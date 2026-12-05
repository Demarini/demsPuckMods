using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// Token: 0x0200022F RID: 559
public class StandardGameMode<TConfig> : BaseGameMode<!0> where TConfig : StandardGameModeConfig, new()
{
	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06001158 RID: 4440 RVA: 0x00027E34 File Offset: 0x00026034
	public override GameModeClientConfig ClientConfig
	{
		get
		{
			return new GameModeClientConfig
			{
				GoalieCreaseProtection = base.Config.goalieCreaseProtection,
				MaxPeriods = base.Config.maxPeriods,
				AllowVoteKick = this.AllowVoteKick,
				AllowTeamAndPositionChanges = this.AllowTeamAndPositionChanges,
				AllowSimulatedLatency = this.AllowSimulatedLatency,
				PlayerPropAllowance = this.PlayerPropAllowance
			};
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06001159 RID: 4441 RVA: 0x00027EAC File Offset: 0x000260AC
	protected bool isGameInProgress
	{
		get
		{
			return GameplayUtils.IsGameInProgress(this.GameManager.Phase);
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x0600115A RID: 4442 RVA: 0x00027EBE File Offset: 0x000260BE
	// (set) Token: 0x0600115B RID: 4443 RVA: 0x00027EC6 File Offset: 0x000260C6
	private protected MatchPhase MatchPhase { protected get; private set; }

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x0600115C RID: 4444 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual bool CanCreateMatch
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x0600115D RID: 4445 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual bool CanLeaveWarmup
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x0600115E RID: 4446 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual bool HasWarmupPucks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x0600115F RID: 4447 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual bool AllowTeamAndPositionChanges
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06001160 RID: 4448 RVA: 0x000154BD File Offset: 0x000136BD
	protected virtual bool AllowSimulatedLatency
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06001161 RID: 4449 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual PlayerPropAllowance PlayerPropAllowance
	{
		get
		{
			return PlayerPropAllowance.Warmup;
		}
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06001162 RID: 4450 RVA: 0x00027ECF File Offset: 0x000260CF
	protected bool isReplayable
	{
		get
		{
			return this.GameManager.Phase == GamePhase.FaceOff || this.GameManager.Phase == GamePhase.Play || this.GameManager.Phase == GamePhase.BlueScore || this.GameManager.Phase == GamePhase.RedScore;
		}
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x00027F0B File Offset: 0x0002610B
	public StandardGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null) : base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x00027F24 File Offset: 0x00026124
	public override bool Initialize(Level level, ServerManager serverManager, GameManager gameManager, ChatManager chatManager, ReplayManager replayManager, VoteManager voteManager, AudioManager audioManager)
	{
		if (!base.Initialize(level, serverManager, gameManager, chatManager, replayManager, voteManager, audioManager))
		{
			return false;
		}
		if (base.Config.goalieCreaseProtection)
		{
			this.creaseProtection = new CreaseProtection();
		}
		this.statistics = new MatchStatistics(this.GameManager);
		this.statistics.Recorded += this.OnStatisticsRecorded;
		this.puckStatistics = new PuckStatistics(this.statistics);
		this.matchRecorder = new MatchRecorder(this.ServerManager.ServerConfig.gameMode);
		this.playerPropSpawner = new PlayerPropSpawner();
		this.StartGame(GamePhase.Warmup);
		this.GameManager.Server_StartTicking();
		return true;
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x00027FD8 File Offset: 0x000261D8
	public override bool Dispose()
	{
		this.CancelMatch();
		if (!base.Dispose())
		{
			return false;
		}
		CreaseProtection creaseProtection = this.creaseProtection;
		if (creaseProtection != null)
		{
			creaseProtection.Dispose();
		}
		this.creaseProtection = null;
		this.statistics.Recorded -= this.OnStatisticsRecorded;
		this.statistics.Dispose();
		this.statistics = null;
		this.puckStatistics.Dispose();
		this.puckStatistics = null;
		this.matchRecorder = null;
		this.playerPropSpawner.Server_DespawnAllSpawnedByPlayers();
		this.playerPropSpawner = null;
		this.MatchPhase = MatchPhase.None;
		return true;
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x00028069 File Offset: 0x00026269
	protected override void HandlePlayerEnterZone(Zone zone, PlayerBody playerBody)
	{
		base.HandlePlayerEnterZone(zone, playerBody);
		CreaseProtection creaseProtection = this.creaseProtection;
		if (creaseProtection == null)
		{
			return;
		}
		creaseProtection.EnterZone(zone, playerBody);
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x00028085 File Offset: 0x00026285
	protected override void HandlePlayerExitZone(Zone zone, PlayerBody playerBody)
	{
		base.HandlePlayerExitZone(zone, playerBody);
		CreaseProtection creaseProtection = this.creaseProtection;
		if (creaseProtection == null)
		{
			return;
		}
		creaseProtection.ExitZone(zone, playerBody);
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x000280A1 File Offset: 0x000262A1
	protected override void HandlePlayerBodyDespawned(PlayerBody playerBody)
	{
		base.HandlePlayerBodyDespawned(playerBody);
		CreaseProtection creaseProtection = this.creaseProtection;
		if (creaseProtection == null)
		{
			return;
		}
		creaseProtection.ForgetBody(playerBody);
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x000280BC File Offset: 0x000262BC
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
			return PlayerUtils.IsPlayingTeam(player.Team) && (player.Role == PlayerRole.Attacker || player.Role == PlayerRole.Goalie) && player.PlayerPosition != null;
		case PlayerPhase.Spectate:
			return player.Team == PlayerTeam.Spectator;
		default:
			return false;
		}
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00028130 File Offset: 0x00026330
	protected virtual void PreparePlayersForGamePhase(GamePhase gamePhase)
	{
		foreach (Player player in PlayerRegistry.GetPlayers(false))
		{
			this.PreparePlayerForGamePhase(player, gamePhase);
		}
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x00028180 File Offset: 0x00026380
	protected virtual bool IsMusicPhase(GamePhase gamePhase)
	{
		return gamePhase != GamePhase.Play;
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0002818C File Offset: 0x0002638C
	protected void Server_ApplyMusicForGamePhase(GamePhase gamePhase)
	{
		if (!this.IsMusicPhase(gamePhase))
		{
			this.AudioManager.Session.Server_SetPlaying(false);
			return;
		}
		if (this.AudioManager.Session.IsPlaying)
		{
			return;
		}
		if (this.AudioManager.Session.HasTrack)
		{
			this.AudioManager.Session.Server_SetPlaying(true);
			return;
		}
		this.AudioManager.Session.Server_PlayNextTrack();
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x000281FC File Offset: 0x000263FC
	protected virtual void PreparePlayerForGamePhase(Player player, GamePhase gamePhase)
	{
		player.Server_CancelDelayedGameState();
		switch (gamePhase)
		{
		case GamePhase.Warmup:
			if (this.CanPlayerEnterPhase(player, PlayerPhase.Play))
			{
				PlayerPhase? phase = new PlayerPhase?(PlayerPhase.Play);
				PlayerTeam? team = null;
				PlayerRole? role = null;
				float? delay = null;
				player.Server_SetGameState(phase, team, role, delay);
			}
			break;
		case GamePhase.PreGame:
			if (this.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				PlayerPhase? phase2 = new PlayerPhase?(PlayerPhase.PositionSelect);
				PlayerTeam? team2 = null;
				PlayerRole? role2 = null;
				float? delay = null;
				player.Server_SetGameState(phase2, team2, role2, delay);
			}
			break;
		case GamePhase.FaceOff:
			if (player.Phase == PlayerPhase.Play)
			{
				player.Server_SpawnCharacter(player.PlayerPosition.transform.position, player.PlayerPosition.transform.rotation, player.Role);
			}
			else if (this.CanPlayerEnterPhase(player, PlayerPhase.Play))
			{
				PlayerPhase? phase3 = new PlayerPhase?(PlayerPhase.Play);
				PlayerTeam? team3 = null;
				PlayerRole? role3 = null;
				float? delay = null;
				player.Server_SetGameState(phase3, team3, role3, delay);
			}
			break;
		case GamePhase.Play:
			if (player.Phase != PlayerPhase.Play && this.CanPlayerEnterPhase(player, PlayerPhase.Play))
			{
				PlayerPhase? phase4 = new PlayerPhase?(PlayerPhase.Play);
				float? delay = new float?(base.Config.spawnDelay);
				player.Server_SetGameState(phase4, null, null, delay);
				this.ChatManager.Server_SendChatMessage(string.Format("Spawning in {0} seconds...", base.Config.spawnDelay), "#ffe97f", new ulong[]
				{
					player.OwnerClientId
				});
			}
			break;
		case GamePhase.Replay:
			if (this.CanPlayerEnterPhase(player, PlayerPhase.Replay))
			{
				PlayerPhase? phase5 = new PlayerPhase?(PlayerPhase.Replay);
				PlayerTeam? team4 = null;
				PlayerRole? role4 = null;
				float? delay = null;
				player.Server_SetGameState(phase5, team4, role4, delay);
			}
			break;
		}
		if (player.IsCharacterSpawned)
		{
			if (gamePhase == GamePhase.FaceOff)
			{
				player.PlayerBody.Server_Freeze((RigidbodyConstraints)10);
				return;
			}
			player.PlayerBody.Server_Unfreeze();
		}
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x00028404 File Offset: 0x00026604
	protected virtual void ClearGameResult()
	{
		this.statistics.Clear();
		this.puckStatistics.Clear();
		foreach (Player player in PlayerRegistry.GetPlayers(false))
		{
			this.SyncStatistics(player);
			if (this.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
			{
				player.Server_SetGameState(new PlayerPhase?(PlayerPhase.PositionSelect), null, null, null);
				if (player.PlayerPosition != null)
				{
					player.PlayerPosition.Server_Unclaim();
				}
			}
		}
		this.gameResult = new GameResult
		{
			playerResults = MatchStatisticsRegistry.PlayerResults
		};
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x000284C8 File Offset: 0x000266C8
	protected virtual void UpdateGameResult(PlayerTeam? forfeitingTeam = null)
	{
		PlayerTeam winningTeam = (forfeitingTeam == null) ? ((this.GameManager.BlueScore > this.GameManager.RedScore) ? PlayerTeam.Blue : ((this.GameManager.BlueScore < this.GameManager.RedScore) ? PlayerTeam.Red : PlayerTeam.None)) : PlayerUtils.GetOpposingTeam(forfeitingTeam.Value).GetValueOrDefault();
		this.gameResult.winningTeam = winningTeam;
		this.gameResult.blueScore = this.GameManager.BlueScore;
		this.gameResult.redScore = this.GameManager.RedScore;
		this.gameResult.forfeit = (forfeitingTeam != null);
		this.statistics.UpdateGameWinningGoals(winningTeam);
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x00028584 File Offset: 0x00026784
	protected void SyncStatistics(Player player)
	{
		List<PlayerResult> playerResults = MatchStatisticsRegistry.GetPlayerResults(player.SteamId);
		player.Server_SetPoints(playerResults.Sum((PlayerResult playerResult) => playerResult.GetTotalGoals()), playerResults.Sum((PlayerResult playerResult) => playerResult.GetTotalAssists()));
		player.Server_SetShotStatistics(playerResults.Sum((PlayerResult playerResult) => playerResult.GetTotalShotsOnGoal()), playerResults.Sum((PlayerResult playerResult) => playerResult.goalie.saves), playerResults.Sum((PlayerResult playerResult) => playerResult.goalie.goalsAgainst));
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x00028664 File Offset: 0x00026864
	private void OnStatisticsRecorded(string steamId)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if (playerBySteamId)
		{
			this.SyncStatistics(playerBySteamId);
		}
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00028688 File Offset: 0x00026888
	protected virtual void StartGame(GamePhase phase = GamePhase.Warmup)
	{
		this.CancelMatch();
		this.ClearGameResult();
		this.UpdateGameResult(null);
		this.GameManager.Server_SetGameState(new GamePhase?(phase), new int?(base.Config.phaseDurationMap[phase]), new int?(1), new int?(0), new int?(0), new bool?(false));
		this.CreateMatch();
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x000286FC File Offset: 0x000268FC
	protected virtual void EndGame()
	{
		this.UpdateGameResult(null);
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.GameOver), new int?(base.Config.phaseDurationMap[GamePhase.GameOver]), null, null, null, null);
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x0002876C File Offset: 0x0002696C
	protected virtual void ForfeitGame(PlayerTeam forfeitingTeam)
	{
		this.UpdateGameResult(new PlayerTeam?(forfeitingTeam));
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.GameOver), new int?(base.Config.phaseDurationMap[GamePhase.GameOver]), null, null, null, null);
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x000287D7 File Offset: 0x000269D7
	protected void CreateMatch()
	{
		if (this.MatchPhase != MatchPhase.None || !this.CanCreateMatch)
		{
			return;
		}
		this.MatchPhase = MatchPhase.Created;
		this.matchRecorder.Create();
		this.HandleMatchCreated();
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x00028802 File Offset: 0x00026A02
	protected void StartMatch()
	{
		if (this.MatchPhase != MatchPhase.Created)
		{
			return;
		}
		this.MatchPhase = MatchPhase.Started;
		this.matchRecorder.Start();
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x00028820 File Offset: 0x00026A20
	protected void EndMatch()
	{
		if (this.MatchPhase == MatchPhase.None)
		{
			return;
		}
		this.MatchPhase = MatchPhase.None;
		this.matchRecorder.End(this.gameResult);
		this.HandleMatchEnded(this.gameResult);
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0002884F File Offset: 0x00026A4F
	protected void CancelMatch()
	{
		if (this.MatchPhase == MatchPhase.None)
		{
			return;
		}
		this.MatchPhase = MatchPhase.None;
		this.matchRecorder.Cancel(this.gameResult.playerResults);
		this.HandleMatchCancelled();
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x0002887D File Offset: 0x00026A7D
	protected void IssueMatchCooldown(string steamId)
	{
		this.matchRecorder.IssueCooldown(steamId);
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleMatchCreated()
	{
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleMatchEnded(GameResult gameResult)
	{
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandleMatchCancelled()
	{
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0002888B File Offset: 0x00026A8B
	protected override void HandleServerAuthenticationPhaseChanged(AuthenticationPhase oldAuthenticationPhase, AuthenticationPhase newAuthenticationPhase)
	{
		base.HandleServerAuthenticationPhaseChanged(oldAuthenticationPhase, newAuthenticationPhase);
		this.matchRecorder.HandleServerAuthenticationPhaseChanged(oldAuthenticationPhase, newAuthenticationPhase);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x000288A2 File Offset: 0x00026AA2
	protected override void HandleServerMatchCreateResponded(ServerMatchCreateRequest request, ServerMatchCreateResponse response)
	{
		base.HandleServerMatchCreateResponded(request, response);
		this.matchRecorder.HandleServerMatchCreateResponded(request, response);
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x000288B9 File Offset: 0x00026AB9
	protected override void HandleServerMatchStartResponded(ServerMatchStartRequest request, ServerMatchStartResponse response)
	{
		base.HandleServerMatchStartResponded(request, response);
		this.matchRecorder.HandleServerMatchStartResponded(request, response);
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x000288D0 File Offset: 0x00026AD0
	protected override void HandleServerMatchEndResponded(ServerMatchEndRequest request, ServerMatchEndResponse response)
	{
		base.HandleServerMatchEndResponded(request, response);
		this.matchRecorder.HandleServerMatchEndResponded(request, response);
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x000288E7 File Offset: 0x00026AE7
	protected override void HandleServerMatchCancelResponded(ServerMatchCancelRequest request, ServerMatchCancelResponse response)
	{
		base.HandleServerMatchCancelResponded(request, response);
		this.matchRecorder.HandleServerMatchCancelResponded(request, response);
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x00028900 File Offset: 0x00026B00
	protected override void HandleWarmupTimedOut()
	{
		base.HandleWarmupTimedOut();
		GamePhase gamePhase = this.CanLeaveWarmup ? GamePhase.PreGame : GamePhase.Warmup;
		this.GameManager.Server_SetGameState(new GamePhase?(gamePhase), new int?(base.Config.phaseDurationMap[gamePhase]), null, null, null, null);
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00028970 File Offset: 0x00026B70
	protected override void HandlePreGameTimedOut()
	{
		base.HandlePreGameTimedOut();
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.FaceOff), new int?(base.Config.phaseDurationMap[GamePhase.FaceOff]), null, null, null, null);
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x000289D4 File Offset: 0x00026BD4
	protected override void HandleFaceOffTimedOut()
	{
		base.HandleFaceOffTimedOut();
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.Play), new int?(this.tickRemainder), null, null, null, null);
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x00028A28 File Offset: 0x00026C28
	protected override void HandlePlayTimedOut()
	{
		base.HandlePlayTimedOut();
		if (this.GameManager.Period < base.Config.maxPeriods)
		{
			this.tickRemainder = base.Config.phaseDurationMap[GamePhase.Play];
			GameManager gameManager = this.GameManager;
			GamePhase? phase = new GamePhase?(GamePhase.Intermission);
			int? tick = new int?(base.Config.phaseDurationMap[GamePhase.Intermission]);
			int? period = new int?(this.GameManager.Period + 1);
			int? blueScore = null;
			int? redScore = null;
			bool? isOvertime = null;
			gameManager.Server_SetGameState(phase, tick, period, blueScore, redScore, isOvertime);
			return;
		}
		if (this.GameManager.BlueScore == this.GameManager.RedScore)
		{
			this.tickRemainder = base.Config.phaseDurationMap[GamePhase.Play];
			GameManager gameManager2 = this.GameManager;
			GamePhase? phase2 = new GamePhase?(GamePhase.Intermission);
			int? tick2 = new int?(base.Config.phaseDurationMap[GamePhase.Intermission]);
			int? period2 = new int?(this.GameManager.Period + 1);
			bool? isOvertime = new bool?(true);
			gameManager2.Server_SetGameState(phase2, tick2, period2, null, null, isOvertime);
			return;
		}
		this.EndGame();
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x00028B64 File Offset: 0x00026D64
	protected override void HandleBlueScoreTimedOut()
	{
		base.HandleBlueScoreTimedOut();
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.Replay), new int?(base.Config.phaseDurationMap[GamePhase.Replay]), null, null, null, null);
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x00028BC8 File Offset: 0x00026DC8
	protected override void HandleRedScoreTimedOut()
	{
		base.HandleRedScoreTimedOut();
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.Replay), new int?(base.Config.phaseDurationMap[GamePhase.Replay]), null, null, null, null);
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x00028C2C File Offset: 0x00026E2C
	protected override void HandleReplayTimedOut()
	{
		base.HandleReplayTimedOut();
		if (this.GameManager.IsOvertime)
		{
			this.EndGame();
			return;
		}
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.FaceOff), new int?(base.Config.phaseDurationMap[GamePhase.FaceOff]), null, null, null, null);
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x00028CA4 File Offset: 0x00026EA4
	protected override void HandleIntermissionTimedOut()
	{
		base.HandleIntermissionTimedOut();
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.FaceOff), new int?(base.Config.phaseDurationMap[GamePhase.FaceOff]), null, null, null, null);
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x00028D08 File Offset: 0x00026F08
	protected override void HandleGameOverTimedOut()
	{
		base.HandleGameOverTimedOut();
		this.GameManager.Server_SetGameState(new GamePhase?(GamePhase.PostGame), new int?(base.Config.phaseDurationMap[GamePhase.PostGame]), null, null, null, null);
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x00028D6D File Offset: 0x00026F6D
	protected override void HandlePostGameTimedOut()
	{
		base.HandlePostGameTimedOut();
		this.StartGame(GamePhase.Warmup);
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x00028D7C File Offset: 0x00026F7C
	protected override void HandleGamePhaseStarted(GamePhase gamePhase)
	{
		base.HandleGamePhaseStarted(gamePhase);
		this.playerPropSpawner.Server_DespawnDisallowed();
		this.Server_ApplyMusicForGamePhase(gamePhase);
		if (this.isReplayable)
		{
			this.ReplayManager.Server_StartRecording();
		}
		else
		{
			this.ReplayManager.Server_StopRecording();
		}
		if (!this.isGameInProgress)
		{
			this.VoteManager.Server_CancelVotes("forfeit");
		}
		this.PreparePlayersForGamePhase(gamePhase);
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x00028DE1 File Offset: 0x00026FE1
	protected override void HandleWarmupStarted()
	{
		base.HandleWarmupStarted();
		EventManager.Trigger<PucksDespawnRequested>();
		if (this.HasWarmupPucks)
		{
			EventManager.Trigger<PucksForPhaseSpawnRequested>(new PucksForPhaseSpawnRequested(GamePhase.Warmup));
		}
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x00028E01 File Offset: 0x00027001
	protected override void HandlePreGameStarted()
	{
		base.HandlePreGameStarted();
		EventManager.Trigger<PucksDespawnRequested>();
		this.tickRemainder = base.Config.phaseDurationMap[GamePhase.Play];
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x00028E2A File Offset: 0x0002702A
	protected override void HandleFaceOffStarted()
	{
		base.HandleFaceOffStarted();
		EventManager.Trigger<PucksDespawnRequested>();
		this.statistics.Begin();
		this.StartMatch();
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x00028E48 File Offset: 0x00027048
	protected override void HandlePlayStarted()
	{
		base.HandlePlayStarted();
		EventManager.Trigger<PucksForPhaseSpawnRequested>(new PucksForPhaseSpawnRequested(GamePhase.Play));
		this.puckStatistics.BeginFaceoff();
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x00028E66 File Offset: 0x00027066
	protected override void HandlePlayEnded()
	{
		base.HandlePlayEnded();
		this.puckStatistics.EndPlay();
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x00028E7C File Offset: 0x0002707C
	protected override void HandleBlueScoreStarted()
	{
		base.HandleBlueScoreStarted();
		this.Level.Server_PlayCheerSound((float)(base.Config.phaseDurationMap[GamePhase.BlueScore] + base.Config.phaseDurationMap[GamePhase.Replay]));
		this.Level.Server_PlayRedGoalSound();
		this.Server_StartGoalSlowMotion();
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x00028EDC File Offset: 0x000270DC
	protected override void HandleRedScoreStarted()
	{
		base.HandleRedScoreStarted();
		this.Level.Server_PlayCheerSound((float)(base.Config.phaseDurationMap[GamePhase.RedScore] + base.Config.phaseDurationMap[GamePhase.Replay]));
		this.Level.Server_PlayBlueGoalSound();
		this.Server_StartGoalSlowMotion();
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x00028F39 File Offset: 0x00027139
	protected override void HandleIntermissionStarted()
	{
		base.HandleIntermissionStarted();
		this.Level.Server_PlayHornSound();
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x00028F4C File Offset: 0x0002714C
	protected virtual void Server_StartGoalSlowMotion()
	{
		if (!base.Config.goalSlowMotion)
		{
			return;
		}
		this.GameManager.Server_StartSlowMotion(0.35f, 0.08f, 0.28f, 0.42f, 1f, 0f);
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x00028F8C File Offset: 0x0002718C
	protected virtual void Server_ScheduleReplaySlowMotion(Player goalPlayer, Puck puck)
	{
		if (!base.Config.goalSlowMotion)
		{
			return;
		}
		if (!puck)
		{
			return;
		}
		float? num = this.Server_GetReplaySlowMotionTouchTime(goalPlayer, puck);
		if (num != null)
		{
			this.Server_ScheduleReplayScorerTouchSlowMotion(num.Value);
		}
		this.Server_ScheduleReplayGoalEntrySlowMotion(Time.time);
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x00028FDF File Offset: 0x000271DF
	protected virtual void Server_ScheduleReplayScorerTouchSlowMotion(float touchTime)
	{
		this.ReplayManager.Server_ScheduleSlowMotionAtWorldTime(touchTime - 0.6f, 0.3f, 0.5f, 0.45f, 0.5f, 0.95f, 12f);
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x00029011 File Offset: 0x00027211
	protected virtual void Server_ScheduleReplayGoalEntrySlowMotion(float goalTime)
	{
		this.ReplayManager.Server_ScheduleSlowMotionAtWorldTime(goalTime - 0.4f, 0.3f, 0.4f, 0.4f, 0.5f, 0.95f, 12f);
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x00029044 File Offset: 0x00027244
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
			return new float?(time);
		}
		float num;
		if (goalPlayer != null && lastContactTimeByPlayer.TryGetValue(goalPlayer, out num) && time - num <= 3f)
		{
			return new float?(num);
		}
		KeyValuePair<Player, float> lastTouch = StandardGameMode<!0>.GetLastTouch(lastContactTimeByPlayer);
		if (puck.IsActivelyTouchedBy(lastTouch.Key))
		{
			return new float?(time);
		}
		return new float?(lastTouch.Value);
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x000290D4 File Offset: 0x000272D4
	private static KeyValuePair<Player, float> GetLastTouch(IReadOnlyDictionary<Player, float> touches)
	{
		KeyValuePair<Player, float> result = new KeyValuePair<Player, float>(null, float.MinValue);
		foreach (KeyValuePair<Player, float> keyValuePair in touches)
		{
			if (keyValuePair.Value > result.Value)
			{
				result = keyValuePair;
			}
		}
		return result;
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x00029138 File Offset: 0x00027338
	protected override void HandleReplayStarted()
	{
		base.HandleReplayStarted();
		this.GameManager.Server_StopSlowMotion(true);
		EventManager.Trigger<PucksDespawnRequested>();
		this.ReplayManager.Server_StartReplaying((float)base.Config.phaseDurationMap[GamePhase.Replay]);
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x00029174 File Offset: 0x00027374
	protected override void HandleGameOverStarted()
	{
		base.HandleGameOverStarted();
		PlayerTeam winningTeam = this.gameResult.winningTeam;
		if (this.gameResult.forfeit)
		{
			string str = PlayerUtils.WrapInTeamColor(winningTeam.ToString(), winningTeam);
			this.ChatManager.Server_BroadcastChatMessage("Game Over! " + str + " team wins by forfeit!", "#ffe97f");
		}
		else
		{
			PlayerTeam team = (winningTeam == PlayerTeam.Blue) ? PlayerTeam.Red : PlayerTeam.Blue;
			int num = Mathf.Max(this.gameResult.blueScore, this.gameResult.redScore);
			int num2 = Mathf.Min(this.gameResult.blueScore, this.gameResult.redScore);
			string content = string.Concat(new string[]
			{
				"Game Over! ",
				PlayerUtils.WrapInTeamColor(winningTeam.ToString(), winningTeam),
				" team wins with a score of ",
				PlayerUtils.WrapInTeamColor(num.ToString(), winningTeam),
				" to ",
				PlayerUtils.WrapInTeamColor(num2.ToString(), team),
				"!"
			});
			this.ChatManager.Server_BroadcastChatMessage(content, "#ffe97f");
		}
		this.Level.Server_PlayBlueGoalSound();
		this.Level.Server_PlayRedGoalSound();
		this.Level.Server_PlayHornSound();
		this.EndMatch();
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x000292B7 File Offset: 0x000274B7
	protected override void HandleReplayEnded()
	{
		base.HandleReplayEnded();
		this.ReplayManager.Server_StopReplaying();
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x000292CA File Offset: 0x000274CA
	protected override void HandlePlayerJoined(Player player)
	{
		base.HandlePlayerJoined(player);
		this.SyncStatistics(player);
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x000292DA File Offset: 0x000274DA
	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		if (player.PlayerPosition != null)
		{
			player.PlayerPosition.Server_Unclaim();
		}
		this.playerPropSpawner.Server_DespawnAll(player);
		this.playerPropSpawner.Forget(player);
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00029314 File Offset: 0x00027514
	protected override void HandlePlayerOwnPropSpawnRequested(Player player, PropType type)
	{
		base.HandlePlayerOwnPropSpawnRequested(player, type);
		this.playerPropSpawner.Server_Spawn(player, type);
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x0002932B File Offset: 0x0002752B
	protected override void HandlePlayerOwnPropDespawnRequested(Player player, Prop prop)
	{
		base.HandlePlayerOwnPropDespawnRequested(player, prop);
		this.playerPropSpawner.Server_Despawn(player, prop);
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x00029342 File Offset: 0x00027542
	protected override void HandlePlayerOwnPropKindDespawnRequested(Player player, PropType type)
	{
		base.HandlePlayerOwnPropKindDespawnRequested(player, type);
		this.playerPropSpawner.Server_DespawnOfType(player, type);
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x0002935C File Offset: 0x0002755C
	protected override void HandlePlayerPhaseChanged(Player player, PlayerPhase oldPhase, PlayerPhase newPhase)
	{
		base.HandlePlayerPhaseChanged(player, oldPhase, newPhase);
		switch (newPhase)
		{
		case PlayerPhase.PositionSelect:
			if (player.IsCharacterSpawned)
			{
				player.Server_DespawnCharacter();
				return;
			}
			break;
		case PlayerPhase.Play:
			player.Server_SpawnCharacter(player.PlayerPosition.transform.position, player.PlayerPosition.transform.rotation, player.Role);
			return;
		case PlayerPhase.Replay:
			if (player.IsCharacterSpawned)
			{
				player.Server_DespawnCharacter();
				return;
			}
			break;
		case PlayerPhase.Spectate:
			player.Server_SpawnSpectatorCamera(Vector3.zero, Quaternion.identity);
			return;
		default:
			if (player.IsCharacterSpawned)
			{
				player.Server_DespawnCharacter();
			}
			if (player.PlayerPosition != null)
			{
				player.PlayerPosition.Server_Unclaim();
			}
			break;
		}
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x0002940F File Offset: 0x0002760F
	protected override void HandlePlayerTeamChanged(Player player, PlayerTeam oldPlayerTeam, PlayerTeam newPlayerTeam)
	{
		base.HandlePlayerTeamChanged(player, oldPlayerTeam, newPlayerTeam);
		this.statistics.AddPlayerResult(player.SteamId, newPlayerTeam);
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x0002942C File Offset: 0x0002762C
	protected override void HandlePlayerPositionChanged(Player player, PlayerPosition oldPlayerPosition, PlayerPosition newPlayerPosition)
	{
		base.HandlePlayerPositionChanged(player, oldPlayerPosition, newPlayerPosition);
		PlayerRole? role;
		if (newPlayerPosition == null)
		{
			role = new PlayerRole?(PlayerRole.None);
			player.Server_SetGameState(null, null, role, null);
			return;
		}
		role = new PlayerRole?(newPlayerPosition.Role);
		player.Server_SetGameState(null, null, role, null);
		this.PreparePlayerForGamePhase(player, this.GameManager.Phase);
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x000294B8 File Offset: 0x000276B8
	protected override void HandleGoalScored(PlayerTeam byTeam, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer, Puck puck)
	{
		base.HandleGoalScored(byTeam, goalPlayer, assistPlayer, secondAssistPlayer, puck);
		this.tickRemainder = this.GameManager.Tick;
		this.Server_ScheduleReplaySlowMotion(goalPlayer, puck);
		if (goalPlayer)
		{
			this.ReplayManager.Server_ScheduleCellyCam(goalPlayer.OwnerClientId, 0.75f);
		}
		if (byTeam != PlayerTeam.Blue)
		{
			if (byTeam == PlayerTeam.Red)
			{
				GameManager gameManager = this.GameManager;
				GamePhase? phase = new GamePhase?(GamePhase.RedScore);
				int? tick = new int?(base.Config.phaseDurationMap[GamePhase.RedScore]);
				int? num = new int?(this.GameManager.RedScore + 1);
				gameManager.Server_SetGameState(phase, tick, null, null, num, null);
			}
		}
		else
		{
			GameManager gameManager2 = this.GameManager;
			GamePhase? phase2 = new GamePhase?(GamePhase.BlueScore);
			int? tick2 = new int?(base.Config.phaseDurationMap[GamePhase.BlueScore]);
			int? num = new int?(this.GameManager.BlueScore + 1);
			gameManager2.Server_SetGameState(phase2, tick2, null, num, null, null);
		}
		if (puck)
		{
			string text = puck.Speed.ToString(CultureInfo.InvariantCulture);
			string text2 = puck.ShotSpeed.ToString(CultureInfo.InvariantCulture);
			this.ChatManager.Server_BroadcastChatMessage(string.Concat(new string[]
			{
				"Goal scored! <united>",
				text,
				"</united> &units across the line, <united>",
				text2,
				"</united> &units from the stick."
			}), "#ffe97f");
		}
		else
		{
			this.ChatManager.Server_BroadcastChatMessage("Goal scored!", "#ffe97f");
		}
		this.UpdateGameResult(null);
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x00029668 File Offset: 0x00027868
	protected override void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		base.HandlePuckEnterGoal(team, puck);
		if (this.GameManager.Phase != GamePhase.Play)
		{
			return;
		}
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(team);
		if (opposingTeam == null)
		{
			return;
		}
		List<PlayerSnapshot> goalCredits = this.puckStatistics.GetGoalCredits(puck, opposingTeam.Value);
		PlayerSnapshot? credit = StandardGameMode<!0>.GetCredit(goalCredits, 0);
		PlayerSnapshot? credit2 = StandardGameMode<!0>.GetCredit(goalCredits, 1);
		PlayerSnapshot? credit3 = StandardGameMode<!0>.GetCredit(goalCredits, 2);
		this.puckStatistics.HandleGoal(puck, credit);
		this.statistics.RecordGoal(opposingTeam.Value, credit, credit2, credit3);
		Player creditedPlayer = StandardGameMode<!0>.GetCreditedPlayer(credit);
		Player creditedPlayer2 = StandardGameMode<!0>.GetCreditedPlayer(credit2);
		Player creditedPlayer3 = StandardGameMode<!0>.GetCreditedPlayer(credit3);
		this.ScoreGoal(opposingTeam.Value, creditedPlayer, creditedPlayer2, creditedPlayer3, puck);
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x00029718 File Offset: 0x00027918
	private static PlayerSnapshot? GetCredit(List<PlayerSnapshot> credits, int index)
	{
		if (index >= credits.Count)
		{
			return null;
		}
		return new PlayerSnapshot?(credits[index]);
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x00029744 File Offset: 0x00027944
	private static Player GetCreditedPlayer(PlayerSnapshot? credit)
	{
		if (credit != null)
		{
			return PlayerRegistry.GetPlayerBySteamId(credit.GetValueOrDefault().SteamId);
		}
		return null;
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x00029772 File Offset: 0x00027972
	protected override void HandlePuckTouched(Puck puck, Player player, bool isStick)
	{
		base.HandlePuckTouched(puck, player, isStick);
		this.puckStatistics.HandleTouch(puck, player, isStick);
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0002978B File Offset: 0x0002798B
	protected override void HandlePuckReleased(Puck puck, Player player, bool isStick, Vector3 position, Vector3 velocity, float releasedAt)
	{
		base.HandlePuckReleased(puck, player, isStick, position, velocity, releasedAt);
		if (isStick)
		{
			this.puckStatistics.HandleStickRelease(puck, player, position, velocity);
		}
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x000297B0 File Offset: 0x000279B0
	protected override void HandlePuckControlGained(Puck puck, Player player)
	{
		base.HandlePuckControlGained(puck, player);
		this.puckStatistics.HandleControlGained(puck, player);
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x000297C7 File Offset: 0x000279C7
	protected override void HandlePuckControlLost(Puck puck, Player player, PuckControlLossReason reason)
	{
		base.HandlePuckControlLost(puck, player, reason);
		this.puckStatistics.HandleControlLost(puck, player, reason);
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x000297E0 File Offset: 0x000279E0
	protected override void HandlePuckDespawned(Puck puck)
	{
		base.HandlePuckDespawned(puck);
		this.puckStatistics.HandlePuckDespawned(puck);
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x000297F5 File Offset: 0x000279F5
	protected override void HandlePlayerBodyTackled(PlayerBody playerBody, PlayerBody targetPlayerBody)
	{
		base.HandlePlayerBodyTackled(playerBody, targetPlayerBody);
		this.statistics.RecordHit(playerBody, targetPlayerBody);
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x0002980C File Offset: 0x00027A0C
	protected override void HandlePlayerPositionSelectRequested(Player player)
	{
		base.HandlePlayerPositionSelectRequested(player);
		if (!this.AllowTeamAndPositionChanges)
		{
			return;
		}
		if (this.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
		{
			player.Server_SetGameState(new PlayerPhase?(PlayerPhase.PositionSelect), null, null, null);
			if (player.PlayerPosition != null)
			{
				player.PlayerPosition.Server_Unclaim();
			}
		}
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x00029874 File Offset: 0x00027A74
	protected override void HandlePlayerPositionClaimRequested(Player player, PlayerPosition position)
	{
		base.HandlePlayerPositionClaimRequested(player, position);
		if (!this.AllowTeamAndPositionChanges)
		{
			return;
		}
		if (position.IsClaimed)
		{
			if (player == position.ClaimedByPlayer)
			{
				position.Server_Unclaim();
				if (this.CanPlayerEnterPhase(player, PlayerPhase.PositionSelect))
				{
					player.Server_SetGameState(new PlayerPhase?(PlayerPhase.PositionSelect), null, null, null);
					return;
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

	// Token: 0x060011B2 RID: 4530 RVA: 0x0002990B File Offset: 0x00027B0B
	protected override void HandlePlayerForfeitRequested(Player player)
	{
		base.HandlePlayerForfeitRequested(player);
		this.StartForfeitVote(player);
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x0002991B File Offset: 0x00027B1B
	protected override void HandlePlayerVoteKickRequested(Player player, Player targetPlayer)
	{
		base.HandlePlayerVoteKickRequested(player, targetPlayer);
		this.RequestVoteKick(player, targetPlayer);
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00029930 File Offset: 0x00027B30
	protected override void HandlePlayerKickRequested(Player player, Player targetPlayer)
	{
		base.HandlePlayerKickRequested(player, targetPlayer);
		ChatCommand chatCommand;
		if (base.ChatCommands.TryAuthorize(player, "/kick", out chatCommand))
		{
			this.KickPlayer(player, targetPlayer);
		}
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x00029964 File Offset: 0x00027B64
	protected override void HandlePlayerBanRequested(Player player, Player targetPlayer)
	{
		base.HandlePlayerBanRequested(player, targetPlayer);
		ChatCommand chatCommand;
		if (base.ChatCommands.TryAuthorize(player, "/ban", out chatCommand))
		{
			this.BanPlayer(player, targetPlayer);
		}
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x00029998 File Offset: 0x00027B98
	private void RequestVoteKick(Player player, Player targetPlayer)
	{
		VoteState voteState;
		switch (VoteKickUtils.GetRequestOutcome(player, targetPlayer, out voteState))
		{
		case VoteKickRequestOutcome.StartVote:
			this.StartVoteKick(player, targetPlayer);
			return;
		case VoteKickRequestOutcome.CastBallot:
			base.CastVote(player, voteState.Id, true);
			return;
		case VoteKickRequestOutcome.Disabled:
			base.Server_SendErrorMessage(player, "Votekick is disabled in this game mode");
			return;
		case VoteKickRequestOutcome.PlayerNotFound:
			base.Server_SendErrorMessage(player, "Player not found");
			return;
		case VoteKickRequestOutcome.TargetIsSelf:
			base.Server_SendErrorMessage(player, "You can't votekick yourself");
			return;
		case VoteKickRequestOutcome.TargetIsAdmin:
			base.Server_SendErrorMessage(player, "You can't votekick an admin");
			return;
		case VoteKickRequestOutcome.AnotherVoteInProgress:
			base.Server_SendErrorMessage(player, "A votekick is already in progress");
			return;
		case VoteKickRequestOutcome.AlreadyVoted:
			base.Server_SendErrorMessage(player, "You have already voted");
			return;
		default:
			return;
		}
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00029A3C File Offset: 0x00027C3C
	private void StartVoteKick(Player player, Player targetPlayer)
	{
		string targetSteamId = targetPlayer.SteamId;
		string coloredUsername = PlayerUtils.GetColoredUsername(targetPlayer);
		this.VoteManager.Server_StartVote(player, new VoteProposal("kick", "Kick " + coloredUsername, "use /vk or /votekick", "Kick " + coloredUsername + "?", new PlayerTeam[]
		{
			PlayerTeam.None,
			PlayerTeam.Blue,
			PlayerTeam.Red,
			PlayerTeam.Spectator
		}, delegate()
		{
			this.KickPlayerBySteamId(targetSteamId);
		}, targetSteamId));
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x00029AC4 File Offset: 0x00027CC4
	private void KickPlayerBySteamId(string steamId)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if (playerBySteamId)
		{
			this.ServerManager.Server_KickPlayer(playerBySteamId, DisconnectionCode.Kicked, null, true);
			return;
		}
		this.ServerManager.TimeoutManager.AddSteamIdTimeout(steamId, 60f);
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x00029B08 File Offset: 0x00027D08
	protected virtual void StartForfeitVote(Player player)
	{
		if (!PlayerUtils.IsPlayingTeam(player.Team))
		{
			base.Server_SendErrorMessage(player, "You must be on a team to start this vote");
			return;
		}
		if (!this.isGameInProgress)
		{
			base.Server_SendErrorMessage(player, "You can't forfeit right now");
			return;
		}
		PlayerTeam forfeitingTeam = player.Team;
		base.CastOrStartVote(player, new VoteProposal("forfeit", "Forfeit", "use /ff or /forfeit", "Forfeit the game?", new PlayerTeam[]
		{
			forfeitingTeam
		}, delegate()
		{
			this.ForfeitGame(forfeitingTeam);
		}, ""));
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x060011BA RID: 4538 RVA: 0x000154F1 File Offset: 0x000136F1
	protected virtual bool AllowVoteKick
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x00029BA0 File Offset: 0x00027DA0
	protected override void RegisterChatCommands()
	{
		base.RegisterChatCommands();
		if (this.AllowVoteKick)
		{
			base.ChatCommands.Add(new ChatCommand(new string[]
			{
				"/vk",
				"/votekick"
			}, "<player>", "Start a vote to kick a player", new Action<Player, string[]>(this.RunVoteKickCommand), PlayerPermission.Everyone, 0));
		}
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/ff",
			"/forfeit"
		}, "", "Start a vote to forfeit the game", delegate(Player player, string[] args)
		{
			this.StartForfeitVote(player);
		}, PlayerPermission.Everyone, 0));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/kick"
		}, "<player>", "Kick a player", new Action<Player, string[]>(this.RunKickCommand), PlayerPermission.Moderator, 1));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/ban"
		}, "<player|steamId>", "Ban a player", new Action<Player, string[]>(this.RunBanCommand), PlayerPermission.Moderator, 1));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/unban"
		}, "<steamId>", "Unban a Steam ID", new Action<Player, string[]>(this.RunUnbanCommand), PlayerPermission.Moderator, 1));
		if (this.CanLeaveWarmup)
		{
			base.ChatCommands.Add(new ChatCommand(new string[]
			{
				"/start"
			}, "", "Start the game", new Action<Player, string[]>(this.RunStartCommand), PlayerPermission.Moderator, 0));
			base.ChatCommands.Add(new ChatCommand(new string[]
			{
				"/warmup"
			}, "", "Return to warmup", new Action<Player, string[]>(this.RunWarmupCommand), PlayerPermission.Moderator, 0));
		}
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/pause"
		}, "", "Pause the game", new Action<Player, string[]>(this.RunPauseCommand), PlayerPermission.Moderator, 0));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/resume",
			"/unpause"
		}, "", "Resume the game", new Action<Player, string[]>(this.RunResumeCommand), PlayerPermission.Moderator, 0));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/skip"
		}, "", "Skip to the next phase", new Action<Player, string[]>(this.RunSkipCommand), PlayerPermission.Moderator, 0));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/time"
		}, "<seconds|m:ss>", "Set the time left in the current phase", new Action<Player, string[]>(this.RunTimeCommand), PlayerPermission.Moderator, 1));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/bots"
		}, "[red|blue] <count> | clear | mode <chase|rookie|destroy>", "Spawn and manage bots", new Action<Player, string[]>(new BotChatCommand(this.ChatManager).Run), PlayerPermission.Developer, 1));
		base.ChatCommands.Add(new ChatCommand(new string[]
		{
			"/music"
		}, "list | play <track> | seek <seconds|m:ss> | pause | resume | next", "Change the music everyone hears", new Action<Player, string[]>(new MusicChatCommand(this.AudioManager, this.ChatManager).Run), PlayerPermission.Moderator, 1));
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00029EB4 File Offset: 0x000280B4
	private void RunVoteKickCommand(Player player, string[] args)
	{
		VoteState voteState;
		if (args.Length == 0 && !VoteRegistry.TryGetTeamVoteByName("kick", player.Team, out voteState))
		{
			base.ChatCommands.SendUsage(player, "/vk");
			return;
		}
		this.RequestVoteKick(player, PlayerRegistry.GetPlayerByNeedle((args.Length != 0) ? args[0] : string.Empty, true));
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x00029F06 File Offset: 0x00028106
	private void RunKickCommand(Player player, string[] args)
	{
		this.KickPlayer(player, PlayerRegistry.GetPlayerByNeedle(args[0], true));
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x00029F18 File Offset: 0x00028118
	private void KickPlayer(Player player, Player targetPlayer)
	{
		if (this.ValidateModerationTarget(player, targetPlayer, "kick"))
		{
			this.ServerManager.Server_KickPlayer(targetPlayer, DisconnectionCode.Kicked, null, true);
		}
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x00029F38 File Offset: 0x00028138
	private bool ValidateModerationTarget(Player player, Player targetPlayer, string action)
	{
		switch (PlayerModerationUtils.GetRequestOutcome(player, targetPlayer))
		{
		case ModerationRequestOutcome.PlayerNotFound:
			base.Server_SendErrorMessage(player, "Player not found");
			return false;
		case ModerationRequestOutcome.TargetIsSelf:
			base.Server_SendErrorMessage(player, "You can't " + action + " yourself");
			return false;
		case ModerationRequestOutcome.TargetIsAdmin:
			base.Server_SendErrorMessage(player, "You can't " + action + " an admin");
			return false;
		default:
			return true;
		}
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x00029FA4 File Offset: 0x000281A4
	private void RunBanCommand(Player player, string[] args)
	{
		string text = args[0];
		Player playerByNeedle = PlayerRegistry.GetPlayerByNeedle(text, true);
		if (playerByNeedle)
		{
			this.BanPlayer(player, playerByNeedle);
			return;
		}
		if (SteamIdUtils.IsValidSteamId64(text))
		{
			this.ServerManager.Server_BanSteamId(text);
			this.ChatManager.Server_SendChatMessage("Banned Steam ID " + text, "#b8b8b8", new ulong[]
			{
				player.OwnerClientId
			});
			return;
		}
		base.Server_SendErrorMessage(player, "Player not found");
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x0002A01C File Offset: 0x0002821C
	private void BanPlayer(Player player, Player targetPlayer)
	{
		if (!this.ValidateModerationTarget(player, targetPlayer, "ban"))
		{
			return;
		}
		this.ServerManager.Server_BanPlayer(targetPlayer);
		this.ChatManager.Server_SendChatMessage("Banned " + PlayerUtils.GetTaggedUsername(targetPlayer), "#b8b8b8", new ulong[]
		{
			player.OwnerClientId
		});
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x0002A074 File Offset: 0x00028274
	private void RunUnbanCommand(Player player, string[] args)
	{
		string text = args[0];
		if (!SteamIdUtils.IsValidSteamId64(text))
		{
			base.Server_SendErrorMessage(player, "Provide a SteamID64 to unban");
			return;
		}
		if (!this.ServerManager.Server_IsSteamIdBanned(text))
		{
			base.Server_SendErrorMessage(player, "Steam ID " + text + " is not banned");
			return;
		}
		this.ServerManager.Server_UnbanSteamId(text);
		this.ChatManager.Server_SendChatMessage("Unbanned Steam ID " + text, "#b8b8b8", new ulong[]
		{
			player.OwnerClientId
		});
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x0002A0F6 File Offset: 0x000282F6
	private void RunStartCommand(Player player, string[] args)
	{
		this.StartGame(GamePhase.PreGame);
		this.BroadcastAdminAction(player, "started the game");
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0002A10B File Offset: 0x0002830B
	private void RunWarmupCommand(Player player, string[] args)
	{
		this.StartGame(GamePhase.Warmup);
		this.BroadcastAdminAction(player, "returned to warmup");
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0002A120 File Offset: 0x00028320
	private void RunPauseCommand(Player player, string[] args)
	{
		if (!this.GameManager.IsTicking)
		{
			base.Server_SendErrorMessage(player, "The game is already paused");
			return;
		}
		this.GameManager.Server_StopTicking();
		this.BroadcastAdminAction(player, "paused the game");
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0002A153 File Offset: 0x00028353
	private void RunResumeCommand(Player player, string[] args)
	{
		if (this.GameManager.IsTicking)
		{
			base.Server_SendErrorMessage(player, "The game is not paused");
			return;
		}
		this.GameManager.Server_StartTicking();
		this.BroadcastAdminAction(player, "resumed the game");
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x0002A186 File Offset: 0x00028386
	private void RunSkipCommand(Player player, string[] args)
	{
		this.GameManager.Server_ExpirePhase();
		this.BroadcastAdminAction(player, "skipped to the next phase");
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x0002A1A0 File Offset: 0x000283A0
	private void RunTimeCommand(Player player, string[] args)
	{
		float f;
		if (!TimeUtils.TryParseDuration(args[0], out f))
		{
			base.ChatCommands.SendUsage(player, "/time");
			return;
		}
		int num = Mathf.RoundToInt(f);
		GameManager gameManager = this.GameManager;
		int? tick = new int?(num);
		gameManager.Server_SetGameState(null, tick, null, null, null, null);
		this.BroadcastAdminAction(player, "set the phase time to " + TimeUtils.FormatDuration((float)num));
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x0002A22F File Offset: 0x0002842F
	private void BroadcastAdminAction(Player player, string action)
	{
		this.ChatManager.Server_BroadcastChatMessage(PlayerUtils.GetColoredUsername(player) + " " + action, "#b8b8b8");
	}

	// Token: 0x0400062C RID: 1580
	protected int tickRemainder;

	// Token: 0x0400062D RID: 1581
	protected GameResult gameResult = new GameResult();

	// Token: 0x0400062E RID: 1582
	protected CreaseProtection creaseProtection;

	// Token: 0x0400062F RID: 1583
	protected MatchStatistics statistics;

	// Token: 0x04000630 RID: 1584
	protected PuckStatistics puckStatistics;

	// Token: 0x04000631 RID: 1585
	private MatchRecorder matchRecorder;

	// Token: 0x04000632 RID: 1586
	private PlayerPropSpawner playerPropSpawner;
}
