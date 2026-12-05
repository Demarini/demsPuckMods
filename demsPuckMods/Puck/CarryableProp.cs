using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200037F RID: 895
public class CarryableProp : NetworkBehaviour
{
	// Token: 0x14000025 RID: 37
	// (add) Token: 0x06001F50 RID: 8016 RVA: 0x00054F64 File Offset: 0x00053164
	// (remove) Token: 0x06001F51 RID: 8017 RVA: 0x00054F9C File Offset: 0x0005319C
	public event Action PickedUp;

	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x06001F52 RID: 8018 RVA: 0x00054FD1 File Offset: 0x000531D1
	public ToggleInteractable Handle
	{
		get
		{
			return this.handle;
		}
	}

	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x06001F53 RID: 8019 RVA: 0x00054FD9 File Offset: 0x000531D9
	// (set) Token: 0x06001F54 RID: 8020 RVA: 0x00054FE1 File Offset: 0x000531E1
	public Player Carrier { get; private set; }

	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x06001F55 RID: 8021 RVA: 0x00054FEA File Offset: 0x000531EA
	public bool IsCarried
	{
		get
		{
			return this.Carrier;
		}
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x00054FF8 File Offset: 0x000531F8
	private void Awake()
	{
		this.prop = base.GetComponent<Prop>();
		this.body = base.GetComponent<Rigidbody>();
		this.motor = new PropMotor(this.body, this.motorSettings);
		this.heldPoint = base.transform.InverseTransformPoint(this.handle.transform.position);
		NetworkVariable<NetworkObjectReference> networkVariable = this.carrierReference;
		networkVariable.OnValueChanged = (NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<NetworkObjectReference>.OnValueChangedDelegate(this.OnCarrierReferenceValueChanged));
		this.handle.Used += this.OnHandleUsed;
	}

	// Token: 0x06001F57 RID: 8023 RVA: 0x00055094 File Offset: 0x00053294
	public override void OnNetworkSpawn()
	{
		this.eventListener.Subscribe<GameModeClientConfigChanged>(new Action<GameModeClientConfigChanged>(this.OnGameModeClientConfigChanged));
		this.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(this.OnGameStateChanged));
		this.eventListener.Subscribe<PlayerCanSpawnPropsChanged>(new Action<PlayerCanSpawnPropsChanged>(this.OnPlayerCanSpawnPropsChanged));
		base.OnNetworkSpawn();
	}

