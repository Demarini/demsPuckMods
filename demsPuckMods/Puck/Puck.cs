using System;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020003A7 RID: 935
public class Puck : NetworkBehaviour
{
	// Token: 0x17000530 RID: 1328
	// (get) Token: 0x060020BE RID: 8382 RVA: 0x00058F4A File Offset: 0x0005714A
	public bool IsReplay
	{
		get
		{
			return this.isReplay.Value;
		}
	}

	// Token: 0x17000531 RID: 1329
	// (get) Token: 0x060020BF RID: 8383 RVA: 0x00058F57 File Offset: 0x00057157
	// (set) Token: 0x060020C0 RID: 8384 RVA: 0x00058F5F File Offset: 0x0005715F
	[HideInInspector]
	public Vector3 VelocityBeforeCollisions { get; private set; }

	// Token: 0x17000532 RID: 1330
	// (get) Token: 0x060020C1 RID: 8385 RVA: 0x00058F68 File Offset: 0x00057168
	[HideInInspector]
	public float PredictedSpeed
	{
		get
		{
			return this.SynchronizedObject.PredictedLinearVelocity.magnitude;
		}
	}

	// Token: 0x17000533 RID: 1331
	// (get) Token: 0x060020C2 RID: 8386 RVA: 0x00058F7A File Offset: 0x0005717A
	// (set) Token: 0x060020C3 RID: 8387 RVA: 0x00058F82 File Offset: 0x00057182
	[HideInInspector]
	public float ShotSpeed { get; private set; }

	// Token: 0x17000534 RID: 1332
	// (get) Token: 0x060020C4 RID: 8388 RVA: 0x00058F8B File Offset: 0x0005718B
	// (set) Token: 0x060020C5 RID: 8389 RVA: 0x00058F93 File Offset: 0x00057193
	[HideInInspector]
	public bool IsGrounded { get; private set; }

	// Token: 0x17000535 RID: 1333
	// (get) Token: 0x060020C6 RID: 8390 RVA: 0x00058F9C File Offset: 0x0005719C
	[HideInInspector]
	public bool IsFrozen
	{
		get
		{
			return this.Rigidbody.constraints > RigidbodyConstraints.None;
		}
	}

	// Token: 0x17000536 RID: 1334
	// (get) Token: 0x060020C7 RID: 8391 RVA: 0x00058FAC File Offset: 0x000571AC
	[HideInInspector]
	public SphereCollider NetSphereCollider
	{
		get
		{
			return this.netSphereCollider;
		}
	}

	// Token: 0x17000537 RID: 1335
	// (get) Token: 0x060020C8 RID: 8392 RVA: 0x00058FB4 File Offset: 0x000571B4
	[HideInInspector]
	public Collider StickCollider
	{
		get
		{
			return this.stickCollider;
		}
	}

	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x060020C9 RID: 8393 RVA: 0x00058FBC File Offset: 0x000571BC
	[HideInInspector]
	public Collider IceCollider
	{
		get
		{
			return this.iceCollider;
		}
	}

	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x060020CA RID: 8394 RVA: 0x00058FC4 File Offset: 0x000571C4
	// (set) Token: 0x060020CB RID: 8395 RVA: 0x00058FCC File Offset: 0x000571CC
	[HideInInspector]
	public Stick TouchingStick { get; private set; }

	// Token: 0x1700053A RID: 1338
	// (get) Token: 0x060020CC RID: 8396 RVA: 0x00058FD5 File Offset: 0x000571D5
	[HideInInspector]
	public bool IsTouchingStick
	{
		get
		{
			return this.TouchingStick != null;
		}
	}

	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x060020CD RID: 8397 RVA: 0x00058FE3 File Offset: 0x000571E3
	[HideInInspector]
	public float MaxSpeed
	{
		get
		{
			return this.maxSpeed;
		}
	}

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x060020CE RID: 8398 RVA: 0x00058FEB File Offset: 0x000571EB
	[HideInInspector]
	public float MaxAngularSpeed
	{
		get
		{
			return this.maxAngularSpeed;
		}
	}

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x060020CF RID: 8399 RVA: 0x00058FF3 File Offset: 0x000571F3
	[HideInInspector]
	public Player Controller
	{
		get
		{
			return this.control.Controller;
		}
	}

	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00059000 File Offset: 0x00057200
	[HideInInspector]
	public bool HasStickContact
	{
		get
		{
			return this.control.HasStickContact;
		}
	}

