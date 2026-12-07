using System;
using System.Collections.Generic;
using UnityEngine;

public class SaveObjective : TutorialObjective
{
	private const int MiddleDistanceNotch = 1;

	public static readonly PuckShooterSettings ShooterSettings = new PuckShooterSettings
	{
		IsOn = true,
		Height = PuckShooter.Heights.FirstValueNotch,
		Speed = PuckShooter.Speeds.FirstValueNotch,
		Rate = PuckShooter.Rates.FirstValueNotch,
		Sweep = PuckShooter.Sweeps.FirstValueNotch,
		Distance = 1
	};

	public int Saves { get; }

	public override int GoalCount => Saves;

	public SaveObjective(string instruction, int saves)
		: base(instruction)
	{
		Saves = saves;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new SaveObjectiveTracker();
	}

	public override IReadOnlyList<PropPlacement> GetProps(PlayerPosition start)
	{
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(start.Team);
		Goal goal = GoalRegistry.GetGoal(start.Team);
		Goal goal2 = ((!opposingTeam.HasValue) ? null : GoalRegistry.GetGoal(opposingTeam.Value));
		if (goal == null || goal2 == null)
		{
			return Array.Empty<PropPlacement>();
		}
		Vector3 center = goal.MouthBounds.center;
		Vector3 normalized = VectorMath.Flatten(goal2.MouthBounds.center - center).normalized;
		Vector3 vector = center + normalized * PuckShooter.Distances.GetValue(ShooterSettings.Distance);
		vector.y = RinkUtils.GetIceHeight(vector);
		return new PropPlacement[1]
		{
			new PropPlacement(PropType.PuckShooter, vector, Quaternion.LookRotation(-normalized))
		};
	}
}
