using System;
using UnityEngine;

// Token: 0x020003A3 RID: 931
public class PuckShooterRamp
{
	// Token: 0x1700052D RID: 1325
	// (get) Token: 0x060020A4 RID: 8356 RVA: 0x00058A24 File Offset: 0x00056C24
	// (set) Token: 0x060020A5 RID: 8357 RVA: 0x00058A2C File Offset: 0x00056C2C
	public float Angle { get; private set; }

	// Token: 0x060020A6 RID: 8358 RVA: 0x00058A35 File Offset: 0x00056C35
	public PuckShooterRamp(Transform ramp, Vector3 pivot, float maxAngle, float turnSpeed)
	{
		this.ramp = ramp;
		this.pivot = pivot;
		this.maxAngle = maxAngle;
		this.turnSpeed = turnSpeed;
	}

	// Token: 0x060020A7 RID: 8359 RVA: 0x00058A5C File Offset: 0x00056C5C
	public void Turn(float pitch, float deltaTime)
	{
		if (this.IsInPlace(pitch))
		{
			return;
		}
		this.Angle = Mathf.MoveTowards(this.Angle, this.GetTargetAngle(pitch), this.turnSpeed * deltaTime);
		this.ramp.localRotation = Quaternion.Euler(this.Angle, 0f, 0f);
	}

	// Token: 0x060020A8 RID: 8360 RVA: 0x00058AB3 File Offset: 0x00056CB3
	public bool IsInPlace(float pitch)
	{
		return this.Angle == this.GetTargetAngle(pitch);
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x00058AC4 File Offset: 0x00056CC4
	public Pose GetLaunchPose(Transform shooter, Vector3 muzzleLocalPosition, float pitch)
	{
		Vector3 vector = new Vector3(-pitch, 0f, 0f);
		return new Pose(shooter.TransformPoint(VectorMath.RotatePointAroundPivot(muzzleLocalPosition, this.pivot, vector)), shooter.rotation * Quaternion.Euler(vector));
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x00058B0D File Offset: 0x00056D0D
	private float GetTargetAngle(float pitch)
	{
		return Mathf.Min(pitch, this.maxAngle);
	}

	// Token: 0x04000CB7 RID: 3255
	private readonly Transform ramp;

	// Token: 0x04000CB8 RID: 3256
	private readonly Vector3 pivot;

	// Token: 0x04000CB9 RID: 3257
	private readonly float maxAngle;

	// Token: 0x04000CBA RID: 3258
	private readonly float turnSpeed;
}
