using System;

// Token: 0x0200050D RID: 1293
public class RespawnPuckObjective : TutorialObjective
{
	// Token: 0x06002ED2 RID: 11986 RVA: 0x00079C9E File Offset: 0x00077E9E
	public RespawnPuckObjective(string instruction) : base(instruction)
	{
		base.HasProgressBar = false;
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x00079F3A File Offset: 0x0007813A
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new RespawnPuckObjectiveTracker();
	}
}
