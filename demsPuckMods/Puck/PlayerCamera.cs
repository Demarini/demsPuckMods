using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamera : BaseCamera
{
	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>();

	[HideInInspector]
	public Player Player;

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

	public void Server_Initialize(Player player)
	{
		playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	protected override void OnNetworkPostSpawn()
	{
		AttachToPlayer();
		EventManager.Trigger(new PlayerCameraSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		DetachFromPlayer();
		base.OnNetworkDespawn();
	}

	public override bool Enable()
	{
		bool num = base.Enable();
		if (num)
		{
			EventManager.Trigger(new PlayerCameraEnabled(this));
		}
		return num;
	}

	public override bool Disable()
	{
		bool num = base.Disable();
		if (num)
		{
			EventManager.Trigger(new PlayerCameraDisabled(this));
		}
		return num;
	}

	private void Update()
	{
		if ((bool)Player)
		{
			PlayerInput playerInput = Player.PlayerInput;
			if ((bool)playerInput)
			{
				playerInput.UpdateLookAngle(Time.deltaTime);
				base.transform.localRotation = Quaternion.Euler(Player.IsLocalPlayer ? playerInput.LookAngleInput.ClientValue : playerInput.LookAngleInput.ServerValue);
			}
		}
	}

	private void AttachToPlayer()
	{
		Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(playerReference.Value);
		if ((bool)Player)
		{
			Player.PlayerCamera = this;
		}
	}

	private void DetachFromPlayer()
	{
		if ((bool)Player && Player.PlayerCamera == this)
		{
			Player.PlayerCamera = null;
		}
		Player = null;
	}

	protected override void __initializeVariables()
	{
		if (playerReference == null)
		{
			throw new Exception("PlayerCamera.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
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
		return "PlayerCamera";
	}
}
