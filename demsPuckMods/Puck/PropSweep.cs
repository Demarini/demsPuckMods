using System;
using UnityEngine;

// Token: 0x0200039C RID: 924
public class PropSweep
{
	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x06002051 RID: 8273 RVA: 0x00056F25 File Offset: 0x00055125
	// (set) Token: 0x06002052 RID: 8274 RVA: 0x00056F2D File Offset: 0x0005512D
	public bool IsMoving { get; private set; }

	// Token: 0x17000519 RID: 1305
	// (get) Token: 0x06002053 RID: 8275 RVA: 0x00056F38 File Offset: 0x00055138
	public PropSweepState State
	{
		get
		{
			return new PropSweepState
			{
				IsSweeping = this.IsMoving,
				HomePosition = this.homePosition,
				HomeRotation = this.homeRotation
			};
		}
	}

	// Token: 0x06002054 RID: 8276 RVA: 0x00056F78 File Offset: 0x00055178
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
		this.motor = new PropMotor(body, motorSettings);
	}

	// Token: 0x06002055 RID: 8277 RVA: 0x00056FE4 File Offset: 0x000551E4
	public static Vector3 GetAimSpot(Vector3 position, Quaternion rotation, float distance)
	{
		return position + VectorMath.Flatten(rotation * Vector3.forward).normalized * distance;
	}

	// Token: 0x06002056 RID: 8278 RVA: 0x00057018 File Offset: 0x00055218
	public void Server_Step(float halfAngle, float aimDistance, bool isPaused, float deltaTime)
	{
		bool flag = halfAngle > 0f;
		bool flag2 = flag && !isPaused;
		if (flag2 && !this.IsMoving)
		{
			this.Begin(aimDistance);
		}
		if (!this.IsMoving)
		{
			return;
		}
		if (!flag && this.angleSpeed == 0f)
		{
			this.Stop();
			return;
		}
		if (flag2)
		{
			this.distance = Mathf.MoveTowards(this.distance, aimDistance, 4f * deltaTime);
		}
		float num = this.distance * 0.017453292f;
		float num2 = this.speed / num;
		float num3 = this.deceleration / num;
		bool flag3 = false;
		float num4 = flag2 ? this.Server_GetRoom(halfAngle, num2, num3, num, out flag3) : 0f;
		float num5 = this.direction * Mathf.Min(num2, Mathf.Sqrt(2f * num3 * Mathf.Max(num4, 0f)));
		float num6 = (num5 * this.angleSpeed >= 0f && Mathf.Abs(num5) > Mathf.Abs(this.angleSpeed)) ? (this.acceleration / num) : num3;
		this.angleSpeed = Mathf.MoveTowards(this.angleSpeed, num5, num6 * deltaTime);
		this.angle += this.angleSpeed * deltaTime;
		if (flag2 && !flag3 && num4 * num <= 0.01f)
		{
			this.direction = -this.direction;
		}
		Vector3 position;
		Quaternion rotation;
		PropSweep.GetPose(this.homePosition, this.homeRotation, this.distance, this.angle, out position, out rotation);
		this.motor.Server_Step(position, rotation, false, deltaTime);
	}

	// Token: 0x06002057 RID: 8279 RVA: 0x000571A4 File Offset: 0x000553A4
	private float Server_GetRoom(float halfAngle, float cruiseSpeed, float angleDeceleration, float metersPerDegree, out bool isWaiting)
	{
		float num = (this.direction * halfAngle - this.angle) * this.direction;
		float num2 = Mathf.Min(cruiseSpeed * cruiseSpeed / (2f * angleDeceleration), Mathf.Max(num, 0f)) + this.clearance / metersPerDegree;
		Vector3 b;
		Quaternion quaternion;
		PropSweep.GetPose(this.homePosition, this.homeRotation, this.distance, this.angle, out b, out quaternion);
		Vector3 a;
		PropSweep.GetPose(this.homePosition, this.homeRotation, this.distance, this.angle + this.direction * num2, out a, out quaternion);
		Vector3 vector = VectorMath.Flatten(a - b);
		Transform transform = this.hull.transform;
		int num3 = Physics.BoxCastNonAlloc(transform.TransformPoint(this.hull.center) + b - this.body.position, Vector3.Scale(this.hull.size, transform.lossyScale) / 2f, vector.normalized, this.obstacleHits, transform.rotation, vector.magnitude, this.turnBackLayers | this.waitLayers, QueryTriggerInteraction.Ignore);
		float positiveInfinity = float.PositiveInfinity;
		int num4 = 0;
		for (int i = 0; i < num3; i++)
		{
			RaycastHit raycastHit = this.obstacleHits[i];
			if (!(raycastHit.collider.attachedRigidbody == this.body) && raycastHit.distance < positiveInfinity)
			{
				positiveInfinity = raycastHit.distance;
				num4 = raycastHit.collider.gameObject.layer;
			}
		}
		float num5 = (positiveInfinity - this.clearance) / metersPerDegree;
		isWaiting = (num5 < num && (this.waitLayers & 1 << num4) != 0);
		return Mathf.Min(num, num5);
	}

	// Token: 0x06002058 RID: 8280 RVA: 0x00057369 File Offset: 0x00055569
	public void Stop()
	{
		if (!this.IsMoving)
		{
			return;
		}
		this.IsMoving = false;
		PropUtils.StopOnIce(this.body);
	}

	// Token: 0x06002059 RID: 8281 RVA: 0x00057388 File Offset: 0x00055588
	private void Begin(float aimDistance)
	{
		this.IsMoving = true;
		this.distance = aimDistance;
		this.angle = 0f;
		this.angleSpeed = 0f;
		this.direction = 1f;
		this.homePosition = this.body.position;
		this.homeRotation = Quaternion.Euler(0f, this.body.rotation.eulerAngles.y, 0f);
		this.motor.Reset();
	}

	// Token: 0x0600205A RID: 8282 RVA: 0x00057410 File Offset: 0x00055610
	public static void GetPose(Vector3 homePosition, Quaternion homeRotation, float distance, float angle, out Vector3 position, out Quaternion rotation)
	{
		Vector3 aimSpot = PropSweep.GetAimSpot(homePosition, homeRotation, distance);
		position = VectorMath.RotatePointAroundPivot(homePosition, aimSpot, new Vector3(0f, angle, 0f));
		rotation = Quaternion.AngleAxis(angle, Vector3.up) * homeRotation;
	}

	// Token: 0x04000C60 RID: 3168
	private const float DistanceEaseMetersPerSecond = 4f;

	// Token: 0x04000C61 RID: 3169
	private const float TurnToleranceMeters = 0.01f;

	// Token: 0x04000C62 RID: 3170
	private const int MaxObstacleHits = 16;

	// Token: 0x04000C63 RID: 3171
	private readonly RaycastHit[] obstacleHits = new RaycastHit[16];

	// Token: 0x04000C64 RID: 3172
	private readonly Rigidbody body;

	// Token: 0x04000C65 RID: 3173
	private readonly BoxCollider hull;

	// Token: 0x04000C66 RID: 3174
	private readonly PropMotor motor;

	// Token: 0x04000C67 RID: 3175
	private readonly float speed;

	// Token: 0x04000C68 RID: 3176
	private readonly float acceleration;

	// Token: 0x04000C69 RID: 3177
	private readonly float deceleration;

	// Token: 0x04000C6A RID: 3178
	private readonly float clearance;

	// Token: 0x04000C6B RID: 3179
	private readonly int turnBackLayers;

	// Token: 0x04000C6C RID: 3180
	private readonly int waitLayers;

	// Token: 0x04000C6D RID: 3181
	private Vector3 homePosition;

	// Token: 0x04000C6E RID: 3182
	private Quaternion homeRotation;

	// Token: 0x04000C6F RID: 3183
	private float distance;

	// Token: 0x04000C70 RID: 3184
	private float angle;

	// Token: 0x04000C71 RID: 3185
	private float angleSpeed;

	// Token: 0x04000C72 RID: 3186
	private float direction;
}
