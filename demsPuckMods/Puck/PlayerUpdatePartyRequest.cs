public class PlayerUpdatePartyRequest : BackendRequest<PlayerUpdatePartyResponse>
{
	public string steamLobbyId { get; set; }

	public PlayerUpdatePartyRequest()
		: base("playerUpdatePartyRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerUpdatePartyResponse response)
	{
		EventManager.Trigger(new PlayerUpdatePartyResponded(this, response));
	}
}
