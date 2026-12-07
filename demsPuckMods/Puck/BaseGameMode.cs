using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public abstract class BaseGameMode<TConfig> : IGameMode where TConfig : BaseGameModeConfig, new()
{
	protected readonly Logger Logger;

	private readonly EventListener eventListener = new EventListener();

	public Level Level;

	public ServerManager ServerManager;

	public GameManager GameManager;

	public ChatManager ChatManager;

	public ReplayManager ReplayManager;

	public VoteManager VoteManager;

	public AudioManager AudioManager;

	private string defaultConfigFilePath;

	private string configFilePathCliArgument;

	private string configCliArgument;

	private string configEnvVariable;

	public bool IsInitialized { get; set; }

	public TConfig Config { get; private set; }

	protected ChatCommandRouter ChatCommands { get; private set; }

	public virtual GameModeClientConfig ClientConfig => default(GameModeClientConfig);

	protected virtual bool AnnouncePlayers => true;

	public BaseGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
	{
		Logger = new Logger(TypeUtils.GetReadableTypeName(GetType()));
		this.defaultConfigFilePath = defaultConfigFilePath;
		this.configFilePathCliArgument = configFilePathCliArgument;
		this.configCliArgument = configCliArgument;
		this.configEnvVariable = configEnvVariable;
	}

	public virtual bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (IsInitialized)
		{
			return false;
		}
		IsInitialized = true;
		Level = level;
		ServerManager = serverManager;
		GameManager = gameManager;
		ChatManager = chatManager;
		ReplayManager = replayManager;
		VoteManager = voteManager;
		AudioManager = audioManager;
		LoadConfig(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable);
		ChatCommands = new ChatCommandRouter(chatManager);
		RegisterChatCommands();
		SubscribeEvents();
		return true;
	}

	public virtual bool Dispose()
	{
		if (!IsInitialized)
		{
			return false;
		}
		IsInitialized = false;
		Level = null;
		GameManager = null;
		ChatManager = null;
		ReplayManager = null;
		VoteManager = null;
		AudioManager = null;
		ChatCommands = null;
		eventListener.Dispose();
		return true;
	}

	private void SubscribeEvents()
	{
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
		eventListener.Subscribe<PlayerSpawned>(OnPlayerSpawned);
		eventListener.Subscribe<PlayerDespawned>(OnPlayerDespawned);
		eventListener.Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		eventListener.Subscribe<PlayerPositionChanged>(OnPlayerPositionChanged);
		eventListener.Subscribe<GoalScored>(OnGoalScored);
		eventListener.Subscribe<PlayerEnterZone>(OnPlayerEnterZone);
		eventListener.Subscribe<PlayerExitZone>(OnPlayerExitZone);
		eventListener.Subscribe<PlayerBodyDespawned>(OnPlayerBodyDespawned);
		eventListener.Subscribe<PuckDespawned>(OnPuckDespawned);
		eventListener.Subscribe<ServerDataChanged>(OnServerDataChanged);
		eventListener.Subscribe<ServerAuthenticationPhaseChanged>(OnServerAuthenticationPhaseChanged);
		eventListener.Subscribe<ServerMatchCreateResponded>(OnServerMatchCreateResponded);
		eventListener.Subscribe<ServerMatchStartResponded>(OnServerMatchStartResponded);
		eventListener.Subscribe<ServerMatchEndResponded>(OnServerMatchEndResponded);
		eventListener.Subscribe<ServerMatchCancelResponded>(OnServerMatchCancelResponded);
		eventListener.Subscribe<PhaseExpired>(OnPhaseExpired);
		eventListener.Subscribe<PuckEnterGoal>(OnPuckEnterGoal);
		eventListener.Subscribe<PuckTouched>(OnPuckTouched);
		eventListener.Subscribe<PuckReleased>(OnPuckReleased);
		eventListener.Subscribe<PuckControlGained>(OnPuckControlGained);
		eventListener.Subscribe<PuckControlLost>(OnPuckControlLost);
		eventListener.Subscribe<PuckShooterFired>(OnPuckShooterFired);
		eventListener.Subscribe<PlayerBodyTackled>(OnPlayerBodyTackled);
		eventListener.Subscribe<PlayerTeamSelectRequested>(OnPlayerTeamSelectRequested);
		eventListener.Subscribe<PlayerTeamChangeRequested>(OnPlayerTeamChangeRequested);
		eventListener.Subscribe<PlayerPositionSelectRequested>(OnPlayerPositionSelectRequested);
		eventListener.Subscribe<PlayerPuckRespawnRequested>(OnPlayerPuckRespawnRequested);
		eventListener.Subscribe<PlayerOwnPropSpawnRequested>(OnPlayerOwnPropSpawnRequested);
		eventListener.Subscribe<PlayerOwnPropDespawnRequested>(OnPlayerOwnPropDespawnRequested);
		eventListener.Subscribe<PlayerOwnPropKindDespawnRequested>(OnPlayerOwnPropKindDespawnRequested);
		eventListener.Subscribe<PlayerPositionClaimRequested>(OnPlayerPositionClaimRequested);
		eventListener.Subscribe<PlayerHandednessChangeRequested>(OnPlayerHandednessChangeRequested);
		eventListener.Subscribe<PlayerIsSupporterLevelHiddenChangeRequested>(OnPlayerIsSupporterLevelHiddenChangeRequested);
		eventListener.Subscribe<PlayerIsAdminLevelHiddenChangeRequested>(OnPlayerIsAdminLevelHiddenChangeRequested);
		eventListener.Subscribe<PlayerUIScreenReceived>(OnPlayerUIScreenReceived);
		eventListener.Subscribe<PlayerTutorialLessonSkipRequested>(OnPlayerTutorialLessonSkipRequested);
		eventListener.Subscribe<PlayerTutorialContinueReceived>(OnPlayerTutorialContinueReceived);
		eventListener.Subscribe<PlayerForfeitRequested>(OnPlayerForfeitRequested);
		eventListener.Subscribe<PlayerVoteKickRequested>(OnPlayerVoteKickRequested);
		eventListener.Subscribe<PlayerKickRequested>(OnPlayerKickRequested);
		eventListener.Subscribe<PlayerBanRequested>(OnPlayerBanRequested);
		eventListener.Subscribe<PlayerVoteCastRequested>(OnPlayerVoteCastRequested);
		eventListener.Subscribe<VoteStarted>(OnVoteStarted);
		eventListener.Subscribe<VoteBallotAdded>(OnVoteBallotAdded);
		eventListener.Subscribe<VoteEnded>(OnVoteEnded);
		eventListener.Subscribe<ChatCommandReceived>(OnChatCommandReceived);
	}

	private void LoadConfig(string defaultFilePath, string filePathCliArgument = null, string cliArgument = null, string envVariable = null)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(envVariable);
		string commandLineArgument = CommandLineUtils.GetCommandLineArgument(cliArgument);
		if (!string.IsNullOrEmpty(commandLineArgument))
		{
			Logger.Info("Deserializing config from CLI argument (" + cliArgument + ")");
			Config = ConfigUtils.LoadConfigFromSerializedString<TConfig>(commandLineArgument);
		}
		else if (!string.IsNullOrEmpty(environmentVariable))
		{
			Logger.Info("Deserializing config from environment variable (" + envVariable + ")");
			Config = ConfigUtils.LoadConfigFromSerializedString<TConfig>(environmentVariable);
		}
		else
		{
			string text = CommandLineUtils.GetCommandLineArgument(filePathCliArgument) ?? defaultFilePath;
			Logger.Info("Deserializing config from file (" + text + ")");
			Config = ConfigUtils.LoadConfigFromFile<TConfig>(text);
		}
		if (Config == null)
		{
			Logger.Error("Game mode config is invalid (see the error above), falling back to default " + typeof(TConfig).Name);
			Config = new TConfig();
		}
		HandleConfigLoaded();
	}

	protected virtual void ScoreGoal(PlayerTeam byTeam, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer, Puck puck)
	{
		NetworkObjectReference goalPlayerNetworkObjectReference = new NetworkObjectReference(goalPlayer?.NetworkObject);
		NetworkObjectReference assistPlayerNetworkObjectReference = new NetworkObjectReference(assistPlayer?.NetworkObject);
		NetworkObjectReference secondAssistPlayerNetworkObjectReference = new NetworkObjectReference(secondAssistPlayer?.NetworkObject);
		NetworkObjectReference puckNetworkObjectReference = new NetworkObjectReference(puck?.NetworkObject);
		GameManager.Server_NotifyGoalScoredRpc(byTeam, goalPlayerNetworkObjectReference, assistPlayerNetworkObjectReference, secondAssistPlayerNetworkObjectReference, puckNetworkObjectReference);
	}

	protected virtual void HandleConfigLoaded()
	{
	}

	protected virtual void HandleGameStateChanged(GameState oldGameState, GameState newGameState)
	{
		if (oldGameState.Phase != newGameState.Phase)
		{
			HandleGamePhaseEnded(oldGameState.Phase);
			HandleGamePhaseStarted(newGameState.Phase);
		}
	}

	protected virtual void HandleGamePhaseTimedOut(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			HandleWarmupTimedOut();
			break;
		case GamePhase.PreGame:
			HandlePreGameTimedOut();
			break;
		case GamePhase.FaceOff:
			HandleFaceOffTimedOut();
			break;
		case GamePhase.BlueScore:
			HandleBlueScoreTimedOut();
			break;
		case GamePhase.RedScore:
			HandleRedScoreTimedOut();
			break;
		case GamePhase.Replay:
			HandleReplayTimedOut();
			break;
		case GamePhase.Intermission:
			HandleIntermissionTimedOut();
			break;
		case GamePhase.Play:
			HandlePlayTimedOut();
			break;
		case GamePhase.GameOver:
			HandleGameOverTimedOut();
			break;
		case GamePhase.PostGame:
			HandlePostGameTimedOut();
			break;
		}
	}

	protected virtual void HandleWarmupTimedOut()
	{
	}

	protected virtual void HandlePreGameTimedOut()
	{
	}

	protected virtual void HandleFaceOffTimedOut()
	{
	}

	protected virtual void HandleBlueScoreTimedOut()
	{
	}

	protected virtual void HandleRedScoreTimedOut()
	{
	}

	protected virtual void HandleReplayTimedOut()
	{
	}

	protected virtual void HandleIntermissionTimedOut()
	{
	}

	protected virtual void HandlePlayTimedOut()
	{
	}

	protected virtual void HandleGameOverTimedOut()
	{
	}

	protected virtual void HandlePostGameTimedOut()
	{
	}

	protected virtual void HandleGamePhaseStarted(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			HandleWarmupStarted();
			break;
		case GamePhase.PreGame:
			HandlePreGameStarted();
			break;
		case GamePhase.FaceOff:
			HandleFaceOffStarted();
			break;
		case GamePhase.BlueScore:
			HandleBlueScoreStarted();
			break;
		case GamePhase.RedScore:
			HandleRedScoreStarted();
			break;
		case GamePhase.Replay:
			HandleReplayStarted();
			break;
		case GamePhase.Intermission:
			HandleIntermissionStarted();
			break;
		case GamePhase.Play:
			HandlePlayStarted();
			break;
		case GamePhase.GameOver:
			HandleGameOverStarted();
			break;
		case GamePhase.PostGame:
			HandlePostGameStarted();
			break;
		}
	}

	protected virtual void HandleWarmupStarted()
	{
	}

	protected virtual void HandlePreGameStarted()
	{
	}

	protected virtual void HandleFaceOffStarted()
	{
	}

	protected virtual void HandleBlueScoreStarted()
	{
	}

	protected virtual void HandleRedScoreStarted()
	{
	}

	protected virtual void HandleReplayStarted()
	{
	}

	protected virtual void HandleIntermissionStarted()
	{
	}

	protected virtual void HandlePlayStarted()
	{
	}

	protected virtual void HandleGameOverStarted()
	{
	}

	protected virtual void HandlePostGameStarted()
	{
	}

	protected virtual void HandleGamePhaseEnded(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			HandleWarmupEnded();
			break;
		case GamePhase.PreGame:
			HandlePreGameEnded();
			break;
		case GamePhase.FaceOff:
			HandleFaceOffEnded();
			break;
		case GamePhase.BlueScore:
			HandleBlueScoreEnded();
			break;
		case GamePhase.RedScore:
			HandleRedScoreEnded();
			break;
		case GamePhase.Replay:
			HandleReplayEnded();
			break;
		case GamePhase.Intermission:
			HandleIntermissionEnded();
			break;
		case GamePhase.Play:
			HandlePlayEnded();
			break;
		case GamePhase.GameOver:
			HandleGameOverEnded();
			break;
		case GamePhase.PostGame:
			HandlePostGameEnded();
			break;
		}
	}

	protected virtual void HandleWarmupEnded()
	{
	}

	protected virtual void HandlePreGameEnded()
	{
	}

	protected virtual void HandleFaceOffEnded()
	{
	}

	protected virtual void HandleBlueScoreEnded()
	{
	}

	protected virtual void HandleRedScoreEnded()
	{
	}

	protected virtual void HandleReplayEnded()
	{
	}

	protected virtual void HandleIntermissionEnded()
	{
	}

	protected virtual void HandlePlayEnded()
	{
	}

	protected virtual void HandleGameOverEnded()
	{
	}

	protected virtual void HandlePostGameEnded()
	{
	}

	protected virtual void HandlePlayerJoined(Player player)
	{
		if (AnnouncePlayers)
		{
			ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetTaggedUsername(player) + " has joined the server", "#b8b8b8");
		}
	}

	protected virtual void HandlePlayerLeft(Player player)
	{
		if (AnnouncePlayers)
		{
			ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetTaggedUsername(player) + " has left the server", "#b8b8b8");
		}
	}

	protected virtual void HandlePlayerGameStateChanged(Player player, PlayerGameState oldGameState, PlayerGameState newGameState)
	{
		if (oldGameState.Phase != newGameState.Phase)
		{
			HandlePlayerPhaseChanged(player, oldGameState.Phase, newGameState.Phase);
		}
		if (oldGameState.Team != newGameState.Team)
		{
			HandlePlayerTeamChanged(player, oldGameState.Team, newGameState.Team);
		}
		if (oldGameState.Role != newGameState.Role)
		{
			HandlePlayerRoleChanged(player, oldGameState.Role, newGameState.Role);
		}
	}

	protected virtual void HandlePlayerPhaseChanged(Player player, PlayerPhase oldPlayerPhase, PlayerPhase newPlayerPhase)
	{
	}

	protected virtual void HandlePlayerTeamChanged(Player player, PlayerTeam oldPlayerTeam, PlayerTeam newPlayerTeam)
	{
		if (AnnouncePlayers && newPlayerTeam != PlayerTeam.None && newPlayerTeam != PlayerTeam.Spectator)
		{
			string text = PlayerUtils.WrapInTeamColor(newPlayerTeam.ToString(), newPlayerTeam);
			ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetTaggedUsername(player) + " joined team " + text, "#b8b8b8");
		}
	}

	protected virtual void HandlePlayerRoleChanged(Player player, PlayerRole oldPlayerRole, PlayerRole newPlayerRole)
	{
	}

	protected virtual void HandlePlayerPositionChanged(Player player, PlayerPosition oldPlayerPosition, PlayerPosition newPlayerPosition)
	{
	}

	protected virtual void HandleGoalScored(PlayerTeam byTeam, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer, Puck puck)
	{
	}

	protected virtual void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
	}

	protected virtual void HandlePuckTouched(Puck puck, Player player, bool isStick)
	{
	}

	protected virtual void HandlePuckReleased(Puck puck, Player player, bool isStick, Vector3 position, Vector3 velocity, float releasedAt)
	{
	}

	protected virtual void HandlePuckControlGained(Puck puck, Player player)
	{
	}

	protected virtual void HandlePuckControlLost(Puck puck, Player player, PuckControlLossReason reason)
	{
	}

	protected virtual void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
	}

	protected virtual void HandlePuckDespawned(Puck puck)
	{
	}

	protected virtual void HandlePlayerBodyTackled(PlayerBody playerBody, PlayerBody targetPlayerBody)
	{
	}

	protected virtual void HandlePlayerEnterZone(Zone zone, PlayerBody playerBody)
	{
	}

	protected virtual void HandlePlayerExitZone(Zone zone, PlayerBody playerBody)
	{
	}

	protected virtual void HandlePlayerBodyDespawned(PlayerBody playerBody)
	{
	}

	protected virtual void HandleServerDataChanged(ServerData oldServerData, ServerData newServerData)
	{
	}

	protected virtual void HandleServerAuthenticationPhaseChanged(AuthenticationPhase oldAuthenticationPhase, AuthenticationPhase newAuthenticationPhase)
	{
	}

	protected virtual void HandleServerMatchCreateResponded(ServerMatchCreateRequest request, ServerMatchCreateResponse response)
	{
	}

	protected virtual void HandleServerMatchStartResponded(ServerMatchStartRequest request, ServerMatchStartResponse response)
	{
	}

	protected virtual void HandleServerMatchEndResponded(ServerMatchEndRequest request, ServerMatchEndResponse response)
	{
	}

	protected virtual void HandleServerMatchCancelResponded(ServerMatchCancelRequest request, ServerMatchCancelResponse response)
	{
	}

	protected virtual void HandlePlayerTeamSelectRequested(Player player)
	{
	}

	protected virtual void HandlePlayerTeamChangeRequested(Player player, PlayerTeam team)
	{
	}

	protected virtual void HandlePlayerPositionSelectRequested(Player player)
	{
	}

	protected virtual void HandlePlayerPuckRespawnRequested(Player player, PuckSpawnLocation location)
	{
	}

	protected virtual void HandlePlayerOwnPropSpawnRequested(Player player, PropType type)
	{
	}

	protected virtual void HandlePlayerOwnPropDespawnRequested(Player player, Prop prop)
	{
	}

	protected virtual void HandlePlayerOwnPropKindDespawnRequested(Player player, PropType type)
	{
	}

	protected virtual void HandlePlayerPositionClaimRequested(Player player, PlayerPosition position)
	{
	}

	protected virtual void HandlePlayerHandednessChangeRequested(Player player, PlayerHandedness handedness)
	{
		player.Server_SetHandedness(handedness);
	}

	protected virtual void HandlePlayerIsSupporterLevelHiddenChangeRequested(Player player, bool isSupporterLevelHidden)
	{
		player.Server_SetIsSupporterLevelHidden(isSupporterLevelHidden);
	}

	protected virtual void HandlePlayerIsAdminLevelHiddenChangeRequested(Player player, bool isAdminLevelHidden)
	{
		player.Server_SetIsAdminLevelHidden(isAdminLevelHidden);
	}

	protected virtual void HandlePlayerUIScreenReceived(Player player, UIScreen screen)
	{
	}

	protected virtual void HandlePlayerTutorialLessonSkipRequested(Player player)
	{
	}

	protected virtual void HandlePlayerTutorialContinueReceived(Player player, int lessonIndex, int objectiveIndex)
	{
	}

	protected virtual void HandlePlayerForfeitRequested(Player player)
	{
	}

	protected virtual void HandlePlayerVoteKickRequested(Player player, Player targetPlayer)
	{
	}

	protected virtual void HandlePlayerKickRequested(Player player, Player targetPlayer)
	{
	}

	protected virtual void HandlePlayerBanRequested(Player player, Player targetPlayer)
	{
	}

	protected virtual void HandlePlayerVoteCastRequested(Player player, int voteId, bool inFavour)
	{
		CastVote(player, voteId, inFavour);
	}

	protected virtual void HandleVoteStarted(VoteState vote)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(vote.SteamId.ToString());
		if ((bool)playerBySteamId)
		{
			string coloredUsername = PlayerUtils.GetColoredUsername(playerBySteamId);
			SendVoteChatMessage(vote, $"{vote.Title} vote started by {coloredUsername} ({vote.Description})");
		}
	}

	protected virtual void HandleVoteBallotAdded(VoteState vote, VoteVoter voter)
	{
		int num = VoteRegistry.CountBallots(vote.Id, VoteBallot.InFavour);
		int requiredVotes = VoteRegistry.GetRequiredVotes(vote.Id);
		if (voter.Ballot == VoteBallot.InFavour && !(voter.SteamId == vote.SteamId) && num < requiredVotes)
		{
			SendVoteChatMessage(vote, $"{vote.Title} vote progressed {num}/{requiredVotes}");
		}
	}

	protected virtual void HandleVoteEnded(VoteState vote)
	{
		if ((bool)PlayerRegistry.GetPlayerBySteamId(vote.SteamId.ToString()))
		{
			SendVoteChatMessage(vote, $"{vote.Title} vote {vote.Outcome.ToString().ToLowerInvariant()}");
		}
	}

	private void SendVoteChatMessage(VoteState vote, string message)
	{
		List<ulong> list = new List<ulong>();
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		for (int i = 0; i < players.Count; i++)
		{
			if (vote.IncludesTeam(players[i].Team))
			{
				list.Add(players[i].OwnerClientId);
			}
		}
		if (list.Count > 0)
		{
			ChatManager.Server_SendChatMessage(message, "#e67e22", list.ToArray());
		}
	}

	protected void CastOrStartVote(Player player, VoteProposal proposal)
	{
		if (VoteRegistry.TryGetTeamVoteByName(proposal.Name, player.Team, out var vote))
		{
			CastVote(player, vote.Id);
		}
		else
		{
			SendVoteCastError(player, VoteManager.Server_StartVote(player, proposal));
		}
	}

	protected void CastVote(Player player, int voteId, bool inFavour = true)
	{
		SendVoteCastError(player, VoteManager.Server_CastVote(voteId, player, inFavour));
	}

	private void SendVoteCastError(Player player, VoteCastResult result)
	{
		switch (result)
		{
		case VoteCastResult.AlreadyVoted:
			Server_SendErrorMessage(player, "You have already voted");
			break;
		case VoteCastResult.VoteNotFound:
			Server_SendErrorMessage(player, "This vote has ended");
			break;
		default:
			Server_SendErrorMessage(player, "You can't take part in this vote");
			break;
		case VoteCastResult.Cast:
			break;
		}
	}

	protected virtual void RegisterChatCommands()
	{
		ChatCommands.Add(new ChatCommand(new string[1] { "/help" }, "", "List the commands available to you", ChatCommands.SendHelp));
	}

	protected void Server_SendErrorMessage(Player player, string message)
	{
		ChatManager.Server_SendErrorMessage(message, player.OwnerClientId);
	}

	private void OnGameStateChanged(GameStateChanged message)
	{
		HandleGameStateChanged(message.OldGameState, message.NewGameState);
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerJoined(player);
		}
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerLeft(player);
		}
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerGameStateChanged(player, message.OldGameState, message.NewGameState);
		}
	}

	private void OnPlayerPositionChanged(PlayerPositionChanged message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerPositionChanged(player, message.OldPlayerPosition, message.NewPlayerPosition);
		}
	}

	private void OnGoalScored(GoalScored message)
	{
		HandleGoalScored(message.ByTeam, message.GoalPlayer, message.AssistPlayer, message.SecondAssistPlayer, message.Puck);
	}

	private void OnPhaseExpired(PhaseExpired message)
	{
		HandleGamePhaseTimedOut(message.Phase);
	}

	private void OnPuckEnterGoal(PuckEnterGoal message)
	{
		HandlePuckEnterGoal(message.Team, message.Puck);
	}

	private void OnPuckTouched(PuckTouched message)
	{
		if (!message.Puck.IsReplay && (bool)message.Player && !message.Player.IsReplay)
		{
			HandlePuckTouched(message.Puck, message.Player, message.IsStick);
		}
	}

	private void OnPuckReleased(PuckReleased message)
	{
		if (!message.Puck.IsReplay && (bool)message.Player && !message.Player.IsReplay)
		{
			HandlePuckReleased(message.Puck, message.Player, message.IsStick, message.Position, message.Velocity, message.ReleasedAt);
		}
	}

	private void OnPuckControlGained(PuckControlGained message)
	{
		if (!message.Puck.IsReplay && !message.Player.IsReplay)
		{
			HandlePuckControlGained(message.Puck, message.Player);
		}
	}

	private void OnPuckControlLost(PuckControlLost message)
	{
		if (!message.Puck.IsReplay)
		{
			HandlePuckControlLost(message.Puck, message.Player, message.Reason);
		}
	}

	private void OnPuckShooterFired(PuckShooterFired message)
	{
		HandlePuckShooterFired(message.PuckShooter, message.Puck);
	}

	private void OnPuckDespawned(PuckDespawned message)
	{
		HandlePuckDespawned(message.Puck);
	}

	private void OnPlayerBodyTackled(PlayerBodyTackled message)
	{
		Player player = message.PlayerBody.Player;
		Player player2 = message.TargetPlayerBody.Player;
		if ((bool)player && (bool)player2 && !player.IsReplay && !player2.IsReplay)
		{
			HandlePlayerBodyTackled(message.PlayerBody, message.TargetPlayerBody);
		}
	}

	private void OnPlayerEnterZone(PlayerEnterZone message)
	{
		HandlePlayerEnterZone(message.Zone, message.PlayerBody);
	}

	private void OnPlayerExitZone(PlayerExitZone message)
	{
		HandlePlayerExitZone(message.Zone, message.PlayerBody);
	}

	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		HandlePlayerBodyDespawned(message.PlayerBody);
	}

	private void OnServerDataChanged(ServerDataChanged message)
	{
		HandleServerDataChanged(message.OldServerData, message.NewServerData);
	}

	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		HandleServerAuthenticationPhaseChanged(message.OldAuthenticationPhase, message.NewAuthenticationPhase);
	}

	private void OnServerMatchCreateResponded(ServerMatchCreateResponded message)
	{
		HandleServerMatchCreateResponded(message.Request, message.Response);
	}

	private void OnServerMatchStartResponded(ServerMatchStartResponded message)
	{
		HandleServerMatchStartResponded(message.Request, message.Response);
	}

	private void OnServerMatchEndResponded(ServerMatchEndResponded message)
	{
		HandleServerMatchEndResponded(message.Request, message.Response);
	}

	private void OnServerMatchCancelResponded(ServerMatchCancelResponded message)
	{
		HandleServerMatchCancelResponded(message.Request, message.Response);
	}

	private void OnPlayerTeamSelectRequested(PlayerTeamSelectRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerTeamSelectRequested(player);
		}
	}

	private void OnPlayerTeamChangeRequested(PlayerTeamChangeRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerTeamChangeRequested(player, message.Team);
		}
	}

	private void OnPlayerPositionSelectRequested(PlayerPositionSelectRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerPositionSelectRequested(player);
		}
	}

	private void OnPlayerPuckRespawnRequested(PlayerPuckRespawnRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerPuckRespawnRequested(player, message.Location);
		}
	}

	private void OnPlayerOwnPropSpawnRequested(PlayerOwnPropSpawnRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerOwnPropSpawnRequested(player, message.Type);
		}
	}

	private void OnPlayerOwnPropDespawnRequested(PlayerOwnPropDespawnRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerOwnPropDespawnRequested(player, message.Prop);
		}
	}

	private void OnPlayerOwnPropKindDespawnRequested(PlayerOwnPropKindDespawnRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerOwnPropKindDespawnRequested(player, message.Type);
		}
	}

	private void OnPlayerPositionClaimRequested(PlayerPositionClaimRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerPositionClaimRequested(player, message.PlayerPosition);
		}
	}

	private void OnPlayerHandednessChangeRequested(PlayerHandednessChangeRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerHandednessChangeRequested(player, message.Handedness);
		}
	}

	private void OnPlayerIsSupporterLevelHiddenChangeRequested(PlayerIsSupporterLevelHiddenChangeRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerIsSupporterLevelHiddenChangeRequested(player, message.IsSupporterLevelHidden);
		}
	}

	private void OnPlayerIsAdminLevelHiddenChangeRequested(PlayerIsAdminLevelHiddenChangeRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerIsAdminLevelHiddenChangeRequested(player, message.IsAdminLevelHidden);
		}
	}

	private void OnPlayerUIScreenReceived(PlayerUIScreenReceived message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerUIScreenReceived(player, message.Screen);
		}
	}

	private void OnPlayerTutorialLessonSkipRequested(PlayerTutorialLessonSkipRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerTutorialLessonSkipRequested(player);
		}
	}

	private void OnPlayerTutorialContinueReceived(PlayerTutorialContinueReceived message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerTutorialContinueReceived(player, message.LessonIndex, message.ObjectiveIndex);
		}
	}

	private void OnPlayerForfeitRequested(PlayerForfeitRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerForfeitRequested(player);
		}
	}

	private void OnPlayerVoteKickRequested(PlayerVoteKickRequested message)
	{
		Player player = message.Player;
		Player targetPlayer = message.TargetPlayer;
		if (!player.IsReplay && (!targetPlayer || !targetPlayer.IsReplay))
		{
			HandlePlayerVoteKickRequested(player, targetPlayer);
		}
	}

	private void OnPlayerKickRequested(PlayerKickRequested message)
	{
		if (!message.Player.IsReplay && (bool)message.TargetPlayer && !message.TargetPlayer.IsReplay)
		{
			HandlePlayerKickRequested(message.Player, message.TargetPlayer);
		}
	}

	private void OnPlayerBanRequested(PlayerBanRequested message)
	{
		if (!message.Player.IsReplay && (bool)message.TargetPlayer && !message.TargetPlayer.IsReplay)
		{
			HandlePlayerBanRequested(message.Player, message.TargetPlayer);
		}
	}

	private void OnPlayerVoteCastRequested(PlayerVoteCastRequested message)
	{
		Player player = message.Player;
		if (!player.IsReplay)
		{
			HandlePlayerVoteCastRequested(player, message.VoteId, message.InFavour);
		}
	}

	private void OnVoteStarted(VoteStarted message)
	{
		HandleVoteStarted(message.Vote);
	}

	private void OnVoteBallotAdded(VoteBallotAdded message)
	{
		HandleVoteBallotAdded(message.Vote, message.Voter);
	}

	private void OnVoteEnded(VoteEnded message)
	{
		HandleVoteEnded(message.Vote);
	}

	private void OnChatCommandReceived(ChatCommandReceived message)
	{
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(message.ClientId);
		if (playerByClientId != null)
		{
			ChatCommands.Route(playerByClientId, message.Command, message.Args);
		}
	}
}
