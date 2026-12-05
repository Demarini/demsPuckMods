using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000400 RID: 1024
public class SynchronizedObjectManager : NetworkBehaviourSingleton<SynchronizedObjectManager>
{
	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x06002365 RID: 9061 RVA: 0x0006186D File Offset: 0x0005FA6D
	// (set) Token: 0x06002366 RID: 9062 RVA: 0x00061875 File Offset: 0x0005FA75
	[HideInInspector]
	public int TickRate
	{
		get
		{
			return this.tickRate;
		}
		set
		{
			if (this.tickRate == value)
			{
				return;
			}
			this.tickRate = value;
			this.clientReceiver.SetTickInterval(this.TickInterval);
		}
	}

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x06002367 RID: 9063 RVA: 0x00061899 File Offset: 0x0005FA99
	[HideInInspector]
	public float TickInterval
	{
		get
		{
			return 1f / (float)this.TickRate;
		}
	}

	// Token: 0x06002368 RID: 9064 RVA: 0x000618A8 File Offset: 0x0005FAA8
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<SynchronizedObjectSpawned>(new Action<SynchronizedObjectSpawned>(this.OnSynchronizedObjectSpawned));
		this.eventListener.Subscribe<SynchronizedObjectDespawned>(new Action<SynchronizedObjectDespawned>(this.OnSynchronizedObjectDespawned));
		this.eventListener.Subscribe<PlayerSpawned>(new Action<PlayerSpawned>(this.OnPlayerSpawned));
		this.eventListener.Subscribe<PlayerDespawned>(new Action<PlayerDespawned>(this.OnPlayerDespawned));
		this.eventListener.Subscribe<PhysicsManagerInitialized>(new Action<PhysicsManagerInitialized>(this.OnPhysicsManagerInitialized));
		this.eventListener.Subscribe<PhysicsManagerTickRateChanged>(new Action<PhysicsManagerTickRateChanged>(this.OnPhysicsManagerTickRateChanged));
		this.eventListener.Subscribe<NetworkBufferingChanged>(new Action<NetworkBufferingChanged>(this.OnNetworkBufferingChanged));
		this.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(this.OnClientStopped));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.eventListener.Subscribe<ClientSceneSynchronizeComplete>(new Action<ClientSceneSynchronizeComplete>(this.OnClientSceneSynchronizeComplete));
		this.clientReceiver = new SynchronizedObjectClientReceiver(this.synchronizedObjectRegistry);
		this.clientReceiver.Configure(this.clientNetworkSmoothingSettings, this.clientDiagnosticsInterval);
		this.clientReceiver.SetTickInterval(this.TickInterval);
		PhysicsManager.OnAfterSimulate += this.OnAfterSimulate;
	}

	// Token: 0x06002369 RID: 9065 RVA: 0x000619EB File Offset: 0x0005FBEB
	public override void OnDestroy()
	{
		PhysicsManager.OnAfterSimulate -= this.OnAfterSimulate;
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x0600236A RID: 9066 RVA: 0x00061A0F File Offset: 0x0005FC0F
	private void Update()
	{
		if (!base.IsSpawned || NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.clientReceiver.Update(Time.unscaledDeltaTime);
	}

	// Token: 0x0600236B RID: 9067 RVA: 0x00061A38 File Offset: 0x0005FC38
	private void OnAfterSimulate(float deltaTime)
	{
		if (!base.IsSpawned || !NetworkManager.Singleton.IsServer)
		{
			return;
		}
		try
		{
			this.Server_Tick(deltaTime);
		}
		catch (Exception exception)
		{
			SynchronizedObjectManager.Logger.Exception("Synchronization tick failed and was skipped", exception);
		}
	}

	// Token: 0x0600236C RID: 9068 RVA: 0x00061A88 File Offset: 0x0005FC88
	private void AddSynchronizedObject(SynchronizedObject synchronizedObject)
	{
		this.synchronizedObjectRegistry.Add(synchronizedObject);
	}

	// Token: 0x0600236D RID: 9069 RVA: 0x00061A98 File Offset: 0x0005FC98
	private void RemoveSynchronizedObject(SynchronizedObject synchronizedObject)
	{
		this.synchronizedObjectRegistry.Remove(synchronizedObject);
		this.clientReceiver.Forget(synchronizedObject.NetworkObjectId);
		foreach (SynchronizedPlayerState synchronizedPlayerState in this.serverSynchronizedPlayerStates)
		{
			synchronizedPlayerState.Forget(synchronizedObject.NetworkObjectId);
		}
	}

	// Token: 0x0600236E RID: 9070 RVA: 0x00061B0C File Offset: 0x0005FD0C
	private void Client_SetTargetTimelinePosition(float value)
	{
		this.clientNetworkSmoothingSettings.TargetTimelinePosition = value;
		this.clientReceiver.Configure(this.clientNetworkSmoothingSettings, this.clientDiagnosticsInterval);
	}

	// Token: 0x0600236F RID: 9071 RVA: 0x00061B31 File Offset: 0x0005FD31
	private void Client_Dispose()
	{
		this.clientReceiver.Dispose();
		this.synchronizedObjectRegistry.Clear();
	}

	// Token: 0x06002370 RID: 9072 RVA: 0x00061B4C File Offset: 0x0005FD4C
	public void Server_Dispose()
	{
		this.serverTickCount = 0U;
		this.serverTickTime = 0.0;
		this.serverTickTimeScale = 1f;
		this.serverSnapshot.Clear();
		this.serverSendBuffers.Reset();
		this.serverForceSnapshot.Clear();
		this.serverForceSendBuffers.Reset();
		this.serverDiagnostics.Reset();
		this.synchronizedObjectRegistry.Clear();
		this.Server_ClearSynchronizedPlayerStates();
	}

	// Token: 0x06002371 RID: 9073 RVA: 0x00061BC4 File Offset: 0x0005FDC4
	private void Server_AddSynchronizedPlayer(Player player)
	{
		SynchronizedPlayerState synchronizedPlayerState;
		if (this.Server_TryGetSynchronizedPlayerState(player.OwnerClientId, out synchronizedPlayerState))
		{
			synchronizedPlayerState.Player = player;
			return;
		}
		this.serverSynchronizedPlayerStates.Add(new SynchronizedPlayerState
		{
			Player = player,
			RpcTarget = base.RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Persistent)
		});
	}

	// Token: 0x06002372 RID: 9074 RVA: 0x00061C18 File Offset: 0x0005FE18
	private void Server_RemoveSynchronizedPlayer(Player player)
	{
		SynchronizedPlayerState synchronizedPlayerState;
		if (!this.Server_TryGetSynchronizedPlayerState(player.OwnerClientId, out synchronizedPlayerState))
		{
			return;
		}
		synchronizedPlayerState.Dispose();
		this.serverSynchronizedPlayerStates.Remove(synchronizedPlayerState);
	}

	// Token: 0x06002373 RID: 9075 RVA: 0x00061C4C File Offset: 0x0005FE4C
	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.serverForceSnapshot.Capture(this.synchronizedObjectRegistry);
		this.serverForceSendBuffers.Clear();
		for (int i = 0; i < this.serverForceSnapshot.Count; i++)
		{
			this.serverForceSendBuffers.AddReliable(this.serverForceSnapshot.GetData(i).WithAsleep());
		}
		SynchronizedObjectData[] array = this.serverForceSendBuffers.TakeReliables();
		if (array.Length == 0)
		{
			return;
		}
		this.Server_ReliableSynchronizeObjectsRpc(this.Server_GetTickHeader(0), array, base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
	}

	// Token: 0x06002374 RID: 9076 RVA: 0x00061CE8 File Offset: 0x0005FEE8
	private bool Server_TryGetSynchronizedPlayerState(ulong clientId, out SynchronizedPlayerState synchronizedPlayerState)
	{
		foreach (SynchronizedPlayerState synchronizedPlayerState2 in this.serverSynchronizedPlayerStates)
		{
			if (!(synchronizedPlayerState2.Player == null) && synchronizedPlayerState2.Player.OwnerClientId == clientId)
			{
				synchronizedPlayerState = synchronizedPlayerState2;
				return true;
			}
		}
		synchronizedPlayerState = null;
		return false;
	}

	// Token: 0x06002375 RID: 9077 RVA: 0x00061D60 File Offset: 0x0005FF60
	private void Server_ClearSynchronizedPlayerStates()
	{
		foreach (SynchronizedPlayerState synchronizedPlayerState in this.serverSynchronizedPlayerStates)
		{
			synchronizedPlayerState.Dispose();
		}
		this.serverSynchronizedPlayerStates.Clear();
	}

	// Token: 0x06002376 RID: 9078 RVA: 0x00061DBC File Offset: 0x0005FFBC
	private void Server_Tick(float deltaTime)
	{
		this.serverTickCount += 1U;
		this.serverTickTime += (double)deltaTime;
		this.serverTickTimeScale = Time.timeScale;
		this.serverDiagnostics.Configure(this.serverDiagnosticsInterval, this.serverLodBands);
		this.serverDiagnostics.Step(deltaTime);
		if (this.serverSynchronizedPlayerStates.Count == 0)
		{
			return;
		}
		this.serverSendPlanner.Configure(this.serverLodBands, this.serverCulling, this.serverNoOriginTickRateDivisor, this.serverLodHysteresis, this.serverUseHighPrecisionRotation);
		this.serverSnapshot.Capture(this.synchronizedObjectRegistry);
		foreach (SynchronizedPlayerState synchronizedPlayerState in this.serverSynchronizedPlayerStates)
		{
			this.Server_SynchronizePlayer(synchronizedPlayerState);
		}
		SynchronizedObjectServerDiagnosticsData synchronizedObjectServerDiagnosticsData;
		if (this.serverDiagnostics.TryGetData(out synchronizedObjectServerDiagnosticsData))
		{
			this.Server_ReportDiagnostics(synchronizedObjectServerDiagnosticsData);
		}
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x00061EBC File Offset: 0x000600BC
	private void Server_SynchronizePlayer(SynchronizedPlayerState synchronizedPlayerState)
	{
		if (synchronizedPlayerState.RpcTarget == null)
		{
			return;
		}
		this.serverSendPlanner.Plan(this.serverSnapshot, synchronizedPlayerState, this.serverTickCount, this.TickRate, this.serverSendBuffers, this.serverDiagnostics.BeginPlayer());
		synchronizedPlayerState.SendSequenceNumber += 1;
		SynchronizedObjectTickHeader synchronizedObjectTickHeader = this.Server_TakeTickHeader(synchronizedPlayerState);
		this.Server_SynchronizeObjectsRpc(synchronizedObjectTickHeader, this.serverSendBuffers.TakeDeltas(), synchronizedPlayerState.RpcTarget);
		SynchronizedObjectData[] array = this.serverSendBuffers.TakeReliables();
		if (array.Length != 0 || synchronizedObjectTickHeader.ChangeMask != 0)
		{
			this.Server_ReliableSynchronizeObjectsRpc(synchronizedObjectTickHeader, array, synchronizedPlayerState.RpcTarget);
		}
		this.serverDiagnostics.EndPlayer(synchronizedPlayerState);
	}

	// Token: 0x06002378 RID: 9080 RVA: 0x00061F6C File Offset: 0x0006016C
	private void Server_ReportDiagnostics(in SynchronizedObjectServerDiagnosticsData diagnosticsData)
	{
		if (!EventManager.HasListeners<ServerObjectSynchronizationDiagnostics>())
		{
			return;
		}
		EventManager.Trigger<ServerObjectSynchronizationDiagnostics>(new ServerObjectSynchronizationDiagnostics(diagnosticsData));
	}

	// Token: 0x06002379 RID: 9081 RVA: 0x00061F86 File Offset: 0x00060186
	private SynchronizedObjectTickHeader Server_GetTickHeader(ushort sequenceNumber)
	{
		return new SynchronizedObjectTickHeader(sequenceNumber, this.serverTickTime, this.serverTickTimeScale, this.TickInterval);
	}

	// Token: 0x0600237A RID: 9082 RVA: 0x00061FA0 File Offset: 0x000601A0
	private SynchronizedObjectTickHeader Server_TakeTickHeader(SynchronizedPlayerState synchronizedPlayerState)
	{
		SynchronizedObjectTickHeader lastSentTickHeader = this.Server_GetTickHeader(synchronizedPlayerState.SendSequenceNumber);
		byte componentMask = this.Server_IsTickHeaderFullSendDue(synchronizedPlayerState) ? 3 : lastSentTickHeader.GetChangeMask(synchronizedPlayerState.LastSentTickHeader);
		synchronizedPlayerState.LastSentTickHeader = lastSentTickHeader;
		synchronizedPlayerState.HasSentTickHeader = true;
		return lastSentTickHeader.WithComponentMask(componentMask);
	}

	// Token: 0x0600237B RID: 9083 RVA: 0x00061FEA File Offset: 0x000601EA
	private bool Server_IsTickHeaderFullSendDue(SynchronizedPlayerState synchronizedPlayerState)
	{
		return !synchronizedPlayerState.HasSentTickHeader || this.serverTickCount % (uint)this.TickRate == 0U;
	}

	// Token: 0x0600237C RID: 9084 RVA: 0x00062008 File Offset: 0x00060208
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
	private void Server_SynchronizeObjectsRpc(SynchronizedObjectTickHeader tickHeader, SynchronizedObjectData[] synchronizedObjectsData, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2889824980U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
			fastBufferWriter.WriteValueSafe<SynchronizedObjectTickHeader>(tickHeader, default(FastBufferWriter.ForNetworkSerializable));
			bool flag = synchronizedObjectsData != null;
			fastBufferWriter.WriteValueSafe<bool>(flag, default(FastBufferWriter.ForPrimitives));
			if (flag)
			{
				fastBufferWriter.WriteValueSafe<SynchronizedObjectData>(synchronizedObjectsData, default(FastBufferWriter.ForNetworkSerializable));
			}
			base.__endSendRpc(ref fastBufferWriter, 2889824980U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.clientReceiver.ReceiveTick(tickHeader, synchronizedObjectsData);
	}

	// Token: 0x0600237D RID: 9085 RVA: 0x00062154 File Offset: 0x00060354
	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Reliable)]
	private void Server_ReliableSynchronizeObjectsRpc(SynchronizedObjectTickHeader tickHeader, SynchronizedObjectData[] synchronizedObjectsData, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3545231968U;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				Delivery = RpcDelivery.Reliable
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<SynchronizedObjectTickHeader>(tickHeader, default(FastBufferWriter.ForNetworkSerializable));
			bool flag = synchronizedObjectsData != null;
			fastBufferWriter.WriteValueSafe<bool>(flag, default(FastBufferWriter.ForPrimitives));
			if (flag)
			{
				fastBufferWriter.WriteValueSafe<SynchronizedObjectData>(synchronizedObjectsData, default(FastBufferWriter.ForNetworkSerializable));
			}
			base.__endSendRpc(ref fastBufferWriter, 3545231968U, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.clientReceiver.ReceiveReliable(tickHeader, synchronizedObjectsData);
	}

	// Token: 0x0600237E RID: 9086 RVA: 0x0006229F File Offset: 0x0006049F
	private void Start()
	{
		this.Client_SetTargetTimelinePosition(SynchronizedObjectManager.GetTargetTimelinePositionFromNetworkBuffering(SettingsManager.NetworkBuffering));
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x000622B1 File Offset: 0x000604B1
	private void OnSynchronizedObjectSpawned(SynchronizedObjectSpawned message)
	{
		this.AddSynchronizedObject(message.SynchronizedObject);
	}

	// Token: 0x06002380 RID: 9088 RVA: 0x000622C0 File Offset: 0x000604C0
	private void OnSynchronizedObjectDespawned(SynchronizedObjectDespawned message)
	{
		this.RemoveSynchronizedObject(message.SynchronizedObject);
	}

	// Token: 0x06002381 RID: 9089 RVA: 0x000622D0 File Offset: 0x000604D0
	private void OnPlayerSpawned(PlayerSpawned message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		if (player.OwnerClientId == 0UL)
		{
			return;
		}
		this.Server_AddSynchronizedPlayer(player);
	}

	// Token: 0x06002382 RID: 9090 RVA: 0x0006230C File Offset: 0x0006050C
	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		if (player.OwnerClientId == 0UL)
		{
			return;
		}
		this.Server_RemoveSynchronizedPlayer(player);
	}

	// Token: 0x06002383 RID: 9091 RVA: 0x00062347 File Offset: 0x00060547
	private void OnPhysicsManagerInitialized(PhysicsManagerInitialized message)
	{
		this.TickRate = message.TickRate;
	}

	// Token: 0x06002384 RID: 9092 RVA: 0x00062356 File Offset: 0x00060556
	private void OnPhysicsManagerTickRateChanged(PhysicsManagerTickRateChanged message)
	{
		this.TickRate = message.NewTickRate;
	}

	// Token: 0x06002385 RID: 9093 RVA: 0x00062365 File Offset: 0x00060565
	private void OnNetworkBufferingChanged(NetworkBufferingChanged message)
	{
		this.Client_SetTargetTimelinePosition(SynchronizedObjectManager.GetTargetTimelinePositionFromNetworkBuffering(message.NewValue));
	}

	// Token: 0x06002386 RID: 9094 RVA: 0x0006237C File Offset: 0x0006057C
	private static float GetTargetTimelinePositionFromNetworkBuffering(NetworkBuffering networkBuffering)
	{
		float result;
		switch (networkBuffering)
		{
		case NetworkBuffering.Predictive:
			result = 0.5f;
			break;
		case NetworkBuffering.Responsive:
			result = 0f;
			break;
		case NetworkBuffering.Balanced:
			result = -0.5f;
			break;
		case NetworkBuffering.Smooth:
			result = -1f;
			break;
		default:
			result = 0f;
			break;
		}
		return result;
	}

	// Token: 0x06002387 RID: 9095 RVA: 0x000623C8 File Offset: 0x000605C8
	private void OnClientStopped(ClientStopped message)
	{
		this.Client_Dispose();
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x000623D0 File Offset: 0x000605D0
	private void OnServerStopped(ServerStopped message)
	{
		this.Server_Dispose();
	}

	// Token: 0x06002389 RID: 9097 RVA: 0x000623D8 File Offset: 0x000605D8
	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId == 0UL)
		{
			return;
		}
		this.Server_ForceSynchronizeClientId(clientId);
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x000624C4 File Offset: 0x000606C4
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x000624DC File Offset: 0x000606DC
	protected override void __initializeRpcs()
	{
		base.__registerRpc(2889824980U, new NetworkBehaviour.RpcReceiveHandler(SynchronizedObjectManager.__rpc_handler_2889824980), "Server_SynchronizeObjectsRpc", RpcInvokePermission.Server);
		base.__registerRpc(3545231968U, new NetworkBehaviour.RpcReceiveHandler(SynchronizedObjectManager.__rpc_handler_3545231968), "Server_ReliableSynchronizeObjectsRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x00062534 File Offset: 0x00060734
	private static void __rpc_handler_2889824980(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		SynchronizedObjectTickHeader tickHeader;
		reader.ReadValueSafe<SynchronizedObjectTickHeader>(out tickHeader, default(FastBufferWriter.ForNetworkSerializable));
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		SynchronizedObjectData[] synchronizedObjectsData = null;
		if (flag)
		{
			reader.ReadValueSafe<SynchronizedObjectData>(out synchronizedObjectsData, default(FastBufferWriter.ForNetworkSerializable));
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((SynchronizedObjectManager)target).Server_SynchronizeObjectsRpc(tickHeader, synchronizedObjectsData, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x000625FC File Offset: 0x000607FC
	private static void __rpc_handler_3545231968(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		SynchronizedObjectTickHeader tickHeader;
		reader.ReadValueSafe<SynchronizedObjectTickHeader>(out tickHeader, default(FastBufferWriter.ForNetworkSerializable));
		bool flag;
		reader.ReadValueSafe<bool>(out flag, default(FastBufferWriter.ForPrimitives));
		SynchronizedObjectData[] synchronizedObjectsData = null;
		if (flag)
		{
			reader.ReadValueSafe<SynchronizedObjectData>(out synchronizedObjectsData, default(FastBufferWriter.ForNetworkSerializable));
		}
		RpcParams ext = rpcParams.Ext;
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((SynchronizedObjectManager)target).Server_ReliableSynchronizeObjectsRpc(tickHeader, synchronizedObjectsData, ext);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x000626C3 File Offset: 0x000608C3
	protected internal override string __getTypeName()
	{
		return "SynchronizedObjectManager";
	}

	// Token: 0x04000EA5 RID: 3749
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SynchronizedObjectManager");

	// Token: 0x04000EA6 RID: 3750
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000EA7 RID: 3751
	[Header("Settings")]
	[SerializeField]
	[Tooltip("Sends rotation at full 8-byte precision instead of 4-byte smallest-three compression for objects that no LOD band and no culling applies to.")]
	private bool serverUseHighPrecisionRotation = true;

	// Token: 0x04000EA8 RID: 3752
	[SerializeField]
	[Range(0f, 0.5f)]
	[Tooltip("Fraction of a band's MinDistance an object must move past the boundary before it changes LOD band or culling state, so objects hovering near a boundary do not switch every tick. 0 disables hysteresis.")]
	private float serverLodHysteresis = 0.1f;

	// Token: 0x04000EA9 RID: 3753
	[SerializeField]
	[Tooltip("Distance bands ordered ascending by MinDistance, overriding the defaults above for objects farther than a band's MinDistance from a player's LOD origin. Objects nearer than the first band, and every object while empty, update every tick.")]
	private SynchronizedObjectBandSettings[] serverLodBands;

	// Token: 0x04000EAA RID: 3754
	[SerializeField]
	[Tooltip("Overrides the defaults above and any LOD band for objects farther than MinDistance from a player's LOD origin and behind the player's camera. A TickRateDivisor of 1 disables culling.")]
	private SynchronizedObjectBandSettings serverCulling;

	// Token: 0x04000EAB RID: 3755
	[SerializeField]
	[Range(1f, 16f)]
	[Tooltip("Replaces the LOD bands for players with no LOD origin, meaning spectators and players whose body has not spawned. Their viewpoint is unknown to the server, so neither distance nor culling can be measured.")]
	private byte serverNoOriginTickRateDivisor = 4;

	// Token: 0x04000EAC RID: 3756
	[SerializeField]
	[Tooltip("Seconds between ServerObjectSynchronizationDiagnostics events, one per player, naming how many objects landed on the defaults, in each LOD band, culled and on the no-origin fallback. 0 disables diagnostics.")]
	private float serverDiagnosticsInterval;

	// Token: 0x04000EAD RID: 3757
	[SerializeField]
	[Tooltip("Client-side snapshot interpolation tuning.")]
	private SynchronizedObjectNetworkSmoothingSettings clientNetworkSmoothingSettings = SynchronizedObjectNetworkSmoothingSettings.Default;

	// Token: 0x04000EAE RID: 3758
	[SerializeField]
	[Tooltip("Seconds between ClientObjectSynchronizationDiagnostics events measuring the incoming synchronization message stream for UI display. 0 disables diagnostics.")]
	private float clientDiagnosticsInterval = 1f;

	// Token: 0x04000EAF RID: 3759
	private int tickRate = 100;

	// Token: 0x04000EB0 RID: 3760
	private SynchronizedObjectRegistry synchronizedObjectRegistry = new SynchronizedObjectRegistry();

	// Token: 0x04000EB1 RID: 3761
	private List<SynchronizedPlayerState> serverSynchronizedPlayerStates = new List<SynchronizedPlayerState>();

	// Token: 0x04000EB2 RID: 3762
	private uint serverTickCount;

	// Token: 0x04000EB3 RID: 3763
	private double serverTickTime;

	// Token: 0x04000EB4 RID: 3764
	private float serverTickTimeScale = 1f;

	// Token: 0x04000EB5 RID: 3765
	private SynchronizedObjectSnapshot serverSnapshot = new SynchronizedObjectSnapshot();

	// Token: 0x04000EB6 RID: 3766
	private SynchronizedObjectSendPlanner serverSendPlanner = new SynchronizedObjectSendPlanner();

	// Token: 0x04000EB7 RID: 3767
	private SynchronizedObjectSendBuffers serverSendBuffers = new SynchronizedObjectSendBuffers();

	// Token: 0x04000EB8 RID: 3768
	private SynchronizedObjectServerDiagnostics serverDiagnostics = new SynchronizedObjectServerDiagnostics();

	// Token: 0x04000EB9 RID: 3769
	private SynchronizedObjectSnapshot serverForceSnapshot = new SynchronizedObjectSnapshot();

	// Token: 0x04000EBA RID: 3770
	private SynchronizedObjectSendBuffers serverForceSendBuffers = new SynchronizedObjectSendBuffers();

	// Token: 0x04000EBB RID: 3771
	private SynchronizedObjectClientReceiver clientReceiver;
}
