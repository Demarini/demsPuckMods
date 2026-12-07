using System;
using Unity.Scripting.LifecycleManagement;

internal sealed class JoinTicketRequester
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("JoinTicketRequester");

	private readonly EventListener eventListener = new EventListener();

	private readonly Action<string> issued;

	private readonly Action<string> refused;

	private PlayerJoinTicketRequest request;

	public bool IsRequesting => request != null;

	public JoinTicketRequester(Action<string> issued, Action<string> refused)
	{
		this.issued = issued;
		this.refused = refused;
		eventListener.Subscribe<PlayerJoinTicketResponded>(OnPlayerJoinTicketResponded);
	}

	public void Dispose()
	{
		eventListener.Dispose();
	}

	public void Request(EndPoint endPoint)
	{
		Logger.Info($"Requesting join ticket for {endPoint.ipAddress}:{endPoint.port}");
		request = new PlayerJoinTicketRequest
		{
			ipAddress = endPoint.ipAddress,
			port = endPoint.port
		};
		BackendTransportManager.Send(request);
	}

	public void Cancel()
	{
		request = null;
	}

	private void OnPlayerJoinTicketResponded(PlayerJoinTicketResponded message)
	{
		if (message.Request == request)
		{
			Cancel();
			if (message.Response.success)
			{
				issued(message.Response.data.ticket);
			}
			else
			{
				refused(message.Response.errorData.message);
			}
		}
	}
}
