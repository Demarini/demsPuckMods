using System;
using System.Threading;
using System.Threading.Tasks;

namespace SocketIO;

internal interface IEngineIOTransport : IDisposable
{
	Task ConnectAsync(CancellationToken cancellationToken);

	void AdoptSession(string sessionId);

	Task SendAsync(string frame, CancellationToken cancellationToken);

	Task<string> ReceiveAsync(CancellationToken cancellationToken);

	Task CloseAsync();
}
