using System;

// Token: 0x0200050C RID: 1292
public class ReadObjectiveTracker : TutorialObjectiveTracker
{
	// Token: 0x06002ED0 RID: 11984 RVA: 0x00079F29 File Offset: 0x00078129
	public override void Begin(TutorialLessonContext context, Player player, TutorialObjective objective)
	{
		base.Begin(context, player, objective);
		base.Complete();
	}
}
