using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class GameModeManager : NetworkBehaviourSingleton<GameModeManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("GameModeManager");

	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private ServerManager serverManager;

	[SerializeField]
	private GameManager gameManager;

	[SerializeField]
	private ChatManager chatManager;

	[SerializeField]
	private ReplayManager replayManager;

	[SerializeField]
	private VoteManager voteManager;

	[SerializeField]
	private AudioManager audioManager;

	[HideInInspector]
	public Level Level;

	private Dictionary<string, IGameMode> gameModeMap = new Dictionary<string, IGameMode>();

	private IGameMode selectedGameMode;

	private readonly NetworkVariable<GameModeClientConfig> ClientConfig = new NetworkVariable<GameModeClientConfig>();

	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		ClientConfig.Reset();
		base.OnNetworkPreSpawn(ref networkManager);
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
		GlobalStateManager.ResetGameModeClientConfig();
		base.OnNetworkDespawn();
	}

	private void ProcessInitialNetworkVariableValues()
	{
		GlobalStateManager.GameModeClientConfig = ClientConfig.Value;
	}

	private void OnClientConfigValueChanged(GameModeClientConfig oldClientConfig, GameModeClientConfig newClientConfig)
	{
		GlobalStateManager.GameModeClientConfig = newClientConfig;
	}

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		eventListener.Subscribe<LoadSceneEventCompleted>(OnLoadSceneEventCompleted);
		eventListener.Subscribe<LevelSpawned>(OnLevelSpawned);
		eventListener.Subscribe<LevelDespawned>(OnLevelDespawned);
		RegisterGameModes();
		NetworkVariable<GameModeClientConfig> clientConfig = ClientConfig;
		clientConfig.OnValueChanged = (NetworkVariable<GameModeClientConfig>.OnValueChangedDelegate)Delegate.Combine(clientConfig.OnValueChanged, new NetworkVariable<GameModeClientConfig>.OnValueChangedDelegate(OnClientConfigValueChanged));
	}

	private void RegisterGameModes()
	{
		PublicGameMode<PublicGameModeConfig> value = new PublicGameMode<PublicGameModeConfig>("./public_game_mode_config.json", "--publicGameModeConfigPath", "--publicGameModeConfig", "PUCK_PUBLIC_GAME_MODE_CONFIG");
		CompetitiveGameMode<CompetitiveGameModeConfig> value2 = new CompetitiveGameMode<CompetitiveGameModeConfig>("./competitive_game_mode_config.json", "--competitiveGameModeConfigPath", "--competitiveGameModeConfig", "PUCK_COMPETITIVE_GAME_MODE_CONFIG");
		PracticeGameMode<PracticeGameModeConfig> value3 = new PracticeGameMode<PracticeGameModeConfig>("./practice_game_mode_config.json", "--practiceGameModeConfigPath", "--practiceGameModeConfig", "PUCK_PRACTICE_GAME_MODE_CONFIG");
		TutorialGameMode<TutorialGameModeConfig> value4 = new TutorialGameMode<TutorialGameModeConfig>("./tutorial_game_mode_config.json", "--tutorialGameModeConfigPath", "--tutorialGameModeConfig", "PUCK_TUTORIAL_GAME_MODE_CONFIG");
		gameModeMap.Add("public", value);
		gameModeMap.Add("competitive", value2);
		gameModeMap.Add("practice", value3);
		gameModeMap.Add("tutorial", value4);
	}

	private void SelectGameMode(string name)
	{
		if (gameModeMap.ContainsKey(name))
		{
			selectedGameMode = gameModeMap[name];
			Logger.Info("Selected game mode " + TypeUtils.GetReadableTypeName(selectedGameMode.GetType()));
		}
	}

	private void DeselectGameMode()
	{
		selectedGameMode = null;
		Logger.Info("Deselected game mode");
	}

	private void EnableSelectedGameMode()
	{
		if (selectedGameMode != null && !selectedGameMode.IsInitialized)
		{
			Logger.Info("Enabling game mode " + TypeUtils.GetReadableTypeName(selectedGameMode.GetType()));
			if (selectedGameMode.Initialize(Level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
			{
				ClientConfig.Value = selectedGameMode.ClientConfig;
			}
		}
	}

	private void DisableSelectedGameMode()
	{
		if (selectedGameMode != null && selectedGameMode.IsInitialized)
		{
			Logger.Info("Disabling game mode " + TypeUtils.GetReadableTypeName(selectedGameMode.GetType()));
			selectedGameMode.Dispose();
		}
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void OnServerStarted(ServerStarted message)
	{
		SelectGameMode(message.ServerConfig.gameMode);
	}

	private void OnServerStopped(ServerStopped message)
	{
		DisableSelectedGameMode();
		DeselectGameMode();
	}

	private void OnLoadSceneEventCompleted(LoadSceneEventCompleted message)
	{
		EnableSelectedGameMode();
	}

	private void OnLevelSpawned(LevelSpawned message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Level = message.Level;
		}
	}

	private void OnLevelDespawned(LevelDespawned message)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			Level = null;
		}
	}

	protected override void __initializeVariables()
	{
		if (ClientConfig == null)
		{
			throw new Exception("GameModeManager.ClientConfig cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		ClientConfig.Initialize(this);
		__nameNetworkVariable(ClientConfig, "ClientConfig");
		NetworkVariableFields.Add(ClientConfig);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "GameModeManager";
	}
}
