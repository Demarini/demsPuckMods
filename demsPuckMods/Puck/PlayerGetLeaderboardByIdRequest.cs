using System;
using System.Text.Json.Serialization;

// Token: 0x0200015B RID: 347
public class PlayerGetLeaderboardByIdRequest : BackendQuery<PlayerGetLeaderboardByIdResponse>
{
	// Token: 0x06000A6C RID: 2668 RVA: 0x00015904 File Offset: 0x00013B04
	public PlayerGetLeaderboardByIdRequest() : base("playerGetLeaderboardByIdRequest", BackendIdentity.Player)
	{
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000A6D RID: 2669 RVA: 0x00015912 File Offset: 0x00013B12
	// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0001591A File Offset: 0x00013B1A
	public string leaderboardId { get; set; }

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000A6F RID: 2671 RVA: 0x000154F1 File Offset: 0x000136F1
	[JsonIgnore]
	public override bool ReusesRecentAnswer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x00015923 File Offset: 0x00013B23
	protected override void TriggerResponded(PlayerGetLeaderboardByIdResponse response)
	{
		EventManager.Trigger<PlayerGetLeaderboardByIdResponded>(new PlayerGetLeaderboardByIdResponded(this, response));
	}
}
