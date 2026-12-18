using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SynchronizedObjectManager : NetworkBehaviourSingleton<SynchronizedObjectManager>
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SynchronizedObjectManager");

	private const string ServerDiagnosticsIntervalEnvironmentVariable = "PUCK_REPLICATION_DIAGNOSTICS_INTERVAL";

	private const string ServerDiagnosticsIntervalArgument = "--replicationDiagnosticsInterval";

	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	[Tooltip("Sends rotation at full 8-byte precision instead of 4-byte smallest-three compression for objects that no LOD band and no culling applies to.")]
	private bool serverUseHighPrecisionRotation = true;

	[SerializeField]
	[Range(0f, 0.5f)]
	[Tooltip("Fraction of a band's MinDistance an object must move past the boundary before it changes LOD band or culling state, so objects hovering near a boundary do not switch every tick. 0 disables hysteresis.")]
	private float serverLodHysteresis = 0.1f;

	[SerializeField]
	[Tooltip("Distance bands ordered ascending by MinDistance, overriding the defaults above for objects farther than a band's MinDistance from a player's LOD origin. Objects nearer than the first band, and every object while empty, update every tick.")]
	private SynchronizedObjectBandSettings[] serverLodBands;

	[SerializeField]
	[Tooltip("Overrides the defaults above and any LOD band for objects farther than MinDistance from a player's LOD origin and behind the player's camera. A TickRateDivisor of 1 disables culling.")]
	private SynchronizedObjectBandSettings serverCulling;

	[SerializeField]
	[Range(1f, 16f)]
	[Tooltip("Replaces the LOD bands for players with no LOD origin, meaning spectators and players whose body has not spawned. Their viewpoint is unknown to the server, so neither distance nor culling can be measured.")]
	private byte serverNoOriginTickRateDivisor = 4;

	[SerializeField]
	[Tooltip("Client-side snapshot interpolation tuning.")]
	private SynchronizedObjectNetworkSmoothingSettings clientNetworkSmoothingSettings = SynchronizedObjectNetworkSmoothingSettings.Default;

	[SerializeField]
	[Tooltip("Seconds between ClientObjectSynchronizationDiagnostics events measuring the incoming synchronization message stream for UI display. 0 disables diagnostics.")]
	private float clientDiagnosticsInterval = 1f;

	private int tickRate = 100;

	private float serverDiagnosticsInterval;

	private SynchronizedObjectRegistry synchronizedObjectRegistry = new SynchronizedObjectRegistry();

	private List<SynchronizedPlayerState> serverSynchronizedPlayerStates = new List<SynchronizedPlayerState>();

	private uint serverTickCount;

	private double serverTickTime;

	private float serverTickTimeScale = 1f;

	private SynchronizedObjectSnapshot serverSnapshot = new SynchronizedObjectSnapshot();

	private SynchronizedObjectSendPlanner serverSendPlanner = new SynchronizedObjectSendPlanner();

	private SynchronizedObjectSendBuffers serverSendBuffers = new SynchronizedObjectSendBuffers();

	private SynchronizedObjectServerDiagnostics serverDiagnostics = new SynchronizedObjectServerDiagnostics();

	private SynchronizedObjectRecordEncoder serverRecordEncoder = new SynchronizedObjectRecordEncoder();

	private SynchronizedObjectSnapshot serverForceSnapshot = new SynchronizedObjectSnapshot();

	private SynchronizedObjectSendBuffers serverForceSendBuffers = new SynchronizedObjectSendBuffers();

	private SynchronizedObjectClientReceiver clientReceiver;

	[HideInInspector]
	public int TickRate
	{
		get
		{
			return tickRate;
		}
		set
		{
			if (tickRate != value)
			{
				tickRate = value;
				clientReceiver.SetTickInterval(TickInterval);
			}
		}
	}

	[HideInInspector]
	public float TickInterval => 1f / (float)TickRate;

	public override void Awake()
	{
		base.Awake();
		serverDiagnosticsInterval = DiagnosticsUtils.ReadInterval("PUCK_REPLICATION_DIAGNOSTICS_INTERVAL", "--replicationDiagnosticsInterval");
		eventListener.Subscribe<SynchronizedObjectSpawned>(OnSynchronizedObjectSpawned);
		eventListener.Subscribe<SynchronizedObjectDespawned>(OnSynchronizedObjectDespawned);
		eventListener.Subscribe<PlayerSpawned>(OnPlayerSpawned);
		eventListener.Subscribe<PlayerDespawned>(OnPlayerDespawned);
		eventListener.Subscribe<PhysicsManagerInitialized>(OnPhysicsManagerInitialized);
		eventListener.Subscribe<PhysicsManagerTickRateChanged>(OnPhysicsManagerTickRateChanged);
		eventListener.Subscribe<NetworkBufferingChanged>(OnNetworkBufferingChanged);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		eventListener.Subscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
		clientReceiver = new SynchronizedObjectClientReceiver(synchronizedObjectRegistry);
		clientReceiver.Configure(clientNetworkSmoothingSettings, clientDiagnosticsInterval);
		clientReceiver.SetTickInterval(TickInterval);
		PhysicsManager.OnAfterSimulate += OnAfterSimulate;
	}

	public override void OnDestroy()
	{
		PhysicsManager.OnAfterSimulate -= OnAfterSimulate;
		serverRecordEncoder.Dispose();
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void Update()
	{
		if (base.IsSpawned && !NetworkManager.Singleton.IsServer)
		{
			clientReceiver.Update(Time.unscaledDeltaTime);
			Client_AcknowledgeReceivedTicks();
		}
	}

	private void OnAfterSimulate(float deltaTime)
	{
		if (!base.IsSpawned || !NetworkManager.Singleton.IsServer)
		{
			return;
		}
		try
		{
			Server_Tick(deltaTime);
		}
		catch (Exception exception)
		{
			Logger.Exception("Synchronization tick failed and was skipped", exception);
		}
	}

	private void AddSynchronizedObject(SynchronizedObject synchronizedObject)
	{
		synchronizedObjectRegistry.Add(synchronizedObject);
	}

	private void RemoveSynchronizedObject(SynchronizedObject synchronizedObject)
	{
		synchronizedObjectRegistry.Remove(synchronizedObject);
		clientReceiver.Forget(synchronizedObject.NetworkObjectId);
		foreach (SynchronizedPlayerState serverSynchronizedPlayerState in serverSynchronizedPlayerStates)
		{
			serverSynchronizedPlayerState.Forget(synchronizedObject.NetworkObjectId);
		}
	}

	private void Client_SetTargetTimelinePosition(float value)
	{
		clientNetworkSmoothingSettings.TargetTimelinePosition = value;
		clientReceiver.Configure(clientNetworkSmoothingSettings, clientDiagnosticsInterval);
	}

	private void Client_AcknowledgeReceivedTicks()
	{
		if (clientReceiver.TryTakeAcknowledgement(out var latestSequence, out var previousMask))
		{
			Client_AcknowledgeTicksRpc(latestSequence, previousMask);
		}
	}

	private void Client_Dispose()
	{
		clientReceiver.Dispose();
		synchronizedObjectRegistry.Clear();
	}

	public void Server_Dispose()
	{
		serverTickCount = 0u;
		serverTickTime = 0.0;
		serverTickTimeScale = 1f;
		serverSnapshot.Clear();
		serverSendBuffers.Reset();
		serverForceSnapshot.Clear();
		serverForceSendBuffers.Reset();
		serverDiagnostics.Reset();
		synchronizedObjectRegistry.Clear();
		Server_ClearSynchronizedPlayerStates();
	}

	private void Server_AddSynchronizedPlayer(Player player)
	{
		if (Server_TryGetSynchronizedPlayerState(player.OwnerClientId, out var synchronizedPlayerState))
		{
			synchronizedPlayerState.Player = player;
			return;
		}
		serverSynchronizedPlayerStates.Add(new SynchronizedPlayerState
		{
			Player = player,
			RpcTarget = base.RpcTarget.Single(player.OwnerClientId, RpcTargetUse.Persistent)
		});
	}

	private void Server_RemoveSynchronizedPlayer(Player player)
	{
		if (Server_TryGetSynchronizedPlayerState(player.OwnerClientId, out var synchronizedPlayerState))
		{
			synchronizedPlayerState.Dispose();
			serverSynchronizedPlayerStates.Remove(synchronizedPlayerState);
		}
	}

	public void Server_ForceSynchronizeClientId(ulong clientId)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			serverForceSnapshot.Capture(synchronizedObjectRegistry);
			serverForceSendBuffers.Clear();
			for (int i = 0; i < serverForceSnapshot.Count; i++)
			{
				serverForceSendBuffers.AddReliable(serverForceSnapshot.GetData(i).WithAsleep());
			}
			SynchronizedObjectData[] array = serverForceSendBuffers.TakeReliables();
			if (array.Length != 0)
			{
				Server_ReliableSynchronizeObjectsRpc(Server_GetTickHeader(0), serverRecordEncoder.EncodeWithoutReferences(array), base.RpcTarget.Single(clientId, RpcTargetUse.Temp));
			}
		}
	}

	private bool Server_TryGetSynchronizedPlayerState(ulong clientId, out SynchronizedPlayerState synchronizedPlayerState)
	{
		foreach (SynchronizedPlayerState serverSynchronizedPlayerState in serverSynchronizedPlayerStates)
		{
			if (!(serverSynchronizedPlayerState.Player == null) && serverSynchronizedPlayerState.Player.OwnerClientId == clientId)
			{
				synchronizedPlayerState = serverSynchronizedPlayerState;
				return true;
			}
		}
		synchronizedPlayerState = null;
		return false;
	}

	private void Server_ClearSynchronizedPlayerStates()
	{
		foreach (SynchronizedPlayerState serverSynchronizedPlayerState in serverSynchronizedPlayerStates)
		{
			serverSynchronizedPlayerState.Dispose();
		}
		serverSynchronizedPlayerStates.Clear();
	}

	private void Server_Tick(float deltaTime)
	{
		serverTickCount++;
		serverTickTime += deltaTime;
		serverTickTimeScale = Time.timeScale;
		serverDiagnostics.Configure(serverDiagnosticsInterval, serverLodBands);
		serverDiagnostics.Step(deltaTime);
		if (serverSynchronizedPlayerStates.Count == 0)
		{
			return;
		}
		serverSendPlanner.Configure(serverLodBands, serverCulling, serverNoOriginTickRateDivisor, serverLodHysteresis, serverUseHighPrecisionRotation);
		serverSnapshot.Capture(synchronizedObjectRegistry);
		foreach (SynchronizedPlayerState serverSynchronizedPlayerState in serverSynchronizedPlayerStates)
		{
			Server_SynchronizePlayer(serverSynchronizedPlayerState);
		}
		if (serverDiagnostics.TryGetData(out var data))
		{
			Server_ReportDiagnostics(in data);
		}
	}

	private void Server_SynchronizePlayer(SynchronizedPlayerState synchronizedPlayerState)
	{
		if (synchronizedPlayerState.RpcTarget != null)
		{
			serverSendPlanner.Plan(serverSnapshot, synchronizedPlayerState, serverTickCount, TickRate, serverSendBuffers, serverDiagnostics.BeginPlayer());
			synchronizedPlayerState.SendTickCount++;
			SynchronizedObjectTickHeader tickHeader = Server_TakeTickHeader(synchronizedPlayerState);
			SynchronizedObjectRecords synchronizedObjectRecords = serverRecordEncoder.EncodeWithReferences(serverSendBuffers.TakeDeltas(), synchronizedPlayerState.SendTickCount, synchronizedPlayerState.SentHistory, synchronizedPlayerState.Acknowledged);
			Server_SynchronizeObjectsRpc(tickHeader, synchronizedObjectRecords, synchronizedPlayerState.RpcTarget);
			SynchronizedObjectData[] array = serverSendBuffers.TakeReliables();
			if (array.Length != 0 || tickHeader.ChangeMask != 0)
			{
				Server_ReliableSynchronizeObjectsRpc(tickHeader, serverRecordEncoder.EncodeWithoutReferences(array), synchronizedPlayerState.RpcTarget);
			}
			serverDiagnostics.EndPlayer(synchronizedPlayerState);
		}
	}

	private void Server_ReportDiagnostics(in SynchronizedObjectServerDiagnosticsData diagnosticsData)
	{
		if (EventManager.HasListeners<ServerObjectSynchronizationDiagnostics>())
		{
			EventManager.Trigger(new ServerObjectSynchronizationDiagnostics(diagnosticsData));
		}
	}

	private SynchronizedObjectTickHeader Server_GetTickHeader(ushort sequenceNumber)
	{
		return new SynchronizedObjectTickHeader(sequenceNumber, serverTickTime, serverTickTimeScale, TickInterval);
	}

	private SynchronizedObjectTickHeader Server_TakeTickHeader(SynchronizedPlayerState synchronizedPlayerState)
	{
		SynchronizedObjectTickHeader lastSentTickHeader = Server_GetTickHeader(synchronizedPlayerState.SendSequenceNumber);
		byte componentMask = (byte)(Server_IsTickHeaderFullSendDue(synchronizedPlayerState) ? 3 : lastSentTickHeader.GetChangeMask(synchronizedPlayerState.LastSentTickHeader));
		synchronizedPlayerState.LastSentTickHeader = lastSentTickHeader;
		synchronizedPlayerState.HasSentTickHeader = true;
		return lastSentTickHeader.WithComponentMask(componentMask);
	}

	private bool Server_IsTickHeaderFullSendDue(SynchronizedPlayerState synchronizedPlayerState)
	{
		if (!synchronizedPlayerState.HasSentTickHeader)
		{
			return true;
		}
		return serverTickCount % (uint)TickRate == 0;
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
	private void Server_SynchronizeObjectsRpc(SynchronizedObjectTickHeader tickHeader, SynchronizedObjectRecords synchronizedObjectRecords, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter bufferWriter = __beginSendRpc(2040545661u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
			bufferWriter.WriteValueSafe(in tickHeader, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in synchronizedObjectRecords, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 2040545661u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Unreliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			clientReceiver.ReceiveTick(tickHeader, synchronizedObjectRecords);
		}
	}

	[Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Reliable)]
	private void Server_ReliableSynchronizeObjectsRpc(SynchronizedObjectTickHeader tickHeader, SynchronizedObjectRecords synchronizedObjectRecords, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				Delivery = RpcDelivery.Reliable
			};
			FastBufferWriter bufferWriter = __beginSendRpc(2208355881u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in tickHeader, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in synchronizedObjectRecords, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 2208355881u, rpcParams, attributeParams, SendTo.SpecifiedInParams, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			clientReceiver.ReceiveReliable(tickHeader, synchronizedObjectRecords);
		}
	}

	[Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
	private void Client_AcknowledgeTicksRpc(ushort latestSequence, uint previousMask, RpcParams rpcParams = default(RpcParams))
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcParams rpcParams2 = rpcParams;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				Delivery = RpcDelivery.Unreliable
			};
			FastBufferWriter bufferWriter = __beginSendRpc(1083904827u, rpcParams2, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
			BytePacker.WriteValueBitPacked(bufferWriter, latestSequence);
			BytePacker.WriteValueBitPacked(bufferWriter, previousMask);
			__endSendRpc(ref bufferWriter, 1083904827u, rpcParams, attributeParams, SendTo.Server, RpcDelivery.Unreliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			if (Server_TryGetSynchronizedPlayerState(rpcParams.Receive.SenderClientId, out var synchronizedPlayerState))
			{
				synchronizedPlayerState.Acknowledged.Add(latestSequence, previousMask);
			}
		}
	}

	private void Start()
	{
		Client_SetTargetTimelinePosition(SettingsUtils.GetTargetTimelinePositionFromNetworkBuffering(SettingsManager.NetworkBuffering));
	}

	private void OnSynchronizedObjectSpawned(SynchronizedObjectSpawned message)
	{
		AddSynchronizedObject(message.SynchronizedObject);
	}

	private void OnSynchronizedObjectDespawned(SynchronizedObjectDespawned message)
	{
		RemoveSynchronizedObject(message.SynchronizedObject);
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		if (NetworkManager.Singleton.IsServer && message.Player.HasRemoteClient)
		{
			Server_AddSynchronizedPlayer(message.Player);
		}
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (NetworkManager.Singleton.IsServer && message.Player.HasRemoteClient)
		{
			Server_RemoveSynchronizedPlayer(message.Player);
		}
	}

	private void OnPhysicsManagerInitialized(PhysicsManagerInitialized message)
	{
		TickRate = message.TickRate;
	}

	private void OnPhysicsManagerTickRateChanged(PhysicsManagerTickRateChanged message)
	{
		TickRate = message.NewTickRate;
	}

	private void OnNetworkBufferingChanged(NetworkBufferingChanged message)
	{
		Client_SetTargetTimelinePosition(SettingsUtils.GetTargetTimelinePositionFromNetworkBuffering(message.NewValue));
	}

	private void OnClientStopped(ClientStopped message)
	{
		Client_Dispose();
	}

	private void OnServerStopped(ServerStopped message)
	{
		Server_Dispose();
	}

	private void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
	{
		ulong clientId = message.ClientId;
		if (clientId != 0L)
		{
			Server_ForceSynchronizeClientId(clientId);
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(2040545661u, __rpc_handler_2040545661, "Server_SynchronizeObjectsRpc", RpcInvokePermission.Server);
		__registerRpc(2208355881u, __rpc_handler_2208355881, "Server_ReliableSynchronizeObjectsRpc", RpcInvokePermission.Server);
		__registerRpc(1083904827u, __rpc_handler_1083904827, "Client_AcknowledgeTicksRpc", RpcInvokePermission.Everyone);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_2040545661(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out SynchronizedObjectTickHeader value, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out SynchronizedObjectRecords value2, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((SynchronizedObjectManager)target).Server_SynchronizeObjectsRpc(value, value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_2208355881(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out SynchronizedObjectTickHeader value, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out SynchronizedObjectRecords value2, default(FastBufferWriter.ForNetworkSerializable));
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((SynchronizedObjectManager)target).Server_ReliableSynchronizeObjectsRpc(value, value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1083904827(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out ushort value);
			ByteUnpacker.ReadValueBitPacked(reader, out uint value2);
			RpcParams ext = rpcParams.Ext;
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((SynchronizedObjectManager)target).Client_AcknowledgeTicksRpc(value, value2, ext);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "SynchronizedObjectManager";
	}
}
