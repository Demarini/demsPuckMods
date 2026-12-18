using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public class StandardGameMode<TConfig> : BaseGameMode<TConfig> where TConfig : StandardGameModeConfig, new()
{
	protected int tickRemainder;

	protected GameResult gameResult = new GameResult();

	protected CreaseProtection creaseProtection;

	protected MatchStatistics statistics;

	protected PuckStatistics puckStatistics;

	private MatchRecorder matchRecorder;

	private PlayerPropSpawner playerPropSpawner;

	public override GameModeClientConfig ClientConfig => new GameModeClientConfig
	{
		GoalieCreaseProtection = base.Config.goalieCreaseProtection,
		MaxPeriods = base.Config.maxPeriods,
		AllowVoteKick = AllowVoteKick,
		AllowTeamAndPositionChanges = AllowTeamAndPositionChanges,
		AllowSimulatedLatency = AllowSimulatedLatency,
		PlayerPropAllowance = PlayerPropAllowance
	};

	protected bool isGameInProgress => GameplayUtils.IsGameInProgress(GameManager.Phase);

	protected MatchPhase MatchPhase { get; private set; }

	protected virtual bool CanCreateMatch => true;

	protected virtual bool CanLeaveWarmup => true;

	protected virtual bool HasWarmupPucks => true;

	protected virtual bool AllowTeamAndPositionChanges => true;

	protected virtual bool AllowSimulatedLatency => false;

	protected virtual PlayerPropAllowance PlayerPropAllowance => PlayerPropAllowance.Warmup;

	protected bool isReplayable
	{
		get
		{
			if (GameManager.Phase != GamePhase.FaceOff && GameManager.Phase != GamePhase.Play && GameManager.Phase != GamePhase.BlueScore)
			{
				return GameManager.Phase == GamePhase.RedScore;
			}
			return true;
		}
	}

	protected virtual bool AllowVoteKick => true;

	public StandardGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
		: base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	public override bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (!base.Initialize(level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
		{
			return false;
		}
		if (base.Config.goalieCreaseProtection)
		{
			creaseProtection = new CreaseProtection();
		}
		statistics = new MatchStatistics(GameManager);
		statistics.Recorded += OnStatisticsRecorded;
		puckStatistics = new PuckStatistics(statistics);
		matchRecorder = new MatchRecorder(ServerManager.ServerConfig.gameMode);
		playerPropSpawner = new PlayerPropSpawner();
		StartGame();
		GameManager.Server_StartTicking();
		return true;
	}

	public override bool Dispose()
	{
		CancelMatch();
		if (!base.Dispose())
		{
			return false;
		}
		creaseProtection?.Dispose();
		creaseProtection = null;
		statistics.Recorded -= OnStatisticsRecorded;
		statistics.Dispose();
		statistics = null;
		puckStatistics.Dispose();
		puckStatistics = null;
		matchRecorder = null;
		playerPropSpawner.Server_DespawnAllSpawnedByPlayers();
		playerPropSpawner = null;
		MatchPhase = MatchPhase.None;
		return true;
	}

	protected override void HandlePlayerEnterZone(Zone zone, PlayerBody playerBody)
	{
		base.HandlePlayerEnterZone(zone, playerBody);
		creaseProtection?.EnterZone(zone, playerBody);
	}

	protected override void HandlePlayerExitZone(Zone zone, PlayerBody playerBody)
	{
		base.HandlePlayerExitZone(zone, playerBody);
		creaseProtection?.ExitZone(zone, playerBody);
	}

	protected override void HandlePlayerBodyDespawned(PlayerBody playerBody)
	{
		base.HandlePlayerBodyDespawned(playerBody);
		creaseProtection?.ForgetBody(playerBody);
	}

	protected bool CanPlayerEnterPhase(Player player, PlayerPhase phase)
	{
		switch (phase)
		{
		case PlayerPhase.TeamSelect:
			return true;
		case PlayerPhase.PositionSelect:
			return PlayerUtils.IsPlayingTeam(player.Team);
		case PlayerPhase.Play:
		case PlayerPhase.Replay:
			if (PlayerUtils.IsPlayingTeam(player.Team) && (player.Role == PlayerRole.Attacker || player.Role == PlayerRole.Goalie))
			{
				return player.PlayerPosition != null;
			}
			return false;
		case PlayerPhase.Spectate:
			return player.Team == PlayerTeam.Spectator;
		default:
			return false;
		}
	}

	protected virtual void PreparePlayersForGamePhase(GamePhase gamePhase)
	{
		foreach (Player player in PlayerRegistry.GetPlayers())
		{
			PreparePlayerForGamePhase(player, gamePhase);
		}
	}

	protected virtual bool IsMusicPhase(GamePhase gamePhase)
	{
		return gamePhase != GamePhase.Play;
	}

	protected void Server_ApplyMusicForGamePhase(GamePhase gamePhase)
	{
		if (!IsMusicPhase(gamePhase))
		{
			AudioManager.Session.Server_SetPlaying(isPlaying: false);
		}
		else if ((gamePhase != GamePhase.BlueScore && gamePhase != GamePhase.RedScore) || !AudioManager.Session.Server_TryPlayDrop(GetSecondsUntilGoalIsReplayed()))
		{
			AudioManager.Session.Server_ResumeForBreak(GetSecondsUntilBreakEnds(gamePhase));
		}
	}

	private float GetSecondsUntilBreakEnds(GamePhase gamePhase)
	{
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			return GetTotalSeconds(gamePhase, GamePhase.PreGame, GamePhase.FaceOff);
		case GamePhase.BlueScore:
		case GamePhase.RedScore:
			if (GameManager.IsOvertime)
			{
				GamePhase[] obj = new GamePhase[4]
				{
					GamePhase.None,
					GamePhase.Replay,
					GamePhase.GameOver,
					GamePhase.PostGame
				};
				obj[0] = gamePhase;
				return GetTotalSeconds(obj);
			}
			return GetTotalSeconds(gamePhase, GamePhase.Replay, GamePhase.FaceOff);
		case GamePhase.GameOver:
			return GetTotalSeconds(gamePhase, GamePhase.PostGame);
		case GamePhase.PreGame:
		case GamePhase.Replay:
		case GamePhase.Intermission:
			return GetTotalSeconds(gamePhase, GamePhase.FaceOff);
		default:
			return GetTotalSeconds(gamePhase);
		}
	}

	private float GetTotalSeconds(params GamePhase[] gamePhases)
	{
		return gamePhases.Sum((GamePhase gamePhase) => GameManager.GetPhaseSeconds(base.Config.phaseDurationMap[gamePhase]));
	}

	private float GetSecondsUntilGoalIsReplayed()
	{
		float secondsUntilPhaseExpires = GameManager.SecondsUntilPhaseExpires;
		return secondsUntilPhaseExpires + ReplayManager.Server_GetSecondsFromReplayStartToNow(base.Config.phaseDurationMap[GamePhase.Replay], GetGameSecondsPassedAfterGoal(secondsUntilPhaseExpires));
	}

	private float GetGameSecondsPassedAfterGoal(float appSeconds)
	{
		using SlowMotionForecast slowMotionForecast = new SlowMotionForecast();
		if (base.Config.goalSlowMotion)
		{
			slowMotionForecast.StartSlowMotion(GameplayConstants.GOAL_SLOW_MOTION);
		}
		slowMotionForecast.AdvanceToAppSeconds(appSeconds);
		return slowMotionForecast.GameSeconds;
	}

	protected virtual void PreparePlayerForGamePhase(Player player, GamePhase gamePhase)
	{
		player.Server_CancelDelayedGameState();
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			if (CanPlayerEnterPhase(player, PlayerPhase.Play))
			{
				player.Server_SetGameState(PlayerPhase.Play);
			}
			break;
		case GamePhase.PreGame:
			if (CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				player.Server_SetGameState(PlayerPhase.PositionSelect);
			}
			break;
		case GamePhase.FaceOff:
			if (player.Phase == PlayerPhase.Play)
			{
				player.Server_SpawnCharacter(player.PlayerPosition.transform.position, player.PlayerPosition.transform.rotation, player.Role);
			}
			else if (CanPlayerEnterPhase(player, PlayerPhase.Play))
			{
				player.Server_SetGameState(PlayerPhase.Play);
			}
			break;
		case GamePhase.Play:
			if (player.Phase != PlayerPhase.Play && CanPlayerEnterPhase(player, PlayerPhase.Play))
			{
				PlayerPhase? phase = PlayerPhase.Play;
				float? delay = base.Config.spawnDelay;
				player.Server_SetGameState(phase, null, null, delay);
				ChatManager.Server_SendChatMessage($"Spawning in {base.Config.spawnDelay} seconds...", "#ffe97f", player.OwnerClientId);
			}
			break;
		case GamePhase.Replay:
			if (CanPlayerEnterPhase(player, PlayerPhase.Replay))
			{
				player.Server_SetGameState(PlayerPhase.Replay);
			}
			break;
		}
		if (player.IsCharacterSpawned)
		{
			if (gamePhase == GamePhase.FaceOff)
			{
				player.PlayerBody.Server_Freeze((RigidbodyConstraints)10);
			}
			else
			{
				player.PlayerBody.Server_Unfreeze();
			}
		}
	}

	protected virtual void ClearGameResult()
	{
		statistics.Clear();
		puckStatistics.Clear();
		foreach (Player player in PlayerRegistry.GetPlayers())
		{
			SyncStatistics(player);
			if (CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				player.Server_SetGameState(PlayerPhase.PositionSelect);
				if (player.PlayerPosition != null)
				{
					player.PlayerPosition.Server_Unclaim();
				}
			}
		}
		gameResult = new GameResult
		{
			playerResults = MatchStatisticsRegistry.PlayerResults
		};
	}

	protected virtual void UpdateGameResult(PlayerTeam? forfeitingTeam = null)
	{
		PlayerTeam winningTeam = (forfeitingTeam.HasValue ? PlayerUtils.GetOpposingTeam(forfeitingTeam.Value).GetValueOrDefault() : ((GameManager.BlueScore > GameManager.RedScore) ? PlayerTeam.Blue : ((GameManager.BlueScore < GameManager.RedScore) ? PlayerTeam.Red : PlayerTeam.None)));
		gameResult.winningTeam = winningTeam;
		gameResult.blueScore = GameManager.BlueScore;
		gameResult.redScore = GameManager.RedScore;
		gameResult.forfeit = forfeitingTeam.HasValue;
		statistics.UpdateGameWinningGoals(winningTeam);
	}

	protected void SyncStatistics(Player player)
	{
		List<PlayerResult> playerResults = MatchStatisticsRegistry.GetPlayerResults(player.SteamId);
		player.Server_SetPoints(playerResults.Sum((PlayerResult playerResult) => playerResult.GetTotalGoals()), playerResults.Sum((PlayerResult playerResult) => playerResult.GetTotalAssists()));
		player.Server_SetShotStatistics(playerResults.Sum((PlayerResult playerResult) => playerResult.GetTotalShotsOnGoal()), playerResults.Sum((PlayerResult playerResult) => playerResult.goalie.saves), playerResults.Sum((PlayerResult playerResult) => playerResult.goalie.goalsAgainst));
	}

	private void OnStatisticsRecorded(string steamId)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if ((bool)playerBySteamId)
		{
			SyncStatistics(playerBySteamId);
		}
	}

	protected virtual void StartGame(GamePhase phase = GamePhase.Warmup)
	{
		CancelMatch();
		ClearGameResult();
		UpdateGameResult();
		GameManager.Server_SetGameState(phase, base.Config.phaseDurationMap[phase], 1, 0, 0, false);
		CreateMatch();
	}

	protected virtual void EndGame()
	{
		UpdateGameResult();
		GameManager.Server_SetGameState(GamePhase.GameOver, base.Config.phaseDurationMap[GamePhase.GameOver]);
	}

	protected virtual void ForfeitGame(PlayerTeam forfeitingTeam)
	{
		UpdateGameResult(forfeitingTeam);
		GameManager.Server_SetGameState(GamePhase.GameOver, base.Config.phaseDurationMap[GamePhase.GameOver]);
	}

	protected void CreateMatch()
	{
		if (MatchPhase == MatchPhase.None && CanCreateMatch)
		{
			MatchPhase = MatchPhase.Created;
			matchRecorder.Create();
			HandleMatchCreated();
		}
	}

	protected void StartMatch()
	{
		if (MatchPhase == MatchPhase.Created)
		{
			MatchPhase = MatchPhase.Started;
			matchRecorder.Start();
		}
	}

	protected void EndMatch()
	{
		if (MatchPhase != MatchPhase.None)
		{
			MatchPhase = MatchPhase.None;
			matchRecorder.End(gameResult);
			HandleMatchEnded(gameResult);
		}
	}

	protected void CancelMatch()
	{
		if (MatchPhase != MatchPhase.None)
		{
			MatchPhase = MatchPhase.None;
			matchRecorder.Cancel(gameResult.playerResults);
			HandleMatchCancelled();
		}
	}

	protected void IssueMatchCooldown(string steamId)
	{
		matchRecorder.IssueCooldown(steamId);
	}

	protected virtual void HandleMatchCreated()
	{
	}

	protected virtual void HandleMatchEnded(GameResult gameResult)
	{
	}

	protected virtual void HandleMatchCancelled()
	{
	}

	protected override void HandleServerAuthenticationPhaseChanged(AuthenticationPhase oldAuthenticationPhase, AuthenticationPhase newAuthenticationPhase)
	{
		base.HandleServerAuthenticationPhaseChanged(oldAuthenticationPhase, newAuthenticationPhase);
		matchRecorder.HandleServerAuthenticationPhaseChanged(oldAuthenticationPhase, newAuthenticationPhase);
	}

	protected override void HandleServerMatchCreateResponded(ServerMatchCreateRequest request, ServerMatchCreateResponse response)
	{
		base.HandleServerMatchCreateResponded(request, response);
		matchRecorder.HandleServerMatchCreateResponded(request, response);
	}

	protected override void HandleServerMatchStartResponded(ServerMatchStartRequest request, ServerMatchStartResponse response)
	{
		base.HandleServerMatchStartResponded(request, response);
		matchRecorder.HandleServerMatchStartResponded(request, response);
	}

	protected override void HandleServerMatchEndResponded(ServerMatchEndRequest request, ServerMatchEndResponse response)
	{
		base.HandleServerMatchEndResponded(request, response);
		matchRecorder.HandleServerMatchEndResponded(request, response);
	}

	protected override void HandleServerMatchCancelResponded(ServerMatchCancelRequest request, ServerMatchCancelResponse response)
	{
		base.HandleServerMatchCancelResponded(request, response);
		matchRecorder.HandleServerMatchCancelResponded(request, response);
	}

	protected override void HandleWarmupTimedOut()
	{
		base.HandleWarmupTimedOut();
		GamePhase gamePhase = ((!CanLeaveWarmup) ? GamePhase.Warmup : GamePhase.PreGame);
		GameManager.Server_SetGameState(gamePhase, base.Config.phaseDurationMap[gamePhase]);
	}

	protected override void HandlePreGameTimedOut()
	{
		base.HandlePreGameTimedOut();
		GameManager.Server_SetGameState(GamePhase.FaceOff, base.Config.phaseDurationMap[GamePhase.FaceOff]);
	}

	protected override void HandleFaceOffTimedOut()
	{
		base.HandleFaceOffTimedOut();
		GameManager.Server_SetGameState(GamePhase.Play, tickRemainder);
	}

	protected override void HandlePlayTimedOut()
	{
		base.HandlePlayTimedOut();
		if (GameManager.Period < base.Config.maxPeriods)
		{
			tickRemainder = base.Config.phaseDurationMap[GamePhase.Play];
			GameManager.Server_SetGameState(GamePhase.Intermission, base.Config.phaseDurationMap[GamePhase.Intermission], GameManager.Period + 1);
		}
		else if (GameManager.BlueScore == GameManager.RedScore)
		{
			tickRemainder = base.Config.phaseDurationMap[GamePhase.Play];
			GameManager gameManager = GameManager;
			GamePhase? phase = GamePhase.Intermission;
			int? tick = base.Config.phaseDurationMap[GamePhase.Intermission];
			int? period = GameManager.Period + 1;
			bool? isOvertime = true;
			gameManager.Server_SetGameState(phase, tick, period, null, null, isOvertime);
		}
		else
		{
			EndGame();
		}
	}

	protected override void HandleBlueScoreTimedOut()
	{
		base.HandleBlueScoreTimedOut();
		GameManager.Server_SetGameState(GamePhase.Replay, base.Config.phaseDurationMap[GamePhase.Replay]);
	}

	protected override void HandleRedScoreTimedOut()
	{
		base.HandleRedScoreTimedOut();
		GameManager.Server_SetGameState(GamePhase.Replay, base.Config.phaseDurationMap[GamePhase.Replay]);
	}

	protected override void HandleReplayTimedOut()
	{
		base.HandleReplayTimedOut();
		if (GameManager.IsOvertime)
		{
			EndGame();
		}
		else
		{
			GameManager.Server_SetGameState(GamePhase.FaceOff, base.Config.phaseDurationMap[GamePhase.FaceOff]);
		}
	}

	protected override void HandleIntermissionTimedOut()
	{
		base.HandleIntermissionTimedOut();
		GameManager.Server_SetGameState(GamePhase.FaceOff, base.Config.phaseDurationMap[GamePhase.FaceOff]);
	}

	protected override void HandleGameOverTimedOut()
	{
		base.HandleGameOverTimedOut();
		GameManager.Server_SetGameState(GamePhase.PostGame, base.Config.phaseDurationMap[GamePhase.PostGame]);
	}

	protected override void HandlePostGameTimedOut()
	{
		base.HandlePostGameTimedOut();
		StartGame();
	}

	protected override void HandleGamePhaseStarted(GamePhase gamePhase)
	{
		base.HandleGamePhaseStarted(gamePhase);
		playerPropSpawner.Server_DespawnDisallowed();
		Server_ApplyMusicForGamePhase(gamePhase);
		if (isReplayable)
		{
			ReplayManager.Server_StartRecording();
		}
		else
		{
			ReplayManager.Server_StopRecording();
		}
		if (!isGameInProgress)
		{
			VoteManager.Server_CancelVotes("forfeit");
		}
		PreparePlayersForGamePhase(gamePhase);
	}

	protected override void HandleWarmupStarted()
	{
		base.HandleWarmupStarted();
		EventManager.Trigger<PucksDespawnRequested>();
		if (HasWarmupPucks)
		{
			EventManager.Trigger(new PucksForPhaseSpawnRequested(GamePhase.Warmup));
		}
	}

	protected override void HandlePreGameStarted()
	{
		base.HandlePreGameStarted();
		EventManager.Trigger<PucksDespawnRequested>();
		tickRemainder = base.Config.phaseDurationMap[GamePhase.Play];
	}

	protected override void HandleFaceOffStarted()
	{
		base.HandleFaceOffStarted();
		EventManager.Trigger<PucksDespawnRequested>();
		statistics.Begin();
		StartMatch();
	}

	protected override void HandlePlayStarted()
	{
		base.HandlePlayStarted();
		EventManager.Trigger(new PucksForPhaseSpawnRequested(GamePhase.Play));
		puckStatistics.BeginFaceoff();
	}

	protected override void HandlePlayEnded()
	{
		base.HandlePlayEnded();
		puckStatistics.EndPlay();
	}

	protected override void HandleBlueScoreStarted()
	{
		base.HandleBlueScoreStarted();
		Level.Server_PlayCheerSound(base.Config.phaseDurationMap[GamePhase.BlueScore] + base.Config.phaseDurationMap[GamePhase.Replay]);
		Level.Server_PlayRedGoalSound();
		Server_StartGoalSlowMotion();
	}

	protected override void HandleRedScoreStarted()
	{
		base.HandleRedScoreStarted();
		Level.Server_PlayCheerSound(base.Config.phaseDurationMap[GamePhase.RedScore] + base.Config.phaseDurationMap[GamePhase.Replay]);
		Level.Server_PlayBlueGoalSound();
		Server_StartGoalSlowMotion();
	}

	protected override void HandleIntermissionStarted()
	{
		base.HandleIntermissionStarted();
		Level.Server_PlayHornSound();
	}

	protected virtual void Server_StartGoalSlowMotion()
	{
		if (base.Config.goalSlowMotion)
		{
			GameManager.Server_StartSlowMotion(GameplayConstants.GOAL_SLOW_MOTION);
		}
	}

	protected virtual void Server_ScheduleReplaySlowMotion(Player goalPlayer, Puck puck)
	{
		if (base.Config.goalSlowMotion && (bool)puck)
		{
			float? num = Server_GetReplaySlowMotionTouchTime(goalPlayer, puck);
			if (num.HasValue)
			{
				Server_ScheduleReplayScorerTouchSlowMotion(num.Value);
			}
			Server_ScheduleReplayGoalEntrySlowMotion(Time.time);
		}
	}

	protected virtual void Server_ScheduleReplayScorerTouchSlowMotion(float touchTime)
	{
		ReplayManager.Server_ScheduleSlowMotionAtWorldTime(touchTime - 0.6f, GameplayConstants.REPLAY_TOUCH_SLOW_MOTION);
	}

	protected virtual void Server_ScheduleReplayGoalEntrySlowMotion(float goalTime)
	{
		ReplayManager.Server_ScheduleSlowMotionAtWorldTime(goalTime - 0.4f, GameplayConstants.REPLAY_GOAL_SLOW_MOTION);
	}

	protected virtual float? Server_GetReplaySlowMotionTouchTime(Player goalPlayer, Puck puck)
	{
		IReadOnlyDictionary<Player, float> lastContactTimeByPlayer = puck.ReplayTouchTracker.LastContactTimeByPlayer;
		float time = Time.time;
		if (lastContactTimeByPlayer.Count == 0)
		{
			return null;
		}
		if (puck.IsActivelyTouchedBy(goalPlayer))
		{
			return time;
		}
		if (goalPlayer != null && lastContactTimeByPlayer.TryGetValue(goalPlayer, out var value) && time - value <= 3f)
		{
			return value;
		}
		KeyValuePair<Player, float> lastTouch = GetLastTouch(lastContactTimeByPlayer);
		if (puck.IsActivelyTouchedBy(lastTouch.Key))
		{
			return time;
		}
		return lastTouch.Value;
	}

	private static KeyValuePair<Player, float> GetLastTouch(IReadOnlyDictionary<Player, float> touches)
	{
		KeyValuePair<Player, float> result = new KeyValuePair<Player, float>(null, float.MinValue);
		foreach (KeyValuePair<Player, float> touch in touches)
		{
			if (touch.Value > result.Value)
			{
				result = touch;
			}
		}
		return result;
	}

	protected override void HandleReplayStarted()
	{
		base.HandleReplayStarted();
		GameManager.Server_StopSlowMotion();
		EventManager.Trigger<PucksDespawnRequested>();
		ReplayManager.Server_StartReplaying(base.Config.phaseDurationMap[GamePhase.Replay]);
	}

	protected override void HandleGameOverStarted()
	{
		base.HandleGameOverStarted();
		PlayerTeam winningTeam = gameResult.winningTeam;
		if (gameResult.forfeit)
		{
			string text = PlayerUtils.WrapInTeamColor(winningTeam.ToString(), winningTeam);
			ChatManager.Server_BroadcastChatMessage("Game Over! " + text + " team wins by forfeit!", "#ffe97f");
		}
		else
		{
			PlayerTeam team = ((winningTeam != PlayerTeam.Blue) ? PlayerTeam.Blue : PlayerTeam.Red);
			int num = Mathf.Max(gameResult.blueScore, gameResult.redScore);
			int num2 = Mathf.Min(gameResult.blueScore, gameResult.redScore);
			string content = "Game Over! " + PlayerUtils.WrapInTeamColor(winningTeam.ToString(), winningTeam) + " team wins with a score of " + PlayerUtils.WrapInTeamColor(num.ToString(), winningTeam) + " to " + PlayerUtils.WrapInTeamColor(num2.ToString(), team) + "!";
			ChatManager.Server_BroadcastChatMessage(content, "#ffe97f");
		}
		Level.Server_PlayBlueGoalSound();
		Level.Server_PlayRedGoalSound();
		Level.Server_PlayHornSound();
		EndMatch();
	}

	protected override void HandleReplayEnded()
	{
		base.HandleReplayEnded();
		ReplayManager.Server_StopReplaying();
	}

	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		SyncStatistics(player);
	}

	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		if (player.PlayerPosition != null)
		{
			player.PlayerPosition.Server_Unclaim();
		}
		playerPropSpawner.Server_DespawnAll(player);
		playerPropSpawner.Forget(player);
	}

	protected override void HandlePlayerOwnPropSpawnRequested(Player player, PropType type)
	{
		base.HandlePlayerOwnPropSpawnRequested(player, type);
		playerPropSpawner.Server_Spawn(player, type);
	}

	protected override void HandlePlayerOwnPropDespawnRequested(Player player, Prop prop)
	{
		base.HandlePlayerOwnPropDespawnRequested(player, prop);
		playerPropSpawner.Server_Despawn(player, prop);
	}

	protected override void HandlePlayerOwnPropKindDespawnRequested(Player player, PropType type)
	{
		base.HandlePlayerOwnPropKindDespawnRequested(player, type);
		playerPropSpawner.Server_DespawnOfType(player, type);
	}

	protected override void HandlePlayerPhaseChanged(Player player, PlayerPhase oldPhase, PlayerPhase newPhase)
	{
		base.HandlePlayerPhaseChanged(player, oldPhase, newPhase);
		switch (newPhase)
		{
		case PlayerPhase.PositionSelect:
			if (player.IsCharacterSpawned)
			{
				player.Server_DespawnCharacter();
			}
			return;
		case PlayerPhase.Play:
			player.Server_SpawnCharacter(player.PlayerPosition.transform.position, player.PlayerPosition.transform.rotation, player.Role);
			return;
		case PlayerPhase.Replay:
			if (player.IsCharacterSpawned)
			{
				player.Server_DespawnCharacter();
			}
			return;
		case PlayerPhase.Spectate:
			player.Server_SpawnSpectatorCamera(Vector3.zero, Quaternion.identity);
			return;
		}
		if (player.IsCharacterSpawned)
		{
			player.Server_DespawnCharacter();
		}
		if (player.PlayerPosition != null)
		{
			player.PlayerPosition.Server_Unclaim();
		}
	}

	protected override void HandlePlayerTeamChanged(Player player, PlayerTeam oldPlayerTeam, PlayerTeam newPlayerTeam)
	{
		base.HandlePlayerTeamChanged(player, oldPlayerTeam, newPlayerTeam);
		statistics.AddPlayerResult(player.SteamId, newPlayerTeam);
	}

	protected override void HandlePlayerPositionChanged(Player player, PlayerPosition oldPlayerPosition, PlayerPosition newPlayerPosition)
	{
		base.HandlePlayerPositionChanged(player, oldPlayerPosition, newPlayerPosition);
		if (newPlayerPosition == null)
		{
			PlayerRole? role = PlayerRole.None;
			player.Server_SetGameState(null, null, role);
		}
		else
		{
			PlayerRole? role = newPlayerPosition.Role;
			player.Server_SetGameState(null, null, role);
			PreparePlayerForGamePhase(player, GameManager.Phase);
		}
	}

	protected override void HandleGoalScored(PlayerTeam byTeam, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer, Puck puck)
	{
		base.HandleGoalScored(byTeam, goalPlayer, assistPlayer, secondAssistPlayer, puck);
		tickRemainder = GameManager.Tick;
		Server_ScheduleReplaySlowMotion(goalPlayer, puck);
		if ((bool)goalPlayer)
		{
			ReplayManager.Server_ScheduleCellyCam(goalPlayer.OwnerClientId, 0.75f);
		}
		switch (byTeam)
		{
		case PlayerTeam.Blue:
		{
			GameManager gameManager2 = GameManager;
			GamePhase? phase2 = GamePhase.BlueScore;
			int? tick2 = base.Config.phaseDurationMap[GamePhase.BlueScore];
			int? redScore = GameManager.BlueScore + 1;
			gameManager2.Server_SetGameState(phase2, tick2, null, redScore);
			break;
		}
		case PlayerTeam.Red:
		{
			GameManager gameManager = GameManager;
			GamePhase? phase = GamePhase.RedScore;
			int? tick = base.Config.phaseDurationMap[GamePhase.RedScore];
			int? redScore = GameManager.RedScore + 1;
			gameManager.Server_SetGameState(phase, tick, null, null, redScore);
			break;
		}
		}
		if ((bool)puck)
		{
			string text = puck.Speed.ToString(CultureInfo.InvariantCulture);
			string text2 = puck.ShotSpeed.ToString(CultureInfo.InvariantCulture);
			ChatManager.Server_BroadcastChatMessage("Goal scored! <united>" + text + "</united> &units across the line, <united>" + text2 + "</united> &units from the stick.", "#ffe97f");
		}
		else
		{
			ChatManager.Server_BroadcastChatMessage("Goal scored!", "#ffe97f");
		}
		UpdateGameResult();
	}

	protected override void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		base.HandlePuckEnterGoal(team, puck);
		if (GameManager.Phase == GamePhase.Play)
		{
			PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(team);
			if (opposingTeam.HasValue)
			{
				List<PlayerSnapshot> goalCredits = puckStatistics.GetGoalCredits(puck, opposingTeam.Value);
				PlayerSnapshot? credit = GetCredit(goalCredits, 0);
				PlayerSnapshot? credit2 = GetCredit(goalCredits, 1);
				PlayerSnapshot? credit3 = GetCredit(goalCredits, 2);
				puckStatistics.HandleGoal(puck, credit);
				statistics.RecordGoal(opposingTeam.Value, credit, credit2, credit3);
				Player creditedPlayer = GetCreditedPlayer(credit);
				Player creditedPlayer2 = GetCreditedPlayer(credit2);
				Player creditedPlayer3 = GetCreditedPlayer(credit3);
				ScoreGoal(opposingTeam.Value, creditedPlayer, creditedPlayer2, creditedPlayer3, puck);
			}
		}
	}

	private static PlayerSnapshot? GetCredit(List<PlayerSnapshot> credits, int index)
	{
		if (index >= credits.Count)
		{
			return null;
		}
		return credits[index];
	}

	private static Player GetCreditedPlayer(PlayerSnapshot? credit)
	{
		if (!credit.HasValue)
		{
			return null;
		}
		return PlayerRegistry.GetPlayerBySteamId(credit.GetValueOrDefault().SteamId);
	}

	protected override void HandlePuckTouched(Puck puck, Player player, bool isStick)
	{
		base.HandlePuckTouched(puck, player, isStick);
		puckStatistics.HandleTouch(puck, player, isStick);
	}

	protected override void HandlePuckReleased(Puck puck, Player player, bool isStick, Vector3 position, Vector3 velocity, float releasedAt)
	{
		base.HandlePuckReleased(puck, player, isStick, position, velocity, releasedAt);
		puckStatistics.HandleRelease(puck, player, isStick, position, velocity);
	}

	protected override void HandlePuckControlGained(Puck puck, Player player)
	{
		base.HandlePuckControlGained(puck, player);
		puckStatistics.HandleControlGained(puck, player);
	}

	protected override void HandlePuckControlLost(Puck puck, Player player, PuckControlLossReason reason)
	{
		base.HandlePuckControlLost(puck, player, reason);
		puckStatistics.HandleControlLost(puck, player, reason);
	}

	protected override void HandlePuckDespawned(Puck puck)
	{
		base.HandlePuckDespawned(puck);
		puckStatistics.HandlePuckDespawned(puck);
	}

	protected override void HandlePlayerBodyTackled(PlayerBody playerBody, PlayerBody targetPlayerBody)
	{
		base.HandlePlayerBodyTackled(playerBody, targetPlayerBody);
		statistics.RecordHit(playerBody, targetPlayerBody);
	}

	protected override void HandlePlayerPositionSelectRequested(Player player)
	{
		base.HandlePlayerPositionSelectRequested(player);
		if (AllowTeamAndPositionChanges && CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
		{
			player.Server_SetGameState(PlayerPhase.PositionSelect);
			if (player.PlayerPosition != null)
			{
				player.PlayerPosition.Server_Unclaim();
			}
		}
	}

	protected override void HandlePlayerPositionClaimRequested(Player player, PlayerPosition position)
	{
		base.HandlePlayerPositionClaimRequested(player, position);
		if (!AllowTeamAndPositionChanges)
		{
			return;
		}
		if (position.IsClaimed)
		{
			if (player == position.ClaimedByPlayer)
			{
				position.Server_Unclaim();
				if (CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
				{
					player.Server_SetGameState(PlayerPhase.PositionSelect);
				}
			}
		}
		else if (position.Team == player.Team)
		{
			PlayerPosition playerPosition = player.PlayerPosition;
			position.Server_Claim(player);
			if (playerPosition != null)
			{
				playerPosition.Server_Unclaim();
			}
		}
	}

	protected override void HandlePlayerForfeitRequested(Player player)
	{
		base.HandlePlayerForfeitRequested(player);
		StartForfeitVote(player);
	}

	protected override void HandlePlayerVoteKickRequested(Player player, Player targetPlayer)
	{
		base.HandlePlayerVoteKickRequested(player, targetPlayer);
		RequestVoteKick(player, targetPlayer);
	}

	protected override void HandlePlayerKickRequested(Player player, Player targetPlayer)
	{
		base.HandlePlayerKickRequested(player, targetPlayer);
		if (base.ChatCommands.TryAuthorize(player, "/kick", out var _))
		{
			KickPlayer(player, targetPlayer);
		}
	}

	protected override void HandlePlayerBanRequested(Player player, Player targetPlayer)
	{
		base.HandlePlayerBanRequested(player, targetPlayer);
		if (base.ChatCommands.TryAuthorize(player, "/ban", out var _))
		{
			BanPlayer(player, targetPlayer);
		}
	}

	private void RequestVoteKick(Player player, Player targetPlayer)
	{
		VoteState kickVote;
		switch (VoteKickUtils.GetRequestOutcome(player, targetPlayer, out kickVote))
		{
		case VoteKickRequestOutcome.StartVote:
			StartVoteKick(player, targetPlayer);
			break;
		case VoteKickRequestOutcome.CastBallot:
			CastVote(player, kickVote.Id);
			break;
		case VoteKickRequestOutcome.Disabled:
			Server_SendErrorMessage(player, "Votekick is disabled in this game mode");
			break;
		case VoteKickRequestOutcome.PlayerNotFound:
			Server_SendErrorMessage(player, "Player not found");
			break;
		case VoteKickRequestOutcome.TargetIsSelf:
			Server_SendErrorMessage(player, "You can't votekick yourself");
			break;
		case VoteKickRequestOutcome.TargetIsAdmin:
			Server_SendErrorMessage(player, "You can't votekick an admin");
			break;
		case VoteKickRequestOutcome.AnotherVoteInProgress:
			Server_SendErrorMessage(player, "A votekick is already in progress");
			break;
		case VoteKickRequestOutcome.AlreadyVoted:
			Server_SendErrorMessage(player, "You have already voted");
			break;
		}
	}

	private void StartVoteKick(Player player, Player targetPlayer)
	{
		string targetSteamId = targetPlayer.SteamId;
		string coloredUsername = PlayerUtils.GetColoredUsername(targetPlayer);
		VoteManager.Server_StartVote(player, new VoteProposal("kick", "Kick " + coloredUsername, "use /vk or /votekick", "Kick " + coloredUsername + "?", new PlayerTeam[4]
		{
			PlayerTeam.None,
			PlayerTeam.Blue,
			PlayerTeam.Red,
			PlayerTeam.Spectator
		}, delegate
		{
			KickPlayerBySteamId(targetSteamId);
		}, targetSteamId));
	}

	private void KickPlayerBySteamId(string steamId)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if ((bool)playerBySteamId)
		{
			ServerManager.Server_KickPlayer(playerBySteamId);
		}
		else
		{
			ServerManager.TimeoutManager.AddSteamIdTimeout(steamId, ServerHostingTimings.Current.KickTimeoutSeconds);
		}
	}

	protected virtual void StartForfeitVote(Player player)
	{
		if (!PlayerUtils.IsPlayingTeam(player.Team))
		{
			Server_SendErrorMessage(player, "You must be on a team to start this vote");
			return;
		}
		if (!isGameInProgress)
		{
			Server_SendErrorMessage(player, "You can't forfeit right now");
			return;
		}
		PlayerTeam forfeitingTeam = player.Team;
		CastOrStartVote(player, new VoteProposal("forfeit", "Forfeit", "use /ff or /forfeit", "Forfeit the game?", new PlayerTeam[1] { forfeitingTeam }, delegate
		{
			ForfeitGame(forfeitingTeam);
		}));
	}

	protected override void RegisterChatCommands()
	{
		base.RegisterChatCommands();
		if (AllowVoteKick)
		{
			base.ChatCommands.Add(new ChatCommand(new string[2] { "/vk", "/votekick" }, "<player>", "Start a vote to kick a player", RunVoteKickCommand));
		}
		base.ChatCommands.Add(new ChatCommand(new string[2] { "/ff", "/forfeit" }, "", "Start a vote to forfeit the game", delegate(Player player, string[] args)
		{
			StartForfeitVote(player);
		}));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/kick" }, "<player>", "Kick a player", RunKickCommand, PlayerPermission.Moderator, 1));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/ban" }, "<player|steamId>", "Ban a player", RunBanCommand, PlayerPermission.Moderator, 1));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/unban" }, "<steamId>", "Unban a Steam ID", RunUnbanCommand, PlayerPermission.Moderator, 1));
		if (CanLeaveWarmup)
		{
			base.ChatCommands.Add(new ChatCommand(new string[1] { "/start" }, "", "Start the game", RunStartCommand, PlayerPermission.Moderator));
			base.ChatCommands.Add(new ChatCommand(new string[1] { "/warmup" }, "", "Return to warmup", RunWarmupCommand, PlayerPermission.Moderator));
		}
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/pause" }, "", "Pause the game", RunPauseCommand, PlayerPermission.Moderator));
		base.ChatCommands.Add(new ChatCommand(new string[2] { "/resume", "/unpause" }, "", "Resume the game", RunResumeCommand, PlayerPermission.Moderator));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/skip" }, "", "Skip to the next phase", RunSkipCommand, PlayerPermission.Moderator));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/time" }, "<seconds|m:ss>", "Set the time left in the current phase", RunTimeCommand, PlayerPermission.Moderator, 1));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/bots" }, "[red|blue] <count> | clear | mode <chase|rookie|destroy>", "Spawn and manage bots", new BotChatCommand(ChatManager).Run, PlayerPermission.Developer, 1));
		base.ChatCommands.Add(new ChatCommand(new string[1] { "/music" }, "list | play <track> | seek <seconds|m:ss> | pause | resume | next", "Change the music everyone hears", new MusicChatCommand(AudioManager, ChatManager).Run, PlayerPermission.Moderator, 1));
	}

	private void RunVoteKickCommand(Player player, string[] args)
	{
		if (args.Length == 0 && !VoteRegistry.TryGetTeamVoteByName("kick", player.Team, out var _))
		{
			base.ChatCommands.SendUsage(player, "/vk");
		}
		else
		{
			RequestVoteKick(player, PlayerRegistry.GetPlayerByNeedle((args.Length != 0) ? args[0] : string.Empty));
		}
	}

	private void RunKickCommand(Player player, string[] args)
	{
		KickPlayer(player, PlayerRegistry.GetPlayerByNeedle(args[0]));
	}

	private void KickPlayer(Player player, Player targetPlayer)
	{
		if (ValidateModerationTarget(player, targetPlayer, "kick"))
		{
			ServerManager.Server_KickPlayer(targetPlayer);
		}
	}

	private bool ValidateModerationTarget(Player player, Player targetPlayer, string action)
	{
		switch (PlayerModerationUtils.GetRequestOutcome(player, targetPlayer))
		{
		case ModerationRequestOutcome.PlayerNotFound:
			Server_SendErrorMessage(player, "Player not found");
			return false;
		case ModerationRequestOutcome.TargetIsSelf:
			Server_SendErrorMessage(player, "You can't " + action + " yourself");
			return false;
		case ModerationRequestOutcome.TargetIsAdmin:
			Server_SendErrorMessage(player, "You can't " + action + " an admin");
			return false;
		default:
			return true;
		}
	}

	private void RunBanCommand(Player player, string[] args)
	{
		string text = args[0];
		Player playerByNeedle = PlayerRegistry.GetPlayerByNeedle(text);
		if ((bool)playerByNeedle)
		{
			BanPlayer(player, playerByNeedle);
		}
		else if (SteamIdUtils.IsValidSteamId64(text))
		{
			ServerManager.Server_BanSteamId(text);
			ChatManager.Server_SendChatMessage("Banned Steam ID " + text, "#b8b8b8", player.OwnerClientId);
		}
		else
		{
			Server_SendErrorMessage(player, "Player not found");
		}
	}

	private void BanPlayer(Player player, Player targetPlayer)
	{
		if (ValidateModerationTarget(player, targetPlayer, "ban"))
		{
			ServerManager.Server_BanPlayer(targetPlayer);
			ChatManager.Server_SendChatMessage("Banned " + PlayerUtils.GetTaggedUsername(targetPlayer), "#b8b8b8", player.OwnerClientId);
		}
	}

	private void RunUnbanCommand(Player player, string[] args)
	{
		string text = args[0];
		if (!SteamIdUtils.IsValidSteamId64(text))
		{
			Server_SendErrorMessage(player, "Provide a SteamID64 to unban");
			return;
		}
		if (!ServerManager.Server_IsSteamIdBanned(text))
		{
			Server_SendErrorMessage(player, "Steam ID " + text + " is not banned");
			return;
		}
		ServerManager.Server_UnbanSteamId(text);
		ChatManager.Server_SendChatMessage("Unbanned Steam ID " + text, "#b8b8b8", player.OwnerClientId);
	}

	private void RunStartCommand(Player player, string[] args)
	{
		StartGame(GamePhase.PreGame);
		BroadcastAdminAction(player, "started the game");
	}

	private void RunWarmupCommand(Player player, string[] args)
	{
		StartGame();
		BroadcastAdminAction(player, "returned to warmup");
	}

	private void RunPauseCommand(Player player, string[] args)
	{
		if (!GameManager.IsTicking)
		{
			Server_SendErrorMessage(player, "The game is already paused");
			return;
		}
		GameManager.Server_StopTicking();
		BroadcastAdminAction(player, "paused the game");
	}

	private void RunResumeCommand(Player player, string[] args)
	{
		if (GameManager.IsTicking)
		{
			Server_SendErrorMessage(player, "The game is not paused");
			return;
		}
		GameManager.Server_StartTicking();
		BroadcastAdminAction(player, "resumed the game");
	}

	private void RunSkipCommand(Player player, string[] args)
	{
		GameManager.Server_ExpirePhase();
		BroadcastAdminAction(player, "skipped to the next phase");
	}

	private void RunTimeCommand(Player player, string[] args)
	{
		if (!TimeUtils.TryParseDuration(args[0], out var seconds))
		{
			base.ChatCommands.SendUsage(player, "/time");
			return;
		}
		int num = Mathf.RoundToInt(seconds);
		GameManager gameManager = GameManager;
		int? tick = num;
		gameManager.Server_SetGameState(null, tick);
		BroadcastAdminAction(player, "set the phase time to " + TimeUtils.FormatDuration(num));
	}

	private void BroadcastAdminAction(Player player, string action)
	{
		ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetColoredUsername(player) + " " + action, "#b8b8b8");
	}
}
