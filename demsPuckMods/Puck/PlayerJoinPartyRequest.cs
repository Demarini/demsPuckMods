public class PlayerJoinPartyRequest : BackendRequest<PlayerJoinPartyResponse>
{
	public string steamLobbyId { get; set; }

	public PlayerJoinPartyRequest()
		: base("playerJoinPartyRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerJoinPartyResponse response)
	{
		EventManager.Trigger(new PlayerJoinPartyResponded(this, response));
	}
}
