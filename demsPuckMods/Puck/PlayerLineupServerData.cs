using System;

// Token: 0x02000088 RID: 136
public class PlayerLineupServerData
{
	// Token: 0x170000EE RID: 238
	// (get) Token: 0x06000458 RID: 1112 RVA: 0x0000C3E7 File Offset: 0x0000A5E7
	// (set) Token: 0x06000459 RID: 1113 RVA: 0x0000C3EF File Offset: 0x0000A5EF
	public string id { get; set; }

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
	// (set) Token: 0x0600045B RID: 1115 RVA: 0x0000C400 File Offset: 0x0000A600
	public EndPoint endPoint { get; set; }

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000C409 File Offset: 0x0000A609
	// (set) Token: 0x0600045D RID: 1117 RVA: 0x0000C411 File Offset: 0x0000A611
	public ServerPlan plan { get; set; }

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000C41A File Offset: 0x0000A61A
	// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000C422 File Offset: 0x0000A622
	public PlayerMatchData match { get; set; }

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000C42B File Offset: 0x0000A62B
	// (set) Token: 0x06000461 RID: 1121 RVA: 0x0000C433 File Offset: 0x0000A633
	public bool hasClosedMatch { get; set; }
}
