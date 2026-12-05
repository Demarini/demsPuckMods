using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000510 RID: 1296
public class SaveObjective : TutorialObjective
{
	// Token: 0x1700071A RID: 1818
	// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x00079FC2 File Offset: 0x000781C2
	public int Saves { get; }

	// Token: 0x1700071B RID: 1819
	// (get) Token: 0x06002EDA RID: 11994 RVA: 0x00079FCA File Offset: 0x000781CA
	public override int GoalCount
	{
		get
		{
			return this.Saves;
		}
	}

	// Token: 0x06002EDB RID: 11995 RVA: 0x00079FD2 File Offset: 0x000781D2
	public SaveObjective(string instruction, int saves) : base(instruction)
	{
		this.Saves = saves;
	}

	// Token: 0x06002EDC RID: 11996 RVA: 0x00079FE2 File Offset: 0x000781E2
	public override TutorialObjectiveTracker CreateTracker()
	{
		return new SaveObjectiveTracker();
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x00079FEC File Offset: 0x000781EC
	public override IReadOnlyList<PropPlacement> GetProps(PlayerPosition start)
	{
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(start.Team);
		Goal goal = GoalRegistry.GetGoal(start.Team);
		Goal goal2 = (opposingTeam == null) ? null : GoalRegistry.GetGoal(opposingTeam.Value);
		if (goal == null || goal2 == null)
		{
			return Array.Empty<PropPlacement>();
		}
		Vector3 center = goal.MouthBounds.center;
		Vector3 normalized = VectorMath.Flatten(goal2.MouthBounds.center - center).normalized;
		Vector3 vector = center + normalized * PuckShooter.Distances.GetValue(SaveObjective.ShooterSettings.Distance);
		vector.y = RinkUtils.GetIceHeight(vector);
		return new PropPlacement[]
		{
			new PropPlacement(PropType.PuckShooter, vector, Quaternion.LookRotation(-normalized))
		};
	}

	// Token: 0x040011D7 RID: 4567
	private const int MiddleDistanceNotch = 1;

	// Token: 0x040011D8 RID: 4568
	public static readonly PuckShooterSettings ShooterSettings = new PuckShooterSettings
	{
		IsOn = true,
		Height = PuckShooter.Heights.FirstValueNotch,
		Speed = PuckShooter.Speeds.FirstValueNotch,
		Rate = PuckShooter.Rates.FirstValueNotch,
		Sweep = PuckShooter.Sweeps.FirstValueNotch,
		Distance = 1
	};
}
