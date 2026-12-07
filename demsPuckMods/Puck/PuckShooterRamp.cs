using UnityEngine;

public class PuckShooterRamp
{
	private readonly Transform ramp;

	private readonly Vector3 pivot;

	private readonly float maxAngle;

	private readonly float turnSpeed;

	public float Angle { get; private set; }

	public PuckShooterRamp(Transform ramp, Vector3 pivot, float maxAngle, float turnSpeed)
	{
		this.ramp = ramp;
		this.pivot = pivot;
		this.maxAngle = maxAngle;
		this.turnSpeed = turnSpeed;
	}

	public void Turn(float pitch, float deltaTime)
	{
		if (!IsInPlace(pitch))
		{
			Angle = Mathf.MoveTowards(Angle, GetTargetAngle(pitch), turnSpeed * deltaTime);
			ramp.localRotation = Quaternion.Euler(Angle, 0f, 0f);
		}
	}

	public bool IsInPlace(float pitch)
	{
		return Angle == GetTargetAngle(pitch);
	}

	public Pose GetLaunchPose(Transform shooter, Vector3 muzzleLocalPosition, float pitch)
	{
		Vector3 vector = new Vector3(0f - pitch, 0f, 0f);
		return new Pose(shooter.TransformPoint(VectorMath.RotatePointAroundPivot(muzzleLocalPosition, pivot, vector)), shooter.rotation * Quaternion.Euler(vector));
	}

	private float GetTargetAngle(float pitch)
	{
		return Mathf.Min(pitch, maxAngle);
	}
}
