public class ServerUnauthenticateRequest : BackendRequest<ServerUnauthenticateResponse>
{
	public ServerUnauthenticateRequest()
		: base("serverUnauthenticateRequest", BackendIdentity.Anonymous)
	{
	}

	protected override void TriggerResponded(ServerUnauthenticateResponse response)
	{
		EventManager.Trigger(new ServerUnauthenticateResponded(this, response));
	}
}
