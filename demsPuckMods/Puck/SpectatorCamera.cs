using System;
using Unity.Netcode;
using UnityEngine;

public class SpectatorCamera : BaseCamera
{
	[Header("Movement Settings")]
	[SerializeField]
	private float movementSpeed = 5f;

	[SerializeField]
	private float positionSmoothTime = 0.25f;

	[SerializeField]
	private float lookSmoothing = 10f;

	[SerializeField]
	private float pitchMin = -89f;

	[SerializeField]
	private float pitchMax = 89f;

	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>();

	[HideInInspector]
	public Player Player;

	private Vector3 position = Vector3.zero;

	private Vector3 positionVelocity = Vector3.zero;

	private float pitch;

	private float yaw;

	private float targetPitch;

	private float targetYaw;

	public void Server_Initialize(Player player)
	{
		playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	protected override void OnNetworkPostSpawn()
	{
		position = base.transform.position;
		pitch = base.transform.eulerAngles.x;
		yaw = base.transform.eulerAngles.y;
		targetPitch = pitch;
		targetYaw = yaw;
		AttachToPlayer();
		EventManager.Trigger(new SpectatorCameraSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		DetachFromPlayer();
		base.OnNetworkDespawn();
	}

	private void Update()
	{
		if (base.IsOwner)
		{
			float deltaTime = Time.deltaTime;
			float num = (InputManager.TurnRightAction.IsPressed() ? 1 : 0) + (InputManager.TurnLeftAction.IsPressed() ? (-1) : 0);
			float num2 = (InputManager.JumpAction.IsPressed() ? 1 : (InputManager.SlideAction.IsPressed() ? (-1) : 0));
			float num3 = (InputManager.MoveForwardAction.IsPressed() ? 1 : 0) + (InputManager.MoveBackwardAction.IsPressed() ? (-1) : 0);
			bool flag = InputManager.SprintAction.IsPressed();
			Vector2 vector = InputManager.StickAction.ReadValue<Vector2>();
			vector = new Vector2(float.IsNaN(vector.x) ? 0f : (vector.x * SettingsManager.LookSensitivity), float.IsNaN(vector.y) ? 0f : (vector.y * SettingsManager.LookSensitivity));
			if (GlobalStateManager.UIState.IsMouseRequired)
			{
				num = 0f;
				num2 = 0f;
				num3 = 0f;
				flag = false;
				vector = Vector2.zero;
			}
			float num4 = (flag ? (movementSpeed * 2f) : movementSpeed);
			position += base.transform.right * num * num4 * deltaTime;
			position += base.transform.up * num2 * num4 * deltaTime;
			position += base.transform.forward * num3 * num4 * deltaTime;
			base.transform.position = Vector3.SmoothDamp(base.transform.position, position, ref positionVelocity, positionSmoothTime, float.PositiveInfinity, deltaTime);
			targetPitch = Mathf.Clamp(targetPitch - vector.y, pitchMin, pitchMax);
			targetYaw += vector.x;
			pitch = Mathf.Lerp(pitch, targetPitch, lookSmoothing * deltaTime);
			yaw = Mathf.Lerp(yaw, targetYaw, lookSmoothing * deltaTime);
			base.transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
		}
	}

	private void AttachToPlayer()
	{
		Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(playerReference.Value);
		if ((bool)Player)
		{
			Player.SpectatorCamera = this;
		}
	}

	private void DetachFromPlayer()
	{
		if ((bool)Player && Player.SpectatorCamera == this)
		{
			Player.SpectatorCamera = null;
		}
		Player = null;
	}

	protected override void __initializeVariables()
	{
		if (playerReference == null)
		{
			throw new Exception("SpectatorCamera.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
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
		return "SpectatorCamera";
	}
}
