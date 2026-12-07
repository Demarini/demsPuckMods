public class PlayerDisbandPartyRequest : BackendRequest<PlayerDisbandPartyResponse>
{
	public PlayerDisbandPartyRequest()
		: base("playerDisbandPartyRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerDisbandPartyResponse response)
	{
		EventManager.Trigger(new PlayerDisbandPartyResponded(this, response));
	}
}
