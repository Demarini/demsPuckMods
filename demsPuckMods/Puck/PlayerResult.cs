using System;

// Token: 0x02000228 RID: 552
public class PlayerResult
{
	// Token: 0x170002DD RID: 733
	// (get) Token: 0x06001126 RID: 4390 RVA: 0x0002764B File Offset: 0x0002584B
	// (set) Token: 0x06001127 RID: 4391 RVA: 0x00027653 File Offset: 0x00025853
	public string steamId { get; set; }

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x06001128 RID: 4392 RVA: 0x0002765C File Offset: 0x0002585C
	// (set) Token: 0x06001129 RID: 4393 RVA: 0x00027664 File Offset: 0x00025864
	public PlayerTeam team { get; set; }

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x0600112A RID: 4394 RVA: 0x0002766D File Offset: 0x0002586D
	// (set) Token: 0x0600112B RID: 4395 RVA: 0x00027675 File Offset: 0x00025875
	public SkaterStatistics skater { get; set; } = new SkaterStatistics();

	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x0600112C RID: 4396 RVA: 0x0002767E File Offset: 0x0002587E
	// (set) Token: 0x0600112D RID: 4397 RVA: 0x00027686 File Offset: 0x00025886
	public GoalieStatistics goalie { get; set; } = new GoalieStatistics();

	// Token: 0x0600112E RID: 4398 RVA: 0x0002768F File Offset: 0x0002588F
	public int GetTotalGoals()
	{
		return this.skater.goals + this.goalie.goals;
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x000276A8 File Offset: 0x000258A8
	public int GetTotalAssists()
	{
		return this.skater.primaryAssists + this.skater.secondaryAssists + this.goalie.primaryAssists + this.goalie.secondaryAssists;
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x000276D9 File Offset: 0x000258D9
	public int GetTotalShotsOnGoal()
	{
		return this.skater.shotsOnGoal + this.goalie.shotsOnGoal;
	}
}
