using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200035C RID: 860
public class PlayerInput : NetworkBehaviour
{
	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x06001DA7 RID: 7591 RVA: 0x0004BA6E File Offset: 0x00049C6E
	[HideInInspector]
	public Vector2 MinimumStickRaycastOriginAngle
	{
		get
		{
			return this.minimumStickRaycastOriginAngle;
		}
	}

	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x0004BA76 File Offset: 0x00049C76
	[HideInInspector]
	public Vector2 MaximumStickRaycastOriginAngle
	{
		get
		{
			return this.maximumStickRaycastOriginAngle;
		}
	}

	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x0004BA7E File Offset: 0x00049C7E
	[HideInInspector]
	public Vector2 MinimumLookAngle
	{
		get
		{
			return this.minimumLookAngle;
		}
	}

	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x06001DAA RID: 7594 RVA: 0x0004BA86 File Offset: 0x00049C86
	[HideInInspector]
	public Vector2 MaximumLookAngle
	{
		get
		{
			return this.maximumLookAngle;
		}
	}

	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x06001DAB RID: 7595 RVA: 0x0004BA8E File Offset: 0x00049C8E
	[HideInInspector]
	public int MinimumBladeAngle
	{
		get
		{
			return this.minimumBladeAngle;
		}
	}

	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x06001DAC RID: 7596 RVA: 0x0004BA96 File Offset: 0x00049C96
	[HideInInspector]
	public int MaximumBladeAngle
	{
		get
		{
			return this.maximumBladeAngle;
		}
	}

	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x06001DAD RID: 7597 RVA: 0x0004BA9E File Offset: 0x00049C9E
	// (set) Token: 0x06001DAE RID: 7598 RVA: 0x0004BAAB File Offset: 0x00049CAB
	[HideInInspector]
	public float InitialLookAngle
	{
		get
		{
			return this.initialLookAngle.x;
		}
		set
		{
			this.initialLookAngle = new Vector3(value, 0f, 0f);
		}
	}

	// Token: 0x06001DAF RID: 7599 RVA: 0x0004BAC3 File Offset: 0x00049CC3
	private void Awake()
	{
		this.Player = base.GetComponent<Player>();
		this.latencySimulator = new InputLatencySimulator(this.Player);
	}

	// Token: 0x06001DB0 RID: 7600 RVA: 0x0004BAE4 File Offset: 0x00049CE4
	public override void OnNetworkSpawn()
	{
		this.eventListener.Subscribe<PlayerBodySpawned>(new Action<PlayerBodySpawned>(this.OnPlayerBodySpawned));
		this.eventListener.Subscribe<PlayerHandednessChanged>(new Action<PlayerHandednessChanged>(this.OnPlayerHandednessChanged));
		this.eventListener.Subscribe<ClientSceneSynchronizeComplete>(new Action<ClientSceneSynchronizeComplete>(this.OnClientSceneSynchronizeComplete));
		this.eventListener.Subscribe<CameraAngleChanged>(new Action<CameraAngleChanged>(this.OnCameraAngleChanged));
		if (this.Player.IsReplay)
		{
			this.shouldTickInputs = true;
		}
		else if (base.IsOwner)
		{
			this.BindInputActions();
			this.shouldUpdateInputs = true;
			this.shouldTickInputs = true;
		}
		base.OnNetworkSpawn();
	}

