using System;

// Token: 0x02000536 RID: 1334
public abstract class TutorialObjectiveTracker<TObjective> : TutorialObjectiveTracker where TObjective : TutorialObjective
{
	// Token: 0x17000754 RID: 1876
	// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x0007C2C4 File Offset: 0x0007A4C4
	protected new TObjective Objective
	{
		get
		{
			return (!0)((object)base.Objective);
		}
	}
}
