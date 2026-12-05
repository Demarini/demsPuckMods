using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000370 RID: 880
public class StickPositioner : NetworkBehaviour
{
	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x06001EDC RID: 7900 RVA: 0x00052C0D File Offset: 0x00050E0D
	[HideInInspector]
	public PlayerBody PlayerBody
	{
		get
		{
			if (!(this.Player == null))
			{
				return this.Player.PlayerBody;
			}
			return null;
		}
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x06001EDD RID: 7901 RVA: 0x00052C2A File Offset: 0x00050E2A
	[HideInInspector]
	public Stick Stick
	{
		get
		{
			if (!(this.Player == null))
			{
				return this.Player.Stick;
			}
			return null;
		}
	}

	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x06001EDE RID: 7902 RVA: 0x00052C47 File Offset: 0x00050E47
	[HideInInspector]
	public Vector3 BladeTargetPosition
	{
		get
		{
			return this.bladeTarget.transform.position;
		}
	}

	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x06001EDF RID: 7903 RVA: 0x00052C59 File Offset: 0x00050E59
	[HideInInspector]
	public Vector3 BladeTargetVelocity
	{
		get
		{
			return this.bladeTargetVelocity;
		}
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x00052C61 File Offset: 0x00050E61
	[HideInInspector]
	public Vector3 ShaftTargetPosition
	{
		get
		{
			return this.shaftTarget.transform.position;
		}
	}

	// Token: 0x170004EB RID: 1259
	// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x00052C73 File Offset: 0x00050E73
	[HideInInspector]
	public Vector3 RaycastOriginPosition
	{
		get
		{
			return this.raycastOrigin.transform.position;
		}
	}

	// Token: 0x170004EC RID: 1260
	// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x00052C85 File Offset: 0x00050E85
	[HideInInspector]
	public float Reach
	{
		get
		{
			return this.maximumReach + 0.5f;
		}
	}

	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x00052C93 File Offset: 0x00050E93
	private Vector3 BladeTargetFocusPointInitialLocalPosition
	{
		get
		{
			if (this.Handedness != PlayerHandedness.Left)
			{
				return this.bladeTargetFocusPointInitialLocalPosition;
			}
			return new Vector3(-this.bladeTargetFocusPointInitialLocalPosition.x, this.bladeTargetFocusPointInitialLocalPosition.y, this.bladeTargetFocusPointInitialLocalPosition.z);
		}
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x00052CCC File Offset: 0x00050ECC
	private Vector3 RaycastOriginInitialLocalPosition
	{
		get
		{
			if (this.Handedness != PlayerHandedness.Left)
			{
				return this.raycastOriginInitialLocalPosition;
			}
			return new Vector3(-this.raycastOriginInitialLocalPosition.x, this.raycastOriginInitialLocalPosition.y, this.raycastOriginInitialLocalPosition.z);
		}
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x00052D05 File Offset: 0x00050F05
	public void Server_Initialize(Player player)
	{
		this.playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x00052D20 File Offset: 0x00050F20
	public bool IsWithinReach(Vector3 point)
	{
		return (point - this.RaycastOriginPosition).sqrMagnitude <= this.Reach * this.Reach;
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x00052D53 File Offset: 0x00050F53
	private void Awake()
	{
		this.bladeTargetFocusPointInitialLocalPosition = this.bladeTargetFocusPoint.transform.localPosition;
		this.raycastOriginInitialLocalPosition = this.raycastOrigin.transform.localPosition;
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x00052D81 File Offset: 0x00050F81
	public override void OnNetworkSpawn()
	{
		this.eventListener.Subscribe<StickSpawned>(new Action<StickSpawned>(this.OnStickSpawned));
		this.eventListener.Subscribe<PlayerHandednessChanged>(new Action<PlayerHandednessChanged>(this.OnPlayerHandednessChanged));
		base.OnNetworkSpawn();
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x00052DB7 File Offset: 0x00050FB7
	protected override void OnNetworkPostSpawn()
	{
		this.AttachToPlayer();
		EventManager.Trigger<StickPositionerSpawned>(new StickPositionerSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x00052DD0 File Offset: 0x00050FD0
	public override void OnNetworkDespawn()
	{
		this.DetachFromPlayer();
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x00052DEC File Offset: 0x00050FEC
	private void FixedUpdate()
	{
		if (!this.Player)
		{
			return;
		}
		this.pidController.proportionalGain = this.proportionalGain;
		this.pidController.integralGain = this.integralGain;
		this.pidController.integralSaturation = this.integralSaturation;
		this.pidController.derivativeMeasurement = this.derivativeMeasurement;
		this.pidController.derivativeGain = this.derivativeGain;
		this.pidController.derivativeSmoothing = this.derivativeSmoothing;
		this.pidController.outputMin = this.outputMin;
		this.pidController.outputMax = this.outputMax;
		this.raycastOriginAngleTarget = this.Player.PlayerInput.StickRaycastOriginAngleInput.ServerValue;
		this.ShootPaddingRay();
		this.RotateRaycastOrigin();
		this.ShootRaycast();
		this.UpdateAudio();
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x00052EC4 File Offset: 0x000510C4
	private void ShootPaddingRay()
	{
		Vector3 vector = new Vector3(0f, this.RaycastOriginInitialLocalPosition.y, 0f);
		Vector3 normalized = (this.RaycastOriginInitialLocalPosition - vector).normalized;
		float num = Vector3.Distance(vector, this.RaycastOriginInitialLocalPosition) + this.raycastOriginPadding;
		Vector3 vector2 = base.transform.TransformPoint(vector);
		Vector3 vector3 = base.transform.TransformDirection(normalized);
		Debug.DrawRay(vector2, vector3 * num, Color.yellow);
		RaycastHit raycastHit;
		if (Physics.Raycast(vector2, vector3, out raycastHit, num, this.raycastLayerMask))
		{
			this.raycastOrigin.transform.localPosition = vector + normalized * (raycastHit.distance - this.raycastOriginPadding);
			return;
		}
		this.raycastOrigin.transform.localPosition = this.RaycastOriginInitialLocalPosition;
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x00052F9C File Offset: 0x0005119C
	private void RotateRaycastOrigin()
	{
		this.raycastOriginAngleDelta = this.pidController.Update(Time.fixedDeltaTime, this.raycastOriginAngle, this.raycastOriginAngleTarget);
		this.raycastOriginAngle += this.raycastOriginAngleDelta * Time.fixedDeltaTime;
		this.raycastOrigin.transform.localRotation = Quaternion.Euler(this.raycastOriginAngle);
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x0005301C File Offset: 0x0005121C
	private void ShootRaycast()
	{
		RaycastHit hit;
		Vector3 hitPosition;
		if (this.TrySolveBladePosition(this.raycastOrigin.transform.forward, out hit, out hitPosition))
		{
			this.Land(hit.transform.gameObject);
			this.ApplySoftCollision(hit, hitPosition);
		}
		else
		{
			this.LeaveGround();
		}
		this.PositionBladeTarget(hitPosition);
		this.bladeTargetFocusPoint.transform.localPosition = this.GetBladeTargetFocusPointLocalPosition(hitPosition, this.raycastOriginAngle);
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x0005308C File Offset: 0x0005128C
	public bool TryGetStickPose(Vector2 aimAngle, out Vector3 position, out Quaternion rotation)
	{
		position = default(Vector3);
		rotation = default(Quaternion);
		if (this.Stick == null)
		{
			return false;
		}
		Vector3 aimDirection = this.raycastOrigin.transform.parent.rotation * Quaternion.Euler(aimAngle) * Vector3.forward;
		RaycastHit raycastHit;
		Vector3 vector;
		this.TrySolveBladePosition(aimDirection, out raycastHit, out vector);
		Vector3 b = base.transform.TransformPoint(this.GetBladeTargetFocusPointLocalPosition(vector, aimAngle));
		rotation = Quaternion.LookRotation(vector - b);
		position = vector - rotation * this.Stick.BladeHandleLocalPosition;
		return true;
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x0005313C File Offset: 0x0005133C
	private bool TrySolveBladePosition(Vector3 aimDirection, out RaycastHit hit, out Vector3 hitPosition)
	{
		if (!Physics.Raycast(this.raycastOrigin.transform.position, aimDirection, out hit, this.maximumReach, this.raycastLayerMask))
		{
			hitPosition = this.raycastOrigin.transform.position + aimDirection * this.maximumReach;
			Debug.DrawRay(this.raycastOrigin.transform.position, aimDirection * this.maximumReach, Color.red);
			return false;
		}
		Vector3 position = this.raycastOrigin.transform.position + aimDirection * this.maximumReach;
		Vector3 vector = StickPositioner.ProjectOntoSurface(position, hit);
		Debug.DrawRay(this.raycastOrigin.transform.position, aimDirection * hit.distance, Color.red);
		Vector3 normalized = (vector - this.raycastOrigin.transform.position).normalized;
		RaycastHit surfaceHit;
		if (!Physics.Raycast(this.raycastOrigin.transform.position, normalized, out surfaceHit, this.maximumReach, this.raycastLayerMask))
		{
			hitPosition = hit.point;
			return true;
		}
		Vector3 vector2 = StickPositioner.ProjectOntoSurface(position, surfaceHit);
		if (hit.normal == Vector3.up && surfaceHit.normal == Vector3.up)
		{
			hitPosition = vector;
		}
		else if (hit.normal == Vector3.up && surfaceHit.normal != Vector3.up)
		{
			hitPosition = vector2;
			hitPosition.y = Mathf.Max(0f, hitPosition.y);
		}
		else
		{
			hitPosition = vector;
			hitPosition.y = Mathf.Max(0f, hitPosition.y);
		}
		Debug.DrawRay(this.raycastOrigin.transform.position, normalized * surfaceHit.distance, Color.blue);
		return true;
	}

	// Token: 0x06001EF1 RID: 7921 RVA: 0x00053334 File Offset: 0x00051534
	private static Vector3 ProjectOntoSurface(Vector3 position, RaycastHit surfaceHit)
	{
		Vector3 a = VectorMath.Vector3Abs(surfaceHit.normal);
		return position - Vector3.Scale(a, position) + Vector3.Scale(a, surfaceHit.point);
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x00053370 File Offset: 0x00051570
	private void PositionBladeTarget(Vector3 hitPosition)
	{
		this.bladeTarget.transform.position = hitPosition;
		this.bladeTarget.transform.rotation = Quaternion.LookRotation(this.bladeTarget.transform.position - this.bladeTargetFocusPoint.transform.position);
		this.bladeTargetVelocity = (this.bladeTarget.transform.position - this.lastBladeTargetPosition) / Time.fixedDeltaTime;
		this.lastBladeTargetPosition = this.bladeTarget.transform.position;
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x0005340C File Offset: 0x0005160C
	private Vector3 GetBladeTargetFocusPointLocalPosition(Vector3 hitPosition, Vector2 aimAngle)
	{
		Vector3 position = this.raycastOrigin.transform.position;
		Vector3 vector = base.transform.InverseTransformPoint(hitPosition);
		float num = Vector3.Distance(position, new Vector3(hitPosition.x, position.y, hitPosition.z));
		float d = this.maximumReach - num;
		Vector3 vector2 = this.raycastOrigin.transform.localPosition - vector;
		Vector3 normalized = new Vector3(vector2.x, 0f, vector2.z).normalized;
		Vector3 vector3 = this.BladeTargetFocusPointInitialLocalPosition + normalized * d;
		PlayerInput playerInput = this.Player.PlayerInput;
		if (!playerInput)
		{
			return vector3;
		}
		float num2 = Mathf.Lerp(1f, 0f, (playerInput.MaximumStickRaycastOriginAngle.x - aimAngle.x) / this.bladeTargetRotationThreshold);
		num2 *= (float)((this.Handedness == PlayerHandedness.Left) ? -1 : 1);
		return VectorMath.RotatePointAroundPivot(vector3, vector, new Vector3(0f, this.bladeTargetMaxAngle * num2, 0f));
	}

	// Token: 0x06001EF4 RID: 7924 RVA: 0x00053525 File Offset: 0x00051725
	private void PrepareShaftTarget(Stick stick)
	{
		this.shaftTarget.transform.localPosition = stick.ShaftHandleLocalPosition - stick.BladeHandleLocalPosition;
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x00053548 File Offset: 0x00051748
	private void ApplySoftCollision(RaycastHit hit, Vector3 hitPosition)
	{
		if (!this.applySoftCollision)
		{
			return;
		}
		if (!this.PlayerBody || this.PlayerBody.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		if (hit.collider.CompareTag("Soft Collider"))
		{
			float d = this.maximumReach - hit.distance;
			float magnitude = Vector3.Cross(hit.normal, this.raycastOrigin.transform.forward).magnitude;
			float num = 1f - magnitude;
			Debug.DrawRay(hitPosition, hit.normal * d * this.softCollisionForce, Color.green);
			this.PlayerBody.Rigidbody.AddForceAtPosition(hit.normal * d * (this.softCollisionForce * num), hitPosition, ForceMode.Acceleration);
		}
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x00053620 File Offset: 0x00051820
	private void UpdateAudio()
	{
		this.windAudioSource.transform.position = this.BladeTargetPosition;
		this.iceHitAudioSource.transform.position = this.BladeTargetPosition;
		this.iceDragAudioSource.transform.position = this.BladeTargetPosition;
		if (this.PlayerBody && this.PlayerBody.IsFrozen)
		{
			this.windAudioSource.Server_SetVolume(0f);
			this.iceDragAudioSource.Server_SetVolume(0f);
			return;
		}
		float num = this.IsGrounded ? this.iceDragVolumeCurve.Evaluate(this.BladeTargetVelocity.magnitude) : 0f;
		if (num > this.iceDragVolume)
		{
			this.iceDragVolume = num;
		}
		else
		{
			this.iceDragVolume = Mathf.Lerp(this.iceDragVolume, num, Time.fixedDeltaTime * this.iceDragVolumeFallOffSpeed);
		}
		this.iceDragPitch = this.iceDragPitchCurve.Evaluate(this.BladeTargetVelocity.magnitude);
		this.iceDragAudioSource.Server_SetVolume(this.iceDragVolume);
		this.iceDragAudioSource.Server_SetPitch(this.iceDragPitch);
		float volume = this.windVolumeCurve.Evaluate(this.raycastOriginAngleDelta.magnitude);
		float pitch = this.windPitchCurve.Evaluate(this.raycastOriginAngleDelta.magnitude);
		this.windAudioSource.Server_SetVolume(volume);
		this.windAudioSource.Server_SetPitch(pitch);
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x0005378C File Offset: 0x0005198C
	private void Land(GameObject ground)
	{
		if (this.IsGrounded)
		{
			return;
		}
		if (ground.layer == LayerMask.NameToLayer("Ice"))
		{
			float volume = this.iceHitVolumeCurve.Evaluate(Mathf.Abs(this.raycastOriginAngleDelta.x));
			float pitch = this.iceHitPitchCurve.Evaluate(Mathf.Abs(this.raycastOriginAngleDelta.x));
			this.iceHitAudioSource.Server_Play(volume, pitch, true, -1, 0f, true, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
		}
		this.IsGrounded = true;
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x0005382A File Offset: 0x00051A2A
	private void LeaveGround()
	{
		if (!this.IsGrounded)
		{
			return;
		}
		this.IsGrounded = false;
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x0005383C File Offset: 0x00051A3C
	private void AttachToPlayer()
	{
		this.Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.playerReference.Value);
		if (!this.Player)
		{
			return;
		}
		this.Player.StickPositioner = this;
		if (this.Player.Stick)
		{
			this.PrepareShaftTarget(this.Player.Stick);
		}
		this.Handedness = this.Player.Handedness;
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x000538AD File Offset: 0x00051AAD
	private void DetachFromPlayer()
	{
		if (this.Player && this.Player.StickPositioner == this)
		{
			this.Player.StickPositioner = null;
		}
		this.Player = null;
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x000538E4 File Offset: 0x00051AE4
	private void OnStickSpawned(StickSpawned message)
	{
		Stick stick = message.Stick;
		if (base.OwnerClientId == stick.OwnerClientId)
		{
			this.PrepareShaftTarget(stick);
		}
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x00053910 File Offset: 0x00051B10
	private void OnPlayerHandednessChanged(PlayerHandednessChanged message)
	{
		Player player = message.Player;
		if (base.OwnerClientId == player.OwnerClientId)
		{
			this.Handedness = player.Handedness;
		}
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x00053A60 File Offset: 0x00051C60
	protected override void __initializeVariables()
	{
		bool flag = this.playerReference == null;
		if (flag)
		{
			throw new Exception("StickPositioner.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.playerReference.Initialize(this);
		base.__nameNetworkVariable(this.playerReference, "playerReference");
		this.NetworkVariableFields.Add(this.playerReference);
		base.__initializeVariables();
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x00053AC3 File Offset: 0x00051CC3
	protected internal override string __getTypeName()
	{
		return "StickPositioner";
	}

	// Token: 0x04000B94 RID: 2964
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000B95 RID: 2965
	[Header("Settings")]
	[SerializeField]
	private float proportionalGain = 0.75f;

	// Token: 0x04000B96 RID: 2966
	[SerializeField]
	private float integralGain = 5f;

	// Token: 0x04000B97 RID: 2967
	[SerializeField]
	private float integralSaturation = 5f;

	// Token: 0x04000B98 RID: 2968
	[SerializeField]
	private DerivativeMeasurement derivativeMeasurement;

	// Token: 0x04000B99 RID: 2969
	[SerializeField]
	private float derivativeGain;

	// Token: 0x04000B9A RID: 2970
	[SerializeField]
	private float derivativeSmoothing;

	// Token: 0x04000B9B RID: 2971
	[SerializeField]
	private float outputMin = -15f;

	// Token: 0x04000B9C RID: 2972
	[SerializeField]
	private float outputMax = 15f;

	// Token: 0x04000B9D RID: 2973
	[Space(20f)]
	[SerializeField]
	private float maximumReach = 2.5f;

	// Token: 0x04000B9E RID: 2974
	[Space(20f)]
	[SerializeField]
	private float bladeTargetRotationThreshold = 25f;

	// Token: 0x04000B9F RID: 2975
	[SerializeField]
	private float bladeTargetMaxAngle = 45f;

	// Token: 0x04000BA0 RID: 2976
	[Space(20f)]
	[SerializeField]
	private LayerMask raycastLayerMask;

	// Token: 0x04000BA1 RID: 2977
	[Space(20f)]
	[SerializeField]
	private float raycastOriginPadding = 0.2f;

	// Token: 0x04000BA2 RID: 2978
	[Space(20f)]
	[SerializeField]
	private bool applySoftCollision = true;

	// Token: 0x04000BA3 RID: 2979
	[SerializeField]
	private float softCollisionForce = 1f;

	// Token: 0x04000BA4 RID: 2980
	[Space(20f)]
	[SerializeField]
	private AnimationCurve windVolumeCurve;

	// Token: 0x04000BA5 RID: 2981
	[SerializeField]
	private AnimationCurve windPitchCurve;

	// Token: 0x04000BA6 RID: 2982
	[SerializeField]
	private AnimationCurve iceHitVolumeCurve;

	// Token: 0x04000BA7 RID: 2983
	[SerializeField]
	private AnimationCurve iceHitPitchCurve;

	// Token: 0x04000BA8 RID: 2984
	[SerializeField]
	private AnimationCurve iceDragVolumeCurve;

	// Token: 0x04000BA9 RID: 2985
	[SerializeField]
	private AnimationCurve iceDragPitchCurve;

	// Token: 0x04000BAA RID: 2986
	[Header("References")]
	[SerializeField]
	private GameObject raycastOrigin;

	// Token: 0x04000BAB RID: 2987
	[SerializeField]
	private GameObject bladeTargetFocusPoint;

	// Token: 0x04000BAC RID: 2988
	[SerializeField]
	private GameObject bladeTarget;

	// Token: 0x04000BAD RID: 2989
	[SerializeField]
	private GameObject shaftTarget;

	// Token: 0x04000BAE RID: 2990
	[Space(20f)]
	[SerializeField]
	private SynchronizedAudio windAudioSource;

	// Token: 0x04000BAF RID: 2991
	[SerializeField]
	private SynchronizedAudio iceHitAudioSource;

	// Token: 0x04000BB0 RID: 2992
	[SerializeField]
	private SynchronizedAudio iceDragAudioSource;

	// Token: 0x04000BB1 RID: 2993
	[SerializeField]
	private float iceDragVolumeFallOffSpeed = 10f;

	// Token: 0x04000BB2 RID: 2994
	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000BB3 RID: 2995
	[HideInInspector]
	public Player Player;

	// Token: 0x04000BB4 RID: 2996
	[HideInInspector]
	public bool IsGrounded;

	// Token: 0x04000BB5 RID: 2997
	[HideInInspector]
	public PlayerHandedness Handedness;

	// Token: 0x04000BB6 RID: 2998
	private Vector3 lastBladeTargetPosition = Vector3.zero;

	// Token: 0x04000BB7 RID: 2999
	private Vector3 bladeTargetVelocity = Vector3.zero;

	// Token: 0x04000BB8 RID: 3000
	private Vector3 bladeTargetFocusPointInitialLocalPosition = Vector3.zero;

	// Token: 0x04000BB9 RID: 3001
	private Vector3 raycastOriginInitialLocalPosition = Vector3.zero;

	// Token: 0x04000BBA RID: 3002
	private Vector2 raycastOriginAngleTarget = Vector2.zero;

	// Token: 0x04000BBB RID: 3003
	private Vector2 raycastOriginAngle = Vector2.zero;

	// Token: 0x04000BBC RID: 3004
	private Vector2 raycastOriginAngleDelta = Vector3.zero;

	// Token: 0x04000BBD RID: 3005
	private float iceDragVolume;

	// Token: 0x04000BBE RID: 3006
	private float iceDragPitch;

	// Token: 0x04000BBF RID: 3007
	private Vector3PIDController pidController = new Vector3PIDController(0f, 0f, 0f);
}
