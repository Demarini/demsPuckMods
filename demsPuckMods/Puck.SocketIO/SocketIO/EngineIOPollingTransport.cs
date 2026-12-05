using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SocketIO;

internal class EngineIOPollingTransport : IEngineIOTransport, IDisposable
{
	private static readonly char[] Separators = new char[1] { '\u001e' };

	private readonly Uri serverUri;

	private readonly SocketIOConnectionOptions options;

	private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);

	private readonly Queue<string> pendingFrames = new Queue<string>();

	private HttpClient client;

	private string sessionId;

	public EngineIOPollingTransport(Uri serverUri, SocketIOConnectionOptions options)
	{
		this.serverUri = serverUri;
		this.options = options;
	}

	public async Task ConnectAsync(CancellationToken cancellationToken)
	{
		client = new HttpClient(CreateHandler())
		{
			Timeout = Timeout.InfiniteTimeSpan
		};
		BufferFrames(await PollAsync(cancellationToken));
	}

	public void AdoptSession(string adoptedSessionId)
	{
		sessionId = adoptedSessionId;
	}

	public async Task SendAsync(string frame, CancellationToken cancellationToken)
	{
		await sendLock.WaitAsync(cancellationToken);
		try
		{
			StringContent content = new StringContent(frame, Encoding.UTF8, "text/plain");
			(await client.PostAsync(CurrentEndPoint(), content, cancellationToken)).EnsureSuccessStatusCode();
		}
		finally
		{
			sendLock.Release();
		}
	}

	public async Task<string> ReceiveAsync(CancellationToken cancellationToken)
	{
		while (pendingFrames.Count == 0)
		{
			cancellationToken.ThrowIfCancellationRequested();
			BufferFrames(await PollAsync(cancellationToken));
		}
		return pendingFrames.Dequeue();
	}

	public async Task CloseAsync()
	{
		if (client != null && !string.IsNullOrEmpty(sessionId))
		{
			await SendAsync(new EngineIOFrame(EngineIOPacketType.Close).ToString(), CancellationToken.None);
		}
	}

	public void Dispose()
	{
		client?.Dispose();
		client = null;
		sendLock.Dispose();
	}

	private HttpClientHandler CreateHandler()
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		if (options.AcceptAnyServerCertificate)
		{
			httpClientHandler.ServerCertificateCustomValidationCallback = (HttpRequestMessage request, X509Certificate2 certificate, X509Chain chain, SslPolicyErrors errors) => true;
		}
		return httpClientHandler;
	}

	private Uri CurrentEndPoint()
	{
		return EngineIOEndPoint.ForPolling(serverUri, options.Path, sessionId);
	}

	private async Task<string> PollAsync(CancellationToken cancellationToken)
	{
		HttpResponseMessage obj = await client.GetAsync(CurrentEndPoint(), cancellationToken);
		obj.EnsureSuccessStatusCode();
		return await obj.Content.ReadAsStringAsync();
	}

	private void BufferFrames(string payload)
	{
		string[] array = payload.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
		foreach (string item in array)
		{
			pendingFrames.Enqueue(item);
		}
	}
}
