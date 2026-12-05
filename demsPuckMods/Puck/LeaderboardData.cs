using System;

// Token: 0x0200008D RID: 141
public class LeaderboardData
{
	// Token: 0x170000FE RID: 254
	// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000C4FB File Offset: 0x0000A6FB
	// (set) Token: 0x0600047D RID: 1149 RVA: 0x0000C503 File Offset: 0x0000A703
	public string id { get; set; }

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x0600047E RID: 1150 RVA: 0x0000C50C File Offset: 0x0000A70C
	// (set) Token: 0x0600047F RID: 1151 RVA: 0x0000C514 File Offset: 0x0000A714
	public LeaderboardEntry[] entries { get; set; }

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000C51D File Offset: 0x0000A71D
	// (set) Token: 0x06000481 RID: 1153 RVA: 0x0000C525 File Offset: 0x0000A725
	public int playerCount { get; set; }

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06000482 RID: 1154 RVA: 0x0000C52E File Offset: 0x0000A72E
	// (set) Token: 0x06000483 RID: 1155 RVA: 0x0000C536 File Offset: 0x0000A736
	public double updatedAt { get; set; }
}
