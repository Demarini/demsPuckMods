using System.Text.Json.Serialization;

public class PlayerStartPatreonLinkRequest : BackendRequest<PlayerStartPatreonLinkResponse>
{
	[JsonIgnore]
	public override bool CanTimeOut => true;

	public PlayerStartPatreonLinkRequest()
		: base("playerStartPatreonLinkRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerStartPatreonLinkResponse response)
	{
		EventManager.Trigger(new PlayerStartPatreonLinkResponded(this, response));
	}
}
