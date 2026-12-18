using System;
using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviourSingleton<GameManager>
{
	private readonly EventListener eventListener = new EventListener();

	private readonly NetworkVariable<GameState> GameState = new NetworkVariable<GameState>();

	private readonly SecondTicker ticker = new SecondTicker(Clock.App);

	[HideInInspector]
	public GamePhase Phase => GameState.Value.Phase;

	[HideInInspector]
	public int Tick => GameState.Value.Tick;

	[HideInInspector]
	public int Period => GameState.Value.Period;

	[HideInInspector]
	public int BlueScore => GameState.Value.BlueScore;

	[HideInInspector]
	public int RedScore => GameState.Value.RedScore;

	[HideInInspector]
	public bool IsOvertime => GameState.Value.IsOvertime;

	public bool IsTicking => ticker.IsRunning;

	public float SecondsUntilPhaseExpires => (float)Tick + ticker.SecondsUntilTick;

	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		GameState.Reset();
		base.OnNetworkPreSpawn(ref networkManager);
	}

	public override void Awake()
	{
		base.Awake();
		NetworkVariable<GameState> gameState = GameState;
		gameState.OnValueChanged = (NetworkVariable<GameState>.OnValueChangedDelegate)Delegate.Combine(gameState.OnValueChanged, new NetworkVariable<GameState>.OnValueChangedDelegate(OnGameStateValueChanged));
		eventListener.Subscribe<ReplaySlowMotionReached>(OnReplaySlowMotionReached);
		eventListener.Subscribe<ReplayCellyCamReached>(OnReplayCellyCamReached);
		eventListener.Subscribe<ReplayPlaybackStopped>(OnReplayPlaybackStopped);
	}

	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			ProcessInitialNetworkVariableValues();
		}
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
		if (NetworkManager.Singleton.IsServer)
		{
			ticker.Stop();
			Server_StopSlowMotion(notifyClients: false);
		}
		GlobalStateManager.ResetGameState();
		base.OnNetworkDespawn();
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void ProcessInitialNetworkVariableValues()
	{
		GlobalStateManager.GameState = GameState.Value;
	}

	private void OnGameStateValueChanged(GameState oldGameState, GameState newGameState)
	{
		GlobalStateManager.GameState = newGameState;
	}

	public static float GetPhaseSeconds(int duration)
	{
		return (float)duration + 1f;
	}

	private void Server_Tick()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			if (GameState.Value.Tick <= 0)
			{
				Server_ExpirePhase();
				return;
			}
			int? tick = GameState.Value.Tick - 1;
			Server_SetGameState(null, tick);
		}
	}

	public void Server_ExpirePhase()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			EventManager.Trigger(new PhaseExpired(GameState.Value.Phase));
		}
	}

	public void Server_StartTicking()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			ticker.Start(Server_Tick);
		}
	}

	public void Server_StopTicking()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			ticker.Stop();
		}
	}

	public void Server_StartSlowMotion(SlowMotion slowMotion)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			slowMotion.Scale = Mathf.Clamp(slowMotion.Scale, 0.01f, 1f);
			TimeManager.StartSlowMotion(slowMotion);
			Server_NotifySlowMotionRpc(slowMotion);
		}
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_NotifySlowMotionRpc(SlowMotion slowMotion)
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
				DeferLocal = true
			};
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(4258291426u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in slowMotion, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 4258291426u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			EventManager.Trigger(new SlowMotionStarted(slowMotion));
		}
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_NotifyReplayCellyCamRpc(ulong scorerClientId)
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
				DeferLocal = true
			};
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(3581845443u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(bufferWriter, scorerClientId);
			__endSendRpc(ref bufferWriter, 3581845443u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			EventManager.Trigger(new ReplayCellyCamStarted(scorerClientId));
		}
	}

	public void Server_StopSlowMotion(bool notifyClients = true)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			bool isSlowMotionPlaying = TimeManager.IsSlowMotionPlaying;
			TimeManager.StopSlowMotion();
			if (notifyClients && isSlowMotionPlaying)
			{
				Server_NotifySlowMotionStopRpc();
			}
		}
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_NotifySlowMotionStopRpc()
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
				DeferLocal = true
			};
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(2324051025u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 2324051025u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			EventManager.Trigger<SlowMotionStopped>();
		}
	}

	public void Server_SetGameState(GamePhase? phase = null, int? tick = null, int? period = null, int? blueScore = null, int? redScore = null, bool? isOvertime = null)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			GameState value = new GameState
			{
				Phase = (phase ?? GameState.Value.Phase),
				Tick = (tick ?? GameState.Value.Tick),
				Period = (period ?? GameState.Value.Period),
				BlueScore = (blueScore ?? GameState.Value.BlueScore),
				RedScore = (redScore ?? GameState.Value.RedScore),
				IsOvertime = (isOvertime ?? GameState.Value.IsOvertime)
			};
			GameState.Value = value;
		}
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_NotifyGoalScoredRpc(PlayerTeam byTeam, NetworkObjectReference goalPlayerNetworkObjectReference, NetworkObjectReference assistPlayerNetworkObjectReference, NetworkObjectReference secondAssistPlayerNetworkObjectReference, NetworkObjectReference puckNetworkObjectReference)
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
				DeferLocal = true
			};
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(1809670267u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			bufferWriter.WriteValueSafe(in byTeam, default(FastBufferWriter.ForEnums));
			bufferWriter.WriteValueSafe(in goalPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in assistPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in secondAssistPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			bufferWriter.WriteValueSafe(in puckNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			__endSendRpc(ref bufferWriter, 1809670267u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(goalPlayerNetworkObjectReference);
			Player componentFromNetworkObjectReference2 = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(assistPlayerNetworkObjectReference);
			Player componentFromNetworkObjectReference3 = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(secondAssistPlayerNetworkObjectReference);
			Puck componentFromNetworkObjectReference4 = NetworkUtils.GetComponentFromNetworkObjectReference<Puck>(puckNetworkObjectReference);
			EventManager.Trigger(new GoalScored(byTeam, componentFromNetworkObjectReference, componentFromNetworkObjectReference2, componentFromNetworkObjectReference3, componentFromNetworkObjectReference4));
		}
	}

	private void OnReplaySlowMotionReached(ReplaySlowMotionReached message)
	{
		Server_StartSlowMotion(message.SlowMotion);
	}

	private void OnReplayCellyCamReached(ReplayCellyCamReached message)
	{
		Server_NotifyReplayCellyCamRpc(message.OwnerClientId);
	}

	private void OnReplayPlaybackStopped(ReplayPlaybackStopped message)
	{
		Server_StopSlowMotion();
	}

	protected override void __initializeVariables()
	{
		if (GameState == null)
		{
			throw new Exception("GameManager.GameState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		GameState.Initialize(this);
		__nameNetworkVariable(GameState, "GameState");
		NetworkVariableFields.Add(GameState);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(4258291426u, __rpc_handler_4258291426, "Server_NotifySlowMotionRpc", RpcInvokePermission.Server);
		__registerRpc(3581845443u, __rpc_handler_3581845443, "Server_NotifyReplayCellyCamRpc", RpcInvokePermission.Server);
		__registerRpc(2324051025u, __rpc_handler_2324051025, "Server_NotifySlowMotionStopRpc", RpcInvokePermission.Server);
		__registerRpc(1809670267u, __rpc_handler_1809670267, "Server_NotifyGoalScoredRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_4258291426(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out SlowMotion value, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((GameManager)target).Server_NotifySlowMotionRpc(value);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_3581845443(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			ByteUnpacker.ReadValueBitPacked(reader, out ulong value);
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((GameManager)target).Server_NotifyReplayCellyCamRpc(value);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_2324051025(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((GameManager)target).Server_NotifySlowMotionStopRpc();
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	private static void __rpc_handler_1809670267(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			reader.ReadValueSafe(out PlayerTeam value, default(FastBufferWriter.ForEnums));
			reader.ReadValueSafe(out NetworkObjectReference value2, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out NetworkObjectReference value3, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out NetworkObjectReference value4, default(FastBufferWriter.ForNetworkSerializable));
			reader.ReadValueSafe(out NetworkObjectReference value5, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((GameManager)target).Server_NotifyGoalScoredRpc(value, value2, value3, value4, value5);
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "GameManager";
	}
}
