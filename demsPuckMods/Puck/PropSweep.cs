using System;
using UnityEngine;

public class PropSweep
{
	private const float DistanceEaseMetersPerSecond = 4f;

	private const float TurnToleranceMeters = 0.01f;

	private const int MaxObstacleHits = 16;

	private readonly RaycastHit[] obstacleHits = new RaycastHit[16];

	private readonly Rigidbody body;

	private readonly BoxCollider hull;

	private readonly PropMotor motor;

	private readonly float speed;

	private readonly float acceleration;

	private readonly float deceleration;

	private readonly float clearance;

	private readonly int turnBackLayers;

	private readonly int waitLayers;

	private Vector3 homePosition;

	private Quaternion homeRotation;

	private float distance;

	private float angle;

	private float angleSpeed;

	private float direction;

	public bool IsMoving { get; private set; }

	public PropSweepState State => new PropSweepState
	{
		IsSweeping = IsMoving,
		HomePosition = homePosition,
		HomeRotation = homeRotation
	};

	public PropSweep(Rigidbody body, BoxCollider hull, PropMotorSettings motorSettings, float speed, float acceleration, float deceleration, float clearance, int turnBackLayers, int waitLayers)
	{
		this.body = body;
		this.hull = hull;
		this.speed = speed;
		this.acceleration = acceleration;
		this.deceleration = deceleration;
		this.clearance = clearance;
		this.turnBackLayers = turnBackLayers;
		this.waitLayers = waitLayers;
		motor = new PropMotor(body, motorSettings);
	}

	public static Vector3 GetAimSpot(Vector3 position, Quaternion rotation, float distance)
	{
		return position + VectorMath.Flatten(rotation * Vector3.forward).normalized * distance;
	}

	public void Server_Step(float halfAngle, float aimDistance, bool isPaused, float deltaTime)
	{
		bool flag = halfAngle > 0f;
		bool flag2 = flag && !isPaused;
		if (flag2 && !IsMoving)
		{
			Begin(aimDistance);
		}
		if (!IsMoving)
		{
			return;
		}
		if (!flag && angleSpeed == 0f)
		{
			Stop();
			return;
		}
		if (flag2)
		{
			distance = Mathf.MoveTowards(distance, aimDistance, 4f * deltaTime);
		}
		float num = distance * (MathF.PI / 180f);
		float num2 = speed / num;
		float num3 = deceleration / num;
		bool isWaiting = false;
		float num4 = (flag2 ? Server_GetRoom(halfAngle, num2, num3, num, out isWaiting) : 0f);
		float num5 = direction * Mathf.Min(num2, Mathf.Sqrt(2f * num3 * Mathf.Max(num4, 0f)));
		float num6 = ((num5 * angleSpeed >= 0f && Mathf.Abs(num5) > Mathf.Abs(angleSpeed)) ? (acceleration / num) : num3);
		angleSpeed = Mathf.MoveTowards(angleSpeed, num5, num6 * deltaTime);
		angle += angleSpeed * deltaTime;
		if (flag2 && !isWaiting && num4 * num <= 0.01f)
		{
			direction = 0f - direction;
		}
		GetPose(homePosition, homeRotation, distance, angle, out var position, out var rotation);
		motor.Server_Step(position, rotation, isLifted: false, deltaTime);
	}

	private float Server_GetRoom(float halfAngle, float cruiseSpeed, float angleDeceleration, float metersPerDegree, out bool isWaiting)
	{
		float num = (direction * halfAngle - angle) * direction;
		float num2 = Mathf.Min(cruiseSpeed * cruiseSpeed / (2f * angleDeceleration), Mathf.Max(num, 0f)) + clearance / metersPerDegree;
		GetPose(homePosition, homeRotation, distance, angle, out var position, out var rotation);
		GetPose(homePosition, homeRotation, distance, angle + direction * num2, out var position2, out rotation);
		Vector3 vector = VectorMath.Flatten(position2 - position);
		Transform transform = hull.transform;
		int num3 = Physics.BoxCastNonAlloc(transform.TransformPoint(hull.center) + position - body.position, Vector3.Scale(hull.size, transform.lossyScale) / 2f, vector.normalized, obstacleHits, transform.rotation, vector.magnitude, turnBackLayers | waitLayers, QueryTriggerInteraction.Ignore);
		float num4 = float.PositiveInfinity;
		int num5 = 0;
		for (int i = 0; i < num3; i++)
		{
			RaycastHit raycastHit = obstacleHits[i];
			if (!(raycastHit.collider.attachedRigidbody == body) && !(raycastHit.distance >= num4))
			{
				num4 = raycastHit.distance;
				num5 = raycastHit.collider.gameObject.layer;
			}
		}
		float num6 = (num4 - clearance) / metersPerDegree;
		isWaiting = num6 < num && (waitLayers & (1 << num5)) != 0;
		return Mathf.Min(num, num6);
	}

	public void Stop()
	{
		if (IsMoving)
		{
			IsMoving = false;
			PropUtils.StopOnIce(body);
		}
	}

	private void Begin(float aimDistance)
	{
		IsMoving = true;
		distance = aimDistance;
		angle = 0f;
		angleSpeed = 0f;
		direction = 1f;
		homePosition = body.position;
		homeRotation = Quaternion.Euler(0f, body.rotation.eulerAngles.y, 0f);
		motor.Reset();
	}

	public static void GetPose(Vector3 homePosition, Quaternion homeRotation, float distance, float angle, out Vector3 position, out Quaternion rotation)
	{
		Vector3 aimSpot = GetAimSpot(homePosition, homeRotation, distance);
		position = VectorMath.RotatePointAroundPivot(homePosition, aimSpot, new Vector3(0f, angle, 0f));
		rotation = Quaternion.AngleAxis(angle, Vector3.up) * homeRotation;
	}
}
