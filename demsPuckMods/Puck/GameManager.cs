using System;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000216 RID: 534
public class GameManager : NetworkBehaviourSingleton<GameManager>
{
	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06000FDD RID: 4061 RVA: 0x00023D8A File Offset: 0x00021F8A
	[HideInInspector]
	public GamePhase Phase
	{
		get
		{
			return this.GameState.Value.Phase;
		}
	}

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00023D9C File Offset: 0x00021F9C
	[HideInInspector]
	public int Tick
	{
		get
		{
			return this.GameState.Value.Tick;
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x06000FDF RID: 4063 RVA: 0x00023DAE File Offset: 0x00021FAE
	[HideInInspector]
	public int Period
	{
		get
		{
			return this.GameState.Value.Period;
		}
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00023DC0 File Offset: 0x00021FC0
	[HideInInspector]
	public int BlueScore
	{
		get
		{
			return this.GameState.Value.BlueScore;
		}
	}

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00023DD2 File Offset: 0x00021FD2
	[HideInInspector]
	public int RedScore
	{
		get
		{
			return this.GameState.Value.RedScore;
		}
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00023DE4 File Offset: 0x00021FE4
	[HideInInspector]
	public bool IsOvertime
	{
		get
		{
			return this.GameState.Value.IsOvertime;
		}
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x00023DF6 File Offset: 0x00021FF6
	public bool IsTicking
	{
		get
		{
			return this.ticker.IsRunning;
		}
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00023E04 File Offset: 0x00022004
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		this.GameState.Reset(default(GameState));
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00023E2C File Offset: 0x0002202C
	public override void Awake()
	{
		base.Awake();
		NetworkVariable<GameState> gameState = this.GameState;
		gameState.OnValueChanged = (NetworkVariable<GameState>.OnValueChangedDelegate)Delegate.Combine(gameState.OnValueChanged, new NetworkVariable<GameState>.OnValueChangedDelegate(this.OnGameStateValueChanged));
		this.eventListener.Subscribe<ReplaySlowMotionReached>(new Action<ReplaySlowMotionReached>(this.OnReplaySlowMotionReached));
		this.eventListener.Subscribe<ReplayCellyCamReached>(new Action<ReplayCellyCamReached>(this.OnReplayCellyCamReached));
		this.eventListener.Subscribe<ReplayPlaybackStopped>(new Action<ReplayPlaybackStopped>(this.OnReplayPlaybackStopped));
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00023EAB File Offset: 0x000220AB
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x00023ED1 File Offset: 0x000220D1
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00023EEB File Offset: 0x000220EB
	public override void OnNetworkDespawn()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			this.ticker.Stop();
			this.Server_StopSlowMotion(false);
		}
		GlobalStateManager.ResetGameState();
		base.OnNetworkDespawn();
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x00023F16 File Offset: 0x00022116
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x00023F29 File Offset: 0x00022129
	private void ProcessInitialNetworkVariableValues()
	{
		GlobalStateManager.GameState = this.GameState.Value;
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x00023F3B File Offset: 0x0002213B
	private void OnGameStateValueChanged(GameState oldGameState, GameState newGameState)
	{
		GlobalStateManager.GameState = newGameState;
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00023F44 File Offset: 0x00022144
	private void Server_Tick()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.GameState.Value.Tick <= 0)
		{
			this.Server_ExpirePhase();
			return;
		}
		int? tick = new int?(this.GameState.Value.Tick - 1);
		this.Server_SetGameState(null, tick, null, null, null, null);
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00023FC5 File Offset: 0x000221C5
	public void Server_ExpirePhase()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		EventManager.Trigger<PhaseExpired>(new PhaseExpired(this.GameState.Value.Phase));
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x00023FEE File Offset: 0x000221EE
	public void Server_StartTicking()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.ticker.Start(new Action(this.Server_Tick));
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00024014 File Offset: 0x00022214
	public void Server_StopTicking()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.ticker.Stop();
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x00024030 File Offset: 0x00022230
	public void Server_StartSlowMotion(float scale, float rampInSeconds, float holdSeconds, float rampOutSeconds, float audioPitchFloor = 1f, float cameraFovPunch = 0f)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		float timeScale = Time.timeScale;
		Sequence sequence = this.slowMotionSequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		scale = Mathf.Clamp(scale, 0.01f, 1f);
		this.slowMotionSequence = TweenUtils.RampHoldRamp(timeScale, scale, 1f, rampInSeconds, holdSeconds, rampOutSeconds, Ease.InQuad, Ease.OutQuad, delegate(float value)
		{
			Time.timeScale = value;
		}).SetTarget(this);
		this.slowMotionSequence.OnKill(delegate
		{
			this.slowMotionSequence = null;
		});
		this.Server_NotifySlowMotionRpc(scale, rampInSeconds, holdSeconds, rampOutSeconds, audioPitchFloor, cameraFovPunch);
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x000240D8 File Offset: 0x000222D8
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_NotifySlowMotionRpc(float scale, float rampInSeconds, float holdSeconds, float rampOutSeconds, float audioPitchFloor, float cameraFovPunch)
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1445539067U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<float>(scale, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe<float>(rampInSeconds, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe<float>(holdSeconds, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe<float>(rampOutSeconds, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe<float>(audioPitchFloor, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe<float>(cameraFovPunch, default(FastBufferWriter.ForPrimitives));
			base.__endSendRpc(ref fastBufferWriter, 1445539067U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		EventManager.Trigger<SlowMotionStarted>(new SlowMotionStarted(scale, rampInSeconds, holdSeconds, rampOutSeconds, audioPitchFloor, cameraFovPunch));
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x00024268 File Offset: 0x00022468
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_NotifyReplayCellyCamRpc(ulong scorerClientId)
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 3581845443U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter writer = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			BytePacker.WriteValueBitPacked(writer, scorerClientId);
			base.__endSendRpc(ref writer, 3581845443U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		EventManager.Trigger<ReplayCellyCamStarted>(new ReplayCellyCamStarted(scorerClientId));
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x00024358 File Offset: 0x00022558
	public void Server_StopSlowMotion(bool notifyClients = true)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		bool flag = this.slowMotionSequence != null;
		Sequence sequence = this.slowMotionSequence;
		if (sequence != null)
		{
			sequence.Kill(false);
		}
		Time.timeScale = 1f;
		if (notifyClients && flag)
		{
			this.Server_NotifySlowMotionStopRpc();
		}
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x000243A4 File Offset: 0x000225A4
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_NotifySlowMotionStopRpc()
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2324051025U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 2324051025U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		EventManager.Trigger<SlowMotionStopped>();
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x00024484 File Offset: 0x00022684
	public void Server_SetGameState(GamePhase? phase = null, int? tick = null, int? period = null, int? blueScore = null, int? redScore = null, bool? isOvertime = null)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		GameState value = new GameState
		{
			Phase = (phase ?? this.GameState.Value.Phase),
			Tick = (tick ?? this.GameState.Value.Tick),
			Period = (period ?? this.GameState.Value.Period),
			BlueScore = (blueScore ?? this.GameState.Value.BlueScore),
			RedScore = (redScore ?? this.GameState.Value.RedScore),
			IsOvertime = (isOvertime ?? this.GameState.Value.IsOvertime)
		};
		this.GameState.Value = value;
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x000245BC File Offset: 0x000227BC
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	public void Server_NotifyGoalScoredRpc(PlayerTeam byTeam, NetworkObjectReference goalPlayerNetworkObjectReference, NetworkObjectReference assistPlayerNetworkObjectReference, NetworkObjectReference secondAssistPlayerNetworkObjectReference, NetworkObjectReference puckNetworkObjectReference)
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 1809670267U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			fastBufferWriter.WriteValueSafe<PlayerTeam>(byTeam, default(FastBufferWriter.ForEnums));
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(goalPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(assistPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(secondAssistPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			fastBufferWriter.WriteValueSafe<NetworkObjectReference>(puckNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
			base.__endSendRpc(ref fastBufferWriter, 1809670267U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		Player componentFromNetworkObjectReference = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(goalPlayerNetworkObjectReference);
		Player componentFromNetworkObjectReference2 = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(assistPlayerNetworkObjectReference);
		Player componentFromNetworkObjectReference3 = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(secondAssistPlayerNetworkObjectReference);
		Puck componentFromNetworkObjectReference4 = NetworkUtils.GetComponentFromNetworkObjectReference<Puck>(puckNetworkObjectReference);
		EventManager.Trigger<GoalScored>(new GoalScored(byTeam, componentFromNetworkObjectReference, componentFromNetworkObjectReference2, componentFromNetworkObjectReference3, componentFromNetworkObjectReference4));
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x00024748 File Offset: 0x00022948
	private void OnReplaySlowMotionReached(ReplaySlowMotionReached message)
	{
		ReplaySlowMotion slowMotion = message.SlowMotion;
		this.Server_StartSlowMotion(slowMotion.Scale, slowMotion.RampInSeconds, slowMotion.HoldSeconds, slowMotion.RampOutSeconds, slowMotion.AudioPitchFloor, slowMotion.CameraFovPunch);
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00024787 File Offset: 0x00022987
	private void OnReplayCellyCamReached(ReplayCellyCamReached message)
	{
		this.Server_NotifyReplayCellyCamRpc(message.OwnerClientId);
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x00024796 File Offset: 0x00022996
	private void OnReplayPlaybackStopped(ReplayPlaybackStopped message)
	{
		this.Server_StopSlowMotion(true);
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x000247E8 File Offset: 0x000229E8
	protected override void __initializeVariables()
	{
		bool flag = this.GameState == null;
		if (flag)
		{
			throw new Exception("GameManager.GameState cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.GameState.Initialize(this);
		base.__nameNetworkVariable(this.GameState, "GameState");
		this.NetworkVariableFields.Add(this.GameState);
		base.__initializeVariables();
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x0002484C File Offset: 0x00022A4C
	protected override void __initializeRpcs()
	{
		base.__registerRpc(1445539067U, new NetworkBehaviour.RpcReceiveHandler(GameManager.__rpc_handler_1445539067), "Server_NotifySlowMotionRpc", RpcInvokePermission.Server);
		base.__registerRpc(3581845443U, new NetworkBehaviour.RpcReceiveHandler(GameManager.__rpc_handler_3581845443), "Server_NotifyReplayCellyCamRpc", RpcInvokePermission.Server);
		base.__registerRpc(2324051025U, new NetworkBehaviour.RpcReceiveHandler(GameManager.__rpc_handler_2324051025), "Server_NotifySlowMotionStopRpc", RpcInvokePermission.Server);
		base.__registerRpc(1809670267U, new NetworkBehaviour.RpcReceiveHandler(GameManager.__rpc_handler_1809670267), "Server_NotifyGoalScoredRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x000248E8 File Offset: 0x00022AE8
	private static void __rpc_handler_1445539067(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		float scale;
		reader.ReadValueSafe<float>(out scale, default(FastBufferWriter.ForPrimitives));
		float rampInSeconds;
		reader.ReadValueSafe<float>(out rampInSeconds, default(FastBufferWriter.ForPrimitives));
		float holdSeconds;
		reader.ReadValueSafe<float>(out holdSeconds, default(FastBufferWriter.ForPrimitives));
		float rampOutSeconds;
		reader.ReadValueSafe<float>(out rampOutSeconds, default(FastBufferWriter.ForPrimitives));
		float audioPitchFloor;
		reader.ReadValueSafe<float>(out audioPitchFloor, default(FastBufferWriter.ForPrimitives));
		float cameraFovPunch;
		reader.ReadValueSafe<float>(out cameraFovPunch, default(FastBufferWriter.ForPrimitives));
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((GameManager)target).Server_NotifySlowMotionRpc(scale, rampInSeconds, holdSeconds, rampOutSeconds, audioPitchFloor, cameraFovPunch);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x000249F4 File Offset: 0x00022BF4
	private static void __rpc_handler_3581845443(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		ulong scorerClientId;
		ByteUnpacker.ReadValueBitPacked(reader, out scorerClientId);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((GameManager)target).Server_NotifyReplayCellyCamRpc(scorerClientId);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x00024A58 File Offset: 0x00022C58
	private static void __rpc_handler_2324051025(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((GameManager)target).Server_NotifySlowMotionStopRpc();
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x00024AAC File Offset: 0x00022CAC
	private static void __rpc_handler_1809670267(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		PlayerTeam byTeam;
		reader.ReadValueSafe<PlayerTeam>(out byTeam, default(FastBufferWriter.ForEnums));
		NetworkObjectReference goalPlayerNetworkObjectReference;
		reader.ReadValueSafe<NetworkObjectReference>(out goalPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
		NetworkObjectReference assistPlayerNetworkObjectReference;
		reader.ReadValueSafe<NetworkObjectReference>(out assistPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
		NetworkObjectReference secondAssistPlayerNetworkObjectReference;
		reader.ReadValueSafe<NetworkObjectReference>(out secondAssistPlayerNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
		NetworkObjectReference puckNetworkObjectReference;
		reader.ReadValueSafe<NetworkObjectReference>(out puckNetworkObjectReference, default(FastBufferWriter.ForNetworkSerializable));
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((GameManager)target).Server_NotifyGoalScoredRpc(byTeam, goalPlayerNetworkObjectReference, assistPlayerNetworkObjectReference, secondAssistPlayerNetworkObjectReference, puckNetworkObjectReference);
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x00024B98 File Offset: 0x00022D98
	protected internal override string __getTypeName()
	{
		return "GameManager";
	}

	// Token: 0x040005D1 RID: 1489
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040005D2 RID: 1490
	private readonly NetworkVariable<GameState> GameState = new NetworkVariable<GameState>(default(GameState), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x040005D3 RID: 1491
	private readonly SecondTicker ticker = new SecondTicker();

	// Token: 0x040005D4 RID: 1492
	private Sequence slowMotionSequence;
}
