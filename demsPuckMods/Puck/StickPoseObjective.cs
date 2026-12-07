using System.Collections.Generic;
using UnityEngine;

public class StickPoseObjective : TutorialObjective
{
	private const float MatchedDegrees = 5f;

	public IReadOnlyList<Vector2> AimAngles { get; }

	public override int GoalCount => AimAngles.Count;

	public StickPoseObjective(string instruction, params Vector2[] aimAngles)
		: base(instruction)
	{
		AimAngles = aimAngles;
	}

	public bool IsMatched(int index, Vector2 aimAngle)
	{
		Vector2 vector = aimAngle - AimAngles[index];
		if (Mathf.Abs(vector.x) <= 5f)
		{
			return Mathf.Abs(vector.y) <= 5f;
		}
		return false;
	}

	public override void GetStickGhosts(TutorialProgress progress, List<Vector2> aimAngles)
	{
		if (progress.ObjectiveStage < AimAngles.Count)
		{
			aimAngles.Add(AimAngles[progress.ObjectiveStage]);
		}
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new StickPoseObjectiveTracker();
	}
}
