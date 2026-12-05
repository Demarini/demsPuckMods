using System;
using UnityEngine;

// Token: 0x020003BD RID: 957
public readonly struct PuckTrajectory
{
	// Token: 0x1700055B RID: 1371
	// (get) Token: 0x060021B9 RID: 8633 RVA: 0x0005B767 File Offset: 0x00059967
	public Vector3 Start { get; }

	// Token: 0x1700055C RID: 1372
	// (get) Token: 0x060021BA RID: 8634 RVA: 0x0005B76F File Offset: 0x0005996F
	public Vector3 Velocity { get; }

	// Token: 0x1700055D RID: 1373
	// (get) Token: 0x060021BB RID: 8635 RVA: 0x0005B777 File Offset: 0x00059977
	public float HorizontalSpeed { get; }

	// Token: 0x060021BC RID: 8636 RVA: 0x0005B780 File Offset: 0x00059980
	public PuckTrajectory(Vector3 start, Vector3 velocity, float damping, Vector3 gravity)
	{
		this.damping = damping;
		this.gravity = gravity;
		this.Start = start;
		this.Velocity = velocity;
		this.HorizontalSpeed = VectorMath.Flatten(velocity).magnitude;
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x0005B7BE File Offset: 0x000599BE
	public bool TryGetArrivalTime(float distance, out float time)
	{
		return this.TryGetTimeToTravel(distance, this.HorizontalSpeed, out time);
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x0005B7D0 File Offset: 0x000599D0
	public bool TryGetTimeToTravel(float distance, float speed, out float time)
	{
		time = 0f;
		if (speed <= 0f || (this.damping > 0f && distance >= speed / this.damping))
		{
			return false;
		}
		time = ((this.damping > 0f) ? (-Mathf.Log(1f - distance * this.damping / speed) / this.damping) : (distance / speed));
		return true;
	}

	// Token: 0x060021BF RID: 8639 RVA: 0x0005B838 File Offset: 0x00059A38
	public float GetTimeToSlowTo(float speed)
	{
		if (this.HorizontalSpeed <= speed)
		{
			return 0f;
		}
		if (this.damping <= 0f)
		{
			return float.PositiveInfinity;
		}
		return Mathf.Log(this.HorizontalSpeed / speed) / this.damping;
	}

	// Token: 0x060021C0 RID: 8640 RVA: 0x0005B870 File Offset: 0x00059A70
	public Vector3 GetPosition(float time)
	{
		if (this.damping <= 0f)
		{
			return this.Start + this.Velocity * time + this.gravity * (0.5f * time * time);
		}
		Vector3 vector = this.gravity / this.damping;
		return this.Start + vector * time + (this.Velocity - vector) * ((1f - Mathf.Exp(-this.damping * time)) / this.damping);
	}

	// Token: 0x04000D3C RID: 3388
	private readonly float damping;

	// Token: 0x04000D3D RID: 3389
	private readonly Vector3 gravity;
}
