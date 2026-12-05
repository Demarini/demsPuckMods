using System;
using System.Text.Json.Serialization;

// Token: 0x02000159 RID: 345
public class PlayerGetPerformanceStatisticsRequest : MatchFilterRequest<PlayerGetPerformanceStatisticsResponse>
{
	// Token: 0x06000A66 RID: 2662 RVA: 0x000158CC File Offset: 0x00013ACC
	public PlayerGetPerformanceStatisticsRequest(MatchFilter filter) : base("playerGetPerformanceStatisticsRequest", filter)
	{
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x06000A67 RID: 2663 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public override bool ReusesRecentAnswer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000A68 RID: 2664 RVA: 0x000158DA File Offset: 0x00013ADA
	protected override void TriggerResponded(PlayerGetPerformanceStatisticsResponse response)
	{
		EventManager.Trigger<PlayerGetPerformanceStatisticsResponded>(new PlayerGetPerformanceStatisticsResponded(this, response));
	}
}
