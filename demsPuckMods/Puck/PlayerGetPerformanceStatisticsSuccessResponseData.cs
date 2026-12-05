using System;

// Token: 0x02000122 RID: 290
public class PlayerGetPerformanceStatisticsSuccessResponseData
{
	// Token: 0x170001CB RID: 459
	// (get) Token: 0x060009CB RID: 2507 RVA: 0x00015362 File Offset: 0x00013562
	// (set) Token: 0x060009CC RID: 2508 RVA: 0x0001536A File Offset: 0x0001356A
	public MatchResults matches { get; set; }

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x060009CD RID: 2509 RVA: 0x00015373 File Offset: 0x00013573
	// (set) Token: 0x060009CE RID: 2510 RVA: 0x0001537B File Offset: 0x0001357B
	public SkaterStatistics skater { get; set; }

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x060009CF RID: 2511 RVA: 0x00015384 File Offset: 0x00013584
	// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0001538C File Offset: 0x0001358C
	public GoalieStatistics goalie { get; set; }
}
