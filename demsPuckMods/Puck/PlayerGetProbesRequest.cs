public class PlayerGetProbesRequest : BackendQuery<PlayerGetProbesResponse>
{
	public PlayerGetProbesRequest()
		: base("playerGetProbesRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerGetProbesResponse response)
	{
		EventManager.Trigger(new PlayerGetProbesResponded(this, response));
	}
}
