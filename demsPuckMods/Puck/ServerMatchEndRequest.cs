public class ServerMatchEndRequest : BackendRequest<ServerMatchEndResponse>
{
	public string matchId { get; set; }

	public GameResult gameResult { get; set; }

	public ServerMatchEndRequest()
		: base("serverMatchEnd", BackendIdentity.Server)
	{
	}

	protected override void TriggerResponded(ServerMatchEndResponse response)
	{
		EventManager.Trigger(new ServerMatchEndResponded(this, response));
	}
}