	// Token: 0x060020D1 RID: 8401 RVA: 0x0005900D File Offset: 0x0005720D
	public void Server_Initialize(bool isReplayPuck)
	{
		this.isReplay.Reset(isReplayPuck);
	}

	// Token: 0x060020D2 RID: 8402 RVA: 0x0005901C File Offset: 0x0005721C
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
		this.ReplayTouchTracker = base.GetComponent<ReplayTouchTracker>();
		this.CollisionReporter = base.GetComponent<CollisionReporter>();
		this.CollisionReporter.ImpactReported += this.OnImpactReported;
		this.CollisionReporter.ContactStarted += this.OnContactStarted;
		this.CollisionReporter.ContactEnded += this.OnContactEnded;
		this.control = new PuckControl(this);
		this.NetSphereCollider.enabled = false;
	}

	// Token: 0x060020D3 RID: 8403 RVA: 0x000590B8 File Offset: 0x000572B8
	private void FixedUpdate()
	{
		this.VelocityBeforeCollisions = this.Rigidbody.linearVelocity;
		this.Speed = this.Rigidbody.linearVelocity.magnitude;
		this.AngularSpeed = this.Rigidbody.angularVelocity.magnitude;
		this.IsGrounded = Physics.CheckSphere(base.transform.position, this.groundedCheckSphereRadius, this.groundedCheckSphereLayerMask);
		if (this.IsGrounded)
		{
			this.Rigidbody.centerOfMass = base.transform.TransformVector(this.groundedCenterOfMass);
		}
		else
		{
			this.Rigidbody.centerOfMass = Vector3.zero;
		}
		float num = this.IsGrounded ? 0f : Mathf.Clamp(this.PredictedSpeed * 0.025f, 0.15f, 0.75f);
		if (this.NetSphereCollider.radius < num)
		{
			this.NetSphereCollider.radius = num;
		}
		else if (this.NetSphereCollider.radius > num)
		{
			this.NetSphereCollider.radius = Mathf.Lerp(this.NetSphereCollider.radius, num, Time.fixedDeltaTime * 5f);
		}
		if (this.IsTouchingStick)
		{
			this.Server_UpdateStickTensor(this.stickTensor, Quaternion.identity);
			this.TouchingStick = null;
		}
		else
		{
			this.Server_UpdateStickTensor(this.defaultTensor, Quaternion.identity);
		}
		this.Server_UpdateAudio();
	}

	// Token: 0x060020D4 RID: 8404 RVA: 0x0005921A File Offset: 0x0005741A
	public override void OnNetworkSpawn()
	{
		if (base.IsServer && !this.IsReplay)
		{
			PhysicsManager.OnAfterSimulate += this.OnAfterSimulate;
		}
		base.OnNetworkSpawn();
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x00059243 File Offset: 0x00057443
	protected override void OnNetworkPostSpawn()
	{
		PuckRegistry.Add(this);
		EventManager.Trigger<PuckSpawned>(new PuckSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x060020D6 RID: 8406 RVA: 0x0005925C File Offset: 0x0005745C
	public override void OnNetworkDespawn()
	{
		this.FlushContacts();
		this.control.Clear();
		PhysicsManager.OnAfterSimulate -= this.OnAfterSimulate;
		PuckRegistry.Remove(this);
		EventManager.Trigger<PuckDespawned>(new PuckDespawned(this));
		base.OnNetworkDespawn();
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x00059298 File Offset: 0x00057498
	public override void OnDestroy()
	{
		this.CollisionReporter.ImpactReported -= this.OnImpactReported;
		this.CollisionReporter.ContactStarted -= this.OnContactStarted;
		this.CollisionReporter.ContactEnded -= this.OnContactEnded;
		base.transform.DOKill(false);
		base.OnDestroy();
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x000592FD File Offset: 0x000574FD
	public PuckTrajectory PredictTrajectory(Vector3 start, Vector3 velocity)
	{
		return new PuckTrajectory(start, velocity, this.Rigidbody.linearDamping, Physics.gravity);
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x00059318 File Offset: 0x00057518
	public bool IsActivelyTouchedBy(Player player)
	{
		return player && ((player.Stick && this.CollisionReporter.IsTouching(player.Stick.gameObject)) || (player.PlayerBody && this.CollisionReporter.IsTouching(player.PlayerBody.gameObject)));
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x0005937B File Offset: 0x0005757B
	private void Server_UpdateStickTensor(Vector3 inertiaTensor, Quaternion inertiaTensorRotation)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.Rigidbody.inertiaTensor = inertiaTensor;
		this.Rigidbody.inertiaTensorRotation = inertiaTensorRotation;
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x000593A4 File Offset: 0x000575A4
	private void Server_UpdateAudio()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.IsFrozen)
		{
			this.windAudioSource.Server_SetVolume(0f);
			return;
		}
		float time = Mathf.Min(this.Speed / this.MaxSpeed, 1f);
		this.windAudioSource.Server_SetVolume(this.windVolumeCurve.Evaluate(time));
		float time2 = Mathf.Min(this.Speed / this.MaxSpeed, 1f);
		this.windAudioSource.Server_SetPitch(this.windPitchCurve.Evaluate(time2));
	}

	// Token: 0x060020DC RID: 8412 RVA: 0x00059438 File Offset: 0x00057638
	private void OnImpactReported(GameObject gameObject, float force)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!gameObject)
		{
			return;
		}
		string a = LayerMask.LayerToName(gameObject.layer);
		if (a == "Goal Post")
		{
			this.hitGoalPostAudioSource.Server_Play(this.hitGoalPostVolumeCurve.Evaluate(force), this.hitGoalPostPitchCurve.Evaluate(force), true, -1, 0f, true, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
			return;
		}
		if (!(a == "Barrier"))
		{
			this.hitIceAudioSource.Server_Play(this.hitIceVolumeCurve.Evaluate(force), this.hitIcePitchCurve.Evaluate(force), true, -1, 0f, true, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
			return;
		}
		this.hitBoardsAudioSource.Server_Play(this.hitBoardsVolumeCurve.Evaluate(force), this.hitBoardsPitchCurve.Evaluate(force), true, -1, 0f, true, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x0005956F File Offset: 0x0005776F
	public void FlushContacts()
	{
		this.CollisionReporter.Flush();
	}

	// Token: 0x060020DE RID: 8414 RVA: 0x0005957C File Offset: 0x0005777C
	private void OnContactStarted(GameObject other)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Stick stick;
		Player contactPlayer = PlayerUtils.GetContactPlayer(other, out stick);
		if (!contactPlayer)
		{
			return;
		}
		if (stick)
		{
			this.control.HandleStickContactStarted(stick, contactPlayer);
		}
		EventManager.Trigger<PuckTouched>(new PuckTouched(this, contactPlayer, stick != null));
	}

	// Token: 0x060020DF RID: 8415 RVA: 0x000595D0 File Offset: 0x000577D0
	private void OnContactEnded(ContactRelease release)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Stick stick;
		Player contactPlayer = PlayerUtils.GetContactPlayer(release.Other, out stick);
		if (stick)
		{
			this.control.HandleStickContactEnded(stick);
		}
		if (contactPlayer)
		{
			EventManager.Trigger<PuckReleased>(new PuckReleased(this, contactPlayer, stick != null, release.Position, release.Velocity, release.ReleasedAt));
		}
	}

	// Token: 0x060020E0 RID: 8416 RVA: 0x0005963D File Offset: 0x0005783D
	private void OnAfterSimulate(float deltaTime)
	{
		this.control.Update();
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x0005964C File Offset: 0x0005784C
	private void OnCollisionEnter(Collision collision)
	{
		Stick touchingStick;
		if (collision.gameObject.TryGetComponent<Stick>(out touchingStick))
		{
			this.TouchingStick = touchingStick;
			this.ShotSpeed = 0f;
		}
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		if (this.IsGrounded)
		{
			return;
		}
		string a = LayerMask.LayerToName(collision.gameObject.layer);
		Vector3 a2 = Vector3.zero;
		int contactCount = collision.contactCount;
		if (contactCount == 0)
		{
			return;
		}
		for (int i = 0; i < contactCount; i++)
		{
			a2 += collision.GetContact(i).normal;
		}
		a2 /= (float)contactCount;
		float t = Mathf.Abs(Vector3.Dot(collision.relativeVelocity.normalized, a2.normalized));
		if (a == "Goal Net")
		{
			if (this.Rigidbody.linearVelocity.magnitude > this.goalNetLinearVelocityMaximumMagnitude)
			{
				Vector3 b = this.Rigidbody.linearVelocity.normalized * this.goalNetLinearVelocityMaximumMagnitude;
				b.y = 0f;
				this.Rigidbody.linearVelocity = Vector3.Lerp(this.Rigidbody.linearVelocity, b, t);
			}
			if (this.Rigidbody.angularVelocity.magnitude > this.goalNetAngularVelocityMaximumMagnitude)
			{
				Vector3 b2 = this.Rigidbody.angularVelocity.normalized * this.goalNetAngularVelocityMaximumMagnitude;
				this.Rigidbody.angularVelocity = Vector3.Lerp(this.Rigidbody.angularVelocity, b2, t);
			}
		}
	}

	// Token: 0x060020E2 RID: 8418 RVA: 0x000597DC File Offset: 0x000579DC
	private void OnCollisionStay(Collision collision)
	{
		Stick touchingStick;
		if (!collision.gameObject.TryGetComponent<Stick>(out touchingStick))
		{
			return;
		}
		this.TouchingStick = touchingStick;
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x00059800 File Offset: 0x00057A00
	private void OnCollisionExit(Collision collision)
	{
		Stick stick;
		if (!collision.gameObject.TryGetComponent<Stick>(out stick))
		{
			return;
		}
		this.ShotSpeed = this.Speed;
		if (this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Rigidbody.linearVelocity = Vector3.ClampMagnitude(this.Rigidbody.linearVelocity, this.MaxSpeed);
		this.Rigidbody.angularVelocity = Vector3.ClampMagnitude(this.Rigidbody.angularVelocity, this.MaxAngularSpeed);
		Vector3 force = new Vector3(0f, Mathf.Min(0f, -this.Rigidbody.linearVelocity.y), 0f) * 5f;
		this.Rigidbody.AddForce(force, ForceMode.Acceleration);
	}

	// Token: 0x060020E4 RID: 8420 RVA: 0x000598BB File Offset: 0x00057ABB
	public void OnDrawGizmos()
	{
		if (!Application.isEditor)
		{
			return;
		}
		Gizmos.color = Color.black;
		Gizmos.DrawWireSphere(base.transform.position, this.groundedCheckSphereRadius);
	}

	// Token: 0x060020E6 RID: 8422 RVA: 0x00059990 File Offset: 0x00057B90
	protected override void __initializeVariables()
	{
		bool flag = this.isReplay == null;
		if (flag)
		{
			throw new Exception("Puck.isReplay cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isReplay.Initialize(this);
		base.__nameNetworkVariable(this.isReplay, "isReplay");
		this.NetworkVariableFields.Add(this.isReplay);
		base.__initializeVariables();
	}

	// Token: 0x060020E7 RID: 8423 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x000599F3 File Offset: 0x00057BF3
	protected internal override string __getTypeName()
	{
		return "Puck";
	}

	// Token: 0x04000CD3 RID: 3283
	[Header("Settings")]
	[SerializeField]
	private float maxSpeed = 30f;

	// Token: 0x04000CD4 RID: 3284
	[SerializeField]
	private float maxAngularSpeed = 30f;

	// Token: 0x04000CD5 RID: 3285
	[Space(20f)]
	[SerializeField]
	private Vector3 stickTensor = new Vector3(0.006f, 0.002f, 0.006f);

	// Token: 0x04000CD6 RID: 3286
	[SerializeField]
	private Vector3 defaultTensor = new Vector3(0.002f, 0.002f, 0.002f);

	// Token: 0x04000CD7 RID: 3287
	[Space(20f)]
	[SerializeField]
	private float groundedCheckSphereRadius = 0.075f;

	// Token: 0x04000CD8 RID: 3288
	[SerializeField]
	private LayerMask groundedCheckSphereLayerMask;

	// Token: 0x04000CD9 RID: 3289
	[Space(20f)]
	[SerializeField]
	private Vector3 groundedCenterOfMass = new Vector3(0f, -0.01f, 0f);

	// Token: 0x04000CDA RID: 3290
	[Space(20f)]
	[SerializeField]
	private float goalNetLinearVelocityMaximumMagnitude = 2f;

	// Token: 0x04000CDB RID: 3291
	[SerializeField]
	private float goalNetAngularVelocityMaximumMagnitude = 2f;

	// Token: 0x04000CDC RID: 3292
	[Space(20f)]
	[SerializeField]
	private AnimationCurve hitIceVolumeCurve;

	// Token: 0x04000CDD RID: 3293
	[SerializeField]
	private AnimationCurve hitIcePitchCurve;

	// Token: 0x04000CDE RID: 3294
	[SerializeField]
	private AnimationCurve hitBoardsVolumeCurve;

	// Token: 0x04000CDF RID: 3295
	[SerializeField]
	private AnimationCurve hitBoardsPitchCurve;

	// Token: 0x04000CE0 RID: 3296
	[SerializeField]
	private AnimationCurve hitGoalPostVolumeCurve;

	// Token: 0x04000CE1 RID: 3297
	[SerializeField]
	private AnimationCurve hitGoalPostPitchCurve;

	// Token: 0x04000CE2 RID: 3298
	[SerializeField]
	private AnimationCurve windVolumeCurve;

	// Token: 0x04000CE3 RID: 3299
	[SerializeField]
	private AnimationCurve windPitchCurve;

	// Token: 0x04000CE4 RID: 3300
	[Header("References")]
	[SerializeField]
	private PuckElevationIndicator verticalityIndicator;

	// Token: 0x04000CE5 RID: 3301
	[SerializeField]
	private SphereCollider netSphereCollider;

	// Token: 0x04000CE6 RID: 3302
	[SerializeField]
	private Collider stickCollider;

	// Token: 0x04000CE7 RID: 3303
	[SerializeField]
	private Collider iceCollider;

	// Token: 0x04000CE8 RID: 3304
	[Space(20f)]
	[SerializeField]
	private SynchronizedAudio hitIceAudioSource;

	// Token: 0x04000CE9 RID: 3305
	[SerializeField]
	private SynchronizedAudio hitBoardsAudioSource;

	// Token: 0x04000CEA RID: 3306
	[SerializeField]
	private SynchronizedAudio hitGoalPostAudioSource;

	// Token: 0x04000CEB RID: 3307
	[SerializeField]
	private SynchronizedAudio windAudioSource;

	// Token: 0x04000CEC RID: 3308
	private readonly NetworkVariable<bool> isReplay = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000CED RID: 3309
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000CEE RID: 3310
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x04000CEF RID: 3311
	[HideInInspector]
	public ReplayTouchTracker ReplayTouchTracker;

	// Token: 0x04000CF0 RID: 3312
	[HideInInspector]
	public CollisionReporter CollisionReporter;

	// Token: 0x04000CF1 RID: 3313
	[HideInInspector]
	public float Speed;

	// Token: 0x04000CF2 RID: 3314
	[HideInInspector]
	public float AngularSpeed;

	// Token: 0x04000CF7 RID: 3319
	private PuckControl control;
}
