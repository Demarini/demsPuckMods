public class PlayerStartMatchmakingRequest : BackendRequest<PlayerStartMatchmakingResponse>
{
	public string[] poolIds { get; set; }

	public PlayerStartMatchmakingRequest()
		: base("playerStartMatchmakingRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerStartMatchmakingResponse response)
	{
		EventManager.Trigger(new PlayerStartMatchmakingResponded(this, response));
	}
}