	// Token: 0x06001F58 RID: 8024 RVA: 0x000550EC File Offset: 0x000532EC
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		this.ApplyCarryingAllowed();
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x00055118 File Offset: 0x00053318
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x00055132 File Offset: 0x00053332
	public override void OnNetworkDespawn()
	{
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x00055148 File Offset: 0x00053348
	private void FixedUpdate()
	{
		if (!base.IsSpawned || !base.IsServer || this.Carrier == null)
		{
			return;
		}
		if (!this.Carrier || !this.Carrier.IsCharacterSpawned)
		{
			this.Server_PutDown();
			return;
		}
		Vector3 vector;
		Quaternion rotation;
		PropUtils.GetPoseInView(this.Carrier, this.distance, this.heldPoint, out vector, out rotation);
		bool isLifted = vector.y > RinkUtils.GetIceHeight(vector);
		this.motor.Server_Step(vector, rotation, isLifted, Time.fixedDeltaTime);
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x000551CC File Offset: 0x000533CC
	public bool IsCarriedBy(Player player)
	{
		return player && this.Carrier == player;
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x000551E4 File Offset: 0x000533E4
	public static CarryableProp GetCarriedBy(Player player)
	{
		IReadOnlyList<Prop> props = PropRegistry.GetProps();
		for (int i = 0; i < props.Count; i++)
		{
			CarryableProp carryable = props[i].Carryable;
			if (carryable && carryable.IsCarriedBy(player))
			{
				return carryable;
			}
		}
		return null;
	}

	// Token: 0x06001F5E RID: 8030 RVA: 0x00055229 File Offset: 0x00053429
	private void Server_PickUp(Player player)
	{
		this.Server_PutDownOthersCarriedBy(player);
		this.motor.Reset();
		this.carrierReference.Value = new NetworkObjectReference(player.NetworkObject);
		Action pickedUp = this.PickedUp;
		if (pickedUp == null)
		{
			return;
		}
		pickedUp();
	}

	// Token: 0x06001F5F RID: 8031 RVA: 0x00055264 File Offset: 0x00053464
	private void Server_PutDown()
	{
		this.carrierReference.Value = default(NetworkObjectReference);
		this.body.linearVelocity = Vector3.zero;
		this.body.angularVelocity = Vector3.zero;
	}

	// Token: 0x06001F60 RID: 8032 RVA: 0x000552A8 File Offset: 0x000534A8
	private void Server_PutDownOthersCarriedBy(Player player)
	{
		CarryableProp carriedBy = CarryableProp.GetCarriedBy(player);
		if (carriedBy && carriedBy != this)
		{
			carriedBy.Server_PutDown();
		}
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x000552D3 File Offset: 0x000534D3
	private void ProcessInitialNetworkVariableValues()
	{
		this.ApplyCarrier();
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x000552DB File Offset: 0x000534DB
	private void ApplyCarrier()
	{
		this.Carrier = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.carrierReference.Value);
		this.handle.SetOn(this.IsCarried);
		this.handle.SetHolder(this.Carrier);
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x00055318 File Offset: 0x00053518
	private void ApplyCarryingAllowed()
	{
		bool flag = PlayerPropUtils.ArePlayerPropsAllowed(this.prop.Spawner);
		this.handle.SetAvailable(flag);
		if (base.IsSpawned && base.IsServer && !flag && this.IsCarried)
		{
			this.Server_PutDown();
		}
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x000552D3 File Offset: 0x000534D3
	private void OnCarrierReferenceValueChanged(NetworkObjectReference oldReference, NetworkObjectReference newReference)
	{
		this.ApplyCarrier();
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x00055363 File Offset: 0x00053563
	private void OnGameModeClientConfigChanged(GameModeClientConfigChanged message)
	{
		this.ApplyCarryingAllowed();
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x0005536B File Offset: 0x0005356B
	private void OnGameStateChanged(GameStateChanged message)
	{
		if (message.OldGameState.Phase != message.NewGameState.Phase)
		{
			this.ApplyCarryingAllowed();
		}
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x0005538D File Offset: 0x0005358D
	private void OnPlayerCanSpawnPropsChanged(PlayerCanSpawnPropsChanged message)
	{
		if (this.prop.IsSpawnedBy(message.Player))
		{
			this.ApplyCarryingAllowed();
		}
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x000553A9 File Offset: 0x000535A9
	private void OnHandleUsed(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsCarried)
		{
			this.Server_PickUp(player);
			return;
		}
		if (this.IsCarriedBy(player))
		{
			this.Server_PutDown();
		}
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x00055424 File Offset: 0x00053624
	protected override void __initializeVariables()
	{
		bool flag = this.carrierReference == null;
		if (flag)
		{
			throw new Exception("CarryableProp.carrierReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.carrierReference.Initialize(this);
		base.__nameNetworkVariable(this.carrierReference, "carrierReference");
		this.NetworkVariableFields.Add(this.carrierReference);
		base.__initializeVariables();
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x00055487 File Offset: 0x00053687
	protected internal override string __getTypeName()
	{
		return "CarryableProp";
	}

	// Token: 0x04000C10 RID: 3088
	private readonly NetworkVariable<NetworkObjectReference> carrierReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000C11 RID: 3089
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000C12 RID: 3090
	[Header("Carry")]
	[SerializeField]
	private float distance = 2.2f;

	// Token: 0x04000C13 RID: 3091
	[SerializeField]
	[FormerlySerializedAs("motor")]
	private PropMotorSettings motorSettings = PropMotorSettings.Default;

	// Token: 0x04000C14 RID: 3092
	[Header("References")]
	[SerializeField]
	private ToggleInteractable handle;

	// Token: 0x04000C15 RID: 3093
	private Prop prop;

	// Token: 0x04000C16 RID: 3094
	private Rigidbody body;

	// Token: 0x04000C17 RID: 3095
	private PropMotor motor;

	// Token: 0x04000C18 RID: 3096
	private Vector3 heldPoint;
}
