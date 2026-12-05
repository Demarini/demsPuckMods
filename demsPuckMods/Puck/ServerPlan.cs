using System;

// Token: 0x02000083 RID: 131
public class ServerPlan
{
	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000C06D File Offset: 0x0000A26D
	// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000C075 File Offset: 0x0000A275
	public string kind { get; set; }

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000C07E File Offset: 0x0000A27E
	// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000C086 File Offset: 0x0000A286
	public string gameMode { get; set; }

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000C08F File Offset: 0x0000A28F
	// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000C097 File Offset: 0x0000A297
	public bool isRanked { get; set; }

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000C0A0 File Offset: 0x0000A2A0
	// (set) Token: 0x06000428 RID: 1064 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
	public MatchLineup lineup { get; set; }
}
