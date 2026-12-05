using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020001BC RID: 444
public class SpectatorCamera : BaseCamera
{
	// Token: 0x06000CFC RID: 3324 RVA: 0x0001BEE4 File Offset: 0x0001A0E4
	public void Server_Initialize(Player player)
	{
		this.playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x0001BEFC File Offset: 0x0001A0FC
	protected override void OnNetworkPostSpawn()
	{
		this.position = base.transform.position;
		this.pitch = base.transform.eulerAngles.x;
		this.yaw = base.transform.eulerAngles.y;
		this.targetPitch = this.pitch;
		this.targetYaw = this.yaw;
		this.AttachToPlayer();
		EventManager.Trigger<SpectatorCameraSpawned>(new SpectatorCameraSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x0001BF75 File Offset: 0x0001A175
	public override void OnNetworkDespawn()
	{
		this.DetachFromPlayer();
		base.OnNetworkDespawn();
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x0001BF84 File Offset: 0x0001A184
	private void Update()
	{
		if (!base.IsOwner)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		float d = (float)(((InputManager.TurnRightAction.IsPressed() > false) ? 1 : 0) + (InputManager.TurnLeftAction.IsPressed() ? -1 : 0));
		float d2 = (float)(InputManager.JumpAction.IsPressed() ? 1 : (InputManager.SlideAction.IsPressed() ? -1 : 0));
		float d3 = (float)(((InputManager.MoveForwardAction.IsPressed() > false) ? 1 : 0) + (InputManager.MoveBackwardAction.IsPressed() ? -1 : 0));
		bool flag = InputManager.SprintAction.IsPressed();
		Vector2 vector = InputManager.StickAction.ReadValue<Vector2>();
		vector = new Vector2(float.IsNaN(vector.x) ? 0f : (vector.x * SettingsManager.LookSensitivity), float.IsNaN(vector.y) ? 0f : (vector.y * SettingsManager.LookSensitivity));
		if (GlobalStateManager.UIState.IsMouseRequired)
		{
			d = 0f;
			d2 = 0f;
			d3 = 0f;
			flag = false;
			vector = Vector2.zero;
		}
		float d4 = flag ? (this.movementSpeed * 2f) : this.movementSpeed;
		this.position += base.transform.right * d * d4 * deltaTime;
		this.position += base.transform.up * d2 * d4 * deltaTime;
		this.position += base.transform.forward * d3 * d4 * deltaTime;
		base.transform.position = Vector3.SmoothDamp(base.transform.position, this.position, ref this.positionVelocity, this.positionSmoothTime, float.PositiveInfinity, deltaTime);
		this.targetPitch = Mathf.Clamp(this.targetPitch - vector.y, this.pitchMin, this.pitchMax);
		this.targetYaw += vector.x;
		this.pitch = Mathf.Lerp(this.pitch, this.targetPitch, this.lookSmoothing * deltaTime);
		this.yaw = Mathf.Lerp(this.yaw, this.targetYaw, this.lookSmoothing * deltaTime);
		base.transform.rotation = Quaternion.Euler(this.pitch, this.yaw, 0f);
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x0001C202 File Offset: 0x0001A402
	private void AttachToPlayer()
	{
		this.Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.playerReference.Value);
		if (this.Player)
		{
			this.Player.SpectatorCamera = this;
		}
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x0001C233 File Offset: 0x0001A433
	private void DetachFromPlayer()
	{
		if (this.Player && this.Player.SpectatorCamera == this)
		{
			this.Player.SpectatorCamera = null;
		}
		this.Player = null;
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x0001C2E0 File Offset: 0x0001A4E0
	protected override void __initializeVariables()
	{
		bool flag = this.playerReference == null;
		if (flag)
		{
			throw new Exception("SpectatorCamera.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.playerReference.Initialize(this);
		base.__nameNetworkVariable(this.playerReference, "playerReference");
		this.NetworkVariableFields.Add(this.playerReference);
		base.__initializeVariables();
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x0001BCEF File Offset: 0x00019EEF
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x0001C343 File Offset: 0x0001A543
	protected internal override string __getTypeName()
	{
		return "SpectatorCamera";
	}

	// Token: 0x0400047C RID: 1148
	[Header("Movement Settings")]
	[SerializeField]
	private float movementSpeed = 5f;

	// Token: 0x0400047D RID: 1149
	[SerializeField]
	private float positionSmoothTime = 0.25f;

	// Token: 0x0400047E RID: 1150
	[SerializeField]
	private float lookSmoothing = 10f;

	// Token: 0x0400047F RID: 1151
	[SerializeField]
	private float pitchMin = -89f;

	// Token: 0x04000480 RID: 1152
	[SerializeField]
	private float pitchMax = 89f;

	// Token: 0x04000481 RID: 1153
	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000482 RID: 1154
	[HideInInspector]
	public Player Player;

	// Token: 0x04000483 RID: 1155
	private Vector3 position = Vector3.zero;

	// Token: 0x04000484 RID: 1156
	private Vector3 positionVelocity = Vector3.zero;

	// Token: 0x04000485 RID: 1157
	private float pitch;

	// Token: 0x04000486 RID: 1158
	private float yaw;

	// Token: 0x04000487 RID: 1159
	private float targetPitch;

	// Token: 0x04000488 RID: 1160
	private float targetYaw;
}
