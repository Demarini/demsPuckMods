using UnityEngine;

public readonly struct GoalMouth
{
	private readonly Vector3 center;

	private readonly Vector3 outward;

	private readonly Vector3 across;

	private readonly float halfWidth;

	private readonly float top;

	private GoalMouth(Bounds bounds, Vector3 outward)
	{
		this.outward = outward;
		across = Vector3.Cross(Vector3.up, outward);
		center = bounds.center + outward * GetExtentAlong(bounds, outward);
		halfWidth = GetExtentAlong(bounds, across);
		top = bounds.max.y;
	}

	public static bool TryGetAttackedBy(PlayerTeam attackingTeam, out GoalMouth mouth)
	{
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(attackingTeam);
		Goal goal = ((!opposingTeam.HasValue) ? null : GoalRegistry.GetGoal(opposingTeam.Value));
		Goal goal2 = GoalRegistry.GetGoal(attackingTeam);
		if (!goal || !goal2)
		{
			mouth = default(GoalMouth);
			return false;
		}
		Vector3 vector = VectorMath.Flatten(goal2.MouthBounds.center - goal.MouthBounds.center);
		mouth = new GoalMouth(goal.MouthBounds, vector.normalized);
		return true;
	}

	public float GetDistanceInFront(Vector3 position)
	{
		return Vector3.Dot(position - center, outward);
	}

	public float GetApproachSpeed(Vector3 velocity)
	{
		return 0f - Vector3.Dot(velocity, outward);
	}

	public bool IsWithinOpening(Vector3 position, float margin)
	{
		if (Mathf.Abs(Vector3.Dot(position - center, across)) <= halfWidth + margin)
		{
			return position.y <= top + margin;
		}
		return false;
	}

	private static float GetExtentAlong(Bounds bounds, Vector3 direction)
	{
		return Mathf.Abs(direction.x) * bounds.extents.x + Mathf.Abs(direction.z) * bounds.extents.z;
	}
}
