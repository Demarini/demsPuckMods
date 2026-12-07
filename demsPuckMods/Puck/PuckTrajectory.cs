using UnityEngine;

public readonly struct PuckTrajectory
{
	private readonly float damping;

	private readonly Vector3 gravity;

	public Vector3 Start { get; }

	public Vector3 Velocity { get; }

	public float HorizontalSpeed { get; }

	public PuckTrajectory(Vector3 start, Vector3 velocity, float damping, Vector3 gravity)
	{
		this.damping = damping;
		this.gravity = gravity;
		Start = start;
		Velocity = velocity;
		HorizontalSpeed = VectorMath.Flatten(velocity).magnitude;
	}

	public bool TryGetArrivalTime(float distance, out float time)
	{
		return TryGetTimeToTravel(distance, HorizontalSpeed, out time);
	}

	public bool TryGetTimeToTravel(float distance, float speed, out float time)
	{
		time = 0f;
		if (speed <= 0f || (damping > 0f && distance >= speed / damping))
		{
			return false;
		}
		time = ((damping > 0f) ? ((0f - Mathf.Log(1f - distance * damping / speed)) / damping) : (distance / speed));
		return true;
	}

	public float GetTimeToSlowTo(float speed)
	{
		if (HorizontalSpeed <= speed)
		{
			return 0f;
		}
		if (!(damping > 0f))
		{
			return float.PositiveInfinity;
		}
		return Mathf.Log(HorizontalSpeed / speed) / damping;
	}

	public Vector3 GetPosition(float time)
	{
		if (damping <= 0f)
		{
			return Start + Velocity * time + gravity * (0.5f * time * time);
		}
		Vector3 vector = gravity / damping;
		return Start + vector * time + (Velocity - vector) * ((1f - Mathf.Exp((0f - damping) * time)) / damping);
	}
}
