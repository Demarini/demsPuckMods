using UnityEngine;

public static class PuckReleaseClassifier
{
	public static PuckRelease Classify(PlayerSnapshot releaser, PuckTrajectory trajectory)
	{
		if (!TryAimAtGoal(releaser.Team, trajectory, out var isOnTarget))
		{
			return new PuckRelease(releaser, PuckReleaseKind.None);
		}
		return new PuckRelease(releaser, PuckReleaseKind.Shot, isOnTarget);
	}

	public static bool IsOnTarget(PlayerTeam shootingTeam, PuckTrajectory trajectory)
	{
		bool isOnTarget;
		return TryAimAtGoal(shootingTeam, trajectory, out isOnTarget) && isOnTarget;
	}

	private static bool TryAimAtGoal(PlayerTeam shootingTeam, PuckTrajectory trajectory, out bool isOnTarget)
	{
		isOnTarget = false;
		if (!GoalMouth.TryGetAttackedBy(shootingTeam, out var mouth))
		{
			return false;
		}
		if (!TryGetGoalLineCrossing(mouth, trajectory, out var crossing))
		{
			return false;
		}
		isOnTarget = mouth.IsWithinOpening(crossing, 0f);
		return mouth.IsWithinOpening(crossing, 1.25f);
	}

	private static bool TryGetGoalLineCrossing(GoalMouth mouth, PuckTrajectory trajectory, out Vector3 crossing)
	{
		crossing = trajectory.Start;
		float distanceInFront = mouth.GetDistanceInFront(trajectory.Start);
		float approachSpeed = mouth.GetApproachSpeed(trajectory.Velocity);
		if (distanceInFront <= 0f || !trajectory.TryGetTimeToTravel(distanceInFront, approachSpeed, out var time))
		{
			return false;
		}
		if (time > trajectory.GetTimeToSlowTo(0.25f))
		{
			return false;
		}
		crossing = trajectory.GetPosition(time);
		return true;
	}
}
