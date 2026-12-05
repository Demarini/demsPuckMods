using System;
using UnityEngine;

// Token: 0x0200026D RID: 621
public static class PuckReleaseClassifier
{
	// Token: 0x060013E8 RID: 5096 RVA: 0x0002F2BC File Offset: 0x0002D4BC
	public static PuckRelease Classify(PlayerSnapshot releaser, PuckTrajectory trajectory)
	{
		bool isOnTarget;
		if (!PuckReleaseClassifier.TryAimAtGoal(releaser.Team, trajectory, out isOnTarget))
		{
			return new PuckRelease(releaser, PuckReleaseKind.None, false);
		}
		return new PuckRelease(releaser, PuckReleaseKind.Shot, isOnTarget);
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x0002F2EC File Offset: 0x0002D4EC
	public static bool IsOnTarget(PlayerTeam shootingTeam, PuckTrajectory trajectory)
	{
		bool flag;
		return PuckReleaseClassifier.TryAimAtGoal(shootingTeam, trajectory, out flag) && flag;
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x0002F304 File Offset: 0x0002D504
	private static bool TryAimAtGoal(PlayerTeam shootingTeam, PuckTrajectory trajectory, out bool isOnTarget)
	{
		isOnTarget = false;
		GoalMouth mouth;
		if (!GoalMouth.TryGetAttackedBy(shootingTeam, out mouth))
		{
			return false;
		}
		Vector3 position;
		if (!PuckReleaseClassifier.TryGetGoalLineCrossing(mouth, trajectory, out position))
		{
			return false;
		}
		isOnTarget = mouth.IsWithinOpening(position, 0f);
		return mouth.IsWithinOpening(position, 1.25f);
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x0002F34C File Offset: 0x0002D54C
	private static bool TryGetGoalLineCrossing(GoalMouth mouth, PuckTrajectory trajectory, out Vector3 crossing)
	{
		crossing = trajectory.Start;
		float distanceInFront = mouth.GetDistanceInFront(trajectory.Start);
		float approachSpeed = mouth.GetApproachSpeed(trajectory.Velocity);
		float num;
		if (distanceInFront <= 0f || !trajectory.TryGetTimeToTravel(distanceInFront, approachSpeed, out num))
		{
			return false;
		}
		if (num > trajectory.GetTimeToSlowTo(0.25f))
		{
			return false;
		}
		crossing = trajectory.GetPosition(num);
		return true;
	}
}
