using System;

// Token: 0x0200007B RID: 123
public class MatchmakingManagerStatistics
{
	// Token: 0x170000BD RID: 189
	// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000BE90 File Offset: 0x0000A090
	// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000BE98 File Offset: 0x0000A098
	public int groupPlayerCount { get; set; }

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000BEA1 File Offset: 0x0000A0A1
	// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000BEA9 File Offset: 0x0000A0A9
	public PoolStatistics[] pools { get; set; }
}
