public class PlayerCreatePartyRequest : BackendRequest<PlayerCreatePartyResponse>
{
	public PlayerCreatePartyRequest()
		: base("playerCreatePartyRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerCreatePartyResponse response)
	{
		EventManager.Trigger(new PlayerCreatePartyResponded(this, response));
	}
}
