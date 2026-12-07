public class PlayerLeavePartyRequest : BackendRequest<PlayerLeavePartyResponse>
{
	public PlayerLeavePartyRequest()
		: base("playerLeavePartyRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerLeavePartyResponse response)
	{
		EventManager.Trigger(new PlayerLeavePartyResponded(this, response));
	}
}
