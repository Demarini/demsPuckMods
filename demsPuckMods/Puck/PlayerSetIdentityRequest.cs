public class PlayerSetIdentityRequest : BackendRequest<PlayerSetIdentityResponse>
{
	public string username { get; set; }

	public int number { get; set; }

	public PlayerSetIdentityRequest()
		: base("playerSetIdentityRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerSetIdentityResponse response)
	{
		EventManager.Trigger(new PlayerSetIdentityResponded(this, response));
	}
}
