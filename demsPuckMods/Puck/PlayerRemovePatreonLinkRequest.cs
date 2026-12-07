public class PlayerRemovePatreonLinkRequest : BackendRequest<PlayerRemovePatreonLinkResponse>
{
	public PlayerRemovePatreonLinkRequest()
		: base("playerRemovePatreonLinkRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerRemovePatreonLinkResponse response)
	{
		EventManager.Trigger(new PlayerRemovePatreonLinkResponded(this, response));
	}
}
