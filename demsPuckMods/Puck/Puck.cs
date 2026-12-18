using System;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine;

public class Puck : NetworkBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private float maxSpeed = 30f;

	[SerializeField]
	private float maxAngularSpeed = 30f;

	[Space(20f)]
	[SerializeField]
	private Vector3 stickTensor = new Vector3(0.006f, 0.002f, 0.006f);

	[SerializeField]
	private Vector3 defaultTensor = new Vector3(0.002f, 0.002f, 0.002f);

	[Space(20f)]
	[SerializeField]
	private float groundedCheckSphereRadius = 0.075f;

	[SerializeField]
	private LayerMask groundedCheckSphereLayerMask;

	[Space(20f)]
	[SerializeField]
	private Vector3 groundedCenterOfMass = new Vector3(0f, -0.01f, 0f);

	[Space(20f)]
	[SerializeField]
	private float goalNetLinearVelocityMaximumMagnitude = 2f;

	[SerializeField]
	private float goalNetAngularVelocityMaximumMagnitude = 2f;

	[Space(20f)]
	[SerializeField]
	private AnimationCurve hitIceVolumeCurve;

	[SerializeField]
	private AnimationCurve hitIcePitchCurve;

	[SerializeField]
	private AnimationCurve hitBoardsVolumeCurve;

	[SerializeField]
	private AnimationCurve hitBoardsPitchCurve;

	[SerializeField]
	private AnimationCurve hitGoalPostVolumeCurve;

	[SerializeField]
	private AnimationCurve hitGoalPostPitchCurve;

	[SerializeField]
	private AnimationCurve windVolumeCurve;

	[SerializeField]
	private AnimationCurve windPitchCurve;

	[Header("References")]
	[SerializeField]
	private PuckElevationIndicator verticalityIndicator;

	[SerializeField]
	private SphereCollider netSphereCollider;

	[SerializeField]
	private Collider stickCollider;

	[SerializeField]
	private Collider iceCollider;

	[Space(20f)]
	[SerializeField]
	private SynchronizedAudio hitIceAudioSource;

	[SerializeField]
	private SynchronizedAudio hitBoardsAudioSource;

	[SerializeField]
	private SynchronizedAudio hitGoalPostAudioSource;

	[SerializeField]
	private SynchronizedAudio windAudioSource;

	private readonly NetworkVariable<bool> isReplay = new NetworkVariable<bool>(value: false);

	[HideInInspector]
	public Rigidbody Rigidbody;

	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	[HideInInspector]
	public ReplayTouchTracker ReplayTouchTracker;

	[HideInInspector]
	public CollisionReporter CollisionReporter;

	[HideInInspector]
	public float Speed;

	[HideInInspector]
	public float AngularSpeed;

	private PuckControl control;

	public bool IsReplay => isReplay.Value;

	[HideInInspector]
	public Vector3 VelocityBeforeCollisions { get; private set; }

	[HideInInspector]
	public float PredictedSpeed => SynchronizedObject.PredictedLinearVelocity.magnitude;

	[HideInInspector]
	public float ShotSpeed { get; private set; }

	[HideInInspector]
	public bool IsGrounded { get; private set; }

	[HideInInspector]
	public bool IsFrozen => Rigidbody.constraints != RigidbodyConstraints.None;

	[HideInInspector]
	public SphereCollider NetSphereCollider => netSphereCollider;

	[HideInInspector]
	public Collider StickCollider => stickCollider;

	[HideInInspector]
	public Collider IceCollider => iceCollider;

	[HideInInspector]
	public Stick TouchingStick { get; private set; }

	[HideInInspector]
	public bool IsTouchingStick => TouchingStick != null;

	[HideInInspector]
	public float MaxSpeed => maxSpeed;

	[HideInInspector]
	public float MaxAngularSpeed => maxAngularSpeed;

	[HideInInspector]
	public Player Controller => control.Controller;

	[HideInInspector]
	public bool HasStickContact => control.HasStickContact;

	public void Server_Initialize(bool isReplayPuck)
	{
		isReplay.Reset(isReplayPuck);
	}

	private void Awake()
	{
		Rigidbody = GetComponent<Rigidbody>();
		SynchronizedObject = GetComponent<SynchronizedObject>();
		ReplayTouchTracker = GetComponent<ReplayTouchTracker>();
		CollisionReporter = GetComponent<CollisionReporter>();
		CollisionReporter.ImpactReported += OnImpactReported;
		CollisionReporter.ContactStarted += OnContactStarted;
		CollisionReporter.ContactEnded += OnContactEnded;
		control = new PuckControl(this);
		NetSphereCollider.enabled = false;
	}

	private void FixedUpdate()
	{
		VelocityBeforeCollisions = Rigidbody.linearVelocity;
		Speed = Rigidbody.linearVelocity.magnitude;
		AngularSpeed = Rigidbody.angularVelocity.magnitude;
		IsGrounded = Physics.CheckSphere(base.transform.position, groundedCheckSphereRadius, groundedCheckSphereLayerMask);
		if (IsGrounded)
		{
			Rigidbody.centerOfMass = base.transform.TransformVector(groundedCenterOfMass);
		}
		else
		{
			Rigidbody.centerOfMass = Vector3.zero;
		}
		float num = (IsGrounded ? 0f : Mathf.Clamp(PredictedSpeed * 0.025f, 0.15f, 0.75f));
		if (NetSphereCollider.radius < num)
		{
			NetSphereCollider.radius = num;
		}
		else if (NetSphereCollider.radius > num)
		{
			NetSphereCollider.radius = Mathf.Lerp(NetSphereCollider.radius, num, Time.fixedDeltaTime * 5f);
		}
		if (IsTouchingStick)
		{
			Server_UpdateStickTensor(stickTensor, Quaternion.identity);
			TouchingStick = null;
		}
		else
		{
			Server_UpdateStickTensor(defaultTensor, Quaternion.identity);
		}
		Server_UpdateAudio();
	}

	public override void OnNetworkSpawn()
	{
		if (base.IsServer && !IsReplay)
		{
			PhysicsManager.OnAfterSimulate += OnAfterSimulate;
		}
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
		PuckRegistry.Add(this);
		EventManager.Trigger(new PuckSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		FlushContacts();
		control.Clear();
		PhysicsManager.OnAfterSimulate -= OnAfterSimulate;
		PuckRegistry.Remove(this);
		EventManager.Trigger(new PuckDespawned(this));
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		CollisionReporter.ImpactReported -= OnImpactReported;
		CollisionReporter.ContactStarted -= OnContactStarted;
		CollisionReporter.ContactEnded -= OnContactEnded;
		base.transform.DOKill();
		base.OnDestroy();
	}

	public PuckTrajectory PredictTrajectory(Vector3 start, Vector3 velocity)
	{
		return new PuckTrajectory(start, velocity, Rigidbody.linearDamping, Physics.gravity);
	}

	public bool IsActivelyTouchedBy(Player player)
	{
		if (!player)
		{
			return false;
		}
		if ((bool)player.Stick && CollisionReporter.IsTouching(player.Stick.gameObject))
		{
			return true;
		}
		if ((bool)player.PlayerBody)
		{
			return CollisionReporter.IsTouching(player.PlayerBody.gameObject);
		}
		return false;
	}

	public bool HasContactWith(Player player)
	{
		if ((bool)player.Stick && CollisionReporter.HasContact(player.Stick.gameObject))
		{
			return true;
		}
		if ((bool)player.PlayerBody)
		{
			return CollisionReporter.HasContact(player.PlayerBody.gameObject);
		}
		return false;
	}

	private void Server_UpdateStickTensor(Vector3 inertiaTensor, Quaternion inertiaTensorRotation)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Rigidbody.inertiaTensor = inertiaTensor;
			Rigidbody.inertiaTensorRotation = inertiaTensorRotation;
		}
	}

	private void Server_UpdateAudio()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			if (IsFrozen)
			{
				windAudioSource.Server_SetVolume(0f);
				return;
			}
			float time = Mathf.Min(Speed / MaxSpeed, 1f);
			windAudioSource.Server_SetVolume(windVolumeCurve.Evaluate(time));
			float time2 = Mathf.Min(Speed / MaxSpeed, 1f);
			windAudioSource.Server_SetPitch(windPitchCurve.Evaluate(time2));
		}
	}

	private void OnImpactReported(GameObject gameObject, float force)
	{
		if (!NetworkManager.Singleton.IsServer || !gameObject)
		{
			return;
		}
		string text = LayerMask.LayerToName(gameObject.layer);
		if (!(text == "Goal Post"))
		{
			if (text == "Barrier")
			{
				hitBoardsAudioSource.Server_Play(hitBoardsVolumeCurve.Evaluate(force), hitBoardsPitchCurve.Evaluate(force), isOneShot: true, -1, 0f, randomClip: true);
			}
			else
			{
				hitIceAudioSource.Server_Play(hitIceVolumeCurve.Evaluate(force), hitIcePitchCurve.Evaluate(force), isOneShot: true, -1, 0f, randomClip: true);
			}
		}
		else
		{
			hitGoalPostAudioSource.Server_Play(hitGoalPostVolumeCurve.Evaluate(force), hitGoalPostPitchCurve.Evaluate(force), isOneShot: true, -1, 0f, randomClip: true);
		}
	}

	public void FlushContacts()
	{
		CollisionReporter.Flush();
	}

	private void OnContactStarted(GameObject other)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Stick stick;
		Player contactPlayer = PlayerUtils.GetContactPlayer(other, out stick);
		if ((bool)contactPlayer)
		{
			if ((bool)stick)
			{
				control.HandleStickContactStarted(stick, contactPlayer);
			}
			EventManager.Trigger(new PuckTouched(this, contactPlayer, stick != null));
		}
	}

	private void OnContactEnded(ContactRelease release)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Stick stick;
			Player contactPlayer = PlayerUtils.GetContactPlayer(release.Other, out stick);
			if ((bool)stick)
			{
				control.HandleStickContactEnded(stick);
			}
			if ((bool)contactPlayer)
			{
				EventManager.Trigger(new PuckReleased(this, contactPlayer, stick != null, release.Position, release.Velocity, release.ReleasedAt));
			}
		}
	}

	private void OnAfterSimulate(float deltaTime)
	{
		control.Update();
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.TryGetComponent<Stick>(out var component))
		{
			TouchingStick = component;
			ShotSpeed = 0f;
		}
		if (SynchronizedObject.IsDrivenExternally || IsGrounded)
		{
			return;
		}
		string text = LayerMask.LayerToName(collision.gameObject.layer);
		Vector3 zero = Vector3.zero;
		int contactCount = collision.contactCount;
		if (contactCount == 0)
		{
			return;
		}
		for (int i = 0; i < contactCount; i++)
		{
			zero += collision.GetContact(i).normal;
		}
		zero /= (float)contactCount;
		float t = Mathf.Abs(Vector3.Dot(collision.relativeVelocity.normalized, zero.normalized));
		if (text == "Goal Net")
		{
			if (Rigidbody.linearVelocity.magnitude > goalNetLinearVelocityMaximumMagnitude)
			{
				Vector3 b = Rigidbody.linearVelocity.normalized * goalNetLinearVelocityMaximumMagnitude;
				b.y = 0f;
				Rigidbody.linearVelocity = Vector3.Lerp(Rigidbody.linearVelocity, b, t);
			}
			if (Rigidbody.angularVelocity.magnitude > goalNetAngularVelocityMaximumMagnitude)
			{
				Vector3 b2 = Rigidbody.angularVelocity.normalized * goalNetAngularVelocityMaximumMagnitude;
				Rigidbody.angularVelocity = Vector3.Lerp(Rigidbody.angularVelocity, b2, t);
			}
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		if (collision.gameObject.TryGetComponent<Stick>(out var component))
		{
			TouchingStick = component;
		}
	}

	private void OnCollisionExit(Collision collision)
	{
		if (collision.gameObject.TryGetComponent<Stick>(out var _))
		{
			ShotSpeed = Speed;
			if (!SynchronizedObject.IsDrivenExternally)
			{
				Rigidbody.linearVelocity = Vector3.ClampMagnitude(Rigidbody.linearVelocity, MaxSpeed);
				Rigidbody.angularVelocity = Vector3.ClampMagnitude(Rigidbody.angularVelocity, MaxAngularSpeed);
				Vector3 force = new Vector3(0f, Mathf.Min(0f, 0f - Rigidbody.linearVelocity.y), 0f) * 5f;
				Rigidbody.AddForce(force, ForceMode.Acceleration);
			}
		}
	}

	public void OnDrawGizmos()
	{
		if (Application.isEditor)
		{
			Gizmos.color = Color.black;
			Gizmos.DrawWireSphere(base.transform.position, groundedCheckSphereRadius);
		}
	}

	protected override void __initializeVariables()
	{
		if (isReplay == null)
		{
			throw new Exception("Puck.isReplay cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isReplay.Initialize(this);
		__nameNetworkVariable(isReplay, "isReplay");
		NetworkVariableFields.Add(isReplay);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "Puck";
	}
}
