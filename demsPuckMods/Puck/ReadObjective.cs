using System;

// Token: 0x0200050B RID: 1291
public class ReadObjective : TutorialObjective
{
	// Token: 0x06002ECD RID: 11981 RVA: 0x000798F1 File Offset: 0x00077AF1
	public ReadObjective(string instruction) : base(instruction)
	{
	}

	// Token: 0x17000719 RID: 1817
	// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000154F1 File Offset: 0x000136F1
	public override bool RequiresContinue
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x00079F22 File Offset: 0x00078122
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new ReadObjectiveTracker();
	}
}
