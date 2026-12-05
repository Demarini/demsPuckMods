using System;

// Token: 0x02000157 RID: 343
public class PlayerGetStatisticsRequest : BackendQuery<PlayerGetStatisticsResponse>
{
	// Token: 0x06000A62 RID: 2658 RVA: 0x00015894 File Offset: 0x00013A94
	public PlayerGetStatisticsRequest() : base("playerGetStatisticsRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x000158A2 File Offset: 0x00013AA2
	protected override void TriggerResponded(PlayerGetStatisticsResponse response)
	{
		EventManager.Trigger<PlayerGetStatisticsResponded>(new PlayerGetStatisticsResponded(this, response));
	}
}
