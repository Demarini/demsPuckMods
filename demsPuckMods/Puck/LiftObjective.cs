using System;

// Token: 0x02000507 RID: 1287
public class LiftObjective : TutorialObjective
{
	// Token: 0x06002EC0 RID: 11968 RVA: 0x00079C9E File Offset: 0x00077E9E
	public LiftObjective(string instruction) : base(instruction)
	{
		base.HasProgressBar = false;
	}

	// Token: 0x06002EC1 RID: 11969 RVA: 0x00079CAE File Offset: 0x00077EAE
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new LiftObjectiveTracker();
	}
}
