public class PlayerAuthenticateRequest : BackendRequest<PlayerAuthenticateResponse>
{
	public string ticket { get; set; }

	public ushort version { get; set; }

	public PlayerAuthenticateRequest()
		: base("playerAuthenticateRequest", BackendIdentity.Anonymous)
	{
	}

	protected override void TriggerResponded(PlayerAuthenticateResponse response)
	{
		EventManager.Trigger(new PlayerAuthenticateResponded(this, response));
	}
}
