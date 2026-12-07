public class PlayerStopMatchmakingRequest : BackendRequest<PlayerStopMatchmakingResponse>
{
	public PlayerStopMatchmakingRequest()
		: base("playerStopMatchmakingRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerStopMatchmakingResponse response)
	{
		EventManager.Trigger(new PlayerStopMatchmakingResponded(this, response));
	}
}
