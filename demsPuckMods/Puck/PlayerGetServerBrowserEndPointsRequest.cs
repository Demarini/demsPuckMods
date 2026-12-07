using System.Text.Json.Serialization;

public class PlayerGetServerBrowserEndPointsRequest : BackendQuery<ServerBrowserEndPointsResponse>
{
	[JsonIgnore]
	public override bool ReusesRecentAnswer => true;

	public PlayerGetServerBrowserEndPointsRequest()
		: base("playerGetServerBrowserEndPointsRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(ServerBrowserEndPointsResponse response)
	{
		EventManager.Trigger(new PlayerGetServerBrowserEndPointsResponded(this, response));
	}
}
