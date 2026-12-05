using System;

// Token: 0x0200026F RID: 623
public abstract class RoleStatistics
{
	// Token: 0x1700033A RID: 826
	// (get) Token: 0x060013FB RID: 5115 RVA: 0x0002F6DF File Offset: 0x0002D8DF
	// (set) Token: 0x060013FC RID: 5116 RVA: 0x0002F6E7 File Offset: 0x0002D8E7
	public int goals { get; set; }

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x060013FD RID: 5117 RVA: 0x0002F6F0 File Offset: 0x0002D8F0
	// (set) Token: 0x060013FE RID: 5118 RVA: 0x0002F6F8 File Offset: 0x0002D8F8
	public int gameWinningGoals { get; set; }

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x060013FF RID: 5119 RVA: 0x0002F701 File Offset: 0x0002D901
	// (set) Token: 0x06001400 RID: 5120 RVA: 0x0002F709 File Offset: 0x0002D909
	public int primaryAssists { get; set; }

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06001401 RID: 5121 RVA: 0x0002F712 File Offset: 0x0002D912
	// (set) Token: 0x06001402 RID: 5122 RVA: 0x0002F71A File Offset: 0x0002D91A
	public int secondaryAssists { get; set; }

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06001403 RID: 5123 RVA: 0x0002F723 File Offset: 0x0002D923
	// (set) Token: 0x06001404 RID: 5124 RVA: 0x0002F72B File Offset: 0x0002D92B
	public int passesCompleted { get; set; }

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06001405 RID: 5125 RVA: 0x0002F734 File Offset: 0x0002D934
	// (set) Token: 0x06001406 RID: 5126 RVA: 0x0002F73C File Offset: 0x0002D93C
	public int passesAttempted { get; set; }

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06001407 RID: 5127 RVA: 0x0002F745 File Offset: 0x0002D945
	// (set) Token: 0x06001408 RID: 5128 RVA: 0x0002F74D File Offset: 0x0002D94D
	public int shotsOnGoal { get; set; }

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06001409 RID: 5129 RVA: 0x0002F756 File Offset: 0x0002D956
	// (set) Token: 0x0600140A RID: 5130 RVA: 0x0002F75E File Offset: 0x0002D95E
	public int shotAttempts { get; set; }

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x0600140B RID: 5131 RVA: 0x0002F767 File Offset: 0x0002D967
	// (set) Token: 0x0600140C RID: 5132 RVA: 0x0002F76F File Offset: 0x0002D96F
	public int hits { get; set; }

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x0600140D RID: 5133 RVA: 0x0002F778 File Offset: 0x0002D978
	// (set) Token: 0x0600140E RID: 5134 RVA: 0x0002F780 File Offset: 0x0002D980
	public int takeaways { get; set; }

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x0600140F RID: 5135 RVA: 0x0002F789 File Offset: 0x0002D989
	// (set) Token: 0x06001410 RID: 5136 RVA: 0x0002F791 File Offset: 0x0002D991
	public int giveaways { get; set; }

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06001411 RID: 5137 RVA: 0x0002F79A File Offset: 0x0002D99A
	// (set) Token: 0x06001412 RID: 5138 RVA: 0x0002F7A2 File Offset: 0x0002D9A2
	public float timeOnIce { get; set; }

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x06001413 RID: 5139 RVA: 0x0002F7AB File Offset: 0x0002D9AB
	// (set) Token: 0x06001414 RID: 5140 RVA: 0x0002F7B3 File Offset: 0x0002D9B3
	public float distanceSkated { get; set; }
}
