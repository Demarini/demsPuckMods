using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;

public class CarryableProp : NetworkBehaviour
{
	private readonly NetworkVariable<NetworkObjectReference> carrierReference = new NetworkVariable<NetworkObjectReference>();

	private readonly EventListener eventListener = new EventListener();

	[Header("Carry")]
	[SerializeField]
	private float distance = 2.2f;

	[SerializeField]
	[FormerlySerializedAs("motor")]
	private PropMotorSettings motorSettings = PropMotorSettings.Default;

	[Header("References")]
	[SerializeField]
	private ToggleInteractable handle;

	private Prop prop;

	private Rigidbody body;

	private PropMotor motor;

	private Vector3 heldPoint;

	public ToggleInteractable Handle => handle;

	public Player Carrier { get; private set; }

	public bool IsCarried => Carrier;

	public event Action PickedUp;

	private void Awake()
	{
		prop = GetComponent<Prop>();
		body = GetComponent<Rigidbody>();
		motor = new PropMotor(body, motorSettings);
		heldPoint = base.transform.InverseTransformPoint(handle.transform.position);
		NetworkVariable<NetworkObjectReference> networkVariable = carrierReference;
		networkVariable.OnValueChanged = (NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate(OnCarrierReferenceValueChanged));
		handle.Used += OnHandleUsed;
	}

	public override void OnNetworkSpawn()
	{
		eventListener.Subscribe<GameModeClientConfigChanged>(OnGameModeClientConfigChanged);
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
		eventListener.Subscribe<PlayerCanSpawnPropsChanged>(OnPlayerCanSpawnPropsChanged);
		base.OnNetworkSpawn();
	}

	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			ProcessInitialNetworkVariableValues();
		}
		ApplyCarryingAllowed();
		base.OnNetworkPostSpawn();
	}

	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	public override void OnNetworkDespawn()
	{
		eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	private void FixedUpdate()
	{
		if (base.IsSpawned && base.IsServer && (object)Carrier != null)
		{
			if (!Carrier || !Carrier.IsCharacterSpawned)
			{
				Server_PutDown();
				return;
			}
			PropUtils.GetPoseInView(Carrier, distance, heldPoint, out var position, out var rotation);
			bool isLifted = position.y > RinkUtils.GetIceHeight(position);
			motor.Server_Step(position, rotation, isLifted, Time.fixedDeltaTime);
		}
	}

	public bool IsCarriedBy(Player player)
	{
		if ((bool)player)
		{
			return Carrier == player;
		}
		return false;
	}

	public static CarryableProp GetCarriedBy(Player player)
	{
		IReadOnlyList<Prop> props = PropRegistry.GetProps();
		for (int i = 0; i < props.Count; i++)
		{
			CarryableProp carryable = props[i].Carryable;
			if ((bool)carryable && carryable.IsCarriedBy(player))
			{
				return carryable;
			}
		}
		return null;
	}

	private void Server_PickUp(Player player)
	{
		Server_PutDownOthersCarriedBy(player);
		motor.Reset();
		carrierReference.Value = new NetworkObjectReference(player.NetworkObject);
		this.PickedUp?.Invoke();
	}

	private void Server_PutDown()
	{
		carrierReference.Value = default(NetworkObjectReference);
		body.linearVelocity = Vector3.zero;
		body.angularVelocity = Vector3.zero;
	}

	private void Server_PutDownOthersCarriedBy(Player player)
	{
		CarryableProp carriedBy = GetCarriedBy(player);
		if ((bool)carriedBy && carriedBy != this)
		{
			carriedBy.Server_PutDown();
		}
	}

	private void ProcessInitialNetworkVariableValues()
	{
		ApplyCarrier();
	}

	private void ApplyCarrier()
	{
		Carrier = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(carrierReference.Value);
		handle.SetOn(IsCarried);
		handle.SetHolder(Carrier);
	}

	private void ApplyCarryingAllowed()
	{
		bool flag = PlayerPropUtils.ArePlayerPropsAllowed(prop.Spawner);
		handle.SetAvailable(flag);
		if (base.IsSpawned && base.IsServer && !flag && IsCarried)
		{
			Server_PutDown();
		}
	}

	private void OnCarrierReferenceValueChanged(NetworkObjectReference oldReference, NetworkObjectReference newReference)
	{
		ApplyCarrier();
	}

	private void OnGameModeClientConfigChanged(GameModeClientConfigChanged message)
	{
		ApplyCarryingAllowed();
	}

	private void OnGameStateChanged(GameStateChanged message)
	{
		if (message.OldGameState.Phase != message.NewGameState.Phase)
		{
			ApplyCarryingAllowed();
		}
	}

	private void OnPlayerCanSpawnPropsChanged(PlayerCanSpawnPropsChanged message)
	{
		if (prop.IsSpawnedBy(message.Player))
		{
			ApplyCarryingAllowed();
		}
	}

	private void OnHandleUsed(Player player)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			if (!IsCarried)
			{
				Server_PickUp(player);
			}
			else if (IsCarriedBy(player))
			{
				Server_PutDown();
			}
		}
	}

	protected override void __initializeVariables()
	{
		if (carrierReference == null)
		{
			throw new Exception("CarryableProp.carrierReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		carrierReference.Initialize(this);
		__nameNetworkVariable(carrierReference, "carrierReference");
		NetworkVariableFields.Add(carrierReference);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "CarryableProp";
	}
}
