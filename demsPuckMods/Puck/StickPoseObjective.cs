using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000517 RID: 1303
public class StickPoseObjective : TutorialObjective
{
	// Token: 0x17000720 RID: 1824
	// (get) Token: 0x06002EFA RID: 12026 RVA: 0x0007A541 File Offset: 0x00078741
	public IReadOnlyList<Vector2> AimAngles { get; }

	// Token: 0x06002EFB RID: 12027 RVA: 0x0007A549 File Offset: 0x00078749
	public StickPoseObjective(string instruction, params Vector2[] aimAngles) : base(instruction)
	{
		this.AimAngles = aimAngles;
	}

	// Token: 0x17000721 RID: 1825
	// (get) Token: 0x06002EFC RID: 12028 RVA: 0x0007A559 File Offset: 0x00078759
	public override int GoalCount
	{
		get
		{
			return this.AimAngles.Count;
		}
	}

	// Token: 0x06002EFD RID: 12029 RVA: 0x0007A568 File Offset: 0x00078768
	public bool IsMatched(int index, Vector2 aimAngle)
	{
		Vector2 vector = aimAngle - this.AimAngles[index];
		return Mathf.Abs(vector.x) <= 5f && Mathf.Abs(vector.y) <= 5f;
	}

	// Token: 0x06002EFE RID: 12030 RVA: 0x0007A5B1 File Offset: 0x000787B1
	public override void GetStickGhosts(TutorialProgress progress, List<Vector2> aimAngles)
	{
		if ((int)progress.ObjectiveStage < this.AimAngles.Count)
		{
			aimAngles.Add(this.AimAngles[(int)progress.ObjectiveStage]);
		}
	}

	// Token: 0x06002EFF RID: 12031 RVA: 0x0007A5DD File Offset: 0x000787DD
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new StickPoseObjectiveTracker();
	}

	// Token: 0x040011E5 RID: 4581
	private const float MatchedDegrees = 5f;
}
