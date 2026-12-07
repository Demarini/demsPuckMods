using System;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine;

public class Stick : NetworkBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private float bladeAngleStep = 12.5f;

	[Space(20f)]
	[SerializeField]
	private bool transferAngularVelocity = true;

	[SerializeField]
	private float angularVelocityTransferMultiplier = 0.25f;

	[Space(20f)]
	[SerializeField]
	private float shaftHandleProportionalGain = 500f;

	[SerializeField]
	private float shaftHandleIntegralGain;

	[SerializeField]
	private float shaftHandleIntegralSaturation;

	[SerializeField]
	private float shaftHandleDerivativeGain = 20f;

	[SerializeField]
	private float shaftHandleDerivativeSmoothing = 0.1f;

	[SerializeField]
	private float minShaftHandleProportionalGainMultiplier = 0.25f;

	[Space(20f)]
	[SerializeField]
	private float bladeHandleProportionalGain = 500f;

	[SerializeField]
	private float bladeHandleIntegralGain;

	[SerializeField]
	private float bladeHandleIntegralSaturation;

	[SerializeField]
	private float bladeHandleDerivativeGain = 20f;

	[SerializeField]
	private float bladeHandleDerivativeSmoothing = 0.1f;

	[Space(20f)]
	[SerializeField]
	private float linearVelocityTransferMultiplier = 0.25f;

	[Header("References")]
	[SerializeField]
	private GameObject shaftHandle;

	[SerializeField]
	private GameObject bladeHandle;

	[SerializeField]
	private GameObject rotationContainer;

	[SerializeField]
	private StickMesh stickMesh;

	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>();

	private readonly NetworkVariable<NetworkObjectReference> lastTouchedPuckReference = new NetworkVariable<NetworkObjectReference>();

	[HideInInspector]
	public Player Player;

	[HideInInspector]
	public Rigidbody Rigidbody;

	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	[HideInInspector]
	public CollisionReporter CollisionReporter;

	[HideInInspector]
	public float Length;

	private Vector3PIDController shaftHandlePIDController = new Vector3PIDController();

	private Vector3PIDController bladeHandlePIDController = new Vector3PIDController();

	private float shaftHandleProportionalGainMultiplier = 1f;

	private float bladeHandleProportionalGainMultiplier = 1f;

	private Vector3 shaftHandleForce = Vector3.zero;

	private Vector3 bladeHandleForce = Vector3.zero;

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
	public StickPositioner StickPositioner
	{
		get
		{
			if (!(Player == null))
			{
				return Player.StickPositioner;
			}
			return null;
		}
	}

	[HideInInspector]
	public Puck LastTouchedPuck => NetworkUtils.GetComponentFromNetworkObjectReference<Puck>(lastTouchedPuckReference.Value);

	[HideInInspector]
	public StickMesh StickMesh => stickMesh;

	[HideInInspector]
	public Vector3 ShaftHandleLocalPosition => shaftHandle.transform.localPosition;

	[HideInInspector]
	public Vector3 BladeHandleLocalPosition => bladeHandle.transform.localPosition;

	[HideInInspector]
	public Vector3 ShaftHandlePosition => shaftHandle.transform.position;

	[HideInInspector]
	public Vector3 BladeHandlePosition => bladeHandle.transform.position;

	[HideInInspector]
	public Quaternion BladeHandleRotation => bladeHandle.transform.rotation;

	[HideInInspector]
	public float BladeAngle
	{
		get
		{
			if (!(Player == null))
			{
				return (float)Player.PlayerInput.BladeAngleInput.ServerValue * bladeAngleStep;
			}
			return 0f;
		}
	}

	public void Server_Initialize(Player player)
	{
		playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	private void Awake()
	{
		Rigidbody = GetComponent<Rigidbody>();
		SynchronizedObject = GetComponent<SynchronizedObject>();
		CollisionReporter = GetComponent<CollisionReporter>();
		CollisionReporter.ContactStarted += OnContactStarted;
		Length = Vector3.Distance(ShaftHandlePosition, BladeHandlePosition);
	}

	public override void OnNetworkSpawn()
	{
		eventListener.Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		eventListener.Subscribe<PlayerCustomizationStateChanged>(OnPlayerCustomizationStateChanged);
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
		AttachToPlayer();
		PlayerRegistry.AddStick(this);
		EventManager.Trigger(new StickSpawned(this));
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		PlayerRegistry.RemoveStick(this);
		EventManager.Trigger(new StickDespawned(this));
		DetachFromPlayer();
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		CollisionReporter.ContactStarted -= OnContactStarted;
		base.transform.DOKill();
		base.OnDestroy();
	}

	private void OnContactStarted(GameObject other)
	{
		if (NetworkManager.Singleton.IsServer && other.TryGetComponent<Puck>(out var component))
		{
			Server_SetLastTouchedPuck(component);
		}
	}

	private void Server_SetLastTouchedPuck(Puck puck)
	{
		lastTouchedPuckReference.Value = new NetworkObjectReference(puck.NetworkObject);
	}

	private void FixedUpdate()
	{
		Server_FixedUpdate();
		if ((bool)Player)
		{
			float angle = (float)Player.PlayerInput.BladeAngleInput.ServerValue * bladeAngleStep;
			rotationContainer.transform.localRotation = Quaternion.AngleAxis(angle, Vector3.forward);
		}
	}

	public void ApplyCustomizations()
	{
		if (Player.Team != PlayerTeam.None && Player.Role != PlayerRole.None)
		{
			PlayerLoadout loadout = Player.Loadout;
			SetSkinID(loadout.StickSkinID, Player.Team);
			SetShaftTapeID(loadout.StickShaftTapeID);
			SetBladeTapeID(loadout.StickBladeTapeID);
		}
	}

	public void SetSkinID(int skinID, PlayerTeam team)
	{
		stickMesh.SetSkinID(skinID, team);
	}

	public void SetShaftTapeID(int shaftTapeID)
	{
		stickMesh.SetShaftTapeID(shaftTapeID);
	}

	public void SetBladeTapeID(int bladeTapeID)
	{
		stickMesh.SetBladeTapeID(bladeTapeID);
	}

	private void OnCollisionStay(Collision collision)
	{
		Server_OnCollisionStay(collision);
	}

	private void AttachToPlayer()
	{
		Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(playerReference.Value);
		if ((bool)Player)
		{
			Player.Stick = this;
			ApplyCustomizations();
		}
	}

	private void DetachFromPlayer()
	{
		if ((bool)Player && Player.Stick == this)
		{
			Player.Stick = null;
		}
		Player = null;
	}

	private void Server_FixedUpdate()
	{
		if (base.IsServer && (bool)Player && !SynchronizedObject.IsDrivenExternally)
		{
			Server_UpdatePidControllers(Time.fixedDeltaTime);
			Server_ApplyForces();
			Server_ClearRollVelocity();
			Server_ResetRoll();
			Server_ApplyFeedbackForces();
			bladeHandleProportionalGainMultiplier = 1f;
		}
	}

	private void Server_UpdatePidControllers(float deltaTime)
	{
		if (base.IsServer && (bool)StickPositioner)
		{
			shaftHandlePIDController.proportionalGain = shaftHandleProportionalGain * shaftHandleProportionalGainMultiplier;
			shaftHandlePIDController.integralGain = shaftHandleIntegralGain;
			shaftHandlePIDController.integralSaturation = shaftHandleIntegralSaturation;
			shaftHandlePIDController.derivativeGain = shaftHandleDerivativeGain;
			shaftHandlePIDController.derivativeSmoothing = shaftHandleDerivativeSmoothing;
			bladeHandlePIDController.proportionalGain = bladeHandleProportionalGain * bladeHandleProportionalGainMultiplier;
			bladeHandlePIDController.integralGain = bladeHandleIntegralGain;
			bladeHandlePIDController.integralSaturation = bladeHandleIntegralSaturation;
			bladeHandlePIDController.derivativeGain = bladeHandleDerivativeGain;
			bladeHandlePIDController.derivativeSmoothing = bladeHandleDerivativeSmoothing;
			shaftHandleForce = shaftHandlePIDController.Update(deltaTime, ShaftHandlePosition, StickPositioner.ShaftTargetPosition);
			bladeHandleForce = bladeHandlePIDController.Update(deltaTime, BladeHandlePosition, StickPositioner.BladeTargetPosition);
		}
	}

	private void Server_ApplyForces()
	{
		if (base.IsServer && (bool)PlayerBody)
		{
			Rigidbody.AddForceAtPosition(PlayerBody.Rigidbody.GetPointVelocity(shaftHandle.transform.position) * linearVelocityTransferMultiplier * Time.fixedDeltaTime, shaftHandle.transform.position, ForceMode.VelocityChange);
			Rigidbody.AddForceAtPosition(PlayerBody.Rigidbody.GetPointVelocity(bladeHandle.transform.position) * linearVelocityTransferMultiplier * Time.fixedDeltaTime, bladeHandle.transform.position, ForceMode.VelocityChange);
			Rigidbody.AddForceAtPosition(shaftHandleForce * Time.fixedDeltaTime, ShaftHandlePosition, ForceMode.VelocityChange);
			Rigidbody.AddForceAtPosition(bladeHandleForce * Time.fixedDeltaTime, BladeHandlePosition, ForceMode.VelocityChange);
		}
	}

	private void Server_ClearRollVelocity()
	{
		if (base.IsServer)
		{
			Vector3 direction = base.transform.InverseTransformVector(Rigidbody.angularVelocity);
			direction.z = 0f;
			Rigidbody.angularVelocity = base.transform.TransformDirection(direction);
		}
	}

	private void Server_ResetRoll()
	{
		if (base.IsServer)
		{
			Vector3 vector = VectorMath.WrapEulerAngles(base.transform.eulerAngles);
			Quaternion rotation = Quaternion.Euler(new Vector3(vector.x, vector.y, 0f));
			Rigidbody.MoveRotation(rotation);
		}
	}

	private void Server_ApplyFeedbackForces()
	{
		if (base.IsServer && (bool)PlayerBody)
		{
			Vector3 vector = Vector3.Scale(Rigidbody.angularVelocity, new Vector3(0.5f, 1f, 0f)) * angularVelocityTransferMultiplier;
			if (transferAngularVelocity)
			{
				PlayerBody.Rigidbody.AddTorque(-vector, ForceMode.Acceleration);
			}
		}
	}

	private void Server_OnCollisionStay(Collision collision)
	{
		if (base.IsServer && collision.gameObject.TryGetComponent<Stick>(out var component) && collision.contactCount != 0)
		{
			ContactPoint contact = collision.GetContact(0);
			Collider thisCollider = contact.thisCollider;
			Collider otherCollider = contact.otherCollider;
			if (thisCollider.CompareTag("Stick Blade") && otherCollider.CompareTag("Stick Shaft"))
			{
				Vector3 point = contact.point;
				float num = Mathf.Clamp(Vector3.Distance(component.ShaftHandlePosition, point) / Length, minShaftHandleProportionalGainMultiplier, 1f);
				bladeHandleProportionalGainMultiplier = num;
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

	private void OnPlayerCustomizationStateChanged(PlayerCustomizationStateChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			ApplyCustomizations();
		}
	}

	protected override void __initializeVariables()
	{
		if (playerReference == null)
		{
			throw new Exception("Stick.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		playerReference.Initialize(this);
		__nameNetworkVariable(playerReference, "playerReference");
		NetworkVariableFields.Add(playerReference);
		if (lastTouchedPuckReference == null)
		{
			throw new Exception("Stick.lastTouchedPuckReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		lastTouchedPuckReference.Initialize(this);
		__nameNetworkVariable(lastTouchedPuckReference, "lastTouchedPuckReference");
		NetworkVariableFields.Add(lastTouchedPuckReference);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "Stick";
	}
}
