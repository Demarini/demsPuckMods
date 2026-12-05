using System;
using UnityEngine;

// Token: 0x020002F8 RID: 760
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerBody))]
[RequireComponent(typeof(Hover))]
public class Movement : MonoBehaviour
{
	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06001902 RID: 6402 RVA: 0x0003CF8C File Offset: 0x0003B18C
	[HideInInspector]
	public float Speed
	{
		get
		{
			return new Vector3(this.Rigidbody.linearVelocity.x, 0f, this.Rigidbody.linearVelocity.z).magnitude;
		}
	}

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06001903 RID: 6403 RVA: 0x0003CFCB File Offset: 0x0003B1CB
	[HideInInspector]
	public float SidewaysSpeed
	{
		get
		{
			return base.transform.InverseTransformDirection(this.Rigidbody.linearVelocity).x;
		}
	}

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06001904 RID: 6404 RVA: 0x0003CFE8 File Offset: 0x0003B1E8
	[HideInInspector]
	public float NormalizedMaximumSpeed
	{
		get
		{
			return this.Speed / this.MaximumSpeed;
		}
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06001905 RID: 6405 RVA: 0x0003CFF7 File Offset: 0x0003B1F7
	[HideInInspector]
	public float NormalizedMinimumSpeed
	{
		get
		{
			return this.Speed / this.MinimumSpeed;
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06001906 RID: 6406 RVA: 0x0003D006 File Offset: 0x0003B206
	[HideInInspector]
	public float TurnSpeed
	{
		get
		{
			return Math.Abs(base.transform.InverseTransformVector(this.Rigidbody.angularVelocity).y);
		}
	}

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x06001907 RID: 6407 RVA: 0x0003D028 File Offset: 0x0003B228
	[HideInInspector]
	public float TurnMaxSpeed
	{
		get
		{
			return this.turnMaxSpeed;
		}
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x06001908 RID: 6408 RVA: 0x0003D030 File Offset: 0x0003B230
	[HideInInspector]
	public float MaximumSpeed
	{
		get
		{
			return Mathf.Max(Mathf.Max(this.maxForwardsSpeed, this.maxForwardsSprintSpeed), Mathf.Max(this.maxBackwardsSpeed, this.maxBackwardsSprintSpeed));
		}
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06001909 RID: 6409 RVA: 0x0003D059 File Offset: 0x0003B259
	[HideInInspector]
	public float MinimumSpeed
	{
		get
		{
			return Mathf.Min(Mathf.Min(this.maxForwardsSpeed, this.maxForwardsSprintSpeed), Mathf.Min(this.maxBackwardsSpeed, this.maxBackwardsSprintSpeed));
		}
	}

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x0600190A RID: 6410 RVA: 0x0003D082 File Offset: 0x0003B282
	[HideInInspector]
	public bool IsMovingForwards
	{
		get
		{
			return this.MovementDirection.InverseTransformVector(this.Rigidbody.linearVelocity).z > 0f;
		}
	}

	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x0600190B RID: 6411 RVA: 0x0003D0A6 File Offset: 0x0003B2A6
	[HideInInspector]
	public bool IsMovingBackwards
	{
		get
		{
			return this.MovementDirection.InverseTransformVector(this.Rigidbody.linearVelocity).z < 0f;
		}
	}

	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x0600190C RID: 6412 RVA: 0x0003D0CA File Offset: 0x0003B2CA
	[HideInInspector]
	public bool IsTurningLeft
	{
		get
		{
			return base.transform.InverseTransformVector(this.Rigidbody.angularVelocity).y < 0f;
		}
	}

	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x0600190D RID: 6413 RVA: 0x0003D0EE File Offset: 0x0003B2EE
	[HideInInspector]
	public bool IsTurningRight
	{
		get
		{
			return base.transform.InverseTransformVector(this.Rigidbody.angularVelocity).y > 0f;
		}
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x0003D112 File Offset: 0x0003B312
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
		this.Hover = base.GetComponent<Hover>();
	}

	// Token: 0x0600190F RID: 6415 RVA: 0x0003D138 File Offset: 0x0003B338
	private void Start()
	{
		this.currentMaxSpeed = this.maxForwardsSpeed;
		this.currentAcceleration = this.forwardsAcceleration;
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x0003D152 File Offset: 0x0003B352
	private void FixedUpdate()
	{
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Move();
		this.Turn();
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x0003D170 File Offset: 0x0003B370
	private void Move()
	{
		if (!this.Hover.IsGrounded)
		{
			return;
		}
		if (this.IsMovingForwards)
		{
			if (this.Sprint)
			{
				this.currentMaxSpeed = this.maxForwardsSprintSpeed;
				this.currentAcceleration = ((this.Speed < this.maxForwardsSpeed) ? this.forwardsSprintAcceleration : this.forwardsSprintOverspeedAcceleration);
			}
			else
			{
				this.currentMaxSpeed = this.maxForwardsSpeed;
				this.currentAcceleration = this.forwardsAcceleration;
			}
		}
		else if (this.IsMovingBackwards)
		{
			if (this.Sprint)
			{
				this.currentMaxSpeed = this.maxBackwardsSprintSpeed;
				this.currentAcceleration = ((this.Speed < this.maxForwardsSpeed) ? this.backwardsSprintAcceleration : this.backwardsSprintOverspeedAcceleration);
			}
			else
			{
				this.currentMaxSpeed = this.maxBackwardsSpeed;
				this.currentAcceleration = this.backwardsAcceleration;
			}
		}
		if (this.MoveForwards)
		{
			if (this.IsMovingForwards)
			{
				float d = (this.Speed < this.currentMaxSpeed) ? this.currentAcceleration : 0f;
				this.Rigidbody.AddForce(this.MovementDirection.forward * d, ForceMode.Acceleration);
			}
			else if (this.IsMovingBackwards)
			{
				float d2 = this.brakeAcceleration;
				this.Rigidbody.AddForce(this.MovementDirection.forward * d2, ForceMode.Acceleration);
			}
		}
		else if (this.MoveBackwards)
		{
			if (this.IsMovingBackwards)
			{
				float d3 = (this.Speed < this.currentMaxSpeed) ? this.currentAcceleration : 0f;
				this.Rigidbody.AddForce(-this.MovementDirection.forward * d3, ForceMode.Acceleration);
			}
			else if (this.IsMovingForwards)
			{
				float d4 = this.brakeAcceleration;
				this.Rigidbody.AddForce(-this.MovementDirection.forward * d4, ForceMode.Acceleration);
			}
		}
		if (this.Speed > this.MaximumSpeed)
		{
			this.Rigidbody.linearVelocity *= 1f - this.overspeedDrag * Time.fixedDeltaTime;
		}
		else
		{
			this.Rigidbody.linearVelocity *= 1f - this.drag * Time.fixedDeltaTime;
		}
		this.Rigidbody.linearVelocity *= 1f - this.AmbientDrag * Time.fixedDeltaTime;
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x0003D3C8 File Offset: 0x0003B5C8
	private void Turn()
	{
		if (this.TurnLeft)
		{
			if (this.IsTurningLeft)
			{
				float num = (this.TurnSpeed < this.turnMaxSpeed * this.TurnMultiplier) ? this.turnAcceleration : 0f;
				this.Rigidbody.AddTorque(base.transform.up * -num * this.TurnMultiplier, ForceMode.Acceleration);
			}
			else if (this.IsTurningRight)
			{
				float num2 = this.turnBrakeAcceleration;
				this.Rigidbody.AddTorque(base.transform.up * -num2 * this.TurnMultiplier, ForceMode.Acceleration);
			}
		}
		else if (this.TurnRight)
		{
			if (this.IsTurningRight)
			{
				float d = (this.TurnSpeed < this.turnMaxSpeed * this.TurnMultiplier) ? this.turnAcceleration : 0f;
				this.Rigidbody.AddTorque(base.transform.up * d * this.TurnMultiplier, ForceMode.Acceleration);
			}
			else if (this.IsTurningLeft)
			{
				float d2 = this.turnBrakeAcceleration;
				this.Rigidbody.AddTorque(base.transform.up * d2 * this.TurnMultiplier, ForceMode.Acceleration);
			}
		}
		else if (this.TurnSpeed < this.turnMaxSpeed * this.TurnMultiplier)
		{
			this.Rigidbody.angularVelocity *= 1f - this.turnDrag * Time.fixedDeltaTime;
		}
		if (this.TurnSpeed > this.turnMaxSpeed * this.TurnMultiplier)
		{
			this.Rigidbody.angularVelocity *= 1f - this.turnOverspeedDrag * Time.fixedDeltaTime;
		}
	}

	// Token: 0x0400092E RID: 2350
	[Header("Settings")]
	[Tooltip("Acceleration (m/s²) applied while skating forwards without sprinting, until maxForwardsSpeed is reached.")]
	[SerializeField]
	private float forwardsAcceleration = 2f;

	// Token: 0x0400092F RID: 2351
	[Tooltip("Acceleration (m/s²) applied while sprinting forwards below maxForwardsSpeed.")]
	[SerializeField]
	private float forwardsSprintAcceleration = 4.75f;

	// Token: 0x04000930 RID: 2352
	[Tooltip("Acceleration (m/s²) applied while sprinting forwards once already above maxForwardsSpeed — controls how quickly the sprint band between maxForwardsSpeed and maxForwardsSprintSpeed fills up.")]
	[SerializeField]
	private float forwardsSprintOverspeedAcceleration = 1f;

	// Token: 0x04000931 RID: 2353
	[Tooltip("Acceleration (m/s²) applied while skating backwards without sprinting, until maxBackwardsSpeed is reached.")]
	[SerializeField]
	private float backwardsAcceleration = 1.8f;

	// Token: 0x04000932 RID: 2354
	[Tooltip("Acceleration (m/s²) applied while sprinting backwards below maxForwardsSpeed.")]
	[SerializeField]
	private float backwardsSprintAcceleration = 2f;

	// Token: 0x04000933 RID: 2355
	[Tooltip("Acceleration (m/s²) applied while sprinting backwards once already above maxForwardsSpeed.")]
	[SerializeField]
	private float backwardsSprintOverspeedAcceleration = 1f;

	// Token: 0x04000934 RID: 2356
	[Tooltip("Deceleration (m/s²) applied when movement input opposes the current direction of travel (e.g. holding back while still gliding forwards). Higher = sharper stops.")]
	[SerializeField]
	private float brakeAcceleration = 5f;

	// Token: 0x04000935 RID: 2357
	[Tooltip("Baseline velocity damping applied every physics tick (velocity *= 1 - drag * dt) — the 'ice friction' that makes a coasting player slowly glide to a stop.")]
	[SerializeField]
	private float drag = 0.025f;

	// Token: 0x04000936 RID: 2358
	[Tooltip("Velocity damping applied instead of drag while above MaximumSpeed (e.g. after an external boost or collision) — how quickly excess speed bleeds off.")]
	[SerializeField]
	private float overspeedDrag = 0.025f;

	// Token: 0x04000937 RID: 2359
	[Space(20f)]
	[Tooltip("Speed (m/s) above which forwards acceleration cuts off when not sprinting.")]
	[SerializeField]
	private float maxForwardsSpeed = 7.5f;

	// Token: 0x04000938 RID: 2360
	[Tooltip("Speed (m/s) above which forwards acceleration cuts off while sprinting.")]
	[SerializeField]
	private float maxForwardsSprintSpeed = 8.75f;

	// Token: 0x04000939 RID: 2361
	[Tooltip("Speed (m/s) above which backwards acceleration cuts off when not sprinting.")]
	[SerializeField]
	private float maxBackwardsSpeed = 7.25f;

	// Token: 0x0400093A RID: 2362
	[Tooltip("Speed (m/s) above which backwards acceleration cuts off while sprinting.")]
	[SerializeField]
	private float maxBackwardsSprintSpeed = 7.25f;

	// Token: 0x0400093B RID: 2363
	[Space(20f)]
	[Tooltip("Angular acceleration (rad/s²) applied while turning, until the turn speed cap is reached.")]
	[SerializeField]
	private float turnAcceleration = 1.625f;

	// Token: 0x0400093C RID: 2364
	[Tooltip("Angular deceleration (rad/s²) applied when turn input opposes the current rotation direction — how sharply a turn can be reversed.")]
	[SerializeField]
	private float turnBrakeAcceleration = 3.25f;

	// Token: 0x0400093D RID: 2365
	[Tooltip("Maximum turn rate (rad/s) around the player's up axis. Scaled at runtime by TurnMultiplier.")]
	[SerializeField]
	private float turnMaxSpeed = 1.375f;

	// Token: 0x0400093E RID: 2366
	[Tooltip("Angular velocity damping applied every physics tick while no turn input is held — how quickly rotation settles once the keys are released.")]
	[SerializeField]
	private float turnDrag = 3f;

	// Token: 0x0400093F RID: 2367
	[Tooltip("Angular velocity damping applied while spinning faster than the turn speed cap — bleeds off excess rotation.")]
	[SerializeField]
	private float turnOverspeedDrag = 2.25f;

	// Token: 0x04000940 RID: 2368
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000941 RID: 2369
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x04000942 RID: 2370
	[HideInInspector]
	public Hover Hover;

	// Token: 0x04000943 RID: 2371
	[HideInInspector]
	public bool MoveForwards;

	// Token: 0x04000944 RID: 2372
	[HideInInspector]
	public bool MoveBackwards;

	// Token: 0x04000945 RID: 2373
	[HideInInspector]
	public bool TurnLeft;

	// Token: 0x04000946 RID: 2374
	[HideInInspector]
	public bool TurnRight;

	// Token: 0x04000947 RID: 2375
	[HideInInspector]
	public float TurnMultiplier;

	// Token: 0x04000948 RID: 2376
	[HideInInspector]
	public bool Sprint;

	// Token: 0x04000949 RID: 2377
	[HideInInspector]
	public float AmbientDrag;

	// Token: 0x0400094A RID: 2378
	[HideInInspector]
	public Transform MovementDirection;

	// Token: 0x0400094B RID: 2379
	private float currentMaxSpeed;

	// Token: 0x0400094C RID: 2380
	private float currentAcceleration;
}
