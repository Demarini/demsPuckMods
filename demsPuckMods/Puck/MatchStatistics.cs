using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class MatchStatistics
{
	private readonly record struct GoalRecord(PlayerTeam Team, PlayerSnapshot? Scorer);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MatchStatistics");

	private readonly GameManager gameManager;

	private readonly List<GoalRecord> goalRecords = new List<GoalRecord>();

	private bool hasBegun;

	public bool IsRecording => gameManager.Phase == GamePhase.Play;

	public event Action<string> Recorded;

	public MatchStatistics(GameManager gameManager)
	{
		this.gameManager = gameManager;
		PhysicsManager.OnAfterSimulate += OnAfterSimulate;
	}

	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= OnAfterSimulate;
		Clear();
	}

	public void Begin()
	{
		if (hasBegun)
		{
			return;
		}
		hasBegun = true;
		foreach (Player player in PlayerRegistry.GetPlayers())
		{
			AddPlayerResult(player.SteamId, player.Team);
		}
	}

	public void AddPlayerResult(string steamId, PlayerTeam team)
	{
		if (hasBegun)
		{
			MatchStatisticsRegistry.GetOrAdd(steamId, team);
		}
	}

	public void Clear()
	{
		MatchStatisticsRegistry.Clear();
		goalRecords.Clear();
		hasBegun = false;
	}

	public void RecordGoal(PlayerTeam byTeam, PlayerSnapshot? scorer, PlayerSnapshot? primaryAssister, PlayerSnapshot? secondaryAssister)
	{
		if (!IsRecording)
		{
			return;
		}
		goalRecords.Add(new GoalRecord(byTeam, scorer));
		Logger.Info($"Goal for {byTeam} by {PlayerSnapshot.Describe(scorer)}, assisted by {PlayerSnapshot.Describe(primaryAssister)} and {PlayerSnapshot.Describe(secondaryAssister)}");
		if (scorer.HasValue)
		{
			PlayerSnapshot valueOrDefault = scorer.GetValueOrDefault();
			RecordForRole(valueOrDefault, delegate(RoleStatistics statistics)
			{
				statistics.goals++;
			});
		}
		if (primaryAssister.HasValue)
		{
			PlayerSnapshot valueOrDefault2 = primaryAssister.GetValueOrDefault();
			RecordForRole(valueOrDefault2, delegate(RoleStatistics statistics)
			{
				statistics.primaryAssists++;
			});
		}
		if (secondaryAssister.HasValue)
		{
			PlayerSnapshot valueOrDefault3 = secondaryAssister.GetValueOrDefault();
			RecordForRole(valueOrDefault3, delegate(RoleStatistics statistics)
			{
				statistics.secondaryAssists++;
			});
		}
		RecordGoalAgainst(byTeam);
	}

	public void UpdateGameWinningGoals(PlayerTeam winningTeam)
	{
		int losingScore = ((winningTeam == PlayerTeam.Blue) ? gameManager.RedScore : gameManager.BlueScore);
		foreach (PlayerResult playerResult in MatchStatisticsRegistry.PlayerResults)
		{
			playerResult.skater.gameWinningGoals = 0;
			playerResult.goalie.gameWinningGoals = 0;
		}
		PlayerSnapshot? playerSnapshot = FindGameWinningGoal(winningTeam, losingScore)?.Scorer;
		if (playerSnapshot.HasValue)
		{
			PlayerSnapshot valueOrDefault = playerSnapshot.GetValueOrDefault();
			RecordForRole(valueOrDefault, delegate(RoleStatistics statistics)
			{
				statistics.gameWinningGoals++;
			});
		}
	}

	public void RecordPassAttempted(PlayerSnapshot passer)
	{
		Logger.Info("Pass attempted by " + PlayerSnapshot.Describe(passer));
		RecordForRole(passer, delegate(RoleStatistics statistics)
		{
			statistics.passesAttempted++;
		});
	}

	public void RecordPassCompleted(PlayerSnapshot passer)
	{
		Logger.Info("Pass completed by " + PlayerSnapshot.Describe(passer));
		RecordForRole(passer, delegate(RoleStatistics statistics)
		{
			statistics.passesCompleted++;
		});
	}

	public void RecordShotAttempt(PlayerSnapshot shooter)
	{
		Logger.Info("Shot attempt by " + PlayerSnapshot.Describe(shooter));
		RecordForRole(shooter, delegate(RoleStatistics statistics)
		{
			statistics.shotAttempts++;
		});
	}

	public void RecordShotOnGoal(PlayerSnapshot shooter)
	{
		Logger.Info("Shot on goal by " + PlayerSnapshot.Describe(shooter));
		RecordForRole(shooter, delegate(RoleStatistics statistics)
		{
			statistics.shotsOnGoal++;
		});
	}

	public void RecordBlockedShot(PlayerSnapshot blocker)
	{
		Logger.Info("Blocked shot by " + PlayerSnapshot.Describe(blocker));
		RecordForSkater(blocker, delegate(SkaterStatistics statistics)
		{
			statistics.blockedShots++;
		});
	}

	public void RecordSave(PlayerSnapshot goalie)
	{
		Logger.Info("Save by " + PlayerSnapshot.Describe(goalie));
		RecordForGoalie(goalie, delegate(GoalieStatistics statistics)
		{
			statistics.saves++;
		});
	}

	public void RecordTakeaway(PlayerSnapshot taker, PlayerSnapshot loser)
	{
		Logger.Info("Takeaway by " + PlayerSnapshot.Describe(taker) + ", giveaway by " + PlayerSnapshot.Describe(loser));
		RecordForRole(taker, delegate(RoleStatistics statistics)
		{
			statistics.takeaways++;
		});
		RecordForRole(loser, delegate(RoleStatistics statistics)
		{
			statistics.giveaways++;
		});
	}

	public void RecordFaceoffWon(PlayerSnapshot center)
	{
		Logger.Info("Faceoff won by " + PlayerSnapshot.Describe(center));
		RecordForSkater(center, delegate(SkaterStatistics statistics)
		{
			statistics.faceoffsWon++;
		});
	}

	public void RecordFaceoffLost(PlayerSnapshot center)
	{
		Logger.Info("Faceoff lost by " + PlayerSnapshot.Describe(center));
		RecordForSkater(center, delegate(SkaterStatistics statistics)
		{
			statistics.faceoffsLost++;
		});
	}

	public void RecordHit(PlayerBody playerBody, PlayerBody targetPlayerBody)
	{
		if (IsRecording && IsOpponent(playerBody.Player, targetPlayerBody.Player))
		{
			PlayerSnapshot playerSnapshot = PlayerSnapshot.From(playerBody.Player);
			Logger.Info("Hit by " + PlayerSnapshot.Describe(playerSnapshot) + " on " + PlayerSnapshot.Describe(PlayerSnapshot.From(targetPlayerBody.Player)));
			RecordForRole(playerSnapshot, delegate(RoleStatistics statistics)
			{
				statistics.hits++;
			});
		}
	}

	private void RecordGoalAgainst(PlayerTeam byTeam)
	{
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(byTeam);
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			if (player.Team == opposingTeam && player.Role == PlayerRole.Goalie && IsOnIce(player))
			{
				PlayerSnapshot playerSnapshot = PlayerSnapshot.From(player);
				Logger.Info("Goal against " + PlayerSnapshot.Describe(playerSnapshot));
				RecordForGoalie(playerSnapshot, delegate(GoalieStatistics statistics)
				{
					statistics.goalsAgainst++;
				});
			}
		}
	}

	private GoalRecord? FindGameWinningGoal(PlayerTeam winningTeam, int losingScore)
	{
		int num = 0;
		foreach (GoalRecord goalRecord in goalRecords)
		{
			if (goalRecord.Team == winningTeam)
			{
				num++;
				if (num == losingScore + 1)
				{
					return goalRecord;
				}
			}
		}
		return null;
	}

	private static bool IsOnIce(Player player)
	{
		if (player.Phase == PlayerPhase.Play)
		{
			return player.IsCharacterSpawned;
		}
		return false;
	}

	private static bool IsOpponent(Player player, Player targetPlayer)
	{
		if (PlayerUtils.IsPlayingTeam(player.Team))
		{
			return player.Team != targetPlayer.Team;
		}
		return false;
	}

	private void RecordForRole(PlayerSnapshot player, Action<RoleStatistics> record)
	{
		Record(player, GetRoleStatistics(player), record);
	}

	private void RecordForSkater(PlayerSnapshot player, Action<SkaterStatistics> record)
	{
		if (player.Role == PlayerRole.Attacker)
		{
			Record(player, MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team)?.skater, record);
		}
	}

	private void RecordForGoalie(PlayerSnapshot player, Action<GoalieStatistics> record)
	{
		if (player.Role == PlayerRole.Goalie)
		{
			Record(player, MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team)?.goalie, record);
		}
	}

	private void Record<TStatistics>(PlayerSnapshot player, TStatistics statistics, Action<TStatistics> record) where TStatistics : RoleStatistics
	{
		if (statistics != null)
		{
			record(statistics);
			this.Recorded?.Invoke(player.SteamId);
		}
	}

	private void OnAfterSimulate(float deltaTime)
	{
		if (!IsRecording || !gameManager.IsTicking)
		{
			return;
		}
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		for (int i = 0; i < players.Count; i++)
		{
			if (IsOnIce(players[i]))
			{
				RecordStepOnIce(players[i], deltaTime);
			}
		}
	}

	private static void RecordStepOnIce(Player player, float deltaTime)
	{
		RoleStatistics roleStatistics = GetRoleStatistics(PlayerSnapshot.From(player));
		if (roleStatistics != null)
		{
			roleStatistics.timeOnIce += deltaTime;
			roleStatistics.distanceSkated += player.PlayerBody.Movement.Speed * deltaTime;
		}
	}

	private static RoleStatistics GetRoleStatistics(PlayerSnapshot player)
	{
		return player.Role switch
		{
			PlayerRole.Attacker => MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team)?.skater, 
			PlayerRole.Goalie => MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team)?.goalie, 
			_ => null, 
		};
	}
}
