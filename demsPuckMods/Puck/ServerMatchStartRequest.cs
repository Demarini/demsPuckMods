public class ServerMatchStartRequest : BackendRequest<ServerMatchStartResponse>
{
	public string matchId { get; set; }

	public ServerMatchStartRequest()
		: base("serverMatchStart", BackendIdentity.Server)
	{
	}

	protected override void TriggerResponded(ServerMatchStartResponse response)
	{
		EventManager.Trigger(new ServerMatchStartResponded(this, response));
	}
}
