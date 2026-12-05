using System;

// Token: 0x02000514 RID: 1300
public class ScoreObjectiveTracker : TutorialObjectiveTracker
{
	// Token: 0x06002EF3 RID: 12019 RVA: 0x0007A4BE File Offset: 0x000786BE
	public override void HandlePuckEnterGoal(Puck puck)
	{
		base.HandlePuckEnterGoal(puck);
		base.Complete();
	}
}
