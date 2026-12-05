using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000218 RID: 536
public abstract class BaseGameMode<TConfig> : IGameMode where TConfig : BaseGameModeConfig, new()
{
	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x06001006 RID: 4102 RVA: 0x00024BB3 File Offset: 0x00022DB3
	// (set) Token: 0x06001007 RID: 4103 RVA: 0x00024BBB File Offset: 0x00022DBB
	public bool IsInitialized { get; set; }

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06001008 RID: 4104 RVA: 0x00024BC4 File Offset: 0x00022DC4
	// (set) Token: 0x06001009 RID: 4105 RVA: 0x00024BCC File Offset: 0x00022DCC
	public TConfig Config { get; private set; }

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x0600100A RID: 4106 RVA: 0x00024BD5 File Offset: 0x00022DD5
	// (set) Token: 0x0600100B RID: 4107 RVA: 0x00024BDD File Offset: 0x00022DDD
	private protected ChatCommandRouter ChatCommands { protected get; private set; }

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x0600100C RID: 4108 RVA: 0x00024BE8 File Offset: 0x00022DE8
	public virtual GameModeClientConfig ClientConfig
	{
		get
		{
			return default(GameModeClientConfig);
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x0600100D RID: 4109 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual bool AnnouncePlayers
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x00024C00 File Offset: 0x00022E00
	public BaseGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
	{
		this.Logger = new global::Logger(TypeUtils.GetReadableTypeName(base.GetType()));
		this.defaultConfigFilePath = defaultConfigFilePath;
		this.configFilePathCliArgument = configFilePathCliArgument;
		this.configCliArgument = configCliArgument;
		this.configEnvVariable = configEnvVariable;
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x00024C54 File Offset: 0x00022E54
	public virtual bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (this.IsInitialized)
		{
			return false;
		}
		this.IsInitialized = true;
		this.Level = level;
		this.ServerManager = serverManager;
		this.GameManager = gameManager;
		this.ChatManager = chatManager;
		this.ReplayManager = replayManager;
		this.VoteManager = voteManager;
		this.AudioManager = audioManager;
		this.LoadConfig(this.defaultConfigFilePath, this.configFilePathCliArgument, this.configCliArgument, this.configEnvVariable);
		this.ChatCommands = new ChatCommandRouter(chatManager);
		this.RegisterChatCommands();
		this.SubscribeEvents();
		return true;
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x00024CE0 File Offset: 0x00022EE0
	public virtual bool Dispose()
	{
		if (!this.IsInitialized)
		{
			return false;
		}
		this.IsInitialized = false;
		this.Level = null;
		this.GameManager = null;
		this.ChatManager = null;
		this.ReplayManager = null;
		this.VoteManager = null;
		this.AudioManager = null;
		this.ChatCommands = null;
		this.eventListener.Dispose();
		return true;
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x00024D3C File Offset: 0x00022F3C
	private void SubscribeEvents()
	{
		this.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(this.OnGameStateChanged));
		this.eventListener.Subscribe<PlayerSpawned>(new Action<PlayerSpawned>(this.OnPlayerSpawned));
		this.eventListener.Subscribe<PlayerDespawned>(new Action<PlayerDespawned>(this.OnPlayerDespawned));
		this.eventListener.Subscribe<PlayerGameStateChanged>(new Action<PlayerGameStateChanged>(this.OnPlayerGameStateChanged));
		this.eventListener.Subscribe<PlayerPositionChanged>(new Action<PlayerPositionChanged>(this.OnPlayerPositionChanged));
		this.eventListener.Subscribe<GoalScored>(new Action<GoalScored>(this.OnGoalScored));
		this.eventListener.Subscribe<PlayerEnterZone>(new Action<PlayerEnterZone>(this.OnPlayerEnterZone));
		this.eventListener.Subscribe<PlayerExitZone>(new Action<PlayerExitZone>(this.OnPlayerExitZone));
		this.eventListener.Subscribe<PlayerBodyDespawned>(new Action<PlayerBodyDespawned>(this.OnPlayerBodyDespawned));
		this.eventListener.Subscribe<PuckDespawned>(new Action<PuckDespawned>(this.OnPuckDespawned));
		this.eventListener.Subscribe<ServerDataChanged>(new Action<ServerDataChanged>(this.OnServerDataChanged));
		this.eventListener.Subscribe<ServerAuthenticationPhaseChanged>(new Action<ServerAuthenticationPhaseChanged>(this.OnServerAuthenticationPhaseChanged));
		this.eventListener.Subscribe<ServerMatchCreateResponded>(new Action<ServerMatchCreateResponded>(this.OnServerMatchCreateResponded));
		this.eventListener.Subscribe<ServerMatchStartResponded>(new Action<ServerMatchStartResponded>(this.OnServerMatchStartResponded));
		this.eventListener.Subscribe<ServerMatchEndResponded>(new Action<ServerMatchEndResponded>(this.OnServerMatchEndResponded));
		this.eventListener.Subscribe<ServerMatchCancelResponded>(new Action<ServerMatchCancelResponded>(this.OnServerMatchCancelResponded));
		this.eventListener.Subscribe<PhaseExpired>(new Action<PhaseExpired>(this.OnPhaseExpired));
		this.eventListener.Subscribe<PuckEnterGoal>(new Action<PuckEnterGoal>(this.OnPuckEnterGoal));
		this.eventListener.Subscribe<PuckTouched>(new Action<PuckTouched>(this.OnPuckTouched));
		this.eventListener.Subscribe<PuckReleased>(new Action<PuckReleased>(this.OnPuckReleased));
		this.eventListener.Subscribe<PuckControlGained>(new Action<PuckControlGained>(this.OnPuckControlGained));
		this.eventListener.Subscribe<PuckControlLost>(new Action<PuckControlLost>(this.OnPuckControlLost));
		this.eventListener.Subscribe<PuckShooterFired>(new Action<PuckShooterFired>(this.OnPuckShooterFired));
		this.eventListener.Subscribe<PlayerBodyTackled>(new Action<PlayerBodyTackled>(this.OnPlayerBodyTackled));
		this.eventListener.Subscribe<PlayerTeamSelectRequested>(new Action<PlayerTeamSelectRequested>(this.OnPlayerTeamSelectRequested));
		this.eventListener.Subscribe<PlayerTeamChangeRequested>(new Action<PlayerTeamChangeRequested>(this.OnPlayerTeamChangeRequested));
		this.eventListener.Subscribe<PlayerPositionSelectRequested>(new Action<PlayerPositionSelectRequested>(this.OnPlayerPositionSelectRequested));
		this.eventListener.Subscribe<PlayerPuckRespawnRequested>(new Action<PlayerPuckRespawnRequested>(this.OnPlayerPuckRespawnRequested));
		this.eventListener.Subscribe<PlayerOwnPropSpawnRequested>(new Action<PlayerOwnPropSpawnRequested>(this.OnPlayerOwnPropSpawnRequested));
		this.eventListener.Subscribe<PlayerOwnPropDespawnRequested>(new Action<PlayerOwnPropDespawnRequested>(this.OnPlayerOwnPropDespawnRequested));
		this.eventListener.Subscribe<PlayerOwnPropKindDespawnRequested>(new Action<PlayerOwnPropKindDespawnRequested>(this.OnPlayerOwnPropKindDespawnRequested));
		this.eventListener.Subscribe<PlayerPositionClaimRequested>(new Action<PlayerPositionClaimRequested>(this.OnPlayerPositionClaimRequested));
		this.eventListener.Subscribe<PlayerHandednessChangeRequested>(new Action<PlayerHandednessChangeRequested>(this.OnPlayerHandednessChangeRequested));
		this.eventListener.Subscribe<PlayerIsPatreonLevelHiddenChangeRequested>(new Action<PlayerIsPatreonLevelHiddenChangeRequested>(this.OnPlayerIsPatreonLevelHiddenChangeRequested));
		this.eventListener.Subscribe<PlayerIsAdminLevelHiddenChangeRequested>(new Action<PlayerIsAdminLevelHiddenChangeRequested>(this.OnPlayerIsAdminLevelHiddenChangeRequested));
		this.eventListener.Subscribe<PlayerUIScreenReceived>(new Action<PlayerUIScreenReceived>(this.OnPlayerUIScreenReceived));
		this.eventListener.Subscribe<PlayerTutorialLessonSkipRequested>(new Action<PlayerTutorialLessonSkipRequested>(this.OnPlayerTutorialLessonSkipRequested));
		this.eventListener.Subscribe<PlayerTutorialContinueReceived>(new Action<PlayerTutorialContinueReceived>(this.OnPlayerTutorialContinueReceived));
		this.eventListener.Subscribe<PlayerForfeitRequested>(new Action<PlayerForfeitRequested>(this.OnPlayerForfeitRequested));
		this.eventListener.Subscribe<PlayerVoteKickRequested>(new Action<PlayerVoteKickRequested>(this.OnPlayerVoteKickRequested));
		this.eventListener.Subscribe<PlayerKickRequested>(new Action<PlayerKickRequested>(this.OnPlayerKickRequested));
		this.eventListener.Subscribe<PlayerBanRequested>(new Action<PlayerBanRequested>(this.OnPlayerBanRequested));
		this.eventListener.Subscribe<PlayerVoteCastRequested>(new Action<PlayerVoteCastRequested>(this.OnPlayerVoteCastRequested));
		this.eventListener.Subscribe<VoteStarted>(new Action<VoteStarted>(this.OnVoteStarted));
		this.eventListener.Subscribe<VoteBallotAdded>(new Action<VoteBallotAdded>(this.OnVoteBallotAdded));
		this.eventListener.Subscribe<VoteEnded>(new Action<VoteEnded>(this.OnVoteEnded));
		this.eventListener.Subscribe<ChatCommandReceived>(new Action<ChatCommandReceived>(this.OnChatCommandReceived));
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x00025184 File Offset: 0x00023384
	private void LoadConfig(string defaultFilePath, string filePathCliArgument = null, string cliArgument = null, string envVariable = null)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(envVariable);
		string commandLineArgument = CommandLineUtils.GetCommandLineArgument(cliArgument, null);
		if (!string.IsNullOrEmpty(commandLineArgument))
		{
			this.Logger.Info("Deserializing config from CLI argument (" + cliArgument + ")");
			this.Config = ConfigUtils.LoadConfigFromSerializedString<TConfig>(commandLineArgument, "serialized string");
		}
		else if (!string.IsNullOrEmpty(environmentVariable))
		{
			this.Logger.Info("Deserializing config from environment variable (" + envVariable + ")");
			this.Config = ConfigUtils.LoadConfigFromSerializedString<TConfig>(environmentVariable, "serialized string");
		}
		else
		{
			string text = CommandLineUtils.GetCommandLineArgument(filePathCliArgument, null) ?? defaultFilePath;
			this.Logger.Info("Deserializing config from file (" + text + ")");
			this.Config = ConfigUtils.LoadConfigFromFile<TConfig>(text, true, true);
		}
		if (this.Config == null)
		{
			this.Logger.Error("Game mode config is invalid (see the error above), falling back to default " + typeof(!0).Name);
			this.Config = Activator.CreateInstance<TConfig>();
		}
		this.HandleConfigLoaded();
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x00025288 File Offset: 0x00023488
	protected virtual void ScoreGoal(PlayerTeam byTeam, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer, Puck puck)
	{
		NetworkObjectReference goalPlayerNetworkObjectReference = new NetworkObjectReference((goalPlayer != null) ? goalPlayer.NetworkObject : null);
		NetworkObjectReference assistPlayerNetworkObjectReference = new NetworkObjectReference((assistPlayer != null) ? assistPlayer.NetworkObject : null);
		NetworkObjectReference secondAssistPlayerNetworkObjectReference = new NetworkObjectReference((secondAssistPlayer != null) ? secondAssistPlayer.NetworkObject : null);
		NetworkObjectReference puckNetworkObjectReference = new NetworkObjectReference((puck != null) ? puck.NetworkObject : null);
		this.GameManager.Server_NotifyGoalScoredRpc(byTeam, goalPlayerNetworkObjectReference, assistPlayerNetworkObjectReference, secondAssistPlayerNetworkObjectReference, puckNetworkObjectReference);
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleConfigLoaded()
	{
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x000252F5 File Offset: 0x000234F5
	protected virtual void HandleGameStateChanged(GameState oldGameState, GameState newGameState)
	{
		if (oldGameState.Phase != newGameState.Phase)
		{
			this.HandleGamePhaseEnded(oldGameState.Phase);
			this.HandleGamePhaseStarted(newGameState.Phase);
		}
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x00025320 File Offset: 0x00023520
	protected virtual void HandleGamePhaseTimedOut(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			this.HandleWarmupTimedOut();
			return;
		case GamePhase.PreGame:
			this.HandlePreGameTimedOut();
			return;
		case GamePhase.FaceOff:
			this.HandleFaceOffTimedOut();
			return;
		case GamePhase.Play:
			this.HandlePlayTimedOut();
			return;
		case GamePhase.BlueScore:
			this.HandleBlueScoreTimedOut();
			return;
		case GamePhase.RedScore:
			this.HandleRedScoreTimedOut();
			return;
		case GamePhase.Replay:
			this.HandleReplayTimedOut();
			return;
		case GamePhase.Intermission:
			this.HandleIntermissionTimedOut();
			return;
		case GamePhase.GameOver:
			this.HandleGameOverTimedOut();
			return;
		case GamePhase.PostGame:
			this.HandlePostGameTimedOut();
			return;
		default:
			return;
		}
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleWarmupTimedOut()
	{
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePreGameTimedOut()
	{
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleFaceOffTimedOut()
	{
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleBlueScoreTimedOut()
	{
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleRedScoreTimedOut()
	{
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleReplayTimedOut()
	{
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleIntermissionTimedOut()
	{
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayTimedOut()
	{
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleGameOverTimedOut()
	{
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePostGameTimedOut()
	{
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x000253A4 File Offset: 0x000235A4
	protected virtual void HandleGamePhaseStarted(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			this.HandleWarmupStarted();
			return;
		case GamePhase.PreGame:
			this.HandlePreGameStarted();
			return;
		case GamePhase.FaceOff:
			this.HandleFaceOffStarted();
			return;
		case GamePhase.Play:
			this.HandlePlayStarted();
			return;
		case GamePhase.BlueScore:
			this.HandleBlueScoreStarted();
			return;
		case GamePhase.RedScore:
			this.HandleRedScoreStarted();
			return;
		case GamePhase.Replay:
			this.HandleReplayStarted();
			return;
		case GamePhase.Intermission:
			this.HandleIntermissionStarted();
			return;
		case GamePhase.GameOver:
			this.HandleGameOverStarted();
			return;
		case GamePhase.PostGame:
			this.HandlePostGameStarted();
			return;
		default:
			return;
		}
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleWarmupStarted()
	{
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePreGameStarted()
	{
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleFaceOffStarted()
	{
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleBlueScoreStarted()
	{
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleRedScoreStarted()
	{
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleReplayStarted()
	{
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleIntermissionStarted()
	{
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayStarted()
	{
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleGameOverStarted()
	{
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePostGameStarted()
	{
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00025428 File Offset: 0x00023628
	protected virtual void HandleGamePhaseEnded(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			this.HandleWarmupEnded();
			return;
		case GamePhase.PreGame:
			this.HandlePreGameEnded();
			return;
		case GamePhase.FaceOff:
			this.HandleFaceOffEnded();
			return;
		case GamePhase.Play:
			this.HandlePlayEnded();
			return;
		case GamePhase.BlueScore:
			this.HandleBlueScoreEnded();
			return;
		case GamePhase.RedScore:
			this.HandleRedScoreEnded();
			return;
		case GamePhase.Replay:
			this.HandleReplayEnded();
			return;
		case GamePhase.Intermission:
			this.HandleIntermissionEnded();
			return;
		case GamePhase.GameOver:
			this.HandleGameOverEnded();
			return;
		case GamePhase.PostGame:
			this.HandlePostGameEnded();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleWarmupEnded()
	{
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePreGameEnded()
	{
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleFaceOffEnded()
	{
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleBlueScoreEnded()
	{
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleRedScoreEnded()
	{
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleReplayEnded()
	{
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleIntermissionEnded()
	{
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayEnded()
	{
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleGameOverEnded()
	{
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePostGameEnded()
	{
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x000254AB File Offset: 0x000236AB
	protected virtual void HandlePlayerJoined(Player player)
	{
		if (!this.AnnouncePlayers)
		{
			return;
		}
		this.ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetTaggedUsername(player) + " has joined the server", "#b8b8b8");
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x000254D6 File Offset: 0x000236D6
	protected virtual void HandlePlayerLeft(Player player)
	{
		if (!this.AnnouncePlayers)
		{
			return;
		}
		this.ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetTaggedUsername(player) + " has left the server", "#b8b8b8");
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x00025504 File Offset: 0x00023704
	protected virtual void HandlePlayerGameStateChanged(Player player, PlayerGameState oldGameState, PlayerGameState newGameState)
	{
		if (oldGameState.Phase != newGameState.Phase)
		{
			this.HandlePlayerPhaseChanged(player, oldGameState.Phase, newGameState.Phase);
		}
		if (oldGameState.Team != newGameState.Team)
		{
			this.HandlePlayerTeamChanged(player, oldGameState.Team, newGameState.Team);
		}
		if (oldGameState.Role != newGameState.Role)
		{
			this.HandlePlayerRoleChanged(player, oldGameState.Role, newGameState.Role);
		}
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerPhaseChanged(Player player, PlayerPhase oldPlayerPhase, PlayerPhase newPlayerPhase)
	{
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x00025574 File Offset: 0x00023774
	protected virtual void HandlePlayerTeamChanged(Player player, PlayerTeam oldPlayerTeam, PlayerTeam newPlayerTeam)
	{
		if (!this.AnnouncePlayers || newPlayerTeam == PlayerTeam.None || newPlayerTeam == PlayerTeam.Spectator)
		{
			return;
		}
		string str = PlayerUtils.WrapInTeamColor(newPlayerTeam.ToString(), newPlayerTeam);
		this.ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetTaggedUsername(player) + " joined team " + str, "#b8b8b8");
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerRoleChanged(Player player, PlayerRole oldPlayerRole, PlayerRole newPlayerRole)
	{
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerPositionChanged(Player player, PlayerPosition oldPlayerPosition, PlayerPosition newPlayerPosition)
	{
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleGoalScored(PlayerTeam byTeam, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer, Puck puck)
	{
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckTouched(Puck puck, Player player, bool isStick)
	{
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckReleased(Puck puck, Player player, bool isStick, Vector3 position, Vector3 velocity, float releasedAt)
	{
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckControlGained(Puck puck, Player player)
	{
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckControlLost(Puck puck, Player player, PuckControlLossReason reason)
	{
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckDespawned(Puck puck)
	{
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerBodyTackled(PlayerBody playerBody, PlayerBody targetPlayerBody)
	{
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerEnterZone(Zone zone, PlayerBody playerBody)
	{
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerExitZone(Zone zone, PlayerBody playerBody)
	{
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerBodyDespawned(PlayerBody playerBody)
	{
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleServerDataChanged(ServerData oldServerData, ServerData newServerData)
	{
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleServerAuthenticationPhaseChanged(AuthenticationPhase oldAuthenticationPhase, AuthenticationPhase newAuthenticationPhase)
	{
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleServerMatchCreateResponded(ServerMatchCreateRequest request, ServerMatchCreateResponse response)
	{
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleServerMatchStartResponded(ServerMatchStartRequest request, ServerMatchStartResponse response)
	{
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleServerMatchEndResponded(ServerMatchEndRequest request, ServerMatchEndResponse response)
	{
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleServerMatchCancelResponded(ServerMatchCancelRequest request, ServerMatchCancelResponse response)
	{
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerTeamSelectRequested(Player player)
	{
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerTeamChangeRequested(Player player, PlayerTeam team)
	{
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerPositionSelectRequested(Player player)
	{
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerPuckRespawnRequested(Player player, PuckSpawnLocation location)
	{
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerOwnPropSpawnRequested(Player player, PropType type)
	{
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerOwnPropDespawnRequested(Player player, Prop prop)
	{
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerOwnPropKindDespawnRequested(Player player, PropType type)
	{
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerPositionClaimRequested(Player player, PlayerPosition position)
	{
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x000255C6 File Offset: 0x000237C6
	protected virtual void HandlePlayerHandednessChangeRequested(Player player, PlayerHandedness handedness)
	{
		player.Server_SetHandedness(handedness);
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x000255CF File Offset: 0x000237CF
	protected virtual void HandlePlayerIsPatreonLevelHiddenChangeRequested(Player player, bool isPatreonLevelHidden)
	{
		player.Server_SetIsPatreonLevelHidden(isPatreonLevelHidden);
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x000255D8 File Offset: 0x000237D8
	protected virtual void HandlePlayerIsAdminLevelHiddenChangeRequested(Player player, bool isAdminLevelHidden)
	{
		player.Server_SetIsAdminLevelHidden(isAdminLevelHidden);
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerUIScreenReceived(Player player, UIScreen screen)
	{
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerTutorialLessonSkipRequested(Player player)
	{
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerTutorialContinueReceived(Player player, int lessonIndex, int objectiveIndex)
	{
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerForfeitRequested(Player player)
	{
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerVoteKickRequested(Player player, Player targetPlayer)
	{
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerKickRequested(Player player, Player targetPlayer)
	{
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePlayerBanRequested(Player player, Player targetPlayer)
	{
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x000255E1 File Offset: 0x000237E1
	protected virtual void HandlePlayerVoteCastRequested(Player player, int voteId, bool inFavour)
	{
		this.CastVote(player, voteId, inFavour);
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x000255EC File Offset: 0x000237EC
	protected virtual void HandleVoteStarted(VoteState vote)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(vote.SteamId.ToString());
		if (!playerBySteamId)
		{
			return;
		}
		string coloredUsername = PlayerUtils.GetColoredUsername(playerBySteamId);
		this.SendVoteChatMessage(vote, string.Format("{0} vote started by {1} ({2})", vote.Title, coloredUsername, vote.Description));
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x0002564C File Offset: 0x0002384C
	protected virtual void HandleVoteBallotAdded(VoteState vote, VoteVoter voter)
	{
		int num = VoteRegistry.CountBallots(vote.Id, VoteBallot.InFavour);
		int requiredVotes = VoteRegistry.GetRequiredVotes(vote.Id);
		if (voter.Ballot != VoteBallot.InFavour || voter.SteamId == vote.SteamId || num >= requiredVotes)
		{
			return;
		}
		this.SendVoteChatMessage(vote, string.Format("{0} vote progressed {1}/{2}", vote.Title, num, requiredVotes));
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x000256C0 File Offset: 0x000238C0
	protected virtual void HandleVoteEnded(VoteState vote)
	{
		if (PlayerRegistry.GetPlayerBySteamId(vote.SteamId.ToString()))
		{
			this.SendVoteChatMessage(vote, string.Format("{0} vote {1}", vote.Title, vote.Outcome.ToString().ToLowerInvariant()));
		}
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x00025720 File Offset: 0x00023920
	private void SendVoteChatMessage(VoteState vote, string message)
	{
		List<ulong> list = new List<ulong>();
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			if (vote.IncludesTeam(players[i].Team))
			{
				list.Add(players[i].OwnerClientId);
			}
		}
		if (list.Count > 0)
		{
			this.ChatManager.Server_SendChatMessage(message, "#e67e22", list.ToArray());
		}
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x00025794 File Offset: 0x00023994
	protected void CastOrStartVote(Player player, VoteProposal proposal)
	{
		VoteState voteState;
		if (VoteRegistry.TryGetTeamVoteByName(proposal.Name, player.Team, out voteState))
		{
			this.CastVote(player, voteState.Id, true);
			return;
		}
		this.SendVoteCastError(player, this.VoteManager.Server_StartVote(player, proposal));
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x000257DA File Offset: 0x000239DA
	protected void CastVote(Player player, int voteId, bool inFavour = true)
	{
		this.SendVoteCastError(player, this.VoteManager.Server_CastVote(voteId, player, inFavour));
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x000257F1 File Offset: 0x000239F1
	private void SendVoteCastError(Player player, VoteCastResult result)
	{
		if (result == VoteCastResult.AlreadyVoted)
		{
			this.Server_SendErrorMessage(player, "You have already voted");
			return;
		}
		if (result == VoteCastResult.VoteNotFound)
		{
			this.Server_SendErrorMessage(player, "This vote has ended");
			return;
		}
		if (result != VoteCastResult.Cast)
		{
			this.Server_SendErrorMessage(player, "You can't take part in this vote");
		}
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x00025824 File Offset: 0x00023A24
	protected virtual void RegisterChatCommands()
	{
		this.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/help"
		}, "", "List the commands available to you", new Action<Player, string[]>(this.ChatCommands.SendHelp), PlayerPermission.Everyone, 0));
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x00025861 File Offset: 0x00023A61
	protected void Server_SendErrorMessage(Player player, string message)
	{
		this.ChatManager.Server_SendErrorMessage(message, player.OwnerClientId);
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x00025875 File Offset: 0x00023A75
	private void OnGameStateChanged(GameStateChanged message)
	{
		this.HandleGameStateChanged(message.OldGameState, message.NewGameState);
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x0002588C File Offset: 0x00023A8C
	private void OnPlayerSpawned(PlayerSpawned message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerJoined(player);
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x000258B4 File Offset: 0x00023AB4
	private void OnPlayerDespawned(PlayerDespawned message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerLeft(player);
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x000258DC File Offset: 0x00023ADC
	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerGameStateChanged(player, message.OldGameState, message.NewGameState);
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x00025910 File Offset: 0x00023B10
	private void OnPlayerPositionChanged(PlayerPositionChanged message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerPositionChanged(player, message.OldPlayerPosition, message.NewPlayerPosition);
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x00025943 File Offset: 0x00023B43
	private void OnGoalScored(GoalScored message)
	{
		this.HandleGoalScored(message.ByTeam, message.GoalPlayer, message.AssistPlayer, message.SecondAssistPlayer, message.Puck);
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x0002596E File Offset: 0x00023B6E
	private void OnPhaseExpired(PhaseExpired message)
	{
		this.HandleGamePhaseTimedOut(message.Phase);
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x0002597D File Offset: 0x00023B7D
	private void OnPuckEnterGoal(PuckEnterGoal message)
	{
		this.HandlePuckEnterGoal(message.Team, message.Puck);
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00025994 File Offset: 0x00023B94
	private void OnPuckTouched(PuckTouched message)
	{
		if (message.Puck.IsReplay || !message.Player || message.Player.IsReplay)
		{
			return;
		}
		this.HandlePuckTouched(message.Puck, message.Player, message.IsStick);
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x000259E8 File Offset: 0x00023BE8
	private void OnPuckReleased(PuckReleased message)
	{
		if (message.Puck.IsReplay || !message.Player || message.Player.IsReplay)
		{
			return;
		}
		this.HandlePuckReleased(message.Puck, message.Player, message.IsStick, message.Position, message.Velocity, message.ReleasedAt);
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00025A50 File Offset: 0x00023C50
	private void OnPuckControlGained(PuckControlGained message)
	{
		if (message.Puck.IsReplay || message.Player.IsReplay)
		{
			return;
		}
		this.HandlePuckControlGained(message.Puck, message.Player);
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00025A83 File Offset: 0x00023C83
	private void OnPuckControlLost(PuckControlLost message)
	{
		if (message.Puck.IsReplay)
		{
			return;
		}
		this.HandlePuckControlLost(message.Puck, message.Player, message.Reason);
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00025AAF File Offset: 0x00023CAF
	private void OnPuckShooterFired(PuckShooterFired message)
	{
		this.HandlePuckShooterFired(message.PuckShooter, message.Puck);
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00025AC5 File Offset: 0x00023CC5
	private void OnPuckDespawned(PuckDespawned message)
	{
		this.HandlePuckDespawned(message.Puck);
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00025AD4 File Offset: 0x00023CD4
	private void OnPlayerBodyTackled(PlayerBodyTackled message)
	{
		Player player = message.PlayerBody.Player;
		Player player2 = message.TargetPlayerBody.Player;
		if (!player || !player2 || player.IsReplay || player2.IsReplay)
		{
			return;
		}
		this.HandlePlayerBodyTackled(message.PlayerBody, message.TargetPlayerBody);
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x00025B30 File Offset: 0x00023D30
	private void OnPlayerEnterZone(PlayerEnterZone message)
	{
		this.HandlePlayerEnterZone(message.Zone, message.PlayerBody);
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x00025B46 File Offset: 0x00023D46
	private void OnPlayerExitZone(PlayerExitZone message)
	{
		this.HandlePlayerExitZone(message.Zone, message.PlayerBody);
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x00025B5C File Offset: 0x00023D5C
	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		this.HandlePlayerBodyDespawned(message.PlayerBody);
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00025B6B File Offset: 0x00023D6B
	private void OnServerDataChanged(ServerDataChanged message)
	{
		this.HandleServerDataChanged(message.OldServerData, message.NewServerData);
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00025B81 File Offset: 0x00023D81
	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		this.HandleServerAuthenticationPhaseChanged(message.OldAuthenticationPhase, message.NewAuthenticationPhase);
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00025B97 File Offset: 0x00023D97
	private void OnServerMatchCreateResponded(ServerMatchCreateResponded message)
	{
		this.HandleServerMatchCreateResponded(message.Request, message.Response);
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00025BAD File Offset: 0x00023DAD
	private void OnServerMatchStartResponded(ServerMatchStartResponded message)
	{
		this.HandleServerMatchStartResponded(message.Request, message.Response);
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x00025BC3 File Offset: 0x00023DC3
	private void OnServerMatchEndResponded(ServerMatchEndResponded message)
	{
		this.HandleServerMatchEndResponded(message.Request, message.Response);
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00025BD9 File Offset: 0x00023DD9
	private void OnServerMatchCancelResponded(ServerMatchCancelResponded message)
	{
		this.HandleServerMatchCancelResponded(message.Request, message.Response);
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00025BF0 File Offset: 0x00023DF0
	private void OnPlayerTeamSelectRequested(PlayerTeamSelectRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerTeamSelectRequested(player);
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00025C18 File Offset: 0x00023E18
	private void OnPlayerTeamChangeRequested(PlayerTeamChangeRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerTeamChangeRequested(player, message.Team);
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00025C44 File Offset: 0x00023E44
	private void OnPlayerPositionSelectRequested(PlayerPositionSelectRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerPositionSelectRequested(player);
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x00025C6C File Offset: 0x00023E6C
	private void OnPlayerPuckRespawnRequested(PlayerPuckRespawnRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerPuckRespawnRequested(player, message.Location);
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00025C98 File Offset: 0x00023E98
	private void OnPlayerOwnPropSpawnRequested(PlayerOwnPropSpawnRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerOwnPropSpawnRequested(player, message.Type);
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x00025CC4 File Offset: 0x00023EC4
	private void OnPlayerOwnPropDespawnRequested(PlayerOwnPropDespawnRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerOwnPropDespawnRequested(player, message.Prop);
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00025CF0 File Offset: 0x00023EF0
	private void OnPlayerOwnPropKindDespawnRequested(PlayerOwnPropKindDespawnRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerOwnPropKindDespawnRequested(player, message.Type);
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00025D1C File Offset: 0x00023F1C
	private void OnPlayerPositionClaimRequested(PlayerPositionClaimRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerPositionClaimRequested(player, message.PlayerPosition);
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x00025D48 File Offset: 0x00023F48
	private void OnPlayerHandednessChangeRequested(PlayerHandednessChangeRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerHandednessChangeRequested(player, message.Handedness);
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x00025D74 File Offset: 0x00023F74
	private void OnPlayerIsPatreonLevelHiddenChangeRequested(PlayerIsPatreonLevelHiddenChangeRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerIsPatreonLevelHiddenChangeRequested(player, message.IsPatreonLevelHidden);
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00025DA0 File Offset: 0x00023FA0
	private void OnPlayerIsAdminLevelHiddenChangeRequested(PlayerIsAdminLevelHiddenChangeRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerIsAdminLevelHiddenChangeRequested(player, message.IsAdminLevelHidden);
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x00025DCC File Offset: 0x00023FCC
	private void OnPlayerUIScreenReceived(PlayerUIScreenReceived message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerUIScreenReceived(player, message.Screen);
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00025DF8 File Offset: 0x00023FF8
	private void OnPlayerTutorialLessonSkipRequested(PlayerTutorialLessonSkipRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerTutorialLessonSkipRequested(player);
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00025E20 File Offset: 0x00024020
	private void OnPlayerTutorialContinueReceived(PlayerTutorialContinueReceived message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerTutorialContinueReceived(player, message.LessonIndex, message.ObjectiveIndex);
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00025E54 File Offset: 0x00024054
	private void OnPlayerForfeitRequested(PlayerForfeitRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerForfeitRequested(player);
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x00025E7C File Offset: 0x0002407C
	private void OnPlayerVoteKickRequested(PlayerVoteKickRequested message)
	{
		Player player = message.Player;
		Player targetPlayer = message.TargetPlayer;
		if (player.IsReplay || (targetPlayer && targetPlayer.IsReplay))
		{
			return;
		}
		this.HandlePlayerVoteKickRequested(player, targetPlayer);
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00025EBC File Offset: 0x000240BC
	private void OnPlayerKickRequested(PlayerKickRequested message)
	{
		if (message.Player.IsReplay || !message.TargetPlayer || message.TargetPlayer.IsReplay)
		{
			return;
		}
		this.HandlePlayerKickRequested(message.Player, message.TargetPlayer);
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00025F08 File Offset: 0x00024108
	private void OnPlayerBanRequested(PlayerBanRequested message)
	{
		if (message.Player.IsReplay || !message.TargetPlayer || message.TargetPlayer.IsReplay)
		{
			return;
		}
		this.HandlePlayerBanRequested(message.Player, message.TargetPlayer);
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00025F54 File Offset: 0x00024154
	private void OnPlayerVoteCastRequested(PlayerVoteCastRequested message)
	{
		Player player = message.Player;
		if (player.IsReplay)
		{
			return;
		}
		this.HandlePlayerVoteCastRequested(player, message.VoteId, message.InFavour);
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x00025F87 File Offset: 0x00024187
	private void OnVoteStarted(VoteStarted message)
	{
		this.HandleVoteStarted(message.Vote);
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00025F96 File Offset: 0x00024196
	private void OnVoteBallotAdded(VoteBallotAdded message)
	{
		this.HandleVoteBallotAdded(message.Vote, message.Voter);
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00025FAC File Offset: 0x000241AC
	private void OnVoteEnded(VoteEnded message)
	{
		this.HandleVoteEnded(message.Vote);
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x00025FBC File Offset: 0x000241BC
	private void OnChatCommandReceived(ChatCommandReceived message)
	{
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(message.ClientId);
		if (playerByClientId != null)
		{
			this.ChatCommands.Route(playerByClientId, message.Command, message.Args);
		}
	}

	// Token: 0x040005D7 RID: 1495
	protected readonly global::Logger Logger;

	// Token: 0x040005D9 RID: 1497
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040005DA RID: 1498
	public Level Level;

	// Token: 0x040005DB RID: 1499
	public ServerManager ServerManager;

	// Token: 0x040005DC RID: 1500
	public GameManager GameManager;

	// Token: 0x040005DD RID: 1501
	public ChatManager ChatManager;

	// Token: 0x040005DE RID: 1502
	public ReplayManager ReplayManager;

	// Token: 0x040005DF RID: 1503
	public VoteManager VoteManager;

	// Token: 0x040005E0 RID: 1504
	public AudioManager AudioManager;

	// Token: 0x040005E3 RID: 1507
	private string defaultConfigFilePath;

	// Token: 0x040005E4 RID: 1508
	private string configFilePathCliArgument;

	// Token: 0x040005E5 RID: 1509
	private string configCliArgument;

	// Token: 0x040005E6 RID: 1510
	private string configEnvVariable;
}
