using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SocketIO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SocketIOBackendTransport : IBackendTransport
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SocketIOBackendTransport");

	private const string BackendUrlAssetName = "backend_url";

	private readonly string url;

	private readonly bool forcePolling;

	private readonly BackendTimings timings;

	private readonly System.Random reconnectRandom = new System.Random();

	private SocketIOConnection socket;

	private CancellationTokenSource cancellationTokenSource;

	private TaskCompletionSource<bool> connectionLoopFinished;

	private bool isTermination;

	private int failedAttempts;

	private DateTime connectedAt = DateTime.MinValue;

	public bool IsConnected
	{
		get
		{
			if (socket != null)
			{
				return socket.Connected;
			}
			return false;
		}
	}

	private bool IsConnectionInProgress => cancellationTokenSource != null;

	public event Action<string> Connecting;

	public event Action Connected;

	public event Action<int, int> Reconnecting;

	public event Action<string> Disconnected;

	public event Action<InMessage> MessageReceived;

	public event Action<BackendRequest, InMessage> ResponseReceived;

	public SocketIOBackendTransport(BackendTimings timings)
	{
		this.timings = timings;
		url = LoadBackendUrl(ApplicationManager.IsDedicatedGameServer);
		forcePolling = bool.TryParse(CommandLineUtils.GetCommandLineArgument("--polling"), out var result) && result;
	}

	public static string LoadBackendUrl(bool isDedicatedGameServer, string[] args = null)
	{
		string text = (isDedicatedGameServer ? CommandLineUtils.GetEnvironmentVariableOrCommandLineArgument("PUCK_BACKEND_URL", "--backendUrl", args) : Environment.GetEnvironmentVariable("PUCK_BACKEND_URL"));
		if (!string.IsNullOrWhiteSpace(text))
		{
			Logger.Info("Backend url overridden at launch");
			return text.Trim();
		}
		TextAsset textAsset = Resources.Load<TextAsset>("backend_url");
		if (textAsset == null)
		{
			Logger.Error("Error loading backend url asset, falling back to ws://localhost:8080");
			return "ws://localhost:8080";
		}
		return textAsset.text.Trim();
	}

	public void Connect()
	{
		ConnectAsync();
	}

	public void Disconnect()
	{
		DisconnectAsync();
	}

	public void Send(BackendRequest request, JsonElement? payload)
	{
		SocketIOConnection connection = socket;
		object[] data = ((!payload.HasValue) ? Array.Empty<object>() : new object[1] { payload.Value });
		Action<SocketIOEventContext> callback = null;
		if (request.HasResponse)
		{
			callback = delegate(SocketIOEventContext eventContext)
			{
				OnResponse(request, eventContext);
			};
		}
		SendMessage(connection, request.MessageName, data, callback);
	}

	private async Task ConnectAsync()
	{
		isTermination = false;
		if (IsConnectionInProgress)
		{
			return;
		}
		Logger.Info("WebSocket connection started");
		this.Connecting?.Invoke(url);
		connectionLoopFinished = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		cancellationTokenSource = new CancellationTokenSource();
		try
		{
			await RunConnectionLoop(cancellationTokenSource.Token);
		}
		finally
		{
			cancellationTokenSource = null;
			connectionLoopFinished.TrySetResult(result: true);
		}
	}

	private async Task RunConnectionLoop(CancellationToken token)
	{
		while (!token.IsCancellationRequested && !isTermination)
		{
			try
			{
				if (failedAttempts > 0)
				{
					await WaitBeforeReconnecting(token);
				}
				CreateSocket();
				await socket.ConnectAsync(token);
				break;
			}
			catch (OperationCanceledException)
			{
				Logger.Warning("WebSocket connection cancelled");
				DisposeSocket();
				break;
			}
			catch (Exception exception)
			{
				failedAttempts++;
				Logger.Error($"WebSocket connection attempt {failedAttempts} failed ({DescribeException(exception)})");
				DisposeSocket();
			}
		}
	}

	private async Task WaitBeforeReconnecting(CancellationToken token)
	{
		int reconnectDelay = GetReconnectDelay(failedAttempts);
		Logger.Warning($"Reconnecting to the backend in {reconnectDelay} ms");
		this.Reconnecting?.Invoke(failedAttempts, reconnectDelay);
		await Task.Delay(reconnectDelay, token);
	}

	private async Task CancelConnection()
	{
		if (IsConnectionInProgress)
		{
			Task<bool> task = connectionLoopFinished.Task;
			if (!cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel();
			}
			await task;
		}
	}

	private async Task DisconnectAsync()
	{
		Logger.Info("WebSocket disconnection started");
		isTermination = true;
		failedAttempts = 0;
		if (IsConnectionInProgress)
		{
			await CancelConnection();
		}
		if (socket != null && socket.Connected)
		{
			await socket.DisconnectAsync();
		}
		DisposeSocket();
	}

	private int GetReconnectDelay(int attempt)
	{
		double num = Math.Min((double)timings.WebSocketReconnect.BaseSeconds * 1000.0 * Math.Pow(2.0, attempt - 1), GetReconnectDelayMaxMilliseconds());
		return (int)(num / 2.0 + reconnectRandom.NextDouble() * (num / 2.0));
	}

	private void CreateSocket()
	{
		if (socket != null)
		{
			DisposeSocket();
		}
		SocketIOConnectionOptions socketIOConnectionOptions = new SocketIOConnectionOptions
		{
			ConnectionTimeout = TimeSpan.FromSeconds(timings.WebSocketConnectionTimeoutSeconds),
			Transport = (forcePolling ? SocketIOTransportKind.Polling : SocketIOTransportKind.WebSocket),
			JsonOptions = BackendTransportManager.JsonOptions,
			AcceptAnyServerCertificate = !UrlUtils.IsSecureUrl(url)
		};
		Logger.Info($"Creating WebSocket (url: {url}, transport: {socketIOConnectionOptions.Transport})");
		socket = new SocketIOConnection(new Uri(url), socketIOConnectionOptions);
		socket.OnConnected += OnConnected;
		socket.OnDisconnected += OnDisconnected;
		socket.OnError += OnError;
		socket.OnWarning += OnWarning;
		socket.OnAnyEvent += OnAny;
	}

	private void DisposeSocket()
	{
		if (socket != null)
		{
			Logger.Info("Disposing WebSocket");
			socket.OnConnected -= OnConnected;
			socket.OnDisconnected -= OnDisconnected;
			socket.OnError -= OnError;
			socket.OnWarning -= OnWarning;
			socket.OnAnyEvent -= OnAny;
			socket.Dispose();
			socket = null;
		}
	}

	private static async Task SendMessage(SocketIOConnection connection, string messageName, object[] data, Action<SocketIOEventContext> callback)
	{
		try
		{
			await connection.EmitAsync(messageName, data, callback);
		}
		catch (Exception ex)
		{
			Logger.Error("WebSocket failed to send message " + messageName + ": " + ex.Message);
		}
	}

	private void OnConnected(object sender, EventArgs args)
	{
		Logger.Info("WebSocket connected");
		connectedAt = DateTime.UtcNow;
		this.Connected?.Invoke();
	}

	private void OnDisconnected(object sender, string reason)
	{
		Logger.Info("WebSocket disconnected (" + reason + ")");
		if (IsTerminationReason(reason))
		{
			isTermination = true;
		}
		this.Disconnected?.Invoke(reason);
		if (!isTermination)
		{
			failedAttempts = ((!WasConnectionStable()) ? (failedAttempts + 1) : 0);
			Connect();
		}
	}

	private bool WasConnectionStable()
	{
		return (DateTime.UtcNow - connectedAt).TotalMilliseconds > GetReconnectDelayMaxMilliseconds();
	}

	private double GetReconnectDelayMaxMilliseconds()
	{
		return (double)timings.WebSocketReconnect.MaxSeconds * 1000.0;
	}

	private static bool IsTerminationReason(string reason)
	{
		return reason == "io client disconnect";
	}

	private void OnError(object sender, string error)
	{
		Logger.Error("WebSocket error: " + error);
	}

	private void OnWarning(object sender, string warning)
	{
		Logger.Warning(warning);
	}

	private static string DescribeException(Exception exception)
	{
		string text = "";
		for (Exception ex = exception; ex != null; ex = ex.InnerException)
		{
			text = text + ((text.Length > 0) ? " ---> " : "") + ex.GetType().Name + ": " + ex.Message;
		}
		return text;
	}

	private void OnAny(string messageName, SocketIOEventContext eventContext)
	{
		this.MessageReceived?.Invoke(new InMessage(messageName, eventContext));
	}

	private void OnResponse(BackendRequest request, SocketIOEventContext eventContext)
	{
		this.ResponseReceived?.Invoke(request, new InMessage(request.MessageName, eventContext));
	}
}
