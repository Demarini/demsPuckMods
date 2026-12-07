using System.Text.Json.Serialization;

public class PlayerGetLeaderboardByIdRequest : BackendQuery<PlayerGetLeaderboardByIdResponse>
{
	public string leaderboardId { get; set; }

	[JsonIgnore]
	public override bool ReusesRecentAnswer => true;

	public PlayerGetLeaderboardByIdRequest()
		: base("playerGetLeaderboardByIdRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerGetLeaderboardByIdResponse response)
	{
		EventManager.Trigger(new PlayerGetLeaderboardByIdResponded(this, response));
	}
}
