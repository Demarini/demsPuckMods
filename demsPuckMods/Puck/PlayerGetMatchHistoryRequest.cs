using System;
using System.Text.Json.Serialization;

// Token: 0x0200015A RID: 346
public class PlayerGetMatchHistoryRequest : MatchFilterRequest<PlayerGetMatchHistoryResponse>
{
	// Token: 0x06000A69 RID: 2665 RVA: 0x000158E8 File Offset: 0x00013AE8
	public PlayerGetMatchHistoryRequest(MatchFilter filter) : base("playerGetMatchHistoryRequest", filter)
	{
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public override bool ReusesRecentAnswer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x000158F6 File Offset: 0x00013AF6
	protected override void TriggerResponded(PlayerGetMatchHistoryResponse response)
	{
		EventManager.Trigger<PlayerGetMatchHistoryResponded>(new PlayerGetMatchHistoryResponded(this, response));
	}
}
