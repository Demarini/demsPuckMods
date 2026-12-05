using System;
using UnityEngine;

// Token: 0x02000256 RID: 598
public readonly struct GoalMouth
{
	// Token: 0x060012F7 RID: 4855 RVA: 0x0002C798 File Offset: 0x0002A998
	private GoalMouth(Bounds bounds, Vector3 outward)
	{
		this.outward = outward;
		this.across = Vector3.Cross(Vector3.up, outward);
		this.center = bounds.center + outward * GoalMouth.GetExtentAlong(bounds, outward);
		this.halfWidth = GoalMouth.GetExtentAlong(bounds, this.across);
		this.top = bounds.max.y;
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x0002C800 File Offset: 0x0002AA00
	public static bool TryGetAttackedBy(PlayerTeam attackingTeam, out GoalMouth mouth)
	{
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(attackingTeam);
		Goal goal = (opposingTeam == null) ? null : GoalRegistry.GetGoal(opposingTeam.Value);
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

	// Token: 0x060012F9 RID: 4857 RVA: 0x0002C88F File Offset: 0x0002AA8F
	public float GetDistanceInFront(Vector3 position)
	{
		return Vector3.Dot(position - this.center, this.outward);
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x0002C8A8 File Offset: 0x0002AAA8
	public float GetApproachSpeed(Vector3 velocity)
	{
		return -Vector3.Dot(velocity, this.outward);
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x0002C8B7 File Offset: 0x0002AAB7
	public bool IsWithinOpening(Vector3 position, float margin)
	{
		return Mathf.Abs(Vector3.Dot(position - this.center, this.across)) <= this.halfWidth + margin && position.y <= this.top + margin;
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x0002C8F4 File Offset: 0x0002AAF4
	private static float GetExtentAlong(Bounds bounds, Vector3 direction)
	{
		return Mathf.Abs(direction.x) * bounds.extents.x + Mathf.Abs(direction.z) * bounds.extents.z;
	}

	// Token: 0x040006CA RID: 1738
	private readonly Vector3 center;

	// Token: 0x040006CB RID: 1739
	private readonly Vector3 outward;

	// Token: 0x040006CC RID: 1740
	private readonly Vector3 across;

	// Token: 0x040006CD RID: 1741
	private readonly float halfWidth;

	// Token: 0x040006CE RID: 1742
	private readonly float top;
}
