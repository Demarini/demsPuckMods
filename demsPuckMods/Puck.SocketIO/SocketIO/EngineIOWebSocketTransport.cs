using System;
using System.IO;
using System.Net.Security;
using System.Net.WebSockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SocketIO;

internal class EngineIOWebSocketTransport : IEngineIOTransport, IDisposable
{
	private const int ReceiveBufferSize = 8192;

	private readonly Uri serverUri;

	private readonly SocketIOConnectionOptions options;

	private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);

	private readonly byte[] receiveBuffer = new byte[8192];

	private ClientWebSocket socket;

	public EngineIOWebSocketTransport(Uri serverUri, SocketIOConnectionOptions options)
	{
		this.serverUri = serverUri;
		this.options = options;
	}

	public async Task ConnectAsync(CancellationToken cancellationToken)
	{
		socket = new ClientWebSocket();
		if (options.AcceptAnyServerCertificate)
		{
			socket.Options.RemoteCertificateValidationCallback = (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors) => true;
		}
		await socket.ConnectAsync(EngineIOEndPoint.ForWebSocket(serverUri, options.Path), cancellationToken);
	}

	public void AdoptSession(string sessionId)
	{
	}

	public async Task SendAsync(string frame, CancellationToken cancellationToken)
	{
		await sendLock.WaitAsync(cancellationToken);
		try
		{
			ArraySegment<byte> buffer = new ArraySegment<byte>(Encoding.UTF8.GetBytes(frame));
			await socket.SendAsync(buffer, WebSocketMessageType.Text, endOfMessage: true, cancellationToken);
		}
		finally
		{
			sendLock.Release();
		}
	}

	public async Task<string> ReceiveAsync(CancellationToken cancellationToken)
	{
		WebSocketReceiveResult webSocketReceiveResult = await ReceiveChunkAsync(cancellationToken);
		if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
		{
			return null;
		}
		if (webSocketReceiveResult.EndOfMessage)
		{
			return Encoding.UTF8.GetString(receiveBuffer, 0, webSocketReceiveResult.Count);
		}
		return await ReceiveRemainingChunksAsync(webSocketReceiveResult.Count, cancellationToken);
	}

	private Task<WebSocketReceiveResult> ReceiveChunkAsync(CancellationToken cancellationToken)
	{
		return socket.ReceiveAsync(new ArraySegment<byte>(receiveBuffer), cancellationToken);
	}

	private async Task<string> ReceiveRemainingChunksAsync(int firstChunkLength, CancellationToken cancellationToken)
	{
		MemoryStream frame = new MemoryStream();
		frame.Write(receiveBuffer, 0, firstChunkLength);
		WebSocketReceiveResult webSocketReceiveResult;
		do
		{
			webSocketReceiveResult = await ReceiveChunkAsync(cancellationToken);
			if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
			{
				return null;
			}
			frame.Write(receiveBuffer, 0, webSocketReceiveResult.Count);
		}
		while (!webSocketReceiveResult.EndOfMessage);
		return Encoding.UTF8.GetString(frame.GetBuffer(), 0, (int)frame.Length);
	}

	public async Task CloseAsync()
	{
		if (socket != null && socket.State == WebSocketState.Open)
		{
			await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
		}
	}

	public void Dispose()
	{
		socket?.Dispose();
		socket = null;
		sendLock.Dispose();
	}
}
