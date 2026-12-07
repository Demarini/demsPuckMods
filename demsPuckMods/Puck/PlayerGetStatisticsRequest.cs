public class PlayerGetStatisticsRequest : BackendQuery<PlayerGetStatisticsResponse>
{
	public PlayerGetStatisticsRequest()
		: base("playerGetStatisticsRequest", BackendIdentity.Player)
	{
	}

	protected override void TriggerResponded(PlayerGetStatisticsResponse response)
	{
		EventManager.Trigger(new PlayerGetStatisticsResponded(this, response));
	}
}
