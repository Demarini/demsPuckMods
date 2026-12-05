using System;

// Token: 0x02000500 RID: 1280
public class BladeAngleObjective : TutorialObjective
{
	// Token: 0x06002EA2 RID: 11938 RVA: 0x000798F1 File Offset: 0x00077AF1
	public BladeAngleObjective(string instruction) : base(instruction)
	{
	}

	// Token: 0x06002EA3 RID: 11939 RVA: 0x000798FA File Offset: 0x00077AFA
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new BladeAngleObjectiveTracker();
	}
}
