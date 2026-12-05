using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020002F9 RID: 761
public class PlayerBody : NetworkBehaviour
{
	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06001914 RID: 6420 RVA: 0x0003D665 File Offset: 0x0003B865
	public float Stamina
	{
		get
		{
			return this.stamina.Value;
		}
	}

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06001915 RID: 6421 RVA: 0x0003D672 File Offset: 0x0003B872
	public float Speed
	{
		get
		{
			return this.speed.Value;
		}
	}

	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06001916 RID: 6422 RVA: 0x0003D67F File Offset: 0x0003B87F
	public bool IsSprinting
	{
		get
		{
			return this.isSprinting.Value;
		}
	}

	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06001917 RID: 6423 RVA: 0x0003D68C File Offset: 0x0003B88C
	public bool IsSliding
	{
		get
		{
			return this.isSliding.Value;
		}
	}

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06001918 RID: 6424 RVA: 0x0003D699 File Offset: 0x0003B899
	public bool IsStopping
	{
		get
		{
			return this.isStopping.Value;
		}
	}

	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06001919 RID: 6425 RVA: 0x0003D6A6 File Offset: 0x0003B8A6
	// (set) Token: 0x0600191A RID: 6426 RVA: 0x0003D6AE File Offset: 0x0003B8AE
	public bool IsHeldStill { get; private set; }

	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x0600191B RID: 6427 RVA: 0x0003D6B7 File Offset: 0x0003B8B7
	public bool IsExtendedLeft
	{
		get
		{
			return this.isExtendedLeft.Value;
		}
	}

	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x0600191C RID: 6428 RVA: 0x0003D6C4 File Offset: 0x0003B8C4
	public bool IsExtendedRight
	{
		get
		{
			return this.isExtendedRight.Value;
		}
	}

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x0600191D RID: 6429 RVA: 0x0003D6D1 File Offset: 0x0003B8D1
	[HideInInspector]
	public PlayerCamera PlayerCamera
	{
		get
		{
			if (!(this.Player == null))
			{
				return this.Player.PlayerCamera;
			}
			return null;
		}
	}

	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x0600191E RID: 6430 RVA: 0x0003D6EE File Offset: 0x0003B8EE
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

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x0600191F RID: 6431 RVA: 0x0003D70B File Offset: 0x0003B90B
	[HideInInspector]
	public PlayerMesh PlayerMesh
	{
		get
		{
			return this.playerMesh;
		}
	}

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x06001920 RID: 6432 RVA: 0x0003D713 File Offset: 0x0003B913
	[HideInInspector]
	public AudioSource VoiceAudioSource
	{
		get
		{
			return this.voiceAudioSource;
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x06001921 RID: 6433 RVA: 0x0003D71B File Offset: 0x0003B91B
	[HideInInspector]
	public float Upwardness
	{
		get
		{
			return Vector3.Dot(base.transform.up, Vector3.up);
		}
	}

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x06001922 RID: 6434 RVA: 0x0003D732 File Offset: 0x0003B932
	[HideInInspector]
	public bool IsUpright
	{
		get
		{
			return this.Upwardness > this.upwardnessThreshold;
		}
	}

	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x06001923 RID: 6435 RVA: 0x0003D742 File Offset: 0x0003B942
	[HideInInspector]
	public bool IsSlipping
	{
		get
		{
			return this.Upwardness < this.upwardnessThreshold;
		}
	}

	// Token: 0x1700040C RID: 1036
	// (get) Token: 0x06001924 RID: 6436 RVA: 0x0003D752 File Offset: 0x0003B952
	[HideInInspector]
	public bool IsSideways
	{
		get
		{
			return this.Upwardness < this.sidewaysThreshold;
		}
	}

	// Token: 0x1700040D RID: 1037
	// (get) Token: 0x06001925 RID: 6437 RVA: 0x0003D762 File Offset: 0x0003B962
	[HideInInspector]
	public bool IsGrounded
	{
		get
		{
			return this.Hover.IsGrounded && this.IsUpright;
		}
	}

	// Token: 0x1700040E RID: 1038
	// (get) Token: 0x06001926 RID: 6438 RVA: 0x0003D779 File Offset: 0x0003B979
	[HideInInspector]
	public bool IsJumping
	{
		get
		{
			return !this.Hover.IsGrounded && this.IsUpright;
		}
	}

	// Token: 0x1700040F RID: 1039
	// (get) Token: 0x06001927 RID: 6439 RVA: 0x0003D790 File Offset: 0x0003B990
	[HideInInspector]
	public bool IsFrozen
	{
		get
		{
			return this.Rigidbody.constraints > RigidbodyConstraints.None;
		}
	}

	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x06001928 RID: 6440 RVA: 0x0003D7A0 File Offset: 0x0003B9A0
	[HideInInspector]
	public bool IsBalanced
	{
		get
		{
			return this.KeepUpright.Balance >= 1f;
		}
	}

	// Token: 0x17000411 RID: 1041
	// (get) Token: 0x06001929 RID: 6441 RVA: 0x0003D7B7 File Offset: 0x0003B9B7
	public bool HasFallen
	{
		get
		{
			return this.hasFallen.Value;
		}
	}

	// Token: 0x17000412 RID: 1042
	// (get) Token: 0x0600192A RID: 6442 RVA: 0x0003D7C4 File Offset: 0x0003B9C4
	private bool IsStanding
	{
		get
		{
			return !this.HasSlipped && !this.hasFallen.Value;
		}
	}

	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x0600192B RID: 6443 RVA: 0x0003D7DE File Offset: 0x0003B9DE
	[HideInInspector]
	public Transform MovementDirection
	{
		get
		{
			return this.movementDirection;
		}
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x0003D7E6 File Offset: 0x0003B9E6
	public void Server_Initialize(Player player)
	{
		this.playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x0003D800 File Offset: 0x0003BA00
	public void Server_ApplyReplayState(in ReplayPlayerBodyStateSample stateSample)
	{
		this.stamina.Value = stateSample.Stamina;
		this.speed.Value = stateSample.Speed;
		this.isSprinting.Value = stateSample.IsSprinting;
		this.isSliding.Value = stateSample.IsSliding;
		this.isStopping.Value = stateSample.IsStopping;
		this.isExtendedLeft.Value = stateSample.IsExtendedLeft;
		this.isExtendedRight.Value = stateSample.IsExtendedRight;
	}

	// Token: 0x0600192E RID: 6446 RVA: 0x0003D884 File Offset: 0x0003BA84
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
		this.bodyColliders = base.GetComponents<Collider>();
		this.softCollider = base.GetComponent<SoftCollider>();
		this.MeshRendererHider = base.GetComponent<MeshRendererHider>();
		this.CollisionReporter = base.GetComponent<CollisionReporter>();
		this.CollisionReporter.ImpactReported += this.Server_OnImpactReported;
		this.Movement = base.GetComponent<Movement>();
		this.Movement.MovementDirection = this.MovementDirection;
		this.VelocityLean = base.GetComponent<VelocityLean>();
		this.VelocityLean.MovementDirection = this.MovementDirection;
		this.Hover = base.GetComponent<Hover>();
		this.Skate = base.GetComponent<Skate>();
		this.Skate.MovementDirection = this.MovementDirection;
		this.KeepUpright = base.GetComponent<KeepUpright>();
		this.stamina.OnRawValueChanged += this.OnStaminaChanged;
		this.speed.OnRawValueChanged += this.OnSpeedChanged;
		NetworkVariable<bool> networkVariable = this.isSprinting;
		networkVariable.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsSprintingValueChanged));
		NetworkVariable<bool> networkVariable2 = this.isSliding;
		networkVariable2.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable2.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsSlidingValueChanged));
		NetworkVariable<bool> networkVariable3 = this.isStopping;
		networkVariable3.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable3.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsStoppingValueChanged));
		NetworkVariable<bool> networkVariable4 = this.isExtendedLeft;
		networkVariable4.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable4.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsExtendedLeftValueChanged));
		NetworkVariable<bool> networkVariable5 = this.isExtendedRight;
		networkVariable5.OnValueChanged = (NetworkVariable<bool>.OnValueChangedDelegate)Delegate.Combine(networkVariable5.OnValueChanged, new NetworkVariable<bool>.OnValueChangedDelegate(this.OnIsExtendedRightValueChanged));
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x0003DA50 File Offset: 0x0003BC50
	public void SetCollisionFilteredWith(PlayerBody other, bool filtered)
	{
		if (other == null || this.bodyColliders == null || other.bodyColliders == null)
		{
			return;
		}
		this.SetColliderCollisionsIgnoredWith(other, filtered);
		this.SetSoftCollisionsIgnoredWith(other, filtered);
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x0003DA7C File Offset: 0x0003BC7C
	private void SetColliderCollisionsIgnoredWith(PlayerBody other, bool ignored)
	{
		foreach (Collider collider in this.bodyColliders)
		{
			if (!(collider == null))
			{
				foreach (Collider collider2 in other.bodyColliders)
				{
					if (!(collider2 == null))
					{
						Physics.IgnoreCollision(collider, collider2, ignored);
					}
				}
			}
		}
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
	private void SetSoftCollisionsIgnoredWith(PlayerBody other, bool ignored)
	{
		if (this.softCollider != null)
		{
			this.softCollider.SetSoftCollisionIgnored(other.Rigidbody, ignored);
		}
		if (other.softCollider != null)
		{
			other.softCollider.SetSoftCollisionIgnored(this.Rigidbody, ignored);
		}
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x0003DB30 File Offset: 0x0003BD30
	public override void OnNetworkSpawn()
	{
		this.eventListener.Subscribe<PlayerGameStateChanged>(new Action<PlayerGameStateChanged>(this.OnPlayerGameStateChanged));
		this.eventListener.Subscribe<PlayerUsernameChanged>(new Action<PlayerUsernameChanged>(this.OnPlayerUsernameChanged));
		this.eventListener.Subscribe<PlayerNumberChanged>(new Action<PlayerNumberChanged>(this.OnPlayerNumberChanged));
		this.eventListener.Subscribe<PlayerCustomizationStateChanged>(new Action<PlayerCustomizationStateChanged>(this.OnPlayerCustomizationStateChanged));
		this.eventListener.Subscribe<HideMyIdentityChanged>(new Action<HideMyIdentityChanged>(this.OnHideMyIdentityChanged));
		this.eventListener.Subscribe<HideOthersIdentityChanged>(new Action<HideOthersIdentityChanged>(this.OnHideOthersIdentityChanged));
		this.eventListener.Subscribe<PlayerVoiceStarted>(new Action<PlayerVoiceStarted>(this.OnPlayerVoiceStarted));
		this.eventListener.Subscribe<PlayerVoiceStopped>(new Action<PlayerVoiceStopped>(this.OnPlayerVoiceStopped));
		this.eventListener.Subscribe<PlayerJumpInput>(new Action<PlayerJumpInput>(this.OnPlayerJumpInput));
		this.eventListener.Subscribe<PlayerDashLeftInput>(new Action<PlayerDashLeftInput>(this.OnPlayerDashLeftInput));
		this.eventListener.Subscribe<PlayerDashRightInput>(new Action<PlayerDashRightInput>(this.OnPlayerDashRightInput));
		this.eventListener.Subscribe<PlayerTwistLeftInput>(new Action<PlayerTwistLeftInput>(this.OnPlayerTwistLeftInput));
		this.eventListener.Subscribe<PlayerTwistRightInput>(new Action<PlayerTwistRightInput>(this.OnPlayerTwistRightInput));
		this.eventListener.Subscribe<PlayerCameraEnabled>(new Action<PlayerCameraEnabled>(this.OnPlayerCameraEnabled));
		this.eventListener.Subscribe<PlayerCameraDisabled>(new Action<PlayerCameraDisabled>(this.OnPlayerCameraDisabled));
		base.OnNetworkSpawn();
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x0003DC9C File Offset: 0x0003BE9C
	protected override void OnNetworkPostSpawn()
	{
		this.AttachToPlayer();
		this.ProcessInitialNetworkVariableValues();
		PlayerRegistry.AddPlayerBody(this);
		EventManager.Trigger<PlayerBodySpawned>(new PlayerBodySpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x0003DCC1 File Offset: 0x0003BEC1
	private void ProcessInitialNetworkVariableValues()
	{
		this.OnIsExtendedLeftValueChanged(false, this.isExtendedLeft.Value);
		this.OnIsExtendedRightValueChanged(false, this.isExtendedRight.Value);
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x0003DCE7 File Offset: 0x0003BEE7
	public override void OnNetworkDespawn()
	{
		PlayerRegistry.RemovePlayerBody(this);
		EventManager.Trigger<PlayerBodyDespawned>(new PlayerBodyDespawned(this));
		this.DetachFromPlayer();
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x0003DD14 File Offset: 0x0003BF14
	public override void OnDestroy()
	{
		Tween tween = this.balanceLossTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		Tween tween2 = this.balanceRecoveryTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		Tween tween3 = this.dashDragTween;
		if (tween3 != null)
		{
			tween3.Kill(false);
		}
		Tween tween4 = this.dashLegPadTween;
		if (tween4 != null)
		{
			tween4.Kill(false);
		}
		this.CollisionReporter.ImpactReported -= this.Server_OnImpactReported;
		base.OnDestroy();
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x0003DD86 File Offset: 0x0003BF86
	private void Update()
	{
		if (!this.Player || !this.Player.PlayerInput)
		{
			return;
		}
		this.UpdateMeshLookAt(this.Player.PlayerInput);
		this.UpdateMeshStretch();
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x0003DDC0 File Offset: 0x0003BFC0
	private void UpdateMeshLookAt(PlayerInput playerInput)
	{
		if (playerInput.LookInput.ServerValue || playerInput.TrackInput.ServerValue)
		{
			if (this.PlayerCamera)
			{
				this.playerMesh.LookAt(this.PlayerCamera.transform.position + this.PlayerCamera.transform.forward * 10f, Time.deltaTime, true, true);
				return;
			}
		}
		else if (this.Stick)
		{
			this.playerMesh.LookAt(this.Stick.BladeHandlePosition, Time.deltaTime, true, true);
		}
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x0003DE60 File Offset: 0x0003C060
	private void UpdateMeshStretch()
	{
		float b = this.IsJumping ? 1.05f : (this.isSliding.Value ? 0.95f : 1f);
		this.PlayerMesh.Stretch = Mathf.Lerp(this.PlayerMesh.Stretch, b, Time.deltaTime * this.stretchSpeed);
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x0003DEC0 File Offset: 0x0003C0C0
	private void FixedUpdate()
	{
		if (!this.Player)
		{
			return;
		}
		PlayerInput playerInput = this.Player.PlayerInput;
		if (!playerInput)
		{
			return;
		}
		if (!base.IsServer)
		{
			return;
		}
		if (!this.Player.IsReplay)
		{
			this.ApplyInputs(playerInput);
		}
		this.speed.Value = this.Movement.Speed;
		if (this.isSprinting.Value)
		{
			this.stamina.Value -= (this.isSprinting.Value ? (Time.deltaTime / this.sprintStaminaDrainRate) : 0f);
		}
		else if (this.stamina.Value < 1f)
		{
			this.stamina.Value += Time.fixedDeltaTime / this.staminaRegenerationRate;
			this.stamina.Value = Mathf.Clamp(this.stamina.Value, 0f, 1f);
		}
		if (this.IsUpright)
		{
			this.Rigidbody.AddForce(Vector3.up * -Physics.gravity.y, ForceMode.Acceleration);
			this.Rigidbody.AddForce(Vector3.down * -Physics.gravity.y * this.gravityMultiplier, ForceMode.Acceleration);
		}
		this.MovementDirection.localRotation = Quaternion.FromToRotation(base.transform.forward, VectorMath.Vector3Slerp3(-base.transform.right, base.transform.forward, base.transform.right, this.Laterality));
		this.Movement.Sprint = this.isSprinting.Value;
		this.Movement.TurnMultiplier = (this.isSliding.Value ? this.slideTurnMultiplier : (this.IsJumping ? this.jumpTurnMultiplier : 1f));
		this.Movement.AmbientDrag = (this.hasFallen.Value ? this.fallenDrag : (this.HasDashed ? this.Movement.AmbientDrag : (this.isStopping.Value ? this.stopDrag : (this.isSliding.Value ? this.slideDrag : 0f))));
		this.Hover.TargetDistance = (this.isSliding.Value ? this.slideHoverDistance : (this.KeepUpright.Balance * this.hoverDistance));
		this.Skate.Intensity = ((this.isSliding.Value || this.isStopping.Value || !this.IsGrounded) ? 0f : this.KeepUpright.Balance);
		this.VelocityLean.AngularIntensity = Mathf.Max(0.1f, this.Movement.NormalizedMaximumSpeed) / (this.isSliding.Value ? 2f : (this.IsJumping ? 2f : 1f));
		this.VelocityLean.Inverted = (!this.IsJumping && !this.isSliding.Value && this.Movement.IsMovingBackwards);
		this.VelocityLean.UseWorldLinearVelocity = (this.IsJumping || this.isSliding.Value);
		if (this.IsStanding && this.IsSlipping)
		{
			this.Slip();
		}
		else if (this.HasSlipped && !this.hasFallen.Value && this.IsSideways)
		{
			this.Fall();
		}
		else if (this.hasFallen.Value && !this.HasSlipped && this.IsUpright)
		{
			this.StandUp();
		}
		this.Server_UpdateAudio();
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x0003E278 File Offset: 0x0003C478
	public void ApplyCustomizations()
	{
		if (this.Player.Team == PlayerTeam.None || this.Player.Role == PlayerRole.None)
		{
			return;
		}
		this.PlayerMesh.SetUsername(PlayerUtils.GetDisplayJerseyName(this.Player));
		this.PlayerMesh.SetNumber(PlayerUtils.GetDisplayNumber(this.Player).ToString());
		this.PlayerMesh.SetLegPadsActive(this.Player.Role == PlayerRole.Goalie);
		this.PlayerMesh.SetFlagID(this.Player.FlagID);
		this.PlayerMesh.SetHeadgearID(this.Player.Loadout.HeadgearID, this.Player.Role);
		this.PlayerMesh.SetMustacheID(this.Player.MustacheID);
		this.PlayerMesh.SetBeardID(this.Player.BeardID);
		this.PlayerMesh.SetJerseyID(this.Player.Loadout.JerseyID, this.Player.Team);
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x0003E384 File Offset: 0x0003C584
	private void ApplyInputs(PlayerInput playerInput)
	{
		if (!this.isSprinting.Value && playerInput.SprintInput.ServerValue && !this.isSliding.Value && this.IsGrounded && this.stamina.Value > 0.25f)
		{
			this.isSprinting.Value = true;
		}
		else if (this.isSprinting.Value && !playerInput.SprintInput.ServerValue)
		{
			this.isSprinting.Value = false;
		}
		else if (this.isSprinting.Value)
		{
			this.isSprinting.Value = (!this.isSliding.Value && this.IsGrounded && this.stamina.Value > 0f);
		}
		this.isSliding.Value = (playerInput.SlideInput.ServerValue && this.IsGrounded);
		this.isStopping.Value = ((playerInput.StopInput.ServerValue || this.IsHeldStill) && this.IsGrounded);
		if (!this.HasDashExtended)
		{
			this.isExtendedLeft.Value = (playerInput.ExtendLeftInput.ServerValue && this.IsGrounded && this.isSliding.Value);
			this.isExtendedRight.Value = (playerInput.ExtendRightInput.ServerValue && this.IsGrounded && this.isSliding.Value);
		}
		this.Movement.MoveForwards = (!this.isSliding.Value && playerInput.MoveInput.ServerValue.y > 0.05f);
		this.Movement.MoveBackwards = (!this.isSliding.Value && playerInput.MoveInput.ServerValue.y < -0.05f);
		this.Movement.TurnRight = (playerInput.MoveInput.ServerValue.x > 0.05f);
		this.Movement.TurnLeft = (playerInput.MoveInput.ServerValue.x < -0.05f);
		float t = Mathf.Clamp01(1f - this.Movement.NormalizedMinimumSpeed);
		float num = Mathf.Lerp(this.minimumLateralitySpeed, this.maximumLateralitySpeed, t);
		float num2 = Mathf.Lerp(this.minimumLaterality, this.maximumLaterality, t);
		if (playerInput.LateralLeftInput.ServerValue)
		{
			this.Laterality = Mathf.Lerp(this.Laterality, -num2, Time.fixedDeltaTime * num);
			return;
		}
		if (playerInput.LateralRightInput.ServerValue)
		{
			this.Laterality = Mathf.Lerp(this.Laterality, num2, Time.fixedDeltaTime * num);
			return;
		}
		this.Laterality = Mathf.Lerp(this.Laterality, 0f, Time.fixedDeltaTime * num);
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x0003E64C File Offset: 0x0003C84C
	private void Slip()
	{
		this.HasSlipped = true;
		this.hasFallen.Value = false;
		Tween tween = this.balanceRecoveryTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		Tween tween2 = this.balanceLossTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		this.balanceLossTween = DOTween.To(() => this.KeepUpright.Balance, delegate(float value)
		{
			this.KeepUpright.Balance = value;
		}, 0f, this.balanceLossTime).SetEase(Ease.Linear);
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x0003E6C4 File Offset: 0x0003C8C4
	private void Fall()
	{
		this.HasSlipped = false;
		this.hasFallen.Value = true;
		Tween tween = this.balanceRecoveryTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.balanceRecoveryTween = DOTween.To(() => this.KeepUpright.Balance, delegate(float value)
		{
			this.KeepUpright.Balance = value;
		}, 1f, this.balanceRecoveryTime).SetEase(Ease.Linear);
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x0003E72A File Offset: 0x0003C92A
	private void StandUp()
	{
		this.HasSlipped = false;
		this.hasFallen.Value = false;
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x0003E740 File Offset: 0x0003C940
	public void Jump()
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.IsGrounded)
		{
			return;
		}
		if (this.stamina.Value < this.jumpStaminaDrain)
		{
			return;
		}
		this.Rigidbody.AddForce(Vector3.up * this.jumpVelocity, ForceMode.VelocityChange);
		this.stamina.Value = Mathf.Max(0f, this.stamina.Value - this.jumpStaminaDrain);
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x0003E7B8 File Offset: 0x0003C9B8
	private void Twist(float direction)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.IsJumping)
		{
			return;
		}
		if (this.stamina.Value < this.twistStaminaDrain)
		{
			return;
		}
		this.Rigidbody.AddTorque(base.transform.up * direction * this.twistVelocity, ForceMode.VelocityChange);
		this.stamina.Value = Mathf.Max(0f, this.stamina.Value - this.twistStaminaDrain);
		EventManager.Trigger<PlayerBodyTwisted>(new PlayerBodyTwisted(this, direction));
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x0003E848 File Offset: 0x0003CA48
	private void Dash(float direction)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.canDash)
		{
			return;
		}
		if (!this.isSliding.Value)
		{
			return;
		}
		if (this.stamina.Value < this.dashStaminaDrain)
		{
			return;
		}
		this.Rigidbody.AddForce(base.transform.right * direction * this.dashVelocity, ForceMode.VelocityChange);
		this.stamina.Value = Mathf.Max(0f, this.stamina.Value - this.dashStaminaDrain);
		this.HasDashed = true;
		this.Movement.AmbientDrag = this.dashDrag;
		Tween tween = this.dashDragTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.dashDragTween = DOTween.To(() => this.Movement.AmbientDrag, delegate(float value)
		{
			this.Movement.AmbientDrag = value;
		}, 0f, this.dashDragTime).OnComplete(delegate
		{
			this.HasDashed = false;
		}).SetEase(Ease.Linear);
		this.HasDashExtended = true;
		NetworkVariable<bool> networkVariable = (direction < 0f) ? this.isExtendedRight : this.isExtendedLeft;
		networkVariable.Value = false;
		networkVariable.Value = true;
		Tween tween2 = this.dashLegPadTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		this.dashLegPadTween = DOVirtual.DelayedCall(this.dashDragTime / 4f, delegate
		{
			this.HasDashExtended = false;
		}, true);
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x0003E9A8 File Offset: 0x0003CBA8
	private void CancelDash()
	{
		if (!base.IsServer)
		{
			return;
		}
		Tween tween = this.dashDragTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.HasDashed = false;
		Tween tween2 = this.dashLegPadTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		this.HasDashExtended = false;
		this.isExtendedLeft.Value = false;
		this.isExtendedRight.Value = false;
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x0003EA08 File Offset: 0x0003CC08
	private void AttachToPlayer()
	{
		this.Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.playerReference.Value);
		if (!this.Player)
		{
			return;
		}
		this.Player.PlayerBody = this;
		this.ApplyCustomizations();
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x0003EA40 File Offset: 0x0003CC40
	private void DetachFromPlayer()
	{
		if (this.Player && this.Player.PlayerBody == this)
		{
			this.Player.PlayerBody = null;
		}
		this.Player = null;
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x0003EA75 File Offset: 0x0003CC75
	private void OnStaminaChanged(float oldStamina, float newStamina)
	{
		EventManager.Trigger<PlayerBodyStaminaChanged>(new PlayerBodyStaminaChanged(this, oldStamina, newStamina));
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x0003EA84 File Offset: 0x0003CC84
	private void OnSpeedChanged(float oldSpeed, float newSpeed)
	{
		EventManager.Trigger<PlayerBodySpeedChanged>(new PlayerBodySpeedChanged(this, oldSpeed, newSpeed));
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x0003EA93 File Offset: 0x0003CC93
	private void OnIsSprintingValueChanged(bool oldIsSprinting, bool newIsSprinting)
	{
		EventManager.Trigger<PlayerBodyIsSprintingChanged>(new PlayerBodyIsSprintingChanged(this, oldIsSprinting, newIsSprinting));
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x0003EAA4 File Offset: 0x0003CCA4
	private void OnIsSlidingValueChanged(bool oldIsSliding, bool newIsSliding)
	{
		this.PlayerMesh.PlayerLegPadLeft.State = PlayerBody.GetLegPadState(newIsSliding, this.isExtendedLeft.Value);
		this.PlayerMesh.PlayerLegPadRight.State = PlayerBody.GetLegPadState(newIsSliding, this.isExtendedRight.Value);
		this.CancelDash();
		EventManager.Trigger<PlayerBodyIsSlidingChanged>(new PlayerBodyIsSlidingChanged(this, oldIsSliding, newIsSliding));
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x0003EB06 File Offset: 0x0003CD06
	private void OnIsStoppingValueChanged(bool oldIsStopping, bool newIsStopping)
	{
		EventManager.Trigger<PlayerBodyIsStoppingChanged>(new PlayerBodyIsStoppingChanged(this, oldIsStopping, newIsStopping));
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x0003EB15 File Offset: 0x0003CD15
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

	// Token: 0x0600194C RID: 6476 RVA: 0x0003EB22 File Offset: 0x0003CD22
	private void OnIsExtendedLeftValueChanged(bool oldIsExtendedLeft, bool newIsExtendedLeft)
	{
		this.PlayerMesh.PlayerLegPadLeft.State = PlayerBody.GetLegPadState(this.isSliding.Value, newIsExtendedLeft);
		EventManager.Trigger<PlayerBodyIsExtendedLeftChanged>(new PlayerBodyIsExtendedLeftChanged(this, oldIsExtendedLeft, newIsExtendedLeft));
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x0003EB52 File Offset: 0x0003CD52
	private void OnIsExtendedRightValueChanged(bool oldIsExtendedRight, bool newIsExtendedRight)
	{
		this.PlayerMesh.PlayerLegPadRight.State = PlayerBody.GetLegPadState(this.isSliding.Value, newIsExtendedRight);
		EventManager.Trigger<PlayerBodyIsExtendedRightChanged>(new PlayerBodyIsExtendedRightChanged(this, oldIsExtendedRight, newIsExtendedRight));
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x0003EB82 File Offset: 0x0003CD82
	public void Server_SetHeldStill(bool isHeldStill)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.IsHeldStill = isHeldStill;
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x0003EB94 File Offset: 0x0003CD94
	public void Server_Freeze(RigidbodyConstraints constraints = RigidbodyConstraints.FreezeAll)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.Rigidbody.constraints = constraints;
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x0003EBAB File Offset: 0x0003CDAB
	public void Server_Unfreeze()
	{
		if (!base.IsServer)
		{
			return;
		}
		this.Rigidbody.constraints = RigidbodyConstraints.None;
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x0003EBC4 File Offset: 0x0003CDC4
	public void Server_Tackle(PlayerBody targetPlayerBody, Vector3 relativeVelocity)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsStanding || !targetPlayerBody.IsStanding)
		{
			return;
		}
		targetPlayerBody.Slip();
		EventManager.Trigger<PlayerBodyTackled>(new PlayerBodyTackled(this, targetPlayerBody));
		Vector3 a = Vector3.ClampMagnitude(relativeVelocity, this.tackleBounceMaximumMagnitude);
		targetPlayerBody.Rigidbody.AddForceAtPosition(-a * this.tackleForceMultiplier, this.Rigidbody.worldCenterOfMass + base.transform.up * 0.5f, ForceMode.VelocityChange);
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x0003EC50 File Offset: 0x0003CE50
	private void Server_UpdateAudio()
	{
		if (!base.IsServer)
		{
			return;
		}
		if (this.IsFrozen)
		{
			this.windAudioSource.Server_SetVolume(0f);
			this.iceAudioSource.Server_SetVolume(0f);
			return;
		}
		float time = Mathf.Min(this.Movement.NormalizedMaximumSpeed, 1f);
		this.windAudioSource.Server_SetVolume(this.windVolumeCurve.Evaluate(time));
		float num = (!this.IsGrounded) ? 0f : (this.isStopping.Value ? 3f : (this.isSliding.Value ? 1.5f : (this.Skate.IsTractionLost ? 2f : 1f)));
		float num2 = this.isStopping.Value ? 3f : (this.isSliding.Value ? 1.5f : (this.Skate.IsTractionLost ? 2f : 1f));
		float time2 = Mathf.Min(this.Movement.NormalizedMaximumSpeed, 1f);
		this.iceAudioSource.Server_SetVolume(this.iceVolumeCurve.Evaluate(time2) * num);
		float time3 = Mathf.Min(this.Movement.NormalizedMaximumSpeed, 1f);
		this.iceAudioSource.Server_SetPitch(this.icePitchCurve.Evaluate(time3) * num2);
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x0003EDB0 File Offset: 0x0003CFB0
	private void Server_OnImpactReported(GameObject gameObject, float force)
	{
		if (!base.IsServer)
		{
			return;
		}
		this.gruntAudioSource.Server_Play(this.gruntVolumeCurve.Evaluate(force), this.gruntPitchCurve.Evaluate(force), true, -1, 0f, true, false, default(AudioFade), default(AudioFade), -1f, 0f, 0f);
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x0003EE14 File Offset: 0x0003D014
	private void OnCollisionEnter(Collision collision)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (collision.gameObject.layer != LayerMask.NameToLayer("Player"))
		{
			return;
		}
		PlayerBody playerBody;
		if (!collision.gameObject.TryGetComponent<PlayerBody>(out playerBody))
		{
			return;
		}
		float normalizedMaximumSpeed = this.Movement.NormalizedMaximumSpeed;
		float normalizedMaximumSpeed2 = playerBody.Movement.NormalizedMaximumSpeed;
		float collisionForce = PhysicsUtils.GetCollisionForce(collision);
		if (this.speed.Value < this.tackleSpeedThreshold)
		{
			return;
		}
		if (normalizedMaximumSpeed < normalizedMaximumSpeed2)
		{
			return;
		}
		if (collisionForce < this.tackleForceThreshold)
		{
			return;
		}
		if (this.IsGrounded)
		{
			return;
		}
		if (!this.IsBalanced)
		{
			return;
		}
		this.Server_Tackle(playerBody, collision.relativeVelocity);
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x0003EEB4 File Offset: 0x0003D0B4
	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		PlayerGameState oldGameState = message.OldGameState;
		PlayerGameState newGameState = message.NewGameState;
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		if (oldGameState.Team == newGameState.Team && oldGameState.Role == newGameState.Role)
		{
			return;
		}
		this.ApplyCustomizations();
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x0003EF09 File Offset: 0x0003D109
	private void OnPlayerUsernameChanged(PlayerUsernameChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			this.ApplyCustomizations();
		}
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x0003EF25 File Offset: 0x0003D125
	private void OnPlayerNumberChanged(PlayerNumberChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			this.ApplyCustomizations();
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x0003EF41 File Offset: 0x0003D141
	private void OnPlayerCustomizationStateChanged(PlayerCustomizationStateChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			this.ApplyCustomizations();
		}
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x0003EF5D File Offset: 0x0003D15D
	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		this.ApplyCustomizations();
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x0003EF5D File Offset: 0x0003D15D
	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		this.ApplyCustomizations();
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x0003EF68 File Offset: 0x0003D168
	private void OnPlayerVoiceStarted(PlayerVoiceStarted message)
	{
		Player player = message.Player;
		if (base.OwnerClientId != player.OwnerClientId)
		{
			return;
		}
		if (player.IsLocalPlayer)
		{
			return;
		}
		this.VoiceAudioSource.clip = message.AudioClip;
		this.VoiceAudioSource.loop = true;
		this.VoiceAudioSource.Play();
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x0003EFC0 File Offset: 0x0003D1C0
	private void OnPlayerVoiceStopped(PlayerVoiceStopped message)
	{
		Player player = message.Player;
		if (base.OwnerClientId != player.OwnerClientId)
		{
			return;
		}
		if (player.IsLocalPlayer)
		{
			return;
		}
		this.VoiceAudioSource.Stop();
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x0003EFF8 File Offset: 0x0003D1F8
	private void OnPlayerJumpInput(PlayerJumpInput message)
	{
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		this.Jump();
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x0003F015 File Offset: 0x0003D215
	private void OnPlayerTwistLeftInput(PlayerTwistLeftInput message)
	{
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		this.Twist(-1f);
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x0003F037 File Offset: 0x0003D237
	private void OnPlayerTwistRightInput(PlayerTwistRightInput message)
	{
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		this.Twist(1f);
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x0003F059 File Offset: 0x0003D259
	private void OnPlayerDashLeftInput(PlayerDashLeftInput message)
	{
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		this.Dash(-1f);
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x0003F07B File Offset: 0x0003D27B
	private void OnPlayerDashRightInput(PlayerDashRightInput message)
	{
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		this.Dash(1f);
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x0003F09D File Offset: 0x0003D29D
	private void OnPlayerCameraEnabled(PlayerCameraEnabled message)
	{
		if (base.OwnerClientId != message.PlayerCamera.OwnerClientId)
		{
			return;
		}
		this.MeshRendererHider.HideMeshRenderers();
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x0003F0BF File Offset: 0x0003D2BF
	private void OnPlayerCameraDisabled(PlayerCameraDisabled message)
	{
		if (base.OwnerClientId != message.PlayerCamera.OwnerClientId)
		{
			return;
		}
		this.MeshRendererHider.ShowMeshRenderers();
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x0003F348 File Offset: 0x0003D548
	protected override void __initializeVariables()
	{
		bool flag = this.playerReference == null;
		if (flag)
		{
			throw new Exception("PlayerBody.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.playerReference.Initialize(this);
		base.__nameNetworkVariable(this.playerReference, "playerReference");
		this.NetworkVariableFields.Add(this.playerReference);
		flag = (this.stamina == null);
		if (flag)
		{
			throw new Exception("PlayerBody.stamina cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.stamina.Initialize(this);
		base.__nameNetworkVariable(this.stamina, "stamina");
		this.NetworkVariableFields.Add(this.stamina);
		flag = (this.speed == null);
		if (flag)
		{
			throw new Exception("PlayerBody.speed cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.speed.Initialize(this);
		base.__nameNetworkVariable(this.speed, "speed");
		this.NetworkVariableFields.Add(this.speed);
		flag = (this.isSprinting == null);
		if (flag)
		{
			throw new Exception("PlayerBody.isSprinting cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isSprinting.Initialize(this);
		base.__nameNetworkVariable(this.isSprinting, "isSprinting");
		this.NetworkVariableFields.Add(this.isSprinting);
		flag = (this.isSliding == null);
		if (flag)
		{
			throw new Exception("PlayerBody.isSliding cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isSliding.Initialize(this);
		base.__nameNetworkVariable(this.isSliding, "isSliding");
		this.NetworkVariableFields.Add(this.isSliding);
		flag = (this.isStopping == null);
		if (flag)
		{
			throw new Exception("PlayerBody.isStopping cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isStopping.Initialize(this);
		base.__nameNetworkVariable(this.isStopping, "isStopping");
		this.NetworkVariableFields.Add(this.isStopping);
		flag = (this.isExtendedLeft == null);
		if (flag)
		{
			throw new Exception("PlayerBody.isExtendedLeft cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isExtendedLeft.Initialize(this);
		base.__nameNetworkVariable(this.isExtendedLeft, "isExtendedLeft");
		this.NetworkVariableFields.Add(this.isExtendedLeft);
		flag = (this.isExtendedRight == null);
		if (flag)
		{
			throw new Exception("PlayerBody.isExtendedRight cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.isExtendedRight.Initialize(this);
		base.__nameNetworkVariable(this.isExtendedRight, "isExtendedRight");
		this.NetworkVariableFields.Add(this.isExtendedRight);
		flag = (this.hasFallen == null);
		if (flag)
		{
			throw new Exception("PlayerBody.hasFallen cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.hasFallen.Initialize(this);
		base.__nameNetworkVariable(this.hasFallen, "hasFallen");
		this.NetworkVariableFields.Add(this.hasFallen);
		base.__initializeVariables();
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x0003F613 File Offset: 0x0003D813
	protected internal override string __getTypeName()
	{
		return "PlayerBody";
	}

	// Token: 0x0400094D RID: 2381
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400094E RID: 2382
	[Header("Settings")]
	[SerializeField]
	private float gravityMultiplier = 2f;

	// Token: 0x0400094F RID: 2383
	[SerializeField]
	private float hoverDistance = 1.2f;

	// Token: 0x04000950 RID: 2384
	[Space(20f)]
	[SerializeField]
	private float upwardnessThreshold = 0.8f;

	// Token: 0x04000951 RID: 2385
	[SerializeField]
	private float sidewaysThreshold = 0.2f;

	// Token: 0x04000952 RID: 2386
	[Space(20f)]
	[SerializeField]
	private float balanceLossTime = 0.25f;

	// Token: 0x04000953 RID: 2387
	[SerializeField]
	private float balanceRecoveryTime = 5f;

	// Token: 0x04000954 RID: 2388
	[Space(20f)]
	[SerializeField]
	private float staminaRegenerationRate = 10f;

	// Token: 0x04000955 RID: 2389
	[Space(20f)]
	[SerializeField]
	private float sprintStaminaDrainRate = 1.4f;

	// Token: 0x04000956 RID: 2390
	[Space(20f)]
	[SerializeField]
	private float slideTurnMultiplier = 2f;

	// Token: 0x04000957 RID: 2391
	[SerializeField]
	private float slideHoverDistance = 0.8f;

	// Token: 0x04000958 RID: 2392
	[Space(20f)]
	[SerializeField]
	private float jumpVelocity = 6f;

	// Token: 0x04000959 RID: 2393
	[SerializeField]
	private float jumpStaminaDrain = 0.125f;

	// Token: 0x0400095A RID: 2394
	[SerializeField]
	private float jumpTurnMultiplier = 5f;

	// Token: 0x0400095B RID: 2395
	[Space(20f)]
	[SerializeField]
	private float twistVelocity = 5f;

	// Token: 0x0400095C RID: 2396
	[SerializeField]
	private float twistStaminaDrain = 0.125f;

	// Token: 0x0400095D RID: 2397
	[Space(20f)]
	[SerializeField]
	private bool canDash = true;

	// Token: 0x0400095E RID: 2398
	[SerializeField]
	private float dashVelocity = 6f;

	// Token: 0x0400095F RID: 2399
	[SerializeField]
	private float dashStaminaDrain = 0.125f;

	// Token: 0x04000960 RID: 2400
	[SerializeField]
	private float dashDrag = 5f;

	// Token: 0x04000961 RID: 2401
	[SerializeField]
	private float dashDragTime = 1f;

	// Token: 0x04000962 RID: 2402
	[Space(20f)]
	[SerializeField]
	private float slideDrag = 0.2f;

	// Token: 0x04000963 RID: 2403
	[SerializeField]
	private float stopDrag = 2.5f;

	// Token: 0x04000964 RID: 2404
	[SerializeField]
	private float fallenDrag = 0.2f;

	// Token: 0x04000965 RID: 2405
	[Space(20f)]
	[SerializeField]
	private float tackleSpeedThreshold = 7.6f;

	// Token: 0x04000966 RID: 2406
	[SerializeField]
	private float tackleForceThreshold = 7f;

	// Token: 0x04000967 RID: 2407
	[SerializeField]
	private float tackleForceMultiplier = 0.3f;

	// Token: 0x04000968 RID: 2408
	[SerializeField]
	private float tackleBounceMaximumMagnitude = 10f;

	// Token: 0x04000969 RID: 2409
	[Space(20f)]
	[SerializeField]
	private float stretchSpeed = 10f;

	// Token: 0x0400096A RID: 2410
	[Space(20f)]
	[SerializeField]
	private float maximumLaterality = 1f;

	// Token: 0x0400096B RID: 2411
	[SerializeField]
	private float minimumLaterality = 0.5f;

	// Token: 0x0400096C RID: 2412
	[SerializeField]
	private float minimumLateralitySpeed = 2f;

	// Token: 0x0400096D RID: 2413
	[SerializeField]
	private float maximumLateralitySpeed = 5f;

	// Token: 0x0400096E RID: 2414
	[Space(20f)]
	[SerializeField]
	private AnimationCurve windVolumeCurve;

	// Token: 0x0400096F RID: 2415
	[SerializeField]
	private AnimationCurve iceVolumeCurve;

	// Token: 0x04000970 RID: 2416
	[SerializeField]
	private AnimationCurve icePitchCurve;

	// Token: 0x04000971 RID: 2417
	[SerializeField]
	private AnimationCurve gruntVolumeCurve;

	// Token: 0x04000972 RID: 2418
	[SerializeField]
	private AnimationCurve gruntPitchCurve;

	// Token: 0x04000973 RID: 2419
	[Header("References")]
	[SerializeField]
	private Transform movementDirection;

	// Token: 0x04000974 RID: 2420
	[SerializeField]
	private PlayerMesh playerMesh;

	// Token: 0x04000975 RID: 2421
	[SerializeField]
	private SynchronizedAudio windAudioSource;

	// Token: 0x04000976 RID: 2422
	[SerializeField]
	private SynchronizedAudio iceAudioSource;

	// Token: 0x04000977 RID: 2423
	[SerializeField]
	private SynchronizedAudio gruntAudioSource;

	// Token: 0x04000978 RID: 2424
	[SerializeField]
	private AudioSource voiceAudioSource;

	// Token: 0x04000979 RID: 2425
	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x0400097A RID: 2426
	private readonly CompressedNetworkVariable<float, byte> stamina = CompressedNetworkVariable<float, byte>.CreateFloatToByte(0f, 1f, 1f, NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);

	// Token: 0x0400097B RID: 2427
	private readonly CompressedNetworkVariable<float, byte> speed = CompressedNetworkVariable<float, byte>.CreateFloatToByte(0f, 16f, 0f, NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);

	// Token: 0x0400097C RID: 2428
	private readonly NetworkVariable<bool> isSprinting = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x0400097D RID: 2429
	private readonly NetworkVariable<bool> isSliding = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x0400097E RID: 2430
	private readonly NetworkVariable<bool> isStopping = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x0400097F RID: 2431
	private readonly NetworkVariable<bool> isExtendedLeft = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000980 RID: 2432
	private readonly NetworkVariable<bool> isExtendedRight = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000982 RID: 2434
	[HideInInspector]
	public Player Player;

	// Token: 0x04000983 RID: 2435
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000984 RID: 2436
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x04000985 RID: 2437
	[HideInInspector]
	public Movement Movement;

	// Token: 0x04000986 RID: 2438
	[HideInInspector]
	public VelocityLean VelocityLean;

	// Token: 0x04000987 RID: 2439
	[HideInInspector]
	public Hover Hover;

	// Token: 0x04000988 RID: 2440
	[HideInInspector]
	public Skate Skate;

	// Token: 0x04000989 RID: 2441
	[HideInInspector]
	public KeepUpright KeepUpright;

	// Token: 0x0400098A RID: 2442
	[HideInInspector]
	public MeshRendererHider MeshRendererHider;

	// Token: 0x0400098B RID: 2443
	[HideInInspector]
	public CollisionReporter CollisionReporter;

	// Token: 0x0400098C RID: 2444
	[HideInInspector]
	public bool HasDashed;

	// Token: 0x0400098D RID: 2445
	[HideInInspector]
	public bool HasDashExtended;

	// Token: 0x0400098E RID: 2446
	[HideInInspector]
	public bool HasSlipped;

	// Token: 0x0400098F RID: 2447
	private readonly NetworkVariable<bool> hasFallen = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000990 RID: 2448
	[HideInInspector]
	public float Laterality;

	// Token: 0x04000991 RID: 2449
	private Collider[] bodyColliders;

	// Token: 0x04000992 RID: 2450
	private SoftCollider softCollider;

	// Token: 0x04000993 RID: 2451
	private Tween balanceLossTween;

	// Token: 0x04000994 RID: 2452
	private Tween balanceRecoveryTween;

	// Token: 0x04000995 RID: 2453
	private Tween dashDragTween;

	// Token: 0x04000996 RID: 2454
	private Tween dashLegPadTween;
}