	// Token: 0x06001DB1 RID: 7601 RVA: 0x0004BB88 File Offset: 0x00049D88
	public override void OnNetworkDespawn()
	{
		this.shouldUpdateInputs = false;
		this.shouldTickInputs = false;
		this.latencySimulator.Clear();
		if (!this.Player.IsReplay && base.IsOwner)
		{
			this.UnbindInputActions();
		}
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001DB2 RID: 7602 RVA: 0x0004BBDC File Offset: 0x00049DDC
	private void BindInputActions()
	{
		InputManager.BladeAngleUpAction.performed += this.OnBladeAngleUpActionPerformed;
		InputManager.BladeAngleDownAction.performed += this.OnBladeAngleDownActionPerformed;
		InputManager.JumpAction.performed += this.OnJumpActionPerformed;
		InputManager.TwistLeftAction.performed += this.OnTwistLeftActionPerformed;
		InputManager.TwistRightAction.performed += this.OnTwistRightActionPerformed;
		InputManager.DashLeftAction.performed += this.OnDashLeftActionPerformed;
		InputManager.DashRightAction.performed += this.OnDashRightActionPerformed;
	}

	// Token: 0x06001DB3 RID: 7603 RVA: 0x0004BC84 File Offset: 0x00049E84
	private void UnbindInputActions()
	{
		InputManager.BladeAngleUpAction.performed -= this.OnBladeAngleUpActionPerformed;
		InputManager.BladeAngleDownAction.performed -= this.OnBladeAngleDownActionPerformed;
		InputManager.JumpAction.performed -= this.OnJumpActionPerformed;
		InputManager.TwistLeftAction.performed -= this.OnTwistLeftActionPerformed;
		InputManager.TwistRightAction.performed -= this.OnTwistRightActionPerformed;
		InputManager.DashLeftAction.performed -= this.OnDashLeftActionPerformed;
		InputManager.DashRightAction.performed -= this.OnDashRightActionPerformed;
	}

	// Token: 0x06001DB4 RID: 7604 RVA: 0x0004BD2C File Offset: 0x00049F2C
	private void Update()
	{
		this.latencySimulator.SendDue();
		if (this.shouldUpdateInputs)
		{
			this.UpdateInputs();
		}
		if (this.shouldTickInputs)
		{
			this.tickAccumulator += Time.deltaTime * (float)GlobalStateManager.Server.FrameRate;
			if (this.tickAccumulator >= 1f)
			{
				while (this.tickAccumulator >= 1f)
				{
					this.tickAccumulator -= 1f;
				}
				this.ClientTick();
			}
		}
	}

	// Token: 0x06001DB5 RID: 7605 RVA: 0x0004BDAC File Offset: 0x00049FAC
	private void UpdateInputs()
	{
		if (GlobalStateManager.UIState.IsGameInputBlocked)
		{
			this.ReleaseHeldInputs();
			return;
		}
		this.MoveInput.ClientValue = new Vector2((float)(((InputManager.TurnRightAction.IsInProgress() > false) ? 1 : 0) + (InputManager.TurnLeftAction.IsInProgress() ? -1 : 0)), (float)(((InputManager.MoveForwardAction.IsInProgress() > false) ? 1 : 0) + (InputManager.MoveBackwardAction.IsInProgress() ? -1 : 0)));
		bool isGameMouseInputBlocked = GlobalStateManager.UIState.IsGameMouseInputBlocked;
		if (!isGameMouseInputBlocked && !this.LookInput.ClientValue)
		{
			Vector2 vector = InputManager.StickAction.ReadValue<Vector2>();
			Vector2 b = new Vector2(float.IsNaN(vector.y) ? 0f : (-vector.y * (SettingsManager.GlobalStickSensitivity / 2f) * SettingsManager.VerticalStickSensitivity), float.IsNaN(vector.x) ? 0f : (vector.x * (SettingsManager.GlobalStickSensitivity / 2f) * SettingsManager.HorizontalStickSensitivity));
			this.StickRaycastOriginAngleInput.ClientValue = VectorMath.Vector2Clamp(this.StickRaycastOriginAngleInput.ClientValue + b, this.minimumStickRaycastOriginAngle, this.maximumStickRaycastOriginAngle);
		}
		this.SlideInput.ClientValue = InputManager.SlideAction.IsInProgress();
		this.SprintInput.ClientValue = InputManager.SprintAction.IsInProgress();
		this.TrackInput.ClientValue = (!isGameMouseInputBlocked && InputManager.TrackAction.IsInProgress() && !GlobalStateManager.UIState.IsClickClaimed);
		this.LookInput.ClientValue = (!isGameMouseInputBlocked && InputManager.LookAction.IsInProgress());
		this.ExtendLeftInput.ClientValue = InputManager.ExtendLeftAction.IsInProgress();
		this.ExtendRightInput.ClientValue = InputManager.ExtendRightAction.IsInProgress();
		this.TalkInput.ClientValue = InputManager.TalkAction.IsInProgress();
		this.StopInput.ClientValue = InputManager.StopAction.IsInProgress();
	}

	// Token: 0x06001DB6 RID: 7606 RVA: 0x0004BFA0 File Offset: 0x0004A1A0
	public void UpdateLookAngle(float deltaTime)
	{
		if (this.TrackInput.ClientValue && !this.LookInput.ClientValue)
		{
			Puck puck = PuckRegistry.GetPlayerPuck(base.OwnerClientId);
			if (!puck)
			{
				puck = PuckRegistry.GetPuck(false);
			}
			PlayerCamera playerCamera = this.Player.PlayerCamera;
			PlayerBody playerBody = this.Player.PlayerBody;
			if (puck && playerCamera && playerBody)
			{
				Quaternion rhs = Quaternion.LookRotation(puck.transform.position - playerCamera.transform.position);
				Vector3 vector = VectorMath.WrapEulerAngles((Quaternion.Inverse(playerBody.transform.rotation) * rhs).eulerAngles);
				vector = VectorMath.Vector2Clamp(vector, this.minimumLookAngle, this.maximumLookAngle);
				this.LookAngleInput.ClientValue = Vector3.LerpUnclamped(this.LookAngleInput.ClientValue, vector, deltaTime * 10f);
			}
		}
		if (this.LookInput.ClientValue)
		{
			Vector2 vector2 = InputManager.StickAction.ReadValue<Vector2>();
			Vector2 b = new Vector2(float.IsNaN(vector2.y) ? 0f : (-vector2.y * (SettingsManager.LookSensitivity / 2f)), float.IsNaN(vector2.x) ? 0f : (vector2.x * (SettingsManager.LookSensitivity / 2f)));
			this.LookAngleInput.ClientValue = VectorMath.Vector2Clamp(this.LookAngleInput.ClientValue + b, this.minimumLookAngle, this.maximumLookAngle);
			return;
		}
		if (!this.TrackInput.ClientValue)
		{
			this.LookAngleInput.ClientValue = Vector3.Lerp(this.LookAngleInput.ClientValue, this.initialLookAngle, deltaTime * 10f);
		}
	}

	// Token: 0x06001DB7 RID: 7607 RVA: 0x0004C197 File Offset: 0x0004A397
	private void ReleaseHeldInputs()
	{
		this.ReleasePlayInputs();
		this.TalkInput.ClientValue = false;
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x0004C1AC File Offset: 0x0004A3AC
	private void ReleasePlayInputs()
	{
		this.MoveInput.ClientValue = Vector2.zero;
		this.SlideInput.ClientValue = false;
		this.SprintInput.ClientValue = false;
		this.TrackInput.ClientValue = false;
		this.LookInput.ClientValue = false;
		this.ExtendLeftInput.ClientValue = false;
		this.ExtendRightInput.ClientValue = false;
		this.StopInput.ClientValue = false;
	}

	// Token: 0x06001DB9 RID: 7609 RVA: 0x0004C220 File Offset: 0x0004A420
	private void ResetInputs(PlayerHandedness handedness)
	{
		this.ReleasePlayInputs();
		this.LookAngleInput.ClientValue = this.initialLookAngle;
		this.StickRaycastOriginAngleInput.ClientValue = new Vector2(this.initialStickRaycastOriginAngle.x, (handedness == PlayerHandedness.Left) ? (-this.initialStickRaycastOriginAngle.y) : this.initialStickRaycastOriginAngle.y);
		this.BladeAngleInput.ClientValue = 0;
		this.LateralLeftInput.ClientValue = false;
		this.LateralRightInput.ClientValue = false;
		this.bladeAngleBuffer = (float)this.BladeAngleInput.ClientValue;
	}

	// Token: 0x06001DBA RID: 7610 RVA: 0x0004C2B8 File Offset: 0x0004A4B8
	private void OnBladeAngleUpActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameMouseInputBlocked)
		{
			return;
		}
		if (!this.Player.Stick)
		{
			return;
		}
		this.bladeAngleBuffer += context.ReadValue<float>();
		this.bladeAngleBuffer = Mathf.Clamp(this.bladeAngleBuffer, (float)this.minimumBladeAngle, (float)this.maximumBladeAngle);
		this.BladeAngleInput.ClientValue = (sbyte)this.bladeAngleBuffer;
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x0004C330 File Offset: 0x0004A530
	private void OnBladeAngleDownActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameMouseInputBlocked)
		{
			return;
		}
		if (!this.Player.Stick)
		{
			return;
		}
		this.bladeAngleBuffer -= context.ReadValue<float>();
		this.bladeAngleBuffer = Mathf.Clamp(this.bladeAngleBuffer, (float)this.minimumBladeAngle, (float)this.maximumBladeAngle);
		this.BladeAngleInput.ClientValue = (sbyte)this.bladeAngleBuffer;
	}

	// Token: 0x06001DBC RID: 7612 RVA: 0x0004C3A8 File Offset: 0x0004A5A8
	private void OnJumpActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameInputBlocked)
		{
			return;
		}
		NetworkedInput<byte> jumpInput = this.JumpInput;
		jumpInput.ClientValue += 1;
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x0004C3DC File Offset: 0x0004A5DC
	private void OnTwistLeftActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameInputBlocked)
		{
			return;
		}
		NetworkedInput<byte> twistLeftInput = this.TwistLeftInput;
		twistLeftInput.ClientValue += 1;
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x0004C410 File Offset: 0x0004A610
	private void OnTwistRightActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameInputBlocked)
		{
			return;
		}
		NetworkedInput<byte> twistRightInput = this.TwistRightInput;
		twistRightInput.ClientValue += 1;
	}

	// Token: 0x06001DBF RID: 7615 RVA: 0x0004C444 File Offset: 0x0004A644
	private void OnDashLeftActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameInputBlocked)
		{
			return;
		}
		NetworkedInput<byte> dashLeftInput = this.DashLeftInput;
		dashLeftInput.ClientValue += 1;
	}

	// Token: 0x06001DC0 RID: 7616 RVA: 0x0004C478 File Offset: 0x0004A678
	private void OnDashRightActionPerformed(InputAction.CallbackContext context)
	{
		if (GlobalStateManager.UIState.IsGameInputBlocked)
		{
			return;
		}
		NetworkedInput<byte> dashRightInput = this.DashRightInput;
		dashRightInput.ClientValue += 1;
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x0004C4AC File Offset: 0x0004A6AC
	private void ClientTick()
	{
		if (this.MoveInput.HasChanged)
		{
			this.latencySimulator.Send<short, short>(new Action<short, short, RpcParams>(this.Client_MoveInputRpc), NetworkUtils.CompressFloatToShort(this.MoveInput.ClientValue.x, -1f, 1f), NetworkUtils.CompressFloatToShort(this.MoveInput.ClientValue.y, -1f, 1f));
			this.MoveInput.ClientTick();
		}
		if (this.StickRaycastOriginAngleInput.HasChanged)
		{
			this.latencySimulator.Send<short, short>(new Action<short, short, RpcParams>(this.Client_RaycastOriginAngleInputRpc), NetworkUtils.CompressFloatToShort(this.StickRaycastOriginAngleInput.ClientValue.x, this.minimumStickRaycastOriginAngle.x, this.maximumStickRaycastOriginAngle.x), NetworkUtils.CompressFloatToShort(this.StickRaycastOriginAngleInput.ClientValue.y, this.minimumStickRaycastOriginAngle.y, this.maximumStickRaycastOriginAngle.y));
			this.StickRaycastOriginAngleInput.ClientTick();
		}
		if (this.LookAngleInput.HasChanged)
		{
			this.latencySimulator.Send<short, short>(new Action<short, short, RpcParams>(this.Client_LookAngleInputRpc), NetworkUtils.CompressFloatToShort(this.LookAngleInput.ClientValue.x, this.minimumLookAngle.x, this.maximumLookAngle.x), NetworkUtils.CompressFloatToShort(this.LookAngleInput.ClientValue.y, this.minimumLookAngle.y, this.maximumLookAngle.y));
			this.LookAngleInput.ClientTick();
		}
		if (this.BladeAngleInput.HasChanged)
		{
			this.latencySimulator.Send<sbyte>(new Action<sbyte, RpcParams>(this.Client_BladeAngleInputRpc), this.BladeAngleInput.ClientValue);
			this.BladeAngleInput.ClientTick();
		}
		if (this.SlideInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_SlideInputRpc), this.SlideInput.ClientValue);
			this.SlideInput.ClientTick();
		}
		if (this.SprintInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_SprintInputRpc), this.SprintInput.ClientValue);
			this.SprintInput.ClientTick();
		}
		if (this.TrackInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_TrackInputRpc), this.TrackInput.ClientValue);
			this.TrackInput.ClientTick();
		}
		if (this.LookInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_LookInputRpc), this.LookInput.ClientValue);
			this.LookInput.ClientTick();
		}
		if (this.JumpInput.HasChanged)
		{
			this.latencySimulator.Send(new Action<RpcParams>(this.Client_JumpInputRpc));
			this.JumpInput.ClientTick();
		}
		if (this.StopInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_StopInputRpc), this.StopInput.ClientValue);
			this.StopInput.ClientTick();
		}
		if (this.TwistLeftInput.HasChanged)
		{
			this.latencySimulator.Send(new Action<RpcParams>(this.Client_TwistLeftInputRpc));
			this.TwistLeftInput.ClientTick();
		}
		if (this.TwistRightInput.HasChanged)
		{
			this.latencySimulator.Send(new Action<RpcParams>(this.Client_TwistRightInputRpc));
			this.TwistRightInput.ClientTick();
		}
		if (this.DashLeftInput.HasChanged)
		{
			this.latencySimulator.Send(new Action<RpcParams>(this.Client_DashLeftInputRpc));
			this.DashLeftInput.ClientTick();
		}
		if (this.DashRightInput.HasChanged)
		{
			this.latencySimulator.Send(new Action<RpcParams>(this.Client_DashRightInputRpc));
			this.DashRightInput.ClientTick();
		}
		if (this.ExtendLeftInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_ExtendLeftInputRpc), this.ExtendLeftInput.ClientValue);
			this.ExtendLeftInput.ClientTick();
		}
		if (this.ExtendRightInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_ExtendRightInputRpc), this.ExtendRightInput.ClientValue);
			this.ExtendRightInput.ClientTick();
		}
		if (this.LateralLeftInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_LateralLeftInputRpc), this.LateralLeftInput.ClientValue);
			this.LateralLeftInput.ClientTick();
		}
		if (this.LateralRightInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_LateralRightInputRpc), this.LateralRightInput.ClientValue);
			this.LateralRightInput.ClientTick();
		}
		if (this.TalkInput.HasChanged)
		{
			this.latencySimulator.Send<bool>(new Action<bool, RpcParams>(this.Client_TalkInputRpc), this.TalkInput.ClientValue);
			this.TalkInput.ClientTick();
		}
	}

	// Token: 0x06001DC2 RID: 7618 RVA: 0x0004C99C File Offset: 0x0004AB9C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_MoveInputRpc(short x, short y, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2880114289U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, x);
			BytePacker.WriteValueBitPacked(writer, y);
			base.__endSendRpc(ref writer, 2880114289U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_MoveInputRpc(x, y, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DC3 RID: 7619 RVA: 0x0004CABC File Offset: 0x0004ACBC
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_MoveInputRpc(short x, short y, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2371540155U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, x);
			BytePacker.WriteValueBitPacked(writer, y);
			base.__endSendRpc(ref writer, 2371540155U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Vector2 vector = new Vector2(NetworkUtils.DecompressShortToFloat(x, -1f, 1f), NetworkUtils.DecompressShortToFloat(y, -1f, 1f));
		vector = VectorMath.Vector2Clamp(vector, -Vector2.one, Vector2.one);
		this.MoveInput.ServerValue = vector;
	}

	// Token: 0x06001DC4 RID: 7620 RVA: 0x0004CBF8 File Offset: 0x0004ADF8
	[Rpc(SendTo.Server, DeferLocal = true, Delivery = RpcDelivery.Unreliable)]
	public void Client_RaycastOriginAngleInputRpc(short x, short y, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 4145643342U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(writer, x);
			BytePacker.WriteValueBitPacked(writer, y);
			base.__endSendRpc(ref writer, 4145643342U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_RaycastOriginAngleInputRpc(x, y, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DC5 RID: 7621 RVA: 0x0004CD24 File Offset: 0x0004AF24
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true, Delivery = RpcDelivery.Unreliable)]
	public void Server_RaycastOriginAngleInputRpc(short x, short y, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3031376689U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(writer, x);
			BytePacker.WriteValueBitPacked(writer, y);
			base.__endSendRpc(ref writer, 3031376689U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Vector2 vector = new Vector2(NetworkUtils.DecompressShortToFloat(x, this.minimumStickRaycastOriginAngle.x, this.maximumStickRaycastOriginAngle.x), NetworkUtils.DecompressShortToFloat(y, this.minimumStickRaycastOriginAngle.y, this.maximumStickRaycastOriginAngle.y));
		vector = VectorMath.Vector2Clamp(vector, this.minimumStickRaycastOriginAngle, this.maximumStickRaycastOriginAngle);
		this.StickRaycastOriginAngleInput.ServerValue = vector;
	}

	// Token: 0x06001DC6 RID: 7622 RVA: 0x0004CE84 File Offset: 0x0004B084
	[Rpc(SendTo.Server, DeferLocal = true, Delivery = RpcDelivery.Unreliable)]
	public void Client_LookAngleInputRpc(short x, short y, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2301322626U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(writer, x);
			BytePacker.WriteValueBitPacked(writer, y);
			base.__endSendRpc(ref writer, 2301322626U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_LookAngleInputRpc(x, y, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x0004CFB0 File Offset: 0x0004B1B0
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true, Delivery = RpcDelivery.Unreliable)]
	public void Server_LookAngleInputRpc(short x, short y, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1047632353U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(writer, x);
			BytePacker.WriteValueBitPacked(writer, y);
			base.__endSendRpc(ref writer, 1047632353U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Vector2 vector = new Vector2(NetworkUtils.DecompressShortToFloat(x, this.minimumLookAngle.x, this.maximumLookAngle.x), NetworkUtils.DecompressShortToFloat(y, this.minimumLookAngle.y, this.maximumLookAngle.y));
		vector = VectorMath.Vector2Clamp(vector, this.minimumLookAngle, this.maximumLookAngle);
		this.LookAngleInput.ServerValue = vector;
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x0004D110 File Offset: 0x0004B310
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_BladeAngleInputRpc(sbyte value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 4018011136U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<sbyte>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 4018011136U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_BladeAngleInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x0004D230 File Offset: 0x0004B430
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_BladeAngleInputRpc(sbyte value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 817646686U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<sbyte>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 817646686U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.BladeAngleInput.ServerValue = (sbyte)Mathf.Clamp((int)value, this.minimumBladeAngle, this.maximumBladeAngle);
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x0004D344 File Offset: 0x0004B544
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_SlideInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3775351339U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3775351339U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_SlideInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x0004D464 File Offset: 0x0004B664
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_SlideInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 4107840079U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 4107840079U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.SlideInput.ServerValue = value;
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x0004D564 File Offset: 0x0004B764
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_SprintInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3297803930U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3297803930U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_SprintInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x0004D684 File Offset: 0x0004B884
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_SprintInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 778340344U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 778340344U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.SprintInput.ServerValue = value;
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x0004D784 File Offset: 0x0004B984
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_TrackInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3231418942U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3231418942U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_TrackInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x0004D8A4 File Offset: 0x0004BAA4
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_TrackInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2722698928U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 2722698928U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.TrackInput.ServerValue = value;
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x0004D9A4 File Offset: 0x0004BBA4
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_LookInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 894150284U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 894150284U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_LookInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x0004DAC4 File Offset: 0x0004BCC4
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_LookInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3779091983U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3779091983U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.LookInput.ServerValue = value;
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x0004DBC4 File Offset: 0x0004BDC4
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_JumpInputRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 566720222U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 566720222U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		if (!this.JumpInput.ShouldChange)
		{
			return;
		}
		EventManager.Trigger<PlayerJumpInput>(new PlayerJumpInput(this.Player));
		this.JumpInput.ServerTick();
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x0004DCD8 File Offset: 0x0004BED8
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_StopInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 212770831U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 212770831U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.StopInput.ServerValue = value;
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x0004DDEC File Offset: 0x0004BFEC
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_DashLeftInputRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1929006103U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 1929006103U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		if (!this.DashLeftInput.ShouldChange)
		{
			return;
		}
		EventManager.Trigger<PlayerDashLeftInput>(new PlayerDashLeftInput(this.Player));
		this.DashLeftInput.ServerTick();
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x0004DF00 File Offset: 0x0004C100
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_DashRightInputRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3135613427U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 3135613427U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		if (!this.DashRightInput.ShouldChange)
		{
			return;
		}
		EventManager.Trigger<PlayerDashRightInput>(new PlayerDashRightInput(this.Player));
		this.DashRightInput.ServerTick();
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x0004E014 File Offset: 0x0004C214
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_TwistLeftInputRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 4104804754U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 4104804754U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		if (!this.TwistLeftInput.ShouldChange)
		{
			return;
		}
		EventManager.Trigger<PlayerTwistLeftInput>(new PlayerTwistLeftInput(this.Player));
		this.TwistLeftInput.ServerTick();
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x0004E128 File Offset: 0x0004C328
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_TwistRightInputRpc(RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2735818857U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 2735818857U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		if (!this.TwistRightInput.ShouldChange)
		{
			return;
		}
		EventManager.Trigger<PlayerTwistRightInput>(new PlayerTwistRightInput(this.Player));
		this.TwistRightInput.ServerTick();
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x0004E23C File Offset: 0x0004C43C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_ExtendLeftInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 537498773U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 537498773U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_ExtendLeftInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x0004E35C File Offset: 0x0004C55C
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_ExtendLeftInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3288109408U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3288109408U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.ExtendLeftInput.ServerValue = value;
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x0004E45C File Offset: 0x0004C65C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_ExtendRightInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 4044541524U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 4044541524U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_ExtendRightInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x0004E57C File Offset: 0x0004C77C
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_ExtendRightInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 152722375U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 152722375U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.ExtendRightInput.ServerValue = value;
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x0004E67C File Offset: 0x0004C87C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_LateralLeftInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 867760499U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 867760499U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_LateralLeftInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x0004E79C File Offset: 0x0004C99C
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_LateralLeftInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1623507309U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 1623507309U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.LateralLeftInput.ServerValue = value;
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x0004E89C File Offset: 0x0004CA9C
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_LateralRightInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2139362476U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 2139362476U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_LateralRightInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x0004E9BC File Offset: 0x0004CBBC
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_LateralRightInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3221925618U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3221925618U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.LateralRightInput.ServerValue = value;
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x0004EABC File Offset: 0x0004CCBC
	[Rpc(SendTo.Server, DeferLocal = true)]
	public void Client_TalkInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1563095812U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 1563095812U, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		if (rpcParams.Receive.SenderClientId != base.OwnerClientId && rpcParams.Receive.SenderClientId != 0UL)
		{
			return;
		}
		this.Server_TalkInputRpc(value, base.RpcTarget.Everyone);
	}

	// Token: 0x06001DE1 RID: 7649 RVA: 0x0004EBDC File Offset: 0x0004CDDC
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_TalkInputRpc(bool value, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3713736028U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<bool>(value, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 3713736028U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.TalkInput.ServerValue = value;
		EventManager.Trigger<PlayerTalkInput>(new PlayerTalkInput(this.Player, value));
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x0004ECEC File Offset: 0x0004CEEC
	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.Server_MoveInputRpc(NetworkUtils.CompressFloatToShort(this.MoveInput.ServerValue.x, -1f, 1f), NetworkUtils.CompressFloatToShort(this.MoveInput.ServerValue.y, -1f, 1f), base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_RaycastOriginAngleInputRpc(NetworkUtils.CompressFloatToShort(this.StickRaycastOriginAngleInput.ServerValue.x, this.minimumStickRaycastOriginAngle.x, this.maximumStickRaycastOriginAngle.x), NetworkUtils.CompressFloatToShort(this.StickRaycastOriginAngleInput.ServerValue.y, this.minimumStickRaycastOriginAngle.y, this.maximumStickRaycastOriginAngle.y), base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_LookAngleInputRpc(NetworkUtils.CompressFloatToShort(this.LookAngleInput.ServerValue.x, this.minimumLookAngle.x, this.maximumLookAngle.x), NetworkUtils.CompressFloatToShort(this.LookAngleInput.ServerValue.y, this.minimumLookAngle.y, this.maximumLookAngle.y), base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_BladeAngleInputRpc(this.BladeAngleInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_SlideInputRpc(this.SlideInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_SprintInputRpc(this.SprintInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_TrackInputRpc(this.TrackInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_LookInputRpc(this.LookInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_ExtendLeftInputRpc(this.ExtendLeftInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_ExtendRightInputRpc(this.ExtendRightInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_LateralLeftInputRpc(this.LateralLeftInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_LateralRightInputRpc(this.LateralRightInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
		this.Server_TalkInputRpc(this.TalkInput.ServerValue, base.RpcTarget.Single(clientId, RpcTargetUse.Persistent));
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x0004EF96 File Offset: 0x0004D196
	private void Start()
	{
		this.InitialLookAngle = SettingsManager.CameraAngle;
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x0004EFA4 File Offset: 0x0004D1A4
	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		PlayerBody playerBody = message.PlayerBody;
		if (playerBody.Player.IsLocalPlayer)
		{
			this.ResetInputs(playerBody.Player.Handedness);
		}
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x0004EFD8 File Offset: 0x0004D1D8
	private void OnPlayerHandednessChanged(PlayerHandednessChanged message)
	{
		Player player = message.Player;
		if (player.IsLocalPlayer)
		{
			this.ResetInputs(player.Handedness);
		}
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x0004F004 File Offset: 0x0004D204
	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId == 0UL)
		{
			return;
		}
		this.Server_ForceSynchronizeClientId(clientId);
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x0004F024 File Offset: 0x0004D224
	private void OnCameraAngleChanged(CameraAngleChanged message)
	{
		this.InitialLookAngle = message.NewValue;
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x0004F2D8 File Offset: 0x0004D4D8
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x0004F2F0 File Offset: 0x0004D4F0
	protected override void __initializeRpcs()
	{
		base.__registerRpc(2880114289U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_2880114289), "Client_MoveInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(2371540155U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_2371540155), "Server_MoveInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(4145643342U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_4145643342), "Client_RaycastOriginAngleInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3031376689U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3031376689), "Server_RaycastOriginAngleInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(2301322626U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_2301322626), "Client_LookAngleInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1047632353U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_1047632353), "Server_LookAngleInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(4018011136U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_4018011136), "Client_BladeAngleInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(817646686U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_817646686), "Server_BladeAngleInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(3775351339U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3775351339), "Client_SlideInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(4107840079U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_4107840079), "Server_SlideInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(3297803930U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3297803930), "Client_SprintInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(778340344U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_778340344), "Server_SprintInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(3231418942U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3231418942), "Client_TrackInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(2722698928U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_2722698928), "Server_TrackInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(894150284U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_894150284), "Client_LookInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3779091983U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3779091983), "Server_LookInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(566720222U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_566720222), "Client_JumpInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(212770831U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_212770831), "Client_StopInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1929006103U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_1929006103), "Client_DashLeftInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3135613427U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3135613427), "Client_DashRightInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(4104804754U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_4104804754), "Client_TwistLeftInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(2735818857U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_2735818857), "Client_TwistRightInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(537498773U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_537498773), "Client_ExtendLeftInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3288109408U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3288109408), "Server_ExtendLeftInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(4044541524U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_4044541524), "Client_ExtendRightInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(152722375U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_152722375), "Server_ExtendRightInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(867760499U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_867760499), "Client_LateralLeftInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(1623507309U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_1623507309), "Server_LateralLeftInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(2139362476U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_2139362476), "Client_LateralRightInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3221925618U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3221925618), "Server_LateralRightInputRpc", RpcInvokePermission.Server);
		base.__registerRpc(1563095812U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_1563095812), "Client_TalkInputRpc", RpcInvokePermission.Everyone);
		base.__registerRpc(3713736028U, new NetworkBehaviour.RpcReceiveHandler(global::PlayerInput.__rpc_handler_3713736028), "Server_TalkInputRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x0004F728 File Offset: 0x0004D928
	private static void __rpc_handler_2880114289(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		short x;
		ByteUnpacker.ReadValueBitPacked(reader, out x);
		short y;
		ByteUnpacker.ReadValueBitPacked(reader, out y);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_MoveInputRpc(x, y, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x0004F7AC File Offset: 0x0004D9AC
	private static void __rpc_handler_2371540155(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		short x;
		ByteUnpacker.ReadValueBitPacked(reader, out x);
		short y;
		ByteUnpacker.ReadValueBitPacked(reader, out y);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_MoveInputRpc(x, y, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x0004F830 File Offset: 0x0004DA30
	private static void __rpc_handler_4145643342(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		short x;
		ByteUnpacker.ReadValueBitPacked(reader, out x);
		short y;
		ByteUnpacker.ReadValueBitPacked(reader, out y);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_RaycastOriginAngleInputRpc(x, y, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x0004F8B4 File Offset: 0x0004DAB4
	private static void __rpc_handler_3031376689(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		short x;
		ByteUnpacker.ReadValueBitPacked(reader, out x);
		short y;
		ByteUnpacker.ReadValueBitPacked(reader, out y);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_RaycastOriginAngleInputRpc(x, y, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x0004F938 File Offset: 0x0004DB38
	private static void __rpc_handler_2301322626(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		short x;
		ByteUnpacker.ReadValueBitPacked(reader, out x);
		short y;
		ByteUnpacker.ReadValueBitPacked(reader, out y);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_LookAngleInputRpc(x, y, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x0004F9BC File Offset: 0x0004DBBC
	private static void __rpc_handler_1047632353(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		short x;
		ByteUnpacker.ReadValueBitPacked(reader, out x);
		short y;
		ByteUnpacker.ReadValueBitPacked(reader, out y);
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_LookAngleInputRpc(x, y, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x0004FA40 File Offset: 0x0004DC40
	private static void __rpc_handler_4018011136(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		sbyte value;
		reader.ReadValueSafe<sbyte>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_BladeAngleInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x0004FAC0 File Offset: 0x0004DCC0
	private static void __rpc_handler_817646686(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		sbyte value;
		reader.ReadValueSafe<sbyte>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_BladeAngleInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x0004FB40 File Offset: 0x0004DD40
	private static void __rpc_handler_3775351339(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_SlideInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x0004FBC0 File Offset: 0x0004DDC0
	private static void __rpc_handler_4107840079(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_SlideInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF5 RID: 7669 RVA: 0x0004FC40 File Offset: 0x0004DE40
	private static void __rpc_handler_3297803930(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_SprintInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF6 RID: 7670 RVA: 0x0004FCC0 File Offset: 0x0004DEC0
	private static void __rpc_handler_778340344(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_SprintInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x0004FD40 File Offset: 0x0004DF40
	private static void __rpc_handler_3231418942(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_TrackInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x0004FDC0 File Offset: 0x0004DFC0
	private static void __rpc_handler_2722698928(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_TrackInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x0004FE40 File Offset: 0x0004E040
	private static void __rpc_handler_894150284(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_LookInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x0004FEC0 File Offset: 0x0004E0C0
	private static void __rpc_handler_3779091983(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_LookInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DFB RID: 7675 RVA: 0x0004FF40 File Offset: 0x0004E140
	private static void __rpc_handler_566720222(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_JumpInputRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x0004FFA0 File Offset: 0x0004E1A0
	private static void __rpc_handler_212770831(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_StopInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x00050020 File Offset: 0x0004E220
	private static void __rpc_handler_1929006103(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_DashLeftInputRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x00050080 File Offset: 0x0004E280
	private static void __rpc_handler_3135613427(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_DashRightInputRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000500E0 File Offset: 0x0004E2E0
	private static void __rpc_handler_4104804754(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_TwistLeftInputRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x00050140 File Offset: 0x0004E340
	private static void __rpc_handler_2735818857(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_TwistRightInputRpc(ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000501A0 File Offset: 0x0004E3A0
	private static void __rpc_handler_537498773(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_ExtendLeftInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x00050220 File Offset: 0x0004E420
	private static void __rpc_handler_3288109408(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_ExtendLeftInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000502A0 File Offset: 0x0004E4A0
	private static void __rpc_handler_4044541524(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_ExtendRightInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x00050320 File Offset: 0x0004E520
	private static void __rpc_handler_152722375(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_ExtendRightInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000503A0 File Offset: 0x0004E5A0
	private static void __rpc_handler_867760499(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_LateralLeftInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x00050420 File Offset: 0x0004E620
	private static void __rpc_handler_1623507309(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_LateralLeftInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x000504A0 File Offset: 0x0004E6A0
	private static void __rpc_handler_2139362476(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_LateralRightInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x00050520 File Offset: 0x0004E720
	private static void __rpc_handler_3221925618(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_LateralRightInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x000505A0 File Offset: 0x0004E7A0
	private static void __rpc_handler_1563095812(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Client_TalkInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E0A RID: 7690 RVA: 0x00050620 File Offset: 0x0004E820
	private static void __rpc_handler_3713736028(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		bool value;
		reader.ReadValueSafe<bool>(out value, default(FastBufferWriter.ForPrimitives));
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((global::PlayerInput)target).Server_TalkInputRpc(value, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x0005069E File Offset: 0x0004E89E
	protected internal override string __getTypeName()
	{
		return "PlayerInput";
	}

	// Token: 0x04000B00 RID: 2816
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000B01 RID: 2817
	[Header("Settings")]
	[SerializeField]
	private Vector3 initialLookAngle = new Vector3(30f, 0f, 0f);

	// Token: 0x04000B02 RID: 2818
	[Space(20f)]
	[SerializeField]
	private Vector2 initialStickRaycastOriginAngle = new Vector2(40f, 80f);

	// Token: 0x04000B03 RID: 2819
	[SerializeField]
	private Vector2 minimumStickRaycastOriginAngle = new Vector2(-25f, -92.5f);

	// Token: 0x04000B04 RID: 2820
	[SerializeField]
	private Vector2 maximumStickRaycastOriginAngle = new Vector2(80f, 92.5f);

	// Token: 0x04000B05 RID: 2821
	[Space(20f)]
	[SerializeField]
	private Vector2 minimumLookAngle = new Vector2(-25f, -135f);

	// Token: 0x04000B06 RID: 2822
	[SerializeField]
	private Vector2 maximumLookAngle = new Vector2(75f, 135f);

	// Token: 0x04000B07 RID: 2823
	[Space(20f)]
	[SerializeField]
	private int minimumBladeAngle = -4;

	// Token: 0x04000B08 RID: 2824
	[SerializeField]
	private int maximumBladeAngle = 4;

	// Token: 0x04000B09 RID: 2825
	[NonSerialized]
	public NetworkedInput<Vector2> MoveInput = new NetworkedInput<Vector2>(default(Vector2), null, null);

	// Token: 0x04000B0A RID: 2826
	[NonSerialized]
	public NetworkedInput<Vector2> StickRaycastOriginAngleInput = new NetworkedInput<Vector2>(default(Vector2), (Vector2 lastSentValue, Vector2 clientValue) => Vector2.Distance(lastSentValue, clientValue) > 0.1f, null);

	// Token: 0x04000B0B RID: 2827
	[NonSerialized]
	public NetworkedInput<Vector2> LookAngleInput = new NetworkedInput<Vector2>(default(Vector2), (Vector2 lastSentValue, Vector2 clientValue) => Vector2.Distance(lastSentValue, clientValue) > 0.1f, null);

	// Token: 0x04000B0C RID: 2828
	[NonSerialized]
	public NetworkedInput<sbyte> BladeAngleInput = new NetworkedInput<sbyte>(0, null, null);

	// Token: 0x04000B0D RID: 2829
	[NonSerialized]
	public NetworkedInput<bool> SlideInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B0E RID: 2830
	[NonSerialized]
	public NetworkedInput<bool> SprintInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B0F RID: 2831
	[NonSerialized]
	public NetworkedInput<bool> TrackInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B10 RID: 2832
	[NonSerialized]
	public NetworkedInput<bool> LookInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B11 RID: 2833
	[NonSerialized]
	public NetworkedInput<byte> JumpInput = new NetworkedInput<byte>(0, null, (byte lastReceivedValue, double lastReceivedTime, byte serverValue) => Time.timeAsDouble - lastReceivedTime > 0.5);

	// Token: 0x04000B12 RID: 2834
	[NonSerialized]
	public NetworkedInput<bool> StopInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B13 RID: 2835
	[NonSerialized]
	public NetworkedInput<byte> TwistLeftInput = new NetworkedInput<byte>(0, null, (byte lastReceivedValue, double lastReceivedTime, byte serverValue) => Time.timeAsDouble - lastReceivedTime > 0.5);

	// Token: 0x04000B14 RID: 2836
	[NonSerialized]
	public NetworkedInput<byte> TwistRightInput = new NetworkedInput<byte>(0, null, (byte lastReceivedValue, double lastReceivedTime, byte serverValue) => Time.timeAsDouble - lastReceivedTime > 0.5);

	// Token: 0x04000B15 RID: 2837
	[NonSerialized]
	public NetworkedInput<byte> DashLeftInput = new NetworkedInput<byte>(0, null, (byte lastReceivedValue, double lastReceivedTime, byte serverValue) => Time.timeAsDouble - lastReceivedTime > 0.25);

	// Token: 0x04000B16 RID: 2838
	[NonSerialized]
	public NetworkedInput<byte> DashRightInput = new NetworkedInput<byte>(0, null, (byte lastReceivedValue, double lastReceivedTime, byte serverValue) => Time.timeAsDouble - lastReceivedTime > 0.25);

	// Token: 0x04000B17 RID: 2839
	[NonSerialized]
	public NetworkedInput<bool> ExtendLeftInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B18 RID: 2840
	[NonSerialized]
	public NetworkedInput<bool> ExtendRightInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B19 RID: 2841
	[NonSerialized]
	public NetworkedInput<bool> LateralLeftInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B1A RID: 2842
	[NonSerialized]
	public NetworkedInput<bool> LateralRightInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B1B RID: 2843
	[NonSerialized]
	public NetworkedInput<bool> TalkInput = new NetworkedInput<bool>(false, null, null);

	// Token: 0x04000B1C RID: 2844
	[HideInInspector]
	public Player Player;

	// Token: 0x04000B1D RID: 2845
	private float bladeAngleBuffer;

	// Token: 0x04000B1E RID: 2846
	private bool shouldUpdateInputs;

	// Token: 0x04000B1F RID: 2847
	private bool shouldTickInputs;

	// Token: 0x04000B20 RID: 2848
	private float tickAccumulator;

	// Token: 0x04000B21 RID: 2849
	private InputLatencySimulator latencySimulator;
}
