using System.Text.Json.Serialization;

public class PlayerGetPerformanceStatisticsRequest : MatchFilterRequest<PlayerGetPerformanceStatisticsResponse>
{
	[JsonIgnore]
	public override bool ReusesRecentAnswer => true;

	public PlayerGetPerformanceStatisticsRequest(MatchFilter filter)
		: base("playerGetPerformanceStatisticsRequest", filter)
	{
	}

	protected override void TriggerResponded(PlayerGetPerformanceStatisticsResponse response)
	{
		EventManager.Trigger(new PlayerGetPerformanceStatisticsResponded(this, response));
	}
}
