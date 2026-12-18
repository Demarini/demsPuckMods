using System;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine;

public class PlayerBody : NetworkBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private float gravityMultiplier = 2f;

	[SerializeField]
	private float hoverDistance = 1.2f;

	[Space(20f)]
	[SerializeField]
	private float upwardnessThreshold = 0.8f;

	[SerializeField]
	private float sidewaysThreshold = 0.2f;

	[Space(20f)]
	[SerializeField]
	private float balanceLossTime = 0.25f;

	[SerializeField]
	private float balanceRecoveryTime = 5f;

	[Space(20f)]
	[SerializeField]
	private float staminaRegenerationRate = 10f;

	[Space(20f)]
	[SerializeField]
	private float sprintStaminaDrainRate = 1.4f;

	[Space(20f)]
	[SerializeField]
	private float slideTurnMultiplier = 2f;

	[SerializeField]
	private float slideHoverDistance = 0.8f;

	[Space(20f)]
	[SerializeField]
	private float jumpVelocity = 6f;

	[SerializeField]
	private float jumpStaminaDrain = 0.125f;

	[SerializeField]
	private float jumpTurnMultiplier = 5f;

	[Space(20f)]
	[SerializeField]
	private float twistVelocity = 5f;

	[SerializeField]
	private float twistStaminaDrain = 0.125f;

	[Space(20f)]
	[SerializeField]
	private bool canDash = true;

	[SerializeField]
	private float dashVelocity = 6f;

	[SerializeField]
	private float dashStaminaDrain = 0.125f;

	[SerializeField]
	private float dashDrag = 5f;

	[SerializeField]
	private float dashDragTime = 1f;

	[Space(20f)]
	[SerializeField]
	private float slideDrag = 0.2f;

	[SerializeField]
	private float stopDrag = 2.5f;

	[SerializeField]
	private float fallenDrag = 0.2f;

	[Space(20f)]
	[SerializeField]
	private float tackleSpeedThreshold = 7.6f;

	[SerializeField]
	private float tackleForceThreshold = 7f;

	[SerializeField]
	private float tackleForceMultiplier = 0.3f;

	[SerializeField]
	private float tackleBounceMaximumMagnitude = 10f;

	[Space(20f)]
	[SerializeField]
	private float stretchSpeed = 10f;

	[Space(20f)]
	[SerializeField]
	private float maximumLaterality = 1f;

	[SerializeField]
	private float minimumLaterality = 0.5f;

	[SerializeField]
	private float minimumLateralitySpeed = 2f;

	[SerializeField]
	private float maximumLateralitySpeed = 5f;

	[Space(20f)]
	[SerializeField]
	private AnimationCurve windVolumeCurve;

	[SerializeField]
	private AnimationCurve iceVolumeCurve;

	[SerializeField]
	private AnimationCurve icePitchCurve;

	[SerializeField]
	private AnimationCurve gruntVolumeCurve;

	[SerializeField]
	private AnimationCurve gruntPitchCurve;

	[Header("References")]
	[SerializeField]
	private Transform movementDirection;

	[SerializeField]
	private PlayerMesh playerMesh;

	[SerializeField]
	private SynchronizedAudio windAudioSource;

	[SerializeField]
	private SynchronizedAudio iceAudioSource;

	[SerializeField]
	private SynchronizedAudio gruntAudioSource;

	[SerializeField]
	private AudioSource voiceAudioSource;

	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>();

	private readonly PlayerBodyOwnerDelivery ownerDelivery = new PlayerBodyOwnerDelivery();

	private float stamina = 1f;

	private float speed;

	private bool isOwnerStateSendDue;

	private readonly NetworkVariable<bool> isSprinting = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isSliding = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isStopping = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isExtendedLeft = new NetworkVariable<bool>(value: false);

	private readonly NetworkVariable<bool> isExtendedRight = new NetworkVariable<bool>(value: false);

	[HideInInspector]
	public Player Player;

	[HideInInspector]
	public Rigidbody Rigidbody;

	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	[HideInInspector]
	public Movement Movement;

	[HideInInspector]
	public VelocityLean VelocityLean;

	[HideInInspector]
	public Hover Hover;

	[HideInInspector]
	public Skate Skate;

	[HideInInspector]
	public KeepUpright KeepUpright;

	[HideInInspector]
	public MeshRendererHider MeshRendererHider;

	[HideInInspector]
	public CollisionReporter CollisionReporter;

	[HideInInspector]
	public bool HasDashed;

	[HideInInspector]
	public bool HasDashExtended;

	[HideInInspector]
	public bool HasSlipped;

	private readonly NetworkVariable<bool> hasFallen = new NetworkVariable<bool>(value: false);

	[HideInInspector]
	public float Laterality;

	private Collider[] bodyColliders;

	private SoftCollider softCollider;

	private Tween balanceLossTween;

	private Tween balanceRecoveryTween;

	private Tween dashDragTween;

	private Tween dashLegPadTween;

	public float Stamina => stamina;

	public float Speed => speed;

	public bool IsSprinting => isSprinting.Value;

	public bool IsSliding => isSliding.Value;

	public bool IsStopping => isStopping.Value;

	public bool IsHeldStill { get; private set; }

	public bool IsExtendedLeft => isExtendedLeft.Value;

	public bool IsExtendedRight => isExtendedRight.Value;

	[HideInInspector]
	public PlayerCamera PlayerCamera
	{
		get
		{
			if (!(Player == null))
			{
				return Player.PlayerCamera;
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
	public PlayerMesh PlayerMesh => playerMesh;

	[HideInInspector]
	public AudioSource VoiceAudioSource => voiceAudioSource;

	[HideInInspector]
	public float Upwardness => Vector3.Dot(base.transform.up, Vector3.up);

	[HideInInspector]
	public bool IsUpright => Upwardness > upwardnessThreshold;

	[HideInInspector]
	public bool IsSlipping => Upwardness < upwardnessThreshold;

	[HideInInspector]
	public bool IsSideways => Upwardness < sidewaysThreshold;

	[HideInInspector]
	public bool IsGrounded
	{
		get
		{
			if (Hover.IsGrounded)
			{
				return IsUpright;
			}
			return false;
		}
	}

	[HideInInspector]
	public bool IsJumping
	{
		get
		{
			if (!Hover.IsGrounded)
			{
				return IsUpright;
			}
			return false;
		}
	}

	[HideInInspector]
	public bool IsFrozen => Rigidbody.constraints != RigidbodyConstraints.None;

	[HideInInspector]
	public bool IsBalanced => KeepUpright.Balance >= 1f;

	public bool HasFallen => hasFallen.Value;

	private bool IsStanding
	{
		get
		{
			if (!HasSlipped)
			{
				return !hasFallen.Value;
			}
			return false;
		}
	}

	[HideInInspector]
	public Transform MovementDirection => movementDirection;

	public void Server_Initialize(Player player)
	{
		playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	public void Server_ApplyReplayState(in ReplayPlayerBodyStateSample stateSample)
	{
		SetStamina(stateSample.Stamina);
		SetSpeed(stateSample.Speed);
		isSprinting.Value = stateSample.IsSprinting;
		isSliding.Value = stateSample.IsSliding;
		isStopping.Value = stateSample.IsStopping;
		isExtendedLeft.Value = stateSample.IsExtendedLeft;
		isExtendedRight.Value = stateSample.IsExtendedRight;
	}

	private void Awake()
	{
		Rigidbody = GetComponent<Rigidbody>();
		SynchronizedObject = GetComponent<SynchronizedObject>();
		bodyColliders = GetComponents<Collider>();
		softCollider = GetComponent<SoftCollider>();
		MeshRendererHider = GetComponent<MeshRendererHider>();
		CollisionReporter = GetComponent<CollisionReporter>();
		CollisionReporter.ImpactReported += Server_OnImpactReported;
		Movement = GetComponent<Movement>();
		Movement.MovementDirection = MovementDirection;
		VelocityLean = GetComponent<VelocityLean>();
		VelocityLean.MovementDirection = MovementDirection;
		Hover = GetComponent<Hover>();
		Skate = GetComponent<Skate>();
		Skate.MovementDirection = MovementDirection;
		KeepUpright = GetComponent<KeepUpright>();
		NetworkVariable<bool> networkVariable = isSprinting;
		networkVariable.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsSprintingValueChanged));
		NetworkVariable<bool> networkVariable2 = isSliding;
		networkVariable2.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable2.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsSlidingValueChanged));
		NetworkVariable<bool> networkVariable3 = isStopping;
		networkVariable3.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable3.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsStoppingValueChanged));
		NetworkVariable<bool> networkVariable4 = isExtendedLeft;
		networkVariable4.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable4.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsExtendedLeftValueChanged));
		NetworkVariable<bool> networkVariable5 = isExtendedRight;
		networkVariable5.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable5.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(OnIsExtendedRightValueChanged));
	}

	public void SetCollisionFilteredWith(PlayerBody other, bool filtered)
	{
		if (!(other == null) && bodyColliders != null && other.bodyColliders != null)
		{
			SetColliderCollisionsIgnoredWith(other, filtered);
			SetSoftCollisionsIgnoredWith(other, filtered);
		}
	}

	private void SetColliderCollisionsIgnoredWith(PlayerBody other, bool ignored)
	{
		Collider[] array = bodyColliders;
		foreach (Collider collider in array)
		{
			if (collider == null)
			{
				continue;
			}
			Collider[] array2 = other.bodyColliders;
			foreach (Collider collider2 in array2)
			{
				if (!(collider2 == null))
				{
					Physics.IgnoreCollision(collider, collider2, ignored);
				}
			}
		}
	}

	private void SetSoftCollisionsIgnoredWith(PlayerBody other, bool ignored)
	{
		if (softCollider != null)
		{
			softCollider.SetSoftCollisionIgnored(other.Rigidbody, ignored);
		}
		if (other.softCollider != null)
		{
			other.softCollider.SetSoftCollisionIgnored(Rigidbody, ignored);
		}
	}

	public override void OnNetworkSpawn()
	{
		eventListener.Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		eventListener.Subscribe<PlayerUsernameChanged>(OnPlayerUsernameChanged);
		eventListener.Subscribe<PlayerNumberChanged>(OnPlayerNumberChanged);
		eventListener.Subscribe<PlayerCustomizationStateChanged>(OnPlayerCustomizationStateChanged);
		eventListener.Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		eventListener.Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
		eventListener.Subscribe<PlayerVoiceStarted>(OnPlayerVoiceStarted);
		eventListener.Subscribe<PlayerVoiceStopped>(OnPlayerVoiceStopped);
		eventListener.Subscribe<MuteListChanged>(OnMuteListChanged);
		eventListener.Subscribe<PlayerJumpInput>(OnPlayerJumpInput);
		eventListener.Subscribe<PlayerDashLeftInput>(OnPlayerDashLeftInput);
		eventListener.Subscribe<PlayerDashRightInput>(OnPlayerDashRightInput);
		eventListener.Subscribe<PlayerTwistLeftInput>(OnPlayerTwistLeftInput);
		eventListener.Subscribe<PlayerTwistRightInput>(OnPlayerTwistRightInput);
		eventListener.Subscribe<PlayerCameraEnabled>(OnPlayerCameraEnabled);
		eventListener.Subscribe<PlayerCameraDisabled>(OnPlayerCameraDisabled);
		ownerDelivery.Clear();
		if (base.IsServer)
		{
			base.NetworkManager.NetworkTickSystem.Tick += OnNetworkTick;
		}
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
		AttachToPlayer();
		ProcessInitialNetworkVariableValues();
		PlayerRegistry.AddPlayerBody(this);
		EventManager.Trigger(new PlayerBodySpawned(this));
		base.OnNetworkPostSpawn();
	}

	private void ProcessInitialNetworkVariableValues()
	{
		OnIsExtendedLeftValueChanged(oldIsExtendedLeft: false, isExtendedLeft.Value);
		OnIsExtendedRightValueChanged(oldIsExtendedRight: false, isExtendedRight.Value);
	}

	public override void OnNetworkDespawn()
	{
		PlayerRegistry.RemovePlayerBody(this);
		EventManager.Trigger(new PlayerBodyDespawned(this));
		DetachFromPlayer();
		if (base.IsServer && base.NetworkManager != null && base.NetworkManager.NetworkTickSystem != null)
		{
			base.NetworkManager.NetworkTickSystem.Tick -= OnNetworkTick;
		}
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		balanceLossTween?.Kill();
		balanceRecoveryTween?.Kill();
		dashDragTween?.Kill();
		dashLegPadTween?.Kill();
		CollisionReporter.ImpactReported -= Server_OnImpactReported;
		base.OnDestroy();
	}

	private void Update()
	{
		if ((bool)Player && (bool)Player.PlayerInput)
		{
			UpdateMeshLookAt(Player.PlayerInput);
			UpdateMeshStretch();
		}
	}

	private void UpdateMeshLookAt(PlayerInput playerInput)
	{
		if (playerInput.LookInput.ServerValue || playerInput.TrackInput.ServerValue)
		{
			if ((bool)PlayerCamera)
			{
				playerMesh.LookAt(PlayerCamera.transform.position + PlayerCamera.transform.forward * 10f, Time.deltaTime);
			}
		}
		else if ((bool)Stick)
		{
			playerMesh.LookAt(Stick.BladeHandlePosition, Time.deltaTime);
		}
	}

	private void UpdateMeshStretch()
	{
		float b = (IsJumping ? 1.05f : (isSliding.Value ? 0.95f : 1f));
		PlayerMesh.Stretch = Mathf.Lerp(PlayerMesh.Stretch, b, Time.deltaTime * stretchSpeed);
	}

	private void LateUpdate()
	{
		if (isOwnerStateSendDue)
		{
			isOwnerStateSendDue = false;
			Server_SendOwnerState();
		}
	}

	private void FixedUpdate()
	{
		if (!Player)
		{
			return;
		}
		PlayerInput playerInput = Player.PlayerInput;
		if ((bool)playerInput && base.IsServer)
		{
			if (!Player.IsReplay)
			{
				ApplyInputs(playerInput);
			}
			SetSpeed(Movement.Speed);
			if (isSprinting.Value)
			{
				SetStamina(stamina - Time.deltaTime / sprintStaminaDrainRate);
			}
			else if (stamina < 1f)
			{
				SetStamina(Mathf.Clamp(stamina + Time.fixedDeltaTime / staminaRegenerationRate, 0f, 1f));
			}
			if (IsUpright)
			{
				Rigidbody.AddForce(Vector3.up * (0f - Physics.gravity.y), ForceMode.Acceleration);
				Rigidbody.AddForce(Vector3.down * (0f - Physics.gravity.y) * gravityMultiplier, ForceMode.Acceleration);
			}
			MovementDirection.localRotation = Quaternion.FromToRotation(base.transform.forward, VectorMath.Vector3Slerp3(-base.transform.right, base.transform.forward, base.transform.right, Laterality));
			Movement.Sprint = isSprinting.Value;
			Movement.TurnMultiplier = (isSliding.Value ? slideTurnMultiplier : (IsJumping ? jumpTurnMultiplier : 1f));
			Movement.AmbientDrag = (hasFallen.Value ? fallenDrag : (HasDashed ? Movement.AmbientDrag : (isStopping.Value ? stopDrag : (isSliding.Value ? slideDrag : 0f))));
			Hover.TargetDistance = (isSliding.Value ? slideHoverDistance : (KeepUpright.Balance * hoverDistance));
			Skate.Intensity = ((isSliding.Value || isStopping.Value || !IsGrounded) ? 0f : KeepUpright.Balance);
			VelocityLean.AngularIntensity = Mathf.Max(0.1f, Movement.NormalizedMaximumSpeed) / (isSliding.Value ? 2f : (IsJumping ? 2f : 1f));
			VelocityLean.Inverted = !IsJumping && !isSliding.Value && Movement.IsMovingBackwards;
			VelocityLean.UseWorldLinearVelocity = IsJumping || isSliding.Value;
			if (IsStanding && IsSlipping)
			{
				Slip();
			}
			else if (HasSlipped && !hasFallen.Value && IsSideways)
			{
				Fall();
			}
			else if (hasFallen.Value && !HasSlipped && IsUpright)
			{
				StandUp();
			}
			Server_UpdateAudio();
		}
	}

	public void ApplyCustomizations()
	{
		if (Player.Team != PlayerTeam.None && Player.Role != PlayerRole.None)
		{
			PlayerMesh.SetUsername(PlayerUtils.GetDisplayJerseyName(Player));
			PlayerMesh.SetNumber(PlayerUtils.GetDisplayNumber(Player).ToString());
			PlayerMesh.SetLegPadsActive(Player.Role == PlayerRole.Goalie);
			PlayerMesh.SetFlagID(Player.FlagID);
			PlayerMesh.SetHeadgearID(Player.Loadout.HeadgearID, Player.Role);
			PlayerMesh.SetMustacheID(Player.MustacheID);
			PlayerMesh.SetBeardID(Player.BeardID);
			PlayerMesh.SetJerseyID(Player.Loadout.JerseyID, Player.Team);
		}
	}

	private void ApplyInputs(PlayerInput playerInput)
	{
		if (!isSprinting.Value && playerInput.SprintInput.ServerValue && !isSliding.Value && IsGrounded && stamina > 0.25f)
		{
			isSprinting.Value = true;
		}
		else if (isSprinting.Value && !playerInput.SprintInput.ServerValue)
		{
			isSprinting.Value = false;
		}
		else if (isSprinting.Value)
		{
			isSprinting.Value = !isSliding.Value && IsGrounded && stamina > 0f;
		}
		isSliding.Value = playerInput.SlideInput.ServerValue && IsGrounded;
		isStopping.Value = (playerInput.StopInput.ServerValue || IsHeldStill) && IsGrounded;
		if (!HasDashExtended)
		{
			isExtendedLeft.Value = playerInput.ExtendLeftInput.ServerValue && IsGrounded && isSliding.Value;
			isExtendedRight.Value = playerInput.ExtendRightInput.ServerValue && IsGrounded && isSliding.Value;
		}
		Movement.MoveForwards = !isSliding.Value && playerInput.MoveInput.ServerValue.y > 0.05f;
		Movement.MoveBackwards = !isSliding.Value && playerInput.MoveInput.ServerValue.y < -0.05f;
		Movement.TurnRight = playerInput.MoveInput.ServerValue.x > 0.05f;
		Movement.TurnLeft = playerInput.MoveInput.ServerValue.x < -0.05f;
		float t = Mathf.Clamp01(1f - Movement.NormalizedMinimumSpeed);
		float num = Mathf.Lerp(minimumLateralitySpeed, maximumLateralitySpeed, t);
		float num2 = Mathf.Lerp(minimumLaterality, maximumLaterality, t);
		if (playerInput.LateralLeftInput.ServerValue)
		{
			Laterality = Mathf.Lerp(Laterality, 0f - num2, Time.fixedDeltaTime * num);
		}
		else if (playerInput.LateralRightInput.ServerValue)
		{
			Laterality = Mathf.Lerp(Laterality, num2, Time.fixedDeltaTime * num);
		}
		else
		{
			Laterality = Mathf.Lerp(Laterality, 0f, Time.fixedDeltaTime * num);
		}
	}

	private void Slip()
	{
		HasSlipped = true;
		hasFallen.Value = false;
		balanceRecoveryTween?.Kill();
		balanceLossTween?.Kill();
		balanceLossTween = DOTween.To(() => KeepUpright.Balance, delegate(float value)
		{
			KeepUpright.Balance = value;
		}, 0f, balanceLossTime).SetEase(Ease.Linear);
	}

	private void Fall()
	{
		HasSlipped = false;
		hasFallen.Value = true;
		balanceRecoveryTween?.Kill();
		balanceRecoveryTween = DOTween.To(() => KeepUpright.Balance, delegate(float value)
		{
			KeepUpright.Balance = value;
		}, 1f, balanceRecoveryTime).SetEase(Ease.Linear);
	}

	private void StandUp()
	{
		HasSlipped = false;
		hasFallen.Value = false;
	}

	public void Jump()
	{
		if (base.IsServer && IsGrounded && !(stamina < jumpStaminaDrain))
		{
			Rigidbody.AddForce(Vector3.up * jumpVelocity, ForceMode.VelocityChange);
			SetStamina(Mathf.Max(0f, stamina - jumpStaminaDrain));
		}
	}

	private void Twist(float direction)
	{
		if (base.IsServer && IsJumping && !(stamina < twistStaminaDrain))
		{
			Rigidbody.AddTorque(base.transform.up * direction * twistVelocity, ForceMode.VelocityChange);
			SetStamina(Mathf.Max(0f, stamina - twistStaminaDrain));
			EventManager.Trigger(new PlayerBodyTwisted(this, direction));
		}
	}

	private void Dash(float direction)
	{
		if (base.IsServer && canDash && isSliding.Value && !(stamina < dashStaminaDrain))
		{
			Rigidbody.AddForce(base.transform.right * direction * dashVelocity, ForceMode.VelocityChange);
			SetStamina(Mathf.Max(0f, stamina - dashStaminaDrain));
			HasDashed = true;
			Movement.AmbientDrag = dashDrag;
			dashDragTween?.Kill();
			dashDragTween = DOTween.To(() => Movement.AmbientDrag, delegate(float value)
			{
				Movement.AmbientDrag = value;
			}, 0f, dashDragTime).OnComplete(delegate
			{
				HasDashed = false;
			}).SetEase(Ease.Linear);
			HasDashExtended = true;
			NetworkVariable<bool> obj = ((direction < 0f) ? isExtendedRight : isExtendedLeft);
			obj.Value = false;
			obj.Value = true;
			dashLegPadTween?.Kill();
			dashLegPadTween = TimeManager.Delay(dashDragTime / 4f, delegate
			{
				HasDashExtended = false;
			}, Clock.Game);
		}
	}

	private void CancelDash()
	{
		if (base.IsServer)
		{
			dashDragTween?.Kill();
			HasDashed = false;
			dashLegPadTween?.Kill();
			HasDashExtended = false;
			isExtendedLeft.Value = false;
			isExtendedRight.Value = false;
		}
	}

	private void AttachToPlayer()
	{
		Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(playerReference.Value);
		if ((bool)Player)
		{
			Player.PlayerBody = this;
			ApplyCustomizations();
			ApplyVoiceMute();
		}
	}

	private void DetachFromPlayer()
	{
		if ((bool)Player && Player.PlayerBody == this)
		{
			Player.PlayerBody = null;
		}
		Player = null;
	}

	private void ApplyVoiceMute()
	{
		VoiceAudioSource.mute = (bool)Player && MuteListManager.IsMuted(Player.SteamId);
	}

	private void OnNetworkTick()
	{
		isOwnerStateSendDue = true;
	}

	private void OnIsSprintingValueChanged(bool oldIsSprinting, bool newIsSprinting)
	{
		EventManager.Trigger(new PlayerBodyIsSprintingChanged(this, oldIsSprinting, newIsSprinting));
	}

	private void OnIsSlidingValueChanged(bool oldIsSliding, bool newIsSliding)
	{
		PlayerMesh.PlayerLegPadLeft.State = GetLegPadState(newIsSliding, isExtendedLeft.Value);
		PlayerMesh.PlayerLegPadRight.State = GetLegPadState(newIsSliding, isExtendedRight.Value);
		CancelDash();
		EventManager.Trigger(new PlayerBodyIsSlidingChanged(this, oldIsSliding, newIsSliding));
	}

	private void OnIsStoppingValueChanged(bool oldIsStopping, bool newIsStopping)
	{
		EventManager.Trigger(new PlayerBodyIsStoppingChanged(this, oldIsStopping, newIsStopping));
	}

	private static PlayerLegPadState GetLegPadState(bool isSliding, bool isExtended)
	{
		if (!isSliding)
		{
			return PlayerLegPadState.Idle;
		}
		if (!isExtended)
		{
			return PlayerLegPadState.Butterfly;
		}
		return PlayerLegPadState.ButterflyExtended;
	}

	private void OnIsExtendedLeftValueChanged(bool oldIsExtendedLeft, bool newIsExtendedLeft)
	{
		PlayerMesh.PlayerLegPadLeft.State = GetLegPadState(isSliding.Value, newIsExtendedLeft);
		EventManager.Trigger(new PlayerBodyIsExtendedLeftChanged(this, oldIsExtendedLeft, newIsExtendedLeft));
	}

	private void OnIsExtendedRightValueChanged(bool oldIsExtendedRight, bool newIsExtendedRight)
	{
		PlayerMesh.PlayerLegPadRight.State = GetLegPadState(isSliding.Value, newIsExtendedRight);
		EventManager.Trigger(new PlayerBodyIsExtendedRightChanged(this, oldIsExtendedRight, newIsExtendedRight));
	}

	public void Server_SetHeldStill(bool isHeldStill)
	{
		if (base.IsServer)
		{
			IsHeldStill = isHeldStill;
		}
	}

	public void Server_Freeze(RigidbodyConstraints constraints = RigidbodyConstraints.FreezeAll)
	{
		if (base.IsServer)
		{
			Rigidbody.constraints = constraints;
		}
	}

	public void Server_Unfreeze()
	{
		if (base.IsServer)
		{
			Rigidbody.constraints = RigidbodyConstraints.None;
		}
	}

	public void Server_Tackle(PlayerBody targetPlayerBody, Vector3 relativeVelocity)
	{
		if (NetworkManager.Singleton.IsServer && IsStanding && targetPlayerBody.IsStanding)
		{
			targetPlayerBody.Slip();
			EventManager.Trigger(new PlayerBodyTackled(this, targetPlayerBody));
			Vector3 vector = Vector3.ClampMagnitude(relativeVelocity, tackleBounceMaximumMagnitude);
			targetPlayerBody.Rigidbody.AddForceAtPosition(-vector * tackleForceMultiplier, Rigidbody.worldCenterOfMass + base.transform.up * 0.5f, ForceMode.VelocityChange);
		}
	}

	private void SetStamina(float value)
	{
		float num = stamina;
		stamina = value;
		if (num != value)
		{
			EventManager.Trigger(new PlayerBodyStaminaChanged(this, num, value));
		}
	}

	private void SetSpeed(float value)
	{
		float num = speed;
		speed = value;
		if (num != value)
		{
			EventManager.Trigger(new PlayerBodySpeedChanged(this, num, value));
		}
	}

	private void Server_SendOwnerState()
	{
		if (base.IsSpawned && base.IsServer && (bool)Player && Player.HasRemoteClient && base.NetworkManager.ConnectedClients.ContainsKey(base.OwnerClientId) && ownerDelivery.Server_TryTakePending(stamina, speed, out var compressedStamina, out var compressedSpeed, out var sequence))
		{
			Server_SynchronizeOwnerStateRpc(compressedStamina, compressedSpeed, sequence);
		}
	}

	[Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
	private void Server_SynchronizeOwnerStateRpc(byte compressedStamina, byte compressedSpeed, ushort sequence)
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				Delivery = RpcDelivery.Unreliable
			};
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(4186453795u, rpcParams, attributeParams, SendTo.Owner, RpcDelivery.Unreliable);
			bufferWriter.WriteValueSafe(in compressedStamina, default(FastBufferWriter.ForPrimitives));
			bufferWriter.WriteValueSafe(in compressedSpeed, default(FastBufferWriter.ForPrimitives));
			BytePacker.WriteValueBitPacked(bufferWriter, sequence);
			__endSendRpc(ref bufferWriter, 4186453795u, rpcParams, attributeParams, SendTo.Owner, RpcDelivery.Unreliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (!base.IsServer && ownerDelivery.Client_TryAccept(sequence))
			{
				SetStamina(PlayerBodyOwnerDelivery.DecompressStamina(compressedStamina));
				SetSpeed(PlayerBodyOwnerDelivery.DecompressSpeed(compressedSpeed));
				Client_AcknowledgeOwnerStateRpc(sequence);
			}
		}
	}

	[Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
	private void Client_AcknowledgeOwnerStateRpc(ushort sequence, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1288828548u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(bufferWriter, sequence);
			__endSendRpc(ref bufferWriter, 1288828548u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (rpcParams.Receive.SenderClientId == base.OwnerClientId)
			{
				ownerDelivery.Server_Acknowledge(sequence);
			}
		}
	}

	private void Server_UpdateAudio()
	{
		if (base.IsServer)
		{
			if (IsFrozen)
			{
				windAudioSource.Server_SetVolume(0f);
				iceAudioSource.Server_SetVolume(0f);
				return;
			}
			float time = Mathf.Min(Movement.NormalizedMaximumSpeed, 1f);
			windAudioSource.Server_SetVolume(windVolumeCurve.Evaluate(time));
			float num = ((!IsGrounded) ? 0f : (isStopping.Value ? 3f : (isSliding.Value ? 1.5f : (Skate.IsTractionLost ? 2f : 1f))));
			float num2 = (isStopping.Value ? 3f : (isSliding.Value ? 1.5f : (Skate.IsTractionLost ? 2f : 1f)));
			float time2 = Mathf.Min(Movement.NormalizedMaximumSpeed, 1f);
			iceAudioSource.Server_SetVolume(iceVolumeCurve.Evaluate(time2) * num);
			float time3 = Mathf.Min(Movement.NormalizedMaximumSpeed, 1f);
			iceAudioSource.Server_SetPitch(icePitchCurve.Evaluate(time3) * num2);
		}
	}

	private void Server_OnImpactReported(GameObject gameObject, float force)
	{
		if (base.IsServer)
		{
			gruntAudioSource.Server_Play(gruntVolumeCurve.Evaluate(force), gruntPitchCurve.Evaluate(force), isOneShot: true, -1, 0f, randomClip: true);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (base.IsServer && collision.gameObject.layer == LayerMask.NameToLayer("Player") && collision.gameObject.TryGetComponent<PlayerBody>(out var component))
		{
			float normalizedMaximumSpeed = Movement.NormalizedMaximumSpeed;
			float normalizedMaximumSpeed2 = component.Movement.NormalizedMaximumSpeed;
			float collisionForce = PhysicsUtils.GetCollisionForce(collision);
			if (!(speed < tackleSpeedThreshold) && !(normalizedMaximumSpeed < normalizedMaximumSpeed2) && !(collisionForce < tackleForceThreshold) && !IsGrounded && IsBalanced)
			{
				Server_Tackle(component, collision.relativeVelocity);
			}
		}
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		PlayerGameState oldGameState = message.OldGameState;
		PlayerGameState newGameState = message.NewGameState;
		if (base.OwnerClientId == message.Player.OwnerClientId && (oldGameState.Team != newGameState.Team || oldGameState.Role != newGameState.Role))
		{
			ApplyCustomizations();
		}
	}

	private void OnPlayerUsernameChanged(PlayerUsernameChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			ApplyCustomizations();
		}
	}

	private void OnPlayerNumberChanged(PlayerNumberChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			ApplyCustomizations();
		}
	}

	private void OnPlayerCustomizationStateChanged(PlayerCustomizationStateChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			ApplyCustomizations();
		}
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		ApplyCustomizations();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		ApplyCustomizations();
	}

	private void OnPlayerVoiceStarted(PlayerVoiceStarted message)
	{
		Player player = message.Player;
		if (base.OwnerClientId == player.OwnerClientId && !player.IsLocalPlayer)
		{
			VoiceAudioSource.clip = message.AudioClip;
			VoiceAudioSource.loop = true;
			VoiceAudioSource.Play();
		}
	}

	private void OnPlayerVoiceStopped(PlayerVoiceStopped message)
	{
		Player player = message.Player;
		if (base.OwnerClientId == player.OwnerClientId && !player.IsLocalPlayer)
		{
			VoiceAudioSource.Stop();
		}
	}

	private void OnMuteListChanged(MuteListChanged message)
	{
		ApplyVoiceMute();
	}

	private void OnPlayerJumpInput(PlayerJumpInput message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			Jump();
		}
	}

	private void OnPlayerTwistLeftInput(PlayerTwistLeftInput message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			Twist(-1f);
		}
	}

	private void OnPlayerTwistRightInput(PlayerTwistRightInput message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			Twist(1f);
		}
	}

	private void OnPlayerDashLeftInput(PlayerDashLeftInput message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			Dash(-1f);
		}
	}

	private void OnPlayerDashRightInput(PlayerDashRightInput message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			Dash(1f);
		}
	}

	private void OnPlayerCameraEnabled(PlayerCameraEnabled message)
	{
		if (base.OwnerClientId == message.PlayerCamera.OwnerClientId)
		{
			MeshRendererHider.HideMeshRenderers();
		}
	}

	private void OnPlayerCameraDisabled(PlayerCameraDisabled message)
	{
		if (base.OwnerClientId == message.PlayerCamera.OwnerClientId)
		{
			MeshRendererHider.ShowMeshRenderers();
		}
	}

	protected override void __initializeVariables()
	{
		if (playerReference == null)
		{
			throw new Exception("PlayerBody.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		playerReference.Initialize(this);
		__nameNetworkVariable(playerReference, "playerReference");
		NetworkVariableFields.Add(playerReference);
		if (isSprinting == null)
		{
			throw new Exception("PlayerBody.isSprinting cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isSprinting.Initialize(this);
		__nameNetworkVariable(isSprinting, "isSprinting");
		NetworkVariableFields.Add(isSprinting);
		if (isSliding == null)
		{
			throw new Exception("PlayerBody.isSliding cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isSliding.Initialize(this);
		__nameNetworkVariable(isSliding, "isSliding");
		NetworkVariableFields.Add(isSliding);
		if (isStopping == null)
		{
			throw new Exception("PlayerBody.isStopping cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isStopping.Initialize(this);
		__nameNetworkVariable(isStopping, "isStopping");
		NetworkVariableFields.Add(isStopping);
		if (isExtendedLeft == null)
		{
			throw new Exception("PlayerBody.isExtendedLeft cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isExtendedLeft.Initialize(this);
		__nameNetworkVariable(isExtendedLeft, "isExtendedLeft");
		NetworkVariableFields.Add(isExtendedLeft);
		if (isExtendedRight == null)
		{
			throw new Exception("PlayerBody.isExtendedRight cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		isExtendedRight.Initialize(this);
		__nameNetworkVariable(isExtendedRight, "isExtendedRight");
		NetworkVariableFields.Add(isExtendedRight);
		if (hasFallen == null)
		{
			throw new Exception("PlayerBody.hasFallen cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		hasFallen.Initialize(this);
		__nameNetworkVariable(hasFallen, "hasFallen");
		NetworkVariableFields.Add(hasFallen);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(4186453795u, __rpc_handler_4186453795, "Server_SynchronizeOwnerStateRpc", RpcInvokePermission.Server);
		__registerRpc(1288828548u, __rpc_handler_1288828548, "Client_AcknowledgeOwnerStateRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_4186453795(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out byte value, default(FastBufferWriter.ForPrimitives));
			reader.ReadValueSafe(out byte value2, default(FastBufferWriter.ForPrimitives));
			ByteUnpacker.ReadValueBitPacked(reader, out ushort value3);
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerBody)target).Server_SynchronizeOwnerStateRpc(value, value2, value3);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1288828548(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out ushort value);
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PlayerBody)target).Client_AcknowledgeOwnerStateRpc(value, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "PlayerBody";
	}
}
