using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020001B9 RID: 441
public class PlayerCamera : BaseCamera
{
	// Token: 0x17000246 RID: 582
	// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0001BAFC File Offset: 0x00019CFC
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

	// Token: 0x06000CE1 RID: 3297 RVA: 0x0001BB19 File Offset: 0x00019D19
	public void Server_Initialize(Player player)
	{
		this.playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x0001BB31 File Offset: 0x00019D31
	protected override void OnNetworkPostSpawn()
	{
		this.AttachToPlayer();
		EventManager.Trigger<PlayerCameraSpawned>(new PlayerCameraSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x0001BB4A File Offset: 0x00019D4A
	public override void OnNetworkDespawn()
	{
		this.DetachFromPlayer();
		base.OnNetworkDespawn();
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0001BB58 File Offset: 0x00019D58
	public override bool Enable()
	{
		bool flag = base.Enable();
		if (flag)
		{
			EventManager.Trigger<PlayerCameraEnabled>(new PlayerCameraEnabled(this));
		}
		return flag;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0001BB6E File Offset: 0x00019D6E
	public override bool Disable()
	{
		bool flag = base.Disable();
		if (flag)
		{
			EventManager.Trigger<PlayerCameraDisabled>(new PlayerCameraDisabled(this));
		}
		return flag;
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x0001BB84 File Offset: 0x00019D84
	private void Update()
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
		playerInput.UpdateLookAngle(Time.deltaTime);
		base.transform.localRotation = Quaternion.Euler(this.Player.IsLocalPlayer ? playerInput.LookAngleInput.ClientValue : playerInput.LookAngleInput.ServerValue);
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0001BBF9 File Offset: 0x00019DF9
	private void AttachToPlayer()
	{
		this.Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.playerReference.Value);
		if (this.Player)
		{
			this.Player.PlayerCamera = this;
		}
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x0001BC2A File Offset: 0x00019E2A
	private void DetachFromPlayer()
	{
		if (this.Player && this.Player.PlayerCamera == this)
		{
			this.Player.PlayerCamera = null;
		}
		this.Player = null;
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0001BC8C File Offset: 0x00019E8C
	protected override void __initializeVariables()
	{
		bool flag = this.playerReference == null;
		if (flag)
		{
			throw new Exception("PlayerCamera.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.playerReference.Initialize(this);
		base.__nameNetworkVariable(this.playerReference, "playerReference");
		this.NetworkVariableFields.Add(this.playerReference);
		base.__initializeVariables();
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x0001BCEF File Offset: 0x00019EEF
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0001BCF9 File Offset: 0x00019EF9
	protected internal override string __getTypeName()
	{
		return "PlayerCamera";
	}

	// Token: 0x04000473 RID: 1139
	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000474 RID: 1140
	[HideInInspector]
	public Player Player;
}
