public class PlayerDeployServerRequest : BackendRequest<PlayerDeployServerResponse>
{
	public string name { get; set; }

	public int maxPlayers { get; set; }

	public string password { get; set; }

	public string probeId { get; set; }

	public PlayerDeployServerRequest()
		: base("playerDeployServerRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerDeployServerResponse response)
	{
		EventManager.Trigger(new PlayerDeployServerResponded(this, response));
	}
}
