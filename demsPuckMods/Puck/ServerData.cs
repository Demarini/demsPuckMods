using System;
using System.Text.Json.Serialization;

// Token: 0x02000082 RID: 130
public class ServerData
{
	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000BFF5 File Offset: 0x0000A1F5
	// (set) Token: 0x06000418 RID: 1048 RVA: 0x0000BFFD File Offset: 0x0000A1FD
	public string ipAddress { get; set; }

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000C006 File Offset: 0x0000A206
	// (set) Token: 0x0600041A RID: 1050 RVA: 0x0000C00E File Offset: 0x0000A20E
	public ushort port { get; set; }

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000C017 File Offset: 0x0000A217
	// (set) Token: 0x0600041C RID: 1052 RVA: 0x0000C01F File Offset: 0x0000A21F
	public bool isTrusted { get; set; }

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000C028 File Offset: 0x0000A228
	// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000C030 File Offset: 0x0000A230
	public ServerPlan plan { get; set; }

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000C03C File Offset: 0x0000A23C
	[JsonIgnore]
	public MatchLineup MatchmakingLineup
	{
		get
		{
			ServerPlan plan = this.plan;
			if (plan == null || !(plan.kind == "matchmaking"))
			{
				return null;
			}
			return plan.lineup;
		}
	}
}
