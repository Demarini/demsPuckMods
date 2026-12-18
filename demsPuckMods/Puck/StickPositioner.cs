using System;
using Unity.Netcode;
using UnityEngine;

public class StickPositioner : NetworkBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private float proportionalGain = 0.75f;

	[SerializeField]
	private float integralGain = 5f;

	[SerializeField]
	private float integralSaturation = 5f;

	[SerializeField]
	private DerivativeMeasurement derivativeMeasurement;

	[SerializeField]
	private float derivativeGain;

	[SerializeField]
	private float derivativeSmoothing;

	[SerializeField]
	private float outputMin = -15f;

	[SerializeField]
	private float outputMax = 15f;

	[Space(20f)]
	[SerializeField]
	private float maximumReach = 2.5f;

	[Space(20f)]
	[SerializeField]
	private float bladeTargetRotationThreshold = 25f;

	[SerializeField]
	private float bladeTargetMaxAngle = 45f;

	[Space(20f)]
	[SerializeField]
	private LayerMask raycastLayerMask;

	[Space(20f)]
	[SerializeField]
	private float raycastOriginPadding = 0.2f;

	[Space(20f)]
	[SerializeField]
	private bool applySoftCollision = true;

	[SerializeField]
	private float softCollisionForce = 1f;

	[Space(20f)]
	[SerializeField]
	private AnimationCurve windVolumeCurve;

	[SerializeField]
	private AnimationCurve windPitchCurve;

	[SerializeField]
	private AnimationCurve iceHitVolumeCurve;

	[SerializeField]
	private AnimationCurve iceHitPitchCurve;

	[SerializeField]
	private AnimationCurve iceDragVolumeCurve;

	[SerializeField]
	private AnimationCurve iceDragPitchCurve;

	[Header("References")]
	[SerializeField]
	private GameObject raycastOrigin;

	[SerializeField]
	private GameObject bladeTargetFocusPoint;

	[SerializeField]
	private GameObject bladeTarget;

	[SerializeField]
	private GameObject shaftTarget;

	[Space(20f)]
	[SerializeField]
	private SynchronizedAudio windAudioSource;

	[SerializeField]
	private SynchronizedAudio iceHitAudioSource;

	[SerializeField]
	private SynchronizedAudio iceDragAudioSource;

	[SerializeField]
	private float iceDragVolumeFallOffSpeed = 10f;

	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>();

	[HideInInspector]
	public Player Player;

	[HideInInspector]
	public bool IsGrounded;

	[HideInInspector]
	public PlayerHandedness Handedness;

	private Vector3 lastBladeTargetPosition = Vector3.zero;

	private Vector3 bladeTargetVelocity = Vector3.zero;

	private Vector3 bladeTargetFocusPointInitialLocalPosition = Vector3.zero;

	private Vector3 raycastOriginInitialLocalPosition = Vector3.zero;

	private Vector2 raycastOriginAngleTarget = Vector2.zero;

	private Vector2 raycastOriginAngle = Vector2.zero;

	private Vector2 raycastOriginAngleDelta = Vector3.zero;

	private float iceDragVolume;

	private float iceDragPitch;

	private Vector3PIDController pidController = new Vector3PIDController();

	[HideInInspector]
	public PlayerBody PlayerBody
	{
		get
		{
			if (!(Player == null))
			{
				return Player.PlayerBody;
			}
			return null;
		}
	}

	[HideInInspector]
	public Stick Stick
	{
		get
		{
			if (!(Player == null))
			{
				return Player.Stick;
			}
			return null;
		}
	}

	[HideInInspector]
	public Vector3 BladeTargetPosition => bladeTarget.transform.position;

	[HideInInspector]
	public Vector3 BladeTargetVelocity => bladeTargetVelocity;

	[HideInInspector]
	public Vector3 ShaftTargetPosition => shaftTarget.transform.position;

	[HideInInspector]
	public Vector3 RaycastOriginPosition => raycastOrigin.transform.position;

	[HideInInspector]
	public float Reach => maximumReach + 0.5f;

	private Vector3 BladeTargetFocusPointInitialLocalPosition
	{
		get
		{
			if (Handedness != PlayerHandedness.Left)
			{
				return bladeTargetFocusPointInitialLocalPosition;
			}
			return new Vector3(0f - bladeTargetFocusPointInitialLocalPosition.x, bladeTargetFocusPointInitialLocalPosition.y, bladeTargetFocusPointInitialLocalPosition.z);
		}
	}

	private Vector3 RaycastOriginInitialLocalPosition
	{
		get
		{
			if (Handedness != PlayerHandedness.Left)
			{
				return raycastOriginInitialLocalPosition;
			}
			return new Vector3(0f - raycastOriginInitialLocalPosition.x, raycastOriginInitialLocalPosition.y, raycastOriginInitialLocalPosition.z);
		}
	}

	public void Server_Initialize(Player player)
	{
		playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	public bool IsWithinReach(Vector3 point)
	{
		return (point - RaycastOriginPosition).sqrMagnitude <= Reach * Reach;
	}

	private void Awake()
	{
		bladeTargetFocusPointInitialLocalPosition = bladeTargetFocusPoint.transform.localPosition;
		raycastOriginInitialLocalPosition = raycastOrigin.transform.localPosition;
	}

	public override void OnNetworkSpawn()
	{
		eventListener.Subscribe<StickSpawned>(OnStickSpawned);
		eventListener.Subscribe<PlayerHandednessChanged>(OnPlayerHandednessChanged);
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
		AttachToPlayer();
		EventManager.Trigger(new StickPositionerSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		DetachFromPlayer();
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	private void FixedUpdate()
	{
		if ((bool)Player)
		{
			pidController.proportionalGain = proportionalGain;
			pidController.integralGain = integralGain;
			pidController.integralSaturation = integralSaturation;
			pidController.derivativeMeasurement = derivativeMeasurement;
			pidController.derivativeGain = derivativeGain;
			pidController.derivativeSmoothing = derivativeSmoothing;
			pidController.outputMin = outputMin;
			pidController.outputMax = outputMax;
			raycastOriginAngleTarget = Player.PlayerInput.StickRaycastOriginAngleInput.ServerValue;
			ShootPaddingRay();
			RotateRaycastOrigin();
			ShootRaycast();
			UpdateAudio();
		}
	}

	private void ShootPaddingRay()
	{
		Vector3 vector = new Vector3(0f, RaycastOriginInitialLocalPosition.y, 0f);
		Vector3 normalized = (RaycastOriginInitialLocalPosition - vector).normalized;
		float num = Vector3.Distance(vector, RaycastOriginInitialLocalPosition) + raycastOriginPadding;
		Vector3 vector2 = base.transform.TransformPoint(vector);
		Vector3 vector3 = base.transform.TransformDirection(normalized);
		Debug.DrawRay(vector2, vector3 * num, Color.yellow);
		if (Physics.Raycast(vector2, vector3, out var hitInfo, num, raycastLayerMask))
		{
			raycastOrigin.transform.localPosition = vector + normalized * (hitInfo.distance - raycastOriginPadding);
		}
		else
		{
			raycastOrigin.transform.localPosition = RaycastOriginInitialLocalPosition;
		}
	}

	private void RotateRaycastOrigin()
	{
		raycastOriginAngleDelta = pidController.Update(Time.fixedDeltaTime, raycastOriginAngle, raycastOriginAngleTarget);
		raycastOriginAngle += raycastOriginAngleDelta * Time.fixedDeltaTime;
		raycastOrigin.transform.localRotation = Quaternion.Euler(raycastOriginAngle);
	}

	private void ShootRaycast()
	{
		if (TrySolveBladePosition(raycastOrigin.transform.forward, out var hit, out var hitPosition))
		{
			Land(hit.transform.gameObject);
			ApplySoftCollision(hit, hitPosition);
		}
		else
		{
			LeaveGround();
		}
		PositionBladeTarget(hitPosition);
		bladeTargetFocusPoint.transform.localPosition = GetBladeTargetFocusPointLocalPosition(hitPosition, raycastOriginAngle);
	}

	public bool TryGetStickPose(Vector2 aimAngle, out Vector3 position, out Quaternion rotation)
	{
		position = default(Vector3);
		rotation = default(Quaternion);
		if (Stick == null)
		{
			return false;
		}
		GetStickPose(aimAngle, Stick.BladeHandleLocalPosition, out position, out rotation);
		return true;
	}

	public void GetStickPose(Vector2 aimAngle, Vector3 bladeHandleLocalPosition, out Vector3 position, out Quaternion rotation)
	{
		Vector3 aimDirection = raycastOrigin.transform.parent.rotation * Quaternion.Euler(aimAngle) * Vector3.forward;
		TrySolveBladePosition(aimDirection, out var _, out var hitPosition);
		Vector3 vector = base.transform.TransformPoint(GetBladeTargetFocusPointLocalPosition(hitPosition, aimAngle));
		rotation = Quaternion.LookRotation(hitPosition - vector);
		position = hitPosition - rotation * bladeHandleLocalPosition;
	}

	private bool TrySolveBladePosition(Vector3 aimDirection, out RaycastHit hit, out Vector3 hitPosition)
	{
		if (!Physics.Raycast(raycastOrigin.transform.position, aimDirection, out hit, maximumReach, raycastLayerMask))
		{
			hitPosition = raycastOrigin.transform.position + aimDirection * maximumReach;
			Debug.DrawRay(raycastOrigin.transform.position, aimDirection * maximumReach, Color.red);
			return false;
		}
		Vector3 position = raycastOrigin.transform.position + aimDirection * maximumReach;
		Vector3 vector = ProjectOntoSurface(position, hit);
		Debug.DrawRay(raycastOrigin.transform.position, aimDirection * hit.distance, Color.red);
		Vector3 normalized = (vector - raycastOrigin.transform.position).normalized;
		if (!Physics.Raycast(raycastOrigin.transform.position, normalized, out var hitInfo, maximumReach, raycastLayerMask))
		{
			hitPosition = hit.point;
			return true;
		}
		Vector3 vector2 = ProjectOntoSurface(position, hitInfo);
		if (hit.normal == Vector3.up && hitInfo.normal == Vector3.up)
		{
			hitPosition = vector;
		}
		else if (hit.normal == Vector3.up && hitInfo.normal != Vector3.up)
		{
			hitPosition = vector2;
			hitPosition.y = Mathf.Max(0f, hitPosition.y);
		}
		else
		{
			hitPosition = vector;
			hitPosition.y = Mathf.Max(0f, hitPosition.y);
		}
		Debug.DrawRay(raycastOrigin.transform.position, normalized * hitInfo.distance, Color.blue);
		return true;
	}

	private static Vector3 ProjectOntoSurface(Vector3 position, RaycastHit surfaceHit)
	{
		Vector3 a = VectorMath.Vector3Abs(surfaceHit.normal);
		return position - Vector3.Scale(a, position) + Vector3.Scale(a, surfaceHit.point);
	}

	private void PositionBladeTarget(Vector3 hitPosition)
	{
		bladeTarget.transform.position = hitPosition;
		bladeTarget.transform.rotation = Quaternion.LookRotation(bladeTarget.transform.position - bladeTargetFocusPoint.transform.position);
		bladeTargetVelocity = (bladeTarget.transform.position - lastBladeTargetPosition) / Time.fixedDeltaTime;
		lastBladeTargetPosition = bladeTarget.transform.position;
	}

	private Vector3 GetBladeTargetFocusPointLocalPosition(Vector3 hitPosition, Vector2 aimAngle)
	{
		Vector3 position = raycastOrigin.transform.position;
		Vector3 vector = base.transform.InverseTransformPoint(hitPosition);
		float num = Vector3.Distance(position, new Vector3(hitPosition.x, position.y, hitPosition.z));
		float num2 = maximumReach - num;
		Vector3 vector2 = raycastOrigin.transform.localPosition - vector;
		Vector3 normalized = new Vector3(vector2.x, 0f, vector2.z).normalized;
		Vector3 vector3 = BladeTargetFocusPointInitialLocalPosition + normalized * num2;
		PlayerInput playerInput = Player.PlayerInput;
		if (!playerInput)
		{
			return vector3;
		}
		float num3 = Mathf.Lerp(1f, 0f, (playerInput.MaximumStickRaycastOriginAngle.x - aimAngle.x) / bladeTargetRotationThreshold);
		num3 *= (float)((Handedness != PlayerHandedness.Left) ? 1 : (-1));
		return VectorMath.RotatePointAroundPivot(vector3, vector, new Vector3(0f, bladeTargetMaxAngle * num3, 0f));
	}

	private void PrepareShaftTarget(Stick stick)
	{
		shaftTarget.transform.localPosition = stick.ShaftHandleLocalPosition - stick.BladeHandleLocalPosition;
	}

	private void ApplySoftCollision(RaycastHit hit, Vector3 hitPosition)
	{
		if (applySoftCollision && (bool)PlayerBody && !PlayerBody.SynchronizedObject.IsDrivenExternally && hit.collider.CompareTag("Soft Collider"))
		{
			float num = maximumReach - hit.distance;
			float magnitude = Vector3.Cross(hit.normal, raycastOrigin.transform.forward).magnitude;
			float num2 = 1f - magnitude;
			Debug.DrawRay(hitPosition, hit.normal * num * softCollisionForce, Color.green);
			PlayerBody.Rigidbody.AddForceAtPosition(hit.normal * num * (softCollisionForce * num2), hitPosition, ForceMode.Acceleration);
		}
	}

	private Vector3 GetAudioPosition()
	{
		if (!Stick)
		{
			return BladeTargetPosition;
		}
		return Stick.BladeHandlePosition;
	}

	private void UpdateAudio()
	{
		Vector3 audioPosition = GetAudioPosition();
		windAudioSource.transform.position = audioPosition;
		iceHitAudioSource.transform.position = audioPosition;
		iceDragAudioSource.transform.position = audioPosition;
		if ((bool)PlayerBody && PlayerBody.IsFrozen)
		{
			windAudioSource.Server_SetVolume(0f);
			iceDragAudioSource.Server_SetVolume(0f);
			return;
		}
		float num = (IsGrounded ? iceDragVolumeCurve.Evaluate(BladeTargetVelocity.magnitude) : 0f);
		if (num > iceDragVolume)
		{
			iceDragVolume = num;
		}
		else
		{
			iceDragVolume = Mathf.Lerp(iceDragVolume, num, Time.fixedDeltaTime * iceDragVolumeFallOffSpeed);
		}
		iceDragPitch = iceDragPitchCurve.Evaluate(BladeTargetVelocity.magnitude);
		iceDragAudioSource.Server_SetVolume(iceDragVolume);
		iceDragAudioSource.Server_SetPitch(iceDragPitch);
		float volume = windVolumeCurve.Evaluate(raycastOriginAngleDelta.magnitude);
		float pitch = windPitchCurve.Evaluate(raycastOriginAngleDelta.magnitude);
		windAudioSource.Server_SetVolume(volume);
		windAudioSource.Server_SetPitch(pitch);
	}

	private void Land(GameObject ground)
	{
		if (!IsGrounded)
		{
			if (ground.layer == LayerMask.NameToLayer("Ice"))
			{
				float volume = iceHitVolumeCurve.Evaluate(Mathf.Abs(raycastOriginAngleDelta.x));
				float pitch = iceHitPitchCurve.Evaluate(Mathf.Abs(raycastOriginAngleDelta.x));
				iceHitAudioSource.Server_Play(volume, pitch, isOneShot: true, -1, 0f, randomClip: true);
			}
			IsGrounded = true;
		}
	}

	private void LeaveGround()
	{
		if (IsGrounded)
		{
			IsGrounded = false;
		}
	}

	private void AttachToPlayer()
	{
		Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(playerReference.Value);
		if ((bool)Player)
		{
			Player.StickPositioner = this;
			if ((bool)Player.Stick)
			{
				PrepareShaftTarget(Player.Stick);
			}
			Handedness = Player.Handedness;
			raycastOriginAngleTarget = Player.PlayerInput.StickRaycastOriginAngleInput.ServerValue;
			raycastOriginAngle = raycastOriginAngleTarget;
			raycastOrigin.transform.localRotation = Quaternion.Euler(raycastOriginAngle);
			ShootPaddingRay();
		}
	}

	private void DetachFromPlayer()
	{
		if ((bool)Player && Player.StickPositioner == this)
		{
			Player.StickPositioner = null;
		}
		Player = null;
	}

	private void OnStickSpawned(StickSpawned message)
	{
		Stick stick = message.Stick;
		if (base.OwnerClientId == stick.OwnerClientId)
		{
			PrepareShaftTarget(stick);
		}
	}

	private void OnPlayerHandednessChanged(PlayerHandednessChanged message)
	{
		Player player = message.Player;
		if (base.OwnerClientId == player.OwnerClientId)
		{
			Handedness = player.Handedness;
		}
	}

	protected override void __initializeVariables()
	{
		if (playerReference == null)
		{
			throw new Exception("StickPositioner.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		playerReference.Initialize(this);
		__nameNetworkVariable(playerReference, "playerReference");
		NetworkVariableFields.Add(playerReference);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "StickPositioner";
	}
}
