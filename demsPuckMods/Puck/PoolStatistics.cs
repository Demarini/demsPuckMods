using System;

// Token: 0x0200007A RID: 122
public class PoolStatistics
{
	// Token: 0x170000BA RID: 186
	// (get) Token: 0x060003DF RID: 991 RVA: 0x0000BE5D File Offset: 0x0000A05D
	// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000BE65 File Offset: 0x0000A065
	public string id { get; set; }

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000BE6E File Offset: 0x0000A06E
	// (set) Token: 0x060003E2 RID: 994 RVA: 0x0000BE76 File Offset: 0x0000A076
	public double? averageGroupLifetime { get; set; }

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000BE7F File Offset: 0x0000A07F
	// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000BE87 File Offset: 0x0000A087
	public int groupPlayerCount { get; set; }
}
