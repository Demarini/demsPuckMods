using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SocketIO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020001A2 RID: 418
public class SocketIOBackendTransport : IBackendTransport
{
	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06000C17 RID: 3095 RVA: 0x00019998 File Offset: 0x00017B98
	// (remove) Token: 0x06000C18 RID: 3096 RVA: 0x000199D0 File Offset: 0x00017BD0
	public event Action<string> Connecting;

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x06000C19 RID: 3097 RVA: 0x00019A08 File Offset: 0x00017C08
	// (remove) Token: 0x06000C1A RID: 3098 RVA: 0x00019A40 File Offset: 0x00017C40
	public event Action Connected;

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000C1B RID: 3099 RVA: 0x00019A78 File Offset: 0x00017C78
	// (remove) Token: 0x06000C1C RID: 3100 RVA: 0x00019AB0 File Offset: 0x00017CB0
	public event Action<int, int> Reconnecting;

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x06000C1D RID: 3101 RVA: 0x00019AE8 File Offset: 0x00017CE8
	// (remove) Token: 0x06000C1E RID: 3102 RVA: 0x00019B20 File Offset: 0x00017D20
	public event Action<string> Disconnected;

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x06000C1F RID: 3103 RVA: 0x00019B58 File Offset: 0x00017D58
	// (remove) Token: 0x06000C20 RID: 3104 RVA: 0x00019B90 File Offset: 0x00017D90
	public event Action<InMessage> MessageReceived;

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06000C21 RID: 3105 RVA: 0x00019BC8 File Offset: 0x00017DC8
	// (remove) Token: 0x06000C22 RID: 3106 RVA: 0x00019C00 File Offset: 0x00017E00
	public event Action<BackendRequest, InMessage> ResponseReceived;

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000C23 RID: 3107 RVA: 0x00019C35 File Offset: 0x00017E35
	public bool IsConnected
	{
		get
		{
			return this.socket != null && this.socket.Connected;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00019C4C File Offset: 0x00017E4C
	private bool IsConnectionInProgress
	{
		get
		{
			return this.cancellationTokenSource != null;
		}
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x00019C58 File Offset: 0x00017E58
	public SocketIOBackendTransport()
	{
		this.url = SocketIOBackendTransport.LoadBackendUrl();
		bool flag;
		this.forcePolling = (bool.TryParse(CommandLineUtils.GetCommandLineArgument("--polling", null), out flag) && flag);
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x00019CAC File Offset: 0x00017EAC
	private static string LoadBackendUrl()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("backend_url");
		if (textAsset == null)
		{
			SocketIOBackendTransport.Logger.Error("Error loading backend url asset, falling back to ws://localhost:8080");
			return "ws://localhost:8080";
		}
		return textAsset.text.Trim();
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x00019CED File Offset: 0x00017EED
	public void Connect()
	{
		this.ConnectAsync();
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x00019CF6 File Offset: 0x00017EF6
	public void Disconnect()
	{
		this.DisconnectAsync();
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x00019D00 File Offset: 0x00017F00
	public void Send(BackendRequest request, JsonElement? payload)
	{
		SocketIOConnection connection = this.socket;
		object[] array;
		if (payload == null)
		{
			array = Array.Empty<object>();
		}
		else
		{
			(array = new object[1])[0] = payload.Value;
		}
		object[] data = array;
		Action<SocketIOEventContext> callback = null;
		if (request.HasResponse)
		{
			callback = delegate(SocketIOEventContext eventContext)
			{
				this.OnResponse(request, eventContext);
			};
		}
		SocketIOBackendTransport.SendMessage(connection, request.MessageName, data, callback);
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x00019D80 File Offset: 0x00017F80
	private Task ConnectAsync()
	{
		SocketIOBackendTransport.<ConnectAsync>d__38 <ConnectAsync>d__;
		<ConnectAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<ConnectAsync>d__.<>4__this = this;
		<ConnectAsync>d__.<>1__state = -1;
		<ConnectAsync>d__.<>t__builder.Start<SocketIOBackendTransport.<ConnectAsync>d__38>(ref <ConnectAsync>d__);
		return <ConnectAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x00019DC4 File Offset: 0x00017FC4
	private Task RunConnectionLoop(CancellationToken token)
	{
		SocketIOBackendTransport.<RunConnectionLoop>d__39 <RunConnectionLoop>d__;
		<RunConnectionLoop>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<RunConnectionLoop>d__.<>4__this = this;
		<RunConnectionLoop>d__.token = token;
		<RunConnectionLoop>d__.<>1__state = -1;
		<RunConnectionLoop>d__.<>t__builder.Start<SocketIOBackendTransport.<RunConnectionLoop>d__39>(ref <RunConnectionLoop>d__);
		return <RunConnectionLoop>d__.<>t__builder.Task;
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x00019E10 File Offset: 0x00018010
	private Task WaitBeforeReconnecting(CancellationToken token)
	{
		SocketIOBackendTransport.<WaitBeforeReconnecting>d__40 <WaitBeforeReconnecting>d__;
		<WaitBeforeReconnecting>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<WaitBeforeReconnecting>d__.<>4__this = this;
		<WaitBeforeReconnecting>d__.token = token;
		<WaitBeforeReconnecting>d__.<>1__state = -1;
		<WaitBeforeReconnecting>d__.<>t__builder.Start<SocketIOBackendTransport.<WaitBeforeReconnecting>d__40>(ref <WaitBeforeReconnecting>d__);
		return <WaitBeforeReconnecting>d__.<>t__builder.Task;
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00019E5C File Offset: 0x0001805C
	private Task CancelConnection()
	{
		SocketIOBackendTransport.<CancelConnection>d__41 <CancelConnection>d__;
		<CancelConnection>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<CancelConnection>d__.<>4__this = this;
		<CancelConnection>d__.<>1__state = -1;
		<CancelConnection>d__.<>t__builder.Start<SocketIOBackendTransport.<CancelConnection>d__41>(ref <CancelConnection>d__);
		return <CancelConnection>d__.<>t__builder.Task;
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00019EA0 File Offset: 0x000180A0
	private Task DisconnectAsync()
	{
		SocketIOBackendTransport.<DisconnectAsync>d__42 <DisconnectAsync>d__;
		<DisconnectAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<DisconnectAsync>d__.<>4__this = this;
		<DisconnectAsync>d__.<>1__state = -1;
		<DisconnectAsync>d__.<>t__builder.Start<SocketIOBackendTransport.<DisconnectAsync>d__42>(ref <DisconnectAsync>d__);
		return <DisconnectAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00019EE4 File Offset: 0x000180E4
	private int GetReconnectDelay(int attempt)
	{
		double num = Math.Min(500.0 * Math.Pow(2.0, (double)(attempt - 1)), 30000.0);
		return (int)(num / 2.0 + this.reconnectRandom.NextDouble() * (num / 2.0));
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00019F40 File Offset: 0x00018140
	private void CreateSocket()
	{
		if (this.socket != null)
		{
			this.DisposeSocket();
		}
		SocketIOConnectionOptions socketIOConnectionOptions = new SocketIOConnectionOptions
		{
			ConnectionTimeout = TimeSpan.FromMilliseconds(5000.0),
			Transport = (this.forcePolling ? SocketIOTransportKind.Polling : SocketIOTransportKind.WebSocket),
			JsonOptions = BackendTransportManager.JsonOptions,
			AcceptAnyServerCertificate = !UrlUtils.IsSecureUrl(this.url)
		};
		SocketIOBackendTransport.Logger.Info(string.Format("Creating WebSocket (url: {0}, transport: {1})", this.url, socketIOConnectionOptions.Transport));
		this.socket = new SocketIOConnection(new Uri(this.url), socketIOConnectionOptions);
		this.socket.OnConnected += this.OnConnected;
		this.socket.OnDisconnected += this.OnDisconnected;
		this.socket.OnError += this.OnError;
		this.socket.OnWarning += this.OnWarning;
		this.socket.OnAnyEvent += this.OnAny;
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x0001A058 File Offset: 0x00018258
	private void DisposeSocket()
	{
		if (this.socket == null)
		{
			return;
		}
		SocketIOBackendTransport.Logger.Info("Disposing WebSocket");
		this.socket.OnConnected -= this.OnConnected;
		this.socket.OnDisconnected -= this.OnDisconnected;
		this.socket.OnError -= this.OnError;
		this.socket.OnWarning -= this.OnWarning;
		this.socket.OnAnyEvent -= this.OnAny;
		this.socket.Dispose();
		this.socket = null;
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x0001A104 File Offset: 0x00018304
	private static Task SendMessage(SocketIOConnection connection, string messageName, object[] data, Action<SocketIOEventContext> callback)
	{
		SocketIOBackendTransport.<SendMessage>d__46 <SendMessage>d__;
		<SendMessage>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<SendMessage>d__.connection = connection;
		<SendMessage>d__.messageName = messageName;
		<SendMessage>d__.data = data;
		<SendMessage>d__.callback = callback;
		<SendMessage>d__.<>1__state = -1;
		<SendMessage>d__.<>t__builder.Start<SocketIOBackendTransport.<SendMessage>d__46>(ref <SendMessage>d__);
		return <SendMessage>d__.<>t__builder.Task;
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x0001A15F File Offset: 0x0001835F
	private void OnConnected(object sender, EventArgs args)
	{
		SocketIOBackendTransport.Logger.Info("WebSocket connected");
		this.connectedAt = DateTime.UtcNow;
		Action connected = this.Connected;
		if (connected == null)
		{
			return;
		}
		connected();
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x0001A18C File Offset: 0x0001838C
	private void OnDisconnected(object sender, string reason)
	{
		SocketIOBackendTransport.Logger.Info("WebSocket disconnected (" + reason + ")");
		if (SocketIOBackendTransport.IsTerminationReason(reason))
		{
			this.isTermination = true;
		}
		Action<string> disconnected = this.Disconnected;
		if (disconnected != null)
		{
			disconnected(reason);
		}
		if (this.isTermination)
		{
			return;
		}
		this.failedAttempts = (this.WasConnectionStable() ? 0 : (this.failedAttempts + 1));
		this.Connect();
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x0001A1FC File Offset: 0x000183FC
	private bool WasConnectionStable()
	{
		return (DateTime.UtcNow - this.connectedAt).TotalMilliseconds > 30000.0;
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x0001A22C File Offset: 0x0001842C
	private static bool IsTerminationReason(string reason)
	{
		return reason == "io client disconnect";
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x0001A239 File Offset: 0x00018439
	private void OnError(object sender, string error)
	{
		SocketIOBackendTransport.Logger.Error("WebSocket error: " + error);
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x0001A250 File Offset: 0x00018450
	private void OnWarning(object sender, string warning)
	{
		SocketIOBackendTransport.Logger.Warning(warning);
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0001A260 File Offset: 0x00018460
	private static string DescribeException(Exception exception)
	{
		string text = "";
		for (Exception ex = exception; ex != null; ex = ex.InnerException)
		{
			text = string.Concat(new string[]
			{
				text,
				(text.Length > 0) ? " ---> " : "",
				ex.GetType().Name,
				": ",
				ex.Message
			});
		}
		return text;
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x0001A2C9 File Offset: 0x000184C9
	private void OnAny(string messageName, SocketIOEventContext eventContext)
	{
		Action<InMessage> messageReceived = this.MessageReceived;
		if (messageReceived == null)
		{
			return;
		}
		messageReceived(new InMessage(messageName, eventContext));
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x0001A2E2 File Offset: 0x000184E2
	private void OnResponse(BackendRequest request, SocketIOEventContext eventContext)
	{
		Action<BackendRequest, InMessage> responseReceived = this.ResponseReceived;
		if (responseReceived == null)
		{
			return;
		}
		responseReceived(request, new InMessage(request.MessageName, eventContext));
	}

	// Token: 0x0400041E RID: 1054
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SocketIOBackendTransport");

	// Token: 0x0400041F RID: 1055
	private const string BackendUrlAssetName = "backend_url";

	// Token: 0x04000426 RID: 1062
	private readonly string url;

	// Token: 0x04000427 RID: 1063
	private readonly bool forcePolling;

	// Token: 0x04000428 RID: 1064
	private readonly Random reconnectRandom = new Random();

	// Token: 0x04000429 RID: 1065
	private SocketIOConnection socket;

	// Token: 0x0400042A RID: 1066
	private CancellationTokenSource cancellationTokenSource;

	// Token: 0x0400042B RID: 1067
	private TaskCompletionSource<bool> connectionLoopFinished;

	// Token: 0x0400042C RID: 1068
	private bool isTermination;

	// Token: 0x0400042D RID: 1069
	private int failedAttempts;

	// Token: 0x0400042E RID: 1070
	private DateTime connectedAt = DateTime.MinValue;
}
