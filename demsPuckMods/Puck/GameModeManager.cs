using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200021E RID: 542
public class GameModeManager : NetworkBehaviourSingleton<GameModeManager>
{
	// Token: 0x060010B8 RID: 4280 RVA: 0x000265E4 File Offset: 0x000247E4
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		this.ClientConfig.Reset(default(GameModeClientConfig));
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0002660C File Offset: 0x0002480C
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x00026632 File Offset: 0x00024832
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.ProcessInitialNetworkVariableValues();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0002664C File Offset: 0x0002484C
	public override void OnNetworkDespawn()
	{
		GlobalStateManager.ResetGameModeClientConfig();
		base.OnNetworkDespawn();
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00026659 File Offset: 0x00024859
	private void ProcessInitialNetworkVariableValues()
	{
		GlobalStateManager.GameModeClientConfig = this.ClientConfig.Value;
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x0002666B File Offset: 0x0002486B
	private void OnClientConfigValueChanged(GameModeClientConfig oldClientConfig, GameModeClientConfig newClientConfig)
	{
		GlobalStateManager.GameModeClientConfig = newClientConfig;
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00026674 File Offset: 0x00024874
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(this.OnServerStarted));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.eventListener.Subscribe<LoadSceneEventCompleted>(new Action<LoadSceneEventCompleted>(this.OnLoadSceneEventCompleted));
		this.eventListener.Subscribe<LevelSpawned>(new Action<LevelSpawned>(this.OnLevelSpawned));
		this.eventListener.Subscribe<LevelDespawned>(new Action<LevelDespawned>(this.OnLevelDespawned));
		this.RegisterGameModes();
		NetworkVariable<GameModeClientConfig> clientConfig = this.ClientConfig;
		clientConfig.OnValueChanged = (NetworkVariable<GameModeClientConfig>.OnValueChangedDelegate)Delegate.Combine(clientConfig.OnValueChanged, new NetworkVariable<GameModeClientConfig>.OnValueChangedDelegate(this.OnClientConfigValueChanged));
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00026728 File Offset: 0x00024928
	private void RegisterGameModes()
	{
		PublicGameMode<PublicGameModeConfig> value = new PublicGameMode<PublicGameModeConfig>("./public_game_mode_config.json", "--publicGameModeConfigPath", "--publicGameModeConfig", "PUCK_PUBLIC_GAME_MODE_CONFIG");
		CompetitiveGameMode<CompetitiveGameModeConfig> value2 = new CompetitiveGameMode<CompetitiveGameModeConfig>("./competitive_game_mode_config.json", "--competitiveGameModeConfigPath", "--competitiveGameModeConfig", "PUCK_COMPETITIVE_GAME_MODE_CONFIG");
		PracticeGameMode<PracticeGameModeConfig> value3 = new PracticeGameMode<PracticeGameModeConfig>("./practice_game_mode_config.json", "--practiceGameModeConfigPath", "--practiceGameModeConfig", "PUCK_PRACTICE_GAME_MODE_CONFIG");
		TutorialGameMode<TutorialGameModeConfig> value4 = new TutorialGameMode<TutorialGameModeConfig>("./tutorial_game_mode_config.json", "--tutorialGameModeConfigPath", "--tutorialGameModeConfig", "PUCK_TUTORIAL_GAME_MODE_CONFIG");
		this.gameModeMap.Add("public", value);
		this.gameModeMap.Add("competitive", value2);
		this.gameModeMap.Add("practice", value3);
		this.gameModeMap.Add("tutorial", value4);
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x000267E4 File Offset: 0x000249E4
	private void SelectGameMode(string name)
	{
		if (!this.gameModeMap.ContainsKey(name))
		{
			return;
		}
		this.selectedGameMode = this.gameModeMap[name];
		GameModeManager.Logger.Info("Selected game mode " + TypeUtils.GetReadableTypeName(this.selectedGameMode.GetType()));
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00026836 File Offset: 0x00024A36
	private void DeselectGameMode()
	{
		this.selectedGameMode = null;
		GameModeManager.Logger.Info("Deselected game mode");
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00026850 File Offset: 0x00024A50
	private void EnableSelectedGameMode()
	{
		if (this.selectedGameMode == null)
		{
			return;
		}
		if (this.selectedGameMode.IsInitialized)
		{
			return;
		}
		GameModeManager.Logger.Info("Enabling game mode " + TypeUtils.GetReadableTypeName(this.selectedGameMode.GetType()));
		if (this.selectedGameMode.Initialize(this.Level, this.serverManager, this.gameManager, this.chatManager, this.replayManager, this.voteManager, this.audioManager))
		{
			this.ClientConfig.Value = this.selectedGameMode.ClientConfig;
		}
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x000268E8 File Offset: 0x00024AE8
	private void DisableSelectedGameMode()
	{
		if (this.selectedGameMode == null)
		{
			return;
		}
		if (!this.selectedGameMode.IsInitialized)
		{
			return;
		}
		GameModeManager.Logger.Info("Disabling game mode " + TypeUtils.GetReadableTypeName(this.selectedGameMode.GetType()));
		this.selectedGameMode.Dispose();
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x0002693C File Offset: 0x00024B3C
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0002694F File Offset: 0x00024B4F
	private void OnServerStarted(ServerStarted message)
	{
		this.SelectGameMode(message.ServerConfig.gameMode);
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00026963 File Offset: 0x00024B63
	private void OnServerStopped(ServerStopped message)
	{
		this.DisableSelectedGameMode();
		this.DeselectGameMode();
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x00026971 File Offset: 0x00024B71
	private void OnLoadSceneEventCompleted(LoadSceneEventCompleted message)
	{
		this.EnableSelectedGameMode();
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00026979 File Offset: 0x00024B79
	private void OnLevelSpawned(LevelSpawned message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.Level = message.Level;
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x00026995 File Offset: 0x00024B95
	private void OnLevelDespawned(LevelDespawned message)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.Level = null;
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x000269FC File Offset: 0x00024BFC
	protected override void __initializeVariables()
	{
		bool flag = this.ClientConfig == null;
		if (flag)
		{
			throw new Exception("GameModeManager.ClientConfig cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.ClientConfig.Initialize(this);
		base.__nameNetworkVariable(this.ClientConfig, "ClientConfig");
		this.NetworkVariableFields.Add(this.ClientConfig);
		base.__initializeVariables();
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x00026A5F File Offset: 0x00024C5F
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x00026A69 File Offset: 0x00024C69
	protected internal override string __getTypeName()
	{
		return "GameModeManager";
	}

	// Token: 0x040005F3 RID: 1523
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("GameModeManager");

	// Token: 0x040005F4 RID: 1524
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040005F5 RID: 1525
	[Header("References")]
	[SerializeField]
	private ServerManager serverManager;

	// Token: 0x040005F6 RID: 1526
	[SerializeField]
	private GameManager gameManager;

	// Token: 0x040005F7 RID: 1527
	[SerializeField]
	private ChatManager chatManager;

	// Token: 0x040005F8 RID: 1528
	[SerializeField]
	private ReplayManager replayManager;

	// Token: 0x040005F9 RID: 1529
	[SerializeField]
	private VoteManager voteManager;

	// Token: 0x040005FA RID: 1530
	[SerializeField]
	private AudioManager audioManager;

	// Token: 0x040005FB RID: 1531
	[HideInInspector]
	public Level Level;

	// Token: 0x040005FC RID: 1532
	private Dictionary<string, IGameMode> gameModeMap = new Dictionary<string, IGameMode>();

	// Token: 0x040005FD RID: 1533
	private IGameMode selectedGameMode;

	// Token: 0x040005FE RID: 1534
	private readonly NetworkVariable<GameModeClientConfig> ClientConfig = new NetworkVariable<GameModeClientConfig>(default(GameModeClientConfig), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
}
