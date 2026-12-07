public class PlayerSetMaxRttRequest : BackendRequest<PlayerSetMaxRttResponse>
{
	public int maxRtt { get; set; }

	public PlayerSetMaxRttRequest()
		: base("playerSetMaxRttRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerSetMaxRttResponse response)
	{
		EventManager.Trigger(new PlayerSetMaxRttResponded(this, response));
	}
}
