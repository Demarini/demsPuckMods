using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000264 RID: 612
public class MatchStatistics
{
	// Token: 0x17000330 RID: 816
	// (get) Token: 0x0600136D RID: 4973 RVA: 0x0002DB66 File Offset: 0x0002BD66
	public bool IsRecording
	{
		get
		{
			return this.gameManager.Phase == GamePhase.Play;
		}
	}

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x0600136E RID: 4974 RVA: 0x0002DB78 File Offset: 0x0002BD78
	// (remove) Token: 0x0600136F RID: 4975 RVA: 0x0002DBB0 File Offset: 0x0002BDB0
	public event Action<string> Recorded;

	// Token: 0x06001370 RID: 4976 RVA: 0x0002DBE5 File Offset: 0x0002BDE5
	public MatchStatistics(GameManager gameManager)
	{
		this.gameManager = gameManager;
		PhysicsManager.OnAfterSimulate += this.OnAfterSimulate;
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x0002DC10 File Offset: 0x0002BE10
	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= this.OnAfterSimulate;
		this.Clear();
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x0002DC2C File Offset: 0x0002BE2C
	public void Begin()
	{
		if (this.hasBegun)
		{
			return;
		}
		this.hasBegun = true;
		foreach (Player player in PlayerRegistry.GetPlayers(false))
		{
			this.AddPlayerResult(player.SteamId, player.Team);
		}
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x0002DC94 File Offset: 0x0002BE94
	public void AddPlayerResult(string steamId, PlayerTeam team)
	{
		if (this.hasBegun)
		{
			MatchStatisticsRegistry.GetOrAdd(steamId, team);
		}
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x0002DCA6 File Offset: 0x0002BEA6
	public void Clear()
	{
		MatchStatisticsRegistry.Clear();
		this.goalRecords.Clear();
		this.hasBegun = false;
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x0002DCC0 File Offset: 0x0002BEC0
	public void RecordGoal(PlayerTeam byTeam, PlayerSnapshot? scorer, PlayerSnapshot? primaryAssister, PlayerSnapshot? secondaryAssister)
	{
		if (!this.IsRecording)
		{
			return;
		}
		this.goalRecords.Add(new MatchStatistics.GoalRecord(byTeam, scorer));
		MatchStatistics.Logger.Info(string.Format("Goal for {0} by {1}, assisted by {2} and {3}", new object[]
		{
			byTeam,
			PlayerSnapshot.Describe(scorer),
			PlayerSnapshot.Describe(primaryAssister),
			PlayerSnapshot.Describe(secondaryAssister)
		}));
		if (scorer != null)
		{
			PlayerSnapshot valueOrDefault = scorer.GetValueOrDefault();
			this.RecordForRole(valueOrDefault, delegate(RoleStatistics statistics)
			{
				int goals = statistics.goals;
				statistics.goals = goals + 1;
			});
		}
		if (primaryAssister != null)
		{
			PlayerSnapshot valueOrDefault2 = primaryAssister.GetValueOrDefault();
			this.RecordForRole(valueOrDefault2, delegate(RoleStatistics statistics)
			{
				int primaryAssists = statistics.primaryAssists;
				statistics.primaryAssists = primaryAssists + 1;
			});
		}
		if (secondaryAssister != null)
		{
			PlayerSnapshot valueOrDefault3 = secondaryAssister.GetValueOrDefault();
			this.RecordForRole(valueOrDefault3, delegate(RoleStatistics statistics)
			{
				int secondaryAssists = statistics.secondaryAssists;
				statistics.secondaryAssists = secondaryAssists + 1;
			});
		}
		this.RecordGoalAgainst(byTeam);
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x0002DDD4 File Offset: 0x0002BFD4
	public void UpdateGameWinningGoals(PlayerTeam winningTeam)
	{
		int losingScore = (winningTeam == PlayerTeam.Blue) ? this.gameManager.RedScore : this.gameManager.BlueScore;
		foreach (PlayerResult playerResult in MatchStatisticsRegistry.PlayerResults)
		{
			playerResult.skater.gameWinningGoals = 0;
			playerResult.goalie.gameWinningGoals = 0;
		}
		MatchStatistics.GoalRecord? goalRecord;
		PlayerSnapshot? playerSnapshot = (this.FindGameWinningGoal(winningTeam, losingScore) != null) ? goalRecord.GetValueOrDefault().Scorer : null;
		if (playerSnapshot != null)
		{
			PlayerSnapshot valueOrDefault = playerSnapshot.GetValueOrDefault();
			this.RecordForRole(valueOrDefault, delegate(RoleStatistics statistics)
			{
				int gameWinningGoals = statistics.gameWinningGoals;
				statistics.gameWinningGoals = gameWinningGoals + 1;
			});
		}
	}

	// Token: 0x06001377 RID: 4983 RVA: 0x0002DEB4 File Offset: 0x0002C0B4
	public void RecordPassAttempted(PlayerSnapshot passer)
	{
		MatchStatistics.Logger.Info("Pass attempted by " + PlayerSnapshot.Describe(new PlayerSnapshot?(passer)));
		this.RecordForRole(passer, delegate(RoleStatistics statistics)
		{
			int passesAttempted = statistics.passesAttempted;
			statistics.passesAttempted = passesAttempted + 1;
		});
	}

	// Token: 0x06001378 RID: 4984 RVA: 0x0002DF08 File Offset: 0x0002C108
	public void RecordPassCompleted(PlayerSnapshot passer)
	{
		MatchStatistics.Logger.Info("Pass completed by " + PlayerSnapshot.Describe(new PlayerSnapshot?(passer)));
		this.RecordForRole(passer, delegate(RoleStatistics statistics)
		{
			int passesCompleted = statistics.passesCompleted;
			statistics.passesCompleted = passesCompleted + 1;
		});
	}

	// Token: 0x06001379 RID: 4985 RVA: 0x0002DF5C File Offset: 0x0002C15C
	public void RecordShotAttempt(PlayerSnapshot shooter)
	{
		MatchStatistics.Logger.Info("Shot attempt by " + PlayerSnapshot.Describe(new PlayerSnapshot?(shooter)));
		this.RecordForRole(shooter, delegate(RoleStatistics statistics)
		{
			int shotAttempts = statistics.shotAttempts;
			statistics.shotAttempts = shotAttempts + 1;
		});
	}

	// Token: 0x0600137A RID: 4986 RVA: 0x0002DFB0 File Offset: 0x0002C1B0
	public void RecordShotOnGoal(PlayerSnapshot shooter)
	{
		MatchStatistics.Logger.Info("Shot on goal by " + PlayerSnapshot.Describe(new PlayerSnapshot?(shooter)));
		this.RecordForRole(shooter, delegate(RoleStatistics statistics)
		{
			int shotsOnGoal = statistics.shotsOnGoal;
			statistics.shotsOnGoal = shotsOnGoal + 1;
		});
	}

	// Token: 0x0600137B RID: 4987 RVA: 0x0002E004 File Offset: 0x0002C204
	public void RecordBlockedShot(PlayerSnapshot blocker)
	{
		MatchStatistics.Logger.Info("Blocked shot by " + PlayerSnapshot.Describe(new PlayerSnapshot?(blocker)));
		this.RecordForSkater(blocker, delegate(SkaterStatistics statistics)
		{
			int blockedShots = statistics.blockedShots;
			statistics.blockedShots = blockedShots + 1;
		});
	}

	// Token: 0x0600137C RID: 4988 RVA: 0x0002E058 File Offset: 0x0002C258
	public void RecordSave(PlayerSnapshot goalie)
	{
		MatchStatistics.Logger.Info("Save by " + PlayerSnapshot.Describe(new PlayerSnapshot?(goalie)));
		this.RecordForGoalie(goalie, delegate(GoalieStatistics statistics)
		{
			int saves = statistics.saves;
			statistics.saves = saves + 1;
		});
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x0002E0AC File Offset: 0x0002C2AC
	public void RecordTakeaway(PlayerSnapshot taker, PlayerSnapshot loser)
	{
		MatchStatistics.Logger.Info("Takeaway by " + PlayerSnapshot.Describe(new PlayerSnapshot?(taker)) + ", giveaway by " + PlayerSnapshot.Describe(new PlayerSnapshot?(loser)));
		this.RecordForRole(taker, delegate(RoleStatistics statistics)
		{
			int takeaways = statistics.takeaways;
			statistics.takeaways = takeaways + 1;
		});
		this.RecordForRole(loser, delegate(RoleStatistics statistics)
		{
			int giveaways = statistics.giveaways;
			statistics.giveaways = giveaways + 1;
		});
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x0002E134 File Offset: 0x0002C334
	public void RecordFaceoffWon(PlayerSnapshot center)
	{
		MatchStatistics.Logger.Info("Faceoff won by " + PlayerSnapshot.Describe(new PlayerSnapshot?(center)));
		this.RecordForSkater(center, delegate(SkaterStatistics statistics)
		{
			int faceoffsWon = statistics.faceoffsWon;
			statistics.faceoffsWon = faceoffsWon + 1;
		});
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x0002E188 File Offset: 0x0002C388
	public void RecordFaceoffLost(PlayerSnapshot center)
	{
		MatchStatistics.Logger.Info("Faceoff lost by " + PlayerSnapshot.Describe(new PlayerSnapshot?(center)));
		this.RecordForSkater(center, delegate(SkaterStatistics statistics)
		{
			int faceoffsLost = statistics.faceoffsLost;
			statistics.faceoffsLost = faceoffsLost + 1;
		});
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x0002E1DC File Offset: 0x0002C3DC
	public void RecordHit(PlayerBody playerBody, PlayerBody targetPlayerBody)
	{
		if (!this.IsRecording || !MatchStatistics.IsOpponent(playerBody.Player, targetPlayerBody.Player))
		{
			return;
		}
		PlayerSnapshot playerSnapshot = PlayerSnapshot.From(playerBody.Player);
		MatchStatistics.Logger.Info("Hit by " + PlayerSnapshot.Describe(new PlayerSnapshot?(playerSnapshot)) + " on " + PlayerSnapshot.Describe(new PlayerSnapshot?(PlayerSnapshot.From(targetPlayerBody.Player))));
		this.RecordForRole(playerSnapshot, delegate(RoleStatistics statistics)
		{
			int hits = statistics.hits;
			statistics.hits = hits + 1;
		});
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x0002E270 File Offset: 0x0002C470
	private void RecordGoalAgainst(PlayerTeam byTeam)
	{
		PlayerTeam? opposingTeam = PlayerUtils.GetOpposingTeam(byTeam);
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			PlayerTeam team = player.Team;
			PlayerTeam? playerTeam = opposingTeam;
			if ((team == playerTeam.GetValueOrDefault() & playerTeam != null) && player.Role == PlayerRole.Goalie && MatchStatistics.IsOnIce(player))
			{
				PlayerSnapshot playerSnapshot = PlayerSnapshot.From(player);
				MatchStatistics.Logger.Info("Goal against " + PlayerSnapshot.Describe(new PlayerSnapshot?(playerSnapshot)));
				this.RecordForGoalie(playerSnapshot, delegate(GoalieStatistics statistics)
				{
					int goalsAgainst = statistics.goalsAgainst;
					statistics.goalsAgainst = goalsAgainst + 1;
				});
			}
		}
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x0002E328 File Offset: 0x0002C528
	private MatchStatistics.GoalRecord? FindGameWinningGoal(PlayerTeam winningTeam, int losingScore)
	{
		int num = 0;
		foreach (MatchStatistics.GoalRecord value in this.goalRecords)
		{
			if (value.Team == winningTeam)
			{
				num++;
				if (num == losingScore + 1)
				{
					return new MatchStatistics.GoalRecord?(value);
				}
			}
		}
		return null;
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
	private static bool IsOnIce(Player player)
	{
		return player.Phase == PlayerPhase.Play && player.IsCharacterSpawned;
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x0002E3B3 File Offset: 0x0002C5B3
	private static bool IsOpponent(Player player, Player targetPlayer)
	{
		return PlayerUtils.IsPlayingTeam(player.Team) && player.Team != targetPlayer.Team;
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x0002E3D5 File Offset: 0x0002C5D5
	private void RecordForRole(PlayerSnapshot player, Action<RoleStatistics> record)
	{
		this.Record<RoleStatistics>(player, MatchStatistics.GetRoleStatistics(player), record);
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x0002E3E5 File Offset: 0x0002C5E5
	private void RecordForSkater(PlayerSnapshot player, Action<SkaterStatistics> record)
	{
		if (player.Role == PlayerRole.Attacker)
		{
			PlayerSnapshot player2 = player;
			PlayerResult orAdd = MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team);
			this.Record<SkaterStatistics>(player2, (orAdd != null) ? orAdd.skater : null, record);
		}
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x0002E418 File Offset: 0x0002C618
	private void RecordForGoalie(PlayerSnapshot player, Action<GoalieStatistics> record)
	{
		if (player.Role == PlayerRole.Goalie)
		{
			PlayerSnapshot player2 = player;
			PlayerResult orAdd = MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team);
			this.Record<GoalieStatistics>(player2, (orAdd != null) ? orAdd.goalie : null, record);
		}
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x0002E44B File Offset: 0x0002C64B
	private void Record<TStatistics>(PlayerSnapshot player, TStatistics statistics, Action<TStatistics> record) where TStatistics : RoleStatistics
	{
		if (statistics == null)
		{
			return;
		}
		record(statistics);
		Action<string> recorded = this.Recorded;
		if (recorded == null)
		{
			return;
		}
		recorded(player.SteamId);
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x0002E474 File Offset: 0x0002C674
	private void OnAfterSimulate(float deltaTime)
	{
		if (!this.IsRecording || !this.gameManager.IsTicking)
		{
			return;
		}
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			if (MatchStatistics.IsOnIce(players[i]))
			{
				MatchStatistics.RecordStepOnIce(players[i], deltaTime);
			}
		}
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x0002E4CC File Offset: 0x0002C6CC
	private static void RecordStepOnIce(Player player, float deltaTime)
	{
		RoleStatistics roleStatistics = MatchStatistics.GetRoleStatistics(PlayerSnapshot.From(player));
		if (roleStatistics == null)
		{
			return;
		}
		roleStatistics.timeOnIce += deltaTime;
		roleStatistics.distanceSkated += player.PlayerBody.Movement.Speed * deltaTime;
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x0002E518 File Offset: 0x0002C718
	private static RoleStatistics GetRoleStatistics(PlayerSnapshot player)
	{
		PlayerRole role = player.Role;
		if (role != PlayerRole.Attacker)
		{
			if (role != PlayerRole.Goalie)
			{
				return null;
			}
			PlayerResult orAdd = MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team);
			if (orAdd == null)
			{
				return null;
			}
			return orAdd.goalie;
		}
		else
		{
			PlayerResult orAdd2 = MatchStatisticsRegistry.GetOrAdd(player.SteamId, player.Team);
			if (orAdd2 == null)
			{
				return null;
			}
			return orAdd2.skater;
		}
	}

	// Token: 0x040006F8 RID: 1784
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MatchStatistics");

	// Token: 0x040006F9 RID: 1785
	private readonly GameManager gameManager;

	// Token: 0x040006FA RID: 1786
	private readonly List<MatchStatistics.GoalRecord> goalRecords = new List<MatchStatistics.GoalRecord>();

	// Token: 0x040006FB RID: 1787
	private bool hasBegun;

	// Token: 0x02000265 RID: 613
	private readonly struct GoalRecord : IEquatable<MatchStatistics.GoalRecord>
	{
		// Token: 0x0600138D RID: 5005 RVA: 0x0002E587 File Offset: 0x0002C787
		public GoalRecord(PlayerTeam Team, PlayerSnapshot? Scorer)
		{
			this.Team = Team;
			this.Scorer = Scorer;
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x0002E597 File Offset: 0x0002C797
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x0002E59F File Offset: 0x0002C79F
		public PlayerTeam Team { get; set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x0002E5A8 File Offset: 0x0002C7A8
		// (set) Token: 0x06001391 RID: 5009 RVA: 0x0002E5B0 File Offset: 0x0002C7B0
		public PlayerSnapshot? Scorer { get; set; }

		// Token: 0x06001392 RID: 5010 RVA: 0x0002E5BC File Offset: 0x0002C7BC
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GoalRecord");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0002E608 File Offset: 0x0002C808
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Team = ");
			builder.Append(this.Team.ToString());
			builder.Append(", Scorer = ");
			builder.Append(this.Scorer.ToString());
			return true;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0002E664 File Offset: 0x0002C864
		[CompilerGenerated]
		public static bool operator !=(MatchStatistics.GoalRecord left, MatchStatistics.GoalRecord right)
		{
			return !(left == right);
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0002E670 File Offset: 0x0002C870
		[CompilerGenerated]
		public static bool operator ==(MatchStatistics.GoalRecord left, MatchStatistics.GoalRecord right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0002E67A File Offset: 0x0002C87A
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<PlayerSnapshot?>.Default.GetHashCode(this.<Scorer>k__BackingField);
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0002E6A3 File Offset: 0x0002C8A3
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is MatchStatistics.GoalRecord && this.Equals((MatchStatistics.GoalRecord)obj);
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0002E6BB File Offset: 0x0002C8BB
		[CompilerGenerated]
		public bool Equals(MatchStatistics.GoalRecord other)
		{
			return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerSnapshot?>.Default.Equals(this.<Scorer>k__BackingField, other.<Scorer>k__BackingField);
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0002E6ED File Offset: 0x0002C8ED
		[CompilerGenerated]
		public void Deconstruct(out PlayerTeam Team, out PlayerSnapshot? Scorer)
		{
			Team = this.Team;
			Scorer = this.Scorer;
		}
	}
}
