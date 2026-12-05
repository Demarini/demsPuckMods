using System;
using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SocketIO;

public class SocketIOConnection : IDisposable
{
	private readonly Uri serverUri;

	private readonly SocketIOConnectionOptions options;

	private readonly ConcurrentDictionary<int, Action<SocketIOEventContext>> acknowledgements = new ConcurrentDictionary<int, Action<SocketIOEventContext>>();

	private IEngineIOTransport transport;

	private CancellationTokenSource sessionCancellation;

	private Timer pingTimeoutTimer;

	private TimeSpan pingDeadline;

	private int lastAckId;

	private int connected;

	public bool Connected => Volatile.Read(ref connected) == 1;

	public event EventHandler OnConnected;

	public event EventHandler<string> OnDisconnected;

	public event EventHandler<string> OnError;

	public event EventHandler<string> OnWarning;

	public event EventHandler OnPing;

	public event Action<string, SocketIOEventContext> OnAnyEvent;

	public SocketIOConnection(Uri serverUri, SocketIOConnectionOptions options)
	{
		this.serverUri = serverUri;
		this.options = options ?? new SocketIOConnectionOptions();
	}

	public async Task ConnectAsync(CancellationToken cancellationToken)
	{
		if (Connected)
		{
			return;
		}
		sessionCancellation = new CancellationTokenSource();
		using CancellationTokenSource handshakeCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, sessionCancellation.Token);
		handshakeCancellation.CancelAfter(options.ConnectionTimeout);
		try
		{
			transport = CreateTransport();
			await transport.ConnectAsync(handshakeCancellation.Token);
			await ExchangeHandshake(handshakeCancellation.Token);
		}
		catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			await TearDownTransport();
			throw new TimeoutException($"Socket.IO handshake timed out after {options.ConnectionTimeout.TotalMilliseconds:F0} ms");
		}
		catch (object obj)
		{
			await TearDownTransport();
			ExceptionDispatchInfo.Capture((obj as Exception) ?? throw obj).Throw();
		}
		Volatile.Write(ref connected, 1);
		ArmPingTimeout();
		this.OnConnected?.Invoke(this, EventArgs.Empty);
		RunReadLoop(sessionCancellation.Token);
	}

	public async Task DisconnectAsync()
	{
		if (transport != null)
		{
			if (Connected)
			{
				await SendDisconnectPacket();
			}
			RaiseDisconnected("io client disconnect");
			sessionCancellation?.Cancel();
			await TearDownTransport();
		}
	}

	public Task EmitAsync(string eventName, object[] data)
	{
		return EmitAsync(eventName, data, null);
	}

	public async Task EmitAsync(string eventName, object[] data, Action<SocketIOEventContext> acknowledgement)
	{
		if (!Connected)
		{
			throw new InvalidOperationException("Cannot emit " + eventName + " while the Socket.IO connection is closed");
		}
		SocketIOPacket packet = new SocketIOPacket(SocketIOPacketType.Event, options.Namespace, RegisterAcknowledgement(acknowledgement), SerializeEventArguments(eventName, data));
		await SendPacket(packet, sessionCancellation.Token);
	}

	public void Dispose()
	{
		Volatile.Write(ref connected, 0);
		pingTimeoutTimer?.Dispose();
		pingTimeoutTimer = null;
		sessionCancellation?.Cancel();
		sessionCancellation = null;
		transport?.Dispose();
		transport = null;
	}

	private IEngineIOTransport CreateTransport()
	{
		if (options.Transport == SocketIOTransportKind.Polling)
		{
			return new EngineIOPollingTransport(serverUri, options);
		}
		return new EngineIOWebSocketTransport(serverUri, options);
	}

	private int? RegisterAcknowledgement(Action<SocketIOEventContext> acknowledgement)
	{
		if (acknowledgement == null)
		{
			return null;
		}
		int num = Interlocked.Increment(ref lastAckId);
		acknowledgements[num] = acknowledgement;
		return num;
	}

	private string SerializeEventArguments(string eventName, object[] data)
	{
		object[] array = new object[((data != null) ? data.Length : 0) + 1];
		array[0] = eventName;
		if (data != null)
		{
			Array.Copy(data, 0, array, 1, data.Length);
		}
		return JsonSerializer.Serialize(array, options.JsonOptions);
	}

	private async Task ExchangeHandshake(CancellationToken cancellationToken)
	{
		EngineIOHandshake engineIOHandshake = EngineIOHandshake.Parse((await ReadOpenFrame(cancellationToken)).Payload);
		pingDeadline = engineIOHandshake.PingDeadline;
		transport.AdoptSession(engineIOHandshake.SessionId);
		await SendPacket(new SocketIOPacket(SocketIOPacketType.Connect, options.Namespace, null, ""), cancellationToken);
		await AwaitNamespaceConnected(cancellationToken);
	}

	private async Task<EngineIOFrame> ReadOpenFrame(CancellationToken cancellationToken)
	{
		EngineIOFrame engineIOFrame;
		while (true)
		{
			engineIOFrame = await ReadFrame(cancellationToken);
			if (engineIOFrame.Type == EngineIOPacketType.Open)
			{
				break;
			}
			await AnswerPing(engineIOFrame, cancellationToken);
		}
		return engineIOFrame;
	}

	private async Task AwaitNamespaceConnected(CancellationToken cancellationToken)
	{
		SocketIOPacket packet;
		while (true)
		{
			EngineIOFrame frame = await ReadFrame(cancellationToken);
			await AnswerPing(frame, cancellationToken);
			if (frame.Type == EngineIOPacketType.Message && SocketIOPacket.TryParse(frame.Payload, out packet))
			{
				if (packet.Type == SocketIOPacketType.Connect)
				{
					return;
				}
				if (packet.Type == SocketIOPacketType.ConnectError)
				{
					break;
				}
			}
		}
		throw new InvalidOperationException("Socket.IO connection refused: " + ReadErrorMessage(packet.Json));
	}

	private async Task<EngineIOFrame> ReadFrame(CancellationToken cancellationToken)
	{
		string text = await transport.ReceiveAsync(cancellationToken);
		if (text == null)
		{
			throw new InvalidOperationException("The Socket.IO transport closed during the handshake");
		}
		if (!EngineIOFrame.TryParse(text, out var frame))
		{
			throw new InvalidOperationException("Received a malformed Engine.IO frame (" + text + ")");
		}
		return frame;
	}

	private async Task RunReadLoop(CancellationToken cancellationToken)
	{
		_ = 1;
		try
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				string text = await transport.ReceiveAsync(cancellationToken);
				if (text == null)
				{
					EndSession("transport close");
					break;
				}
				await HandleFrame(text, cancellationToken);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			EndSession(ex2.Message);
		}
	}

	private async Task HandleFrame(string text, CancellationToken cancellationToken)
	{
		if (!EngineIOFrame.TryParse(text, out var frame))
		{
			RaiseError("Received a malformed Engine.IO frame (" + text + ")");
			return;
		}
		await AnswerPing(frame, cancellationToken);
		if (frame.Type == EngineIOPacketType.Close)
		{
			EndSession("transport close");
		}
		if (frame.Type == EngineIOPacketType.Message)
		{
			HandleMessageIsolated(frame.Payload);
		}
	}

	private void HandleMessageIsolated(string payload)
	{
		try
		{
			HandleMessage(payload);
		}
		catch (Exception ex)
		{
			RaiseError("Failed to handle a Socket.IO packet (" + payload + "): " + ex.Message);
		}
	}

	private async Task AnswerPing(EngineIOFrame frame, CancellationToken cancellationToken)
	{
		if (frame.Type == EngineIOPacketType.Ping)
		{
			ResetPingTimeout();
			await transport.SendAsync(new EngineIOFrame(EngineIOPacketType.Pong).ToString(), cancellationToken);
			this.OnPing?.Invoke(this, EventArgs.Empty);
		}
	}

	private void HandleMessage(string payload)
	{
		if (!SocketIOPacket.TryParse(payload, out var packet))
		{
			RaiseError("Received a malformed Socket.IO packet (" + payload + ")");
			return;
		}
		switch (packet.Type)
		{
		case SocketIOPacketType.Disconnect:
			EndSession("io server disconnect");
			break;
		case SocketIOPacketType.Event:
			DispatchEvent(packet);
			break;
		case SocketIOPacketType.Ack:
			DispatchAcknowledgement(packet);
			break;
		case SocketIOPacketType.ConnectError:
			RaiseError(ReadErrorMessage(packet.Json));
			break;
		case SocketIOPacketType.BinaryEvent:
		case SocketIOPacketType.BinaryAck:
			RaiseWarning("Socket.IO dropped an unsupported binary packet (" + payload + ")");
			break;
		}
	}

	private void DispatchEvent(SocketIOPacket packet)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(packet.Json);
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.ValueKind != JsonValueKind.Array || rootElement.GetArrayLength() == 0)
		{
			RaiseError("Received a Socket.IO event without a name (" + packet.Json + ")");
			return;
		}
		SocketIOEventContext arg = new SocketIOEventContext(packet.Json, ReadArguments(rootElement, 1), options.JsonOptions, CreateAcknowledgeSender(packet.AckId));
		this.OnAnyEvent?.Invoke(rootElement[0].GetString(), arg);
	}

	private Func<object[], CancellationToken, Task> CreateAcknowledgeSender(int? ackId)
	{
		if (!ackId.HasValue)
		{
			return null;
		}
		return (object[] data, CancellationToken cancellationToken) => SendPacket(new SocketIOPacket(SocketIOPacketType.Ack, options.Namespace, ackId.Value, JsonSerializer.Serialize(data, options.JsonOptions)), cancellationToken);
	}

	private void DispatchAcknowledgement(SocketIOPacket packet)
	{
		if (!packet.AckId.HasValue || !acknowledgements.TryRemove(packet.AckId.Value, out var value))
		{
			RaiseWarning("Socket.IO received an acknowledgement with no pending request (" + packet.Json + ")");
		}
		else
		{
			value(new SocketIOEventContext(packet.Json, ReadAcknowledgementArguments(packet.Json), options.JsonOptions, null));
		}
	}

	private static string[] ReadAcknowledgementArguments(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return Array.Empty<string>();
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		if (jsonDocument.RootElement.ValueKind != JsonValueKind.Array)
		{
			return Array.Empty<string>();
		}
		return ReadArguments(jsonDocument.RootElement, 0);
	}

	private static string[] ReadArguments(JsonElement array, int startIndex)
	{
		string[] array2 = new string[array.GetArrayLength() - startIndex];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = array[startIndex + i].GetRawText();
		}
		return array2;
	}

	private void ArmPingTimeout()
	{
		pingTimeoutTimer?.Dispose();
		pingTimeoutTimer = new Timer(delegate
		{
			HandlePingTimeout();
		}, null, pingDeadline, Timeout.InfiniteTimeSpan);
	}

	private void ResetPingTimeout()
	{
		pingTimeoutTimer?.Change(pingDeadline, Timeout.InfiniteTimeSpan);
	}

	private void DisarmPingTimeout()
	{
		pingTimeoutTimer?.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
	}

	private void HandlePingTimeout()
	{
		EndSession("ping timeout");
	}

	private void EndSession(string reason)
	{
		if (Connected)
		{
			sessionCancellation?.Cancel();
			TearDownTransport();
			RaiseDisconnected(reason);
		}
	}

	private string ReadErrorMessage(string json)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			if (jsonDocument.RootElement.TryGetProperty("message", out var value))
			{
				return value.GetString();
			}
			return json;
		}
		catch (JsonException)
		{
			return json;
		}
	}

	private Task SendPacket(SocketIOPacket packet, CancellationToken cancellationToken)
	{
		EngineIOFrame engineIOFrame = new EngineIOFrame(EngineIOPacketType.Message, packet.Encode());
		return transport.SendAsync(engineIOFrame.ToString(), cancellationToken);
	}

	private async Task SendDisconnectPacket()
	{
		try
		{
			await SendPacket(new SocketIOPacket(SocketIOPacketType.Disconnect, options.Namespace, null, ""), CancellationToken.None);
		}
		catch (Exception ex)
		{
			RaiseWarning("Socket.IO failed to send the disconnect packet: " + ex.Message);
		}
	}

	private async Task TearDownTransport()
	{
		IEngineIOTransport closing = Interlocked.Exchange(ref transport, null);
		if (closing != null)
		{
			try
			{
				await closing.CloseAsync();
			}
			catch (Exception ex)
			{
				RaiseWarning("Socket.IO failed to close the transport cleanly: " + ex.Message);
			}
			closing.Dispose();
		}
	}

	private void RaiseDisconnected(string reason)
	{
		if (Interlocked.CompareExchange(ref connected, 0, 1) == 1)
		{
			DisarmPingTimeout();
			acknowledgements.Clear();
			this.OnDisconnected?.Invoke(this, reason);
		}
	}

	private void RaiseError(string error)
	{
		this.OnError?.Invoke(this, error);
	}

	private void RaiseWarning(string warning)
	{
		this.OnWarning?.Invoke(this, warning);
	}
}
