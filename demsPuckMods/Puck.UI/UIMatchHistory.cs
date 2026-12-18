using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIMatchHistory : UIView
{
	private const string RankedText = "RANKED";

	private const string ScoreSeparator = "-";

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset mmrAsset;

	private Window matchHistory;

	private VisualElement matchDetailsSlot;

	private VisualElement matchDetails;

	private VisualElement noMatches;

	private Label statusLabel;

	private LoadingBody body;

	private Table matchesTable;

	private VisualElement result;

	private Label ownTeamLabel;

	private Label opponentTeamLabel;

	private Label resultLabel;

	private StatBlock gameModeStat;

	private StatBlock typeStat;

	private StatBlock durationStat;

	private PlayerStatisticsPanel playerStatistics;

	private TableColumn mmrColumn;

	private TableRows<string> matchRows;

	private TableRows<MatchParticipant> playerRows;

	private readonly Dictionary<string, MatchDetails> matchesById = new Dictionary<string, MatchDetails>();

	private readonly List<string> matchIds = new List<string>();

	private MatchDetails[] matches;

	private LoadPhase loadPhase;

	private string selectedMatchId;

	private string paintedMatchId;

	private MatchParticipant selectedPlayer;

	private SlideFadeTransition detailsTransition;

	private UITransitionPlayer detailsTransitionPlayer;

	private Comparison<string> compareMatchIds;

	private Comparison<MatchParticipant> compareParticipants;

	private static MatchFilter EndedMatches => new MatchFilter(null, null, null, "ended");

	protected override bool ShouldBeVisible
	{
		get
		{
			UIScreen screen = GlobalStateManager.UINavigation.Screen;
			if ((uint)(screen - 9) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	protected override UITransition ShowTransition => FadeTransition.Window;

	private MatchDetails ShownMatch
	{
		get
		{
			if (GlobalStateManager.UINavigation.Screen != UIScreen.MatchDetails || selectedMatchId == null)
			{
				return null;
			}
			return matchesById.GetValueOrDefault(selectedMatchId);
		}
	}

	private MatchParticipant ShownPlayer
	{
		get
		{
			if (ShownMatch != null)
			{
				return selectedPlayer;
			}
			return null;
		}
	}

	protected override void Initialize()
	{
		matchHistory = base.View.Q<Window>("MatchHistory");
		matchDetailsSlot = base.View.Q("MatchDetailsSlot");
		matchDetails = base.View.Query<VisualElement>("MatchDetails");
		matchHistory.CloseClicked += OnClickClose;
		detailsTransition = new SlideFadeTransition(GetDetailsHiddenOffset);
		detailsTransitionPlayer?.Kill();
		detailsTransitionPlayer = new UITransitionPlayer(matchDetails);
		HideDetailsAtOnce();
		noMatches = matchHistory.Query<VisualElement>("NoMatches");
		statusLabel = noMatches.Query<Label>("StatusLabel");
		body = matchHistory.Q<LoadingBody>("Body");
		matchesTable = matchHistory.Q<Table>("Matches");
		matchRows = new TableRows<string>(matchesTable, UpdateMatchRow);
		matchRows.BindCell("Result", BuildResultCell, UpdateResultCell);
		matchRows.BindCell("Match", BuildMatchCell, UpdateMatchCell);
		matchRows.BindCell("Played", BuildPlayedCell, UpdatePlayedCell);
		matchRows.BindClick(OnMatchClicked);
		compareMatchIds = CompareMatchIds;
		result = matchDetails.Query<VisualElement>("Result");
		ownTeamLabel = result.Query<Label>("OwnTeamLabel");
		opponentTeamLabel = result.Query<Label>("OpponentTeamLabel");
		resultLabel = result.Query<Label>("ResultLabel");
		gameModeStat = matchDetails.Q<StatBlock>("GameModeStat");
		typeStat = matchDetails.Q<StatBlock>("TypeStat");
		durationStat = matchDetails.Q<StatBlock>("DurationStat");
		Table table = matchDetails.Q<Table>("Players");
		table.Q<TableColumn>("Position").Shown = false;
		table.Q<TableColumn>("Ping").Shown = false;
		mmrColumn = table.Q<TableColumn>("Mmr");
		playerRows = ScoreboardRows.Bind<MatchParticipant>(table, mmrAsset, GetEntry, UpdatePlayerRow);
		playerRows.BindClick(OnPlayerClicked, HasStatistics);
		playerRows.RowContextClicked += OnPlayerContextClicked;
		compareParticipants = CompareParticipants;
		playerStatistics = new PlayerStatisticsPanel(matchDetails.Q("PlayerStatistics"));
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		loadPhase = LoadPhase.Loading;
		MarkDirty();
		EventManager.Trigger(new MatchHistoryRequested(EndedMatches));
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		HideDetailsAtOnce();
	}

	private void HideDetailsAtOnce()
	{
		detailsTransitionPlayer.HideAtOnce();
		paintedMatchId = null;
	}

	private Vector2 GetDetailsHiddenOffset()
	{
		return new Vector2(matchHistory.worldBound.xMax - matchDetailsSlot.worldBound.xMax, 0f);
	}

	private void PaintDetailsTransition(string matchId)
	{
		if (!(matchId == paintedMatchId))
		{
			if (matchId == null)
			{
				detailsTransitionPlayer.Hide(detailsTransition);
			}
			else if (paintedMatchId == null)
			{
				detailsTransitionPlayer.Show(detailsTransition);
			}
			else
			{
				detailsTransitionPlayer.Replay(detailsTransition);
			}
			paintedMatchId = matchId;
		}
	}

	private MatchDetails GetMatch(string matchId)
	{
		return matchesById[matchId];
	}

	private void UpdateMatchRow(string matchId, VisualElement row)
	{
		row.EnableInClassList("selected", matchId == ShownMatch?.id);
	}

	private static void BuildResultCell(VisualElement cell)
	{
		cell.Add(new ResultBadge
		{
			name = "ResultBadge"
		});
	}

	private void UpdateResultCell(string matchId, VisualElement cell)
	{
		cell.Q<ResultBadge>().Result = GetResult(GetMatch(matchId));
	}

	private static void BuildMatchCell(VisualElement cell)
	{
		ChildClassifier childClassifier = new ChildClassifier
		{
			name = "Score"
		};
		childClassifier.Add(new Label
		{
			name = "OwnScoreLabel"
		});
		childClassifier.Add(new Label
		{
			name = "ScoreDashLabel",
			text = "-"
		});
		childClassifier.Add(new Label
		{
			name = "OpponentScoreLabel"
		});
		ChildClassifier childClassifier2 = new ChildClassifier
		{
			name = "Mode"
		};
		Badge badge = new Badge
		{
			name = "RankedBadge",
			text = "RANKED"
		};
		badge.AddToClassList("risen");
		childClassifier2.Add(new Label
		{
			name = "ModeLabel"
		});
		childClassifier2.Add(badge);
		cell.Add(childClassifier);
		cell.Add(childClassifier2);
	}

	private void UpdateMatchCell(string matchId, VisualElement cell)
	{
		MatchDetails match = GetMatch(matchId);
		UpdateScore(cell.Q("Score"), match);
		cell.Q<Label>("ModeLabel").text = FormatGameMode(match);
		UIUtils.SetShown(cell.Q("RankedBadge"), match.isRanked);
	}

	private static void BuildPlayedCell(VisualElement cell)
	{
		StatBlock statBlock = new StatBlock
		{
			name = "PlayedStat"
		};
		statBlock.AddToClassList("right");
		cell.Add(statBlock);
	}

	private void UpdatePlayedCell(string matchId, VisualElement cell)
	{
		StatBlock statBlock = cell.Q<StatBlock>();
		double? startedAt = GetMatch(matchId).startedAt;
		statBlock.Value = FormatTimeAgo(startedAt);
		statBlock.Caption = FormatDate(startedAt);
	}

	private static void UpdateScore(VisualElement score, MatchDetails match)
	{
		PlayerTeam firstTeam = GetFirstTeam(match);
		PlayerTeam secondTeam = GetSecondTeam(match);
		UpdateTeamScoreLabel(score.Q<Label>("OwnScoreLabel"), match, firstTeam);
		UpdateTeamScoreLabel(score.Q<Label>("OpponentScoreLabel"), match, secondTeam);
	}

	private static void UpdateTeamScoreLabel(Label label, MatchRecord match, PlayerTeam team)
	{
		label.text = FormatScore(match.GetScore(team));
		UIUtils.SetTeamClass(label, team);
	}

	private static void UpdateTeamNameLabel(Label label, PlayerTeam team)
	{
		label.text = PlayerUtils.GetNameFromTeam(team);
		UIUtils.SetTeamClass(label, team);
	}

	private void UpdateResultLabel(MatchDetails match)
	{
		MatchResult matchResult = GetResult(match);
		Label label = resultLabel;
		label.text = matchResult switch
		{
			MatchResult.Win => "WIN", 
			MatchResult.Loss => "LOSS", 
			MatchResult.Draw => "DRAW", 
			_ => GetWinnerText(match.WinningTeam), 
		};
		ResultBadge.SetResultClass(resultLabel, matchResult);
		UIUtils.SetTeamClass(resultLabel, (matchResult == MatchResult.None) ? match.WinningTeam : PlayerTeam.None);
	}

	private static MatchResult GetResult(MatchDetails match)
	{
		PlayerTeam? ownTeam = GetOwnTeam(match);
		if (!ownTeam.HasValue)
		{
			return MatchResult.None;
		}
		if (!PlayerUtils.IsPlayingTeam(match.WinningTeam))
		{
			return MatchResult.Draw;
		}
		if (match.WinningTeam != ownTeam)
		{
			return MatchResult.Loss;
		}
		return MatchResult.Win;
	}

	private static PlayerTeam? GetOwnTeam(MatchDetails match)
	{
		return Array.Find(match.players, (MatchParticipant participant) => PlayerUtils.IsLocalPlayer(participant.steamId))?.Team;
	}

	private static PlayerTeam GetFirstTeam(MatchDetails match)
	{
		return GetOwnTeam(match) ?? PlayerTeam.Blue;
	}

	private static PlayerTeam GetSecondTeam(MatchDetails match)
	{
		return PlayerUtils.GetOpposingTeam(GetFirstTeam(match)).GetValueOrDefault();
	}

	private ScoreboardEntry GetEntry(MatchParticipant participant)
	{
		MatchDetails shownMatch = ShownMatch;
		return new ScoreboardEntry(participant.Team, PlayerUtils.GetDisplayName(participant), participant.mmr, participant.mmrChange, shownMatch.GetGoals(participant), shownMatch.GetAssists(participant), shownMatch.GetShotsOnGoal(participant), shownMatch.GetSaves(participant), shownMatch.GetGoalsAgainst(participant));
	}

	private void UpdatePlayerRow(MatchParticipant participant, VisualElement row)
	{
		row.EnableInClassList("selected", participant == ShownPlayer);
	}

	private bool HasStatistics(MatchParticipant participant)
	{
		MatchDetails shownMatch = ShownMatch;
		if (shownMatch != null)
		{
			return PlayerStatisticsPanel.HasAnyData(shownMatch.GetSkaterStatistics(participant), shownMatch.GetGoalieStatistics(participant));
		}
		return false;
	}

	private static PlayerRole GetMostPlayedRole(MatchDetails match, MatchParticipant participant)
	{
		float num = match.GetSkaterStatistics(participant)?.timeOnIce ?? 0f;
		if (!((match.GetGoalieStatistics(participant)?.timeOnIce ?? 0f) > num))
		{
			return PlayerRole.Attacker;
		}
		return PlayerRole.Goalie;
	}

	private int GetPoints(MatchParticipant participant)
	{
		return ShownMatch.GetGoals(participant) + ShownMatch.GetAssists(participant);
	}

	private static string GetWinnerText(PlayerTeam winningTeam)
	{
		if (!PlayerUtils.IsPlayingTeam(winningTeam))
		{
			return "NO WINNER";
		}
		return PlayerUtils.GetNameFromTeam(winningTeam) + " WINS";
	}

	private static string FormatScore(int? score)
	{
		if (score.HasValue)
		{
			int valueOrDefault = score.GetValueOrDefault();
			return UIUtils.FormatCount(valueOrDefault);
		}
		return "-";
	}

	private static string FormatGameMode(MatchRecord match)
	{
		return match.gameMode.ToUpperInvariant();
	}

	private static string FormatTimeAgo(double? unixMilliseconds)
	{
		if (unixMilliseconds.HasValue)
		{
			double valueOrDefault = unixMilliseconds.GetValueOrDefault();
			return TimeUtils.HumanizeRelativeTime(TimeUtils.GetTime(valueOrDefault)).ToUpperInvariant();
		}
		return "-";
	}

	private static string FormatDate(double? unixMilliseconds)
	{
		if (unixMilliseconds.HasValue)
		{
			double valueOrDefault = unixMilliseconds.GetValueOrDefault();
			return TimeUtils.HumanizeDate(TimeUtils.GetTime(valueOrDefault).LocalDateTime).ToUpperInvariant();
		}
		return "-";
	}

	private static string FormatDuration(MatchRecord match)
	{
		double? startedAt = match.startedAt;
		if (startedAt.HasValue)
		{
			double valueOrDefault = startedAt.GetValueOrDefault();
			startedAt = match.endedAt;
			if (startedAt.HasValue)
			{
				double valueOrDefault2 = startedAt.GetValueOrDefault();
				return TimeUtils.FormatClock((int)TimeSpan.FromMilliseconds(valueOrDefault2 - valueOrDefault).TotalSeconds);
			}
		}
		return "-";
	}

	private string GetStatusText()
	{
		if (loadPhase != LoadPhase.Failed)
		{
			return "NO MATCHES PLAYED YET";
		}
		return "COULD NOT LOAD MATCH HISTORY";
	}

	private int CompareMatchIds(string matchIdA, string matchIdB)
	{
		return Nullable.Compare(GetMatch(matchIdB).startedAt, GetMatch(matchIdA).startedAt);
	}

	private void StoreMatches(MatchDetails[] storedMatches)
	{
		matches = storedMatches;
		matchesById.Clear();
		matchIds.Clear();
		if (storedMatches != null)
		{
			foreach (MatchDetails matchDetails in storedMatches)
			{
				matchesById[matchDetails.id] = matchDetails;
				matchIds.Add(matchDetails.id);
			}
			selectedPlayer = FindParticipant((selectedMatchId == null) ? null : matchesById.GetValueOrDefault(selectedMatchId), selectedPlayer);
		}
	}

	private static MatchParticipant FindParticipant(MatchDetails match, MatchParticipant participant)
	{
		if (match == null || participant == null)
		{
			return null;
		}
		return Array.Find(match.players, (MatchParticipant player) => player.steamId == participant.steamId && player.team == participant.team);
	}

	private int CompareParticipants(MatchParticipant participantA, MatchParticipant participantB)
	{
		PlayerTeam firstTeam = GetFirstTeam(ShownMatch);
		bool flag = participantA.Team == firstTeam;
		bool flag2 = participantB.Team == firstTeam;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		if (participantA.Team != participantB.Team)
		{
			return participantA.Team.CompareTo(participantB.Team);
		}
		int points = GetPoints(participantA);
		int points2 = GetPoints(participantB);
		if (points != points2)
		{
			return points2.CompareTo(points);
		}
		return string.Compare(PlayerUtils.GetDisplayName(participantA), PlayerUtils.GetDisplayName(participantB), StringComparison.Ordinal);
	}

	private void PlacePlayerStatisticsBelowShownPlayer()
	{
		VisualElement root = playerStatistics.Root;
		if (ShownPlayer == null || !playerRows.TryGetRow(ShownPlayer, out var row))
		{
			UIUtils.SetShown(root, isShown: false);
			return;
		}
		VisualElement parent = row.parent;
		if (parent.IndexOf(root) != parent.IndexOf(row) + 1)
		{
			parent.Add(root);
			root.PlaceInFront(row);
		}
		UIUtils.SetShown(root, isShown: true);
	}

	private void OnMatchClicked(string matchId)
	{
		if (matchId == ShownMatch?.id)
		{
			EventManager.Trigger<MatchHistoryClickShownMatch>();
			return;
		}
		selectedMatchId = matchId;
		selectedPlayer = null;
		MarkDirty();
		EventManager.Trigger<MatchHistoryClickMatch>();
	}

	private void OnPlayerClicked(MatchParticipant participant)
	{
		if (participant == ShownPlayer)
		{
			selectedPlayer = null;
			MarkDirty();
		}
		else
		{
			selectedPlayer = participant;
			playerStatistics.PreferRole(GetMostPlayedRole(ShownMatch, participant));
			MarkDirty();
		}
	}

	private void OnPlayerContextClicked(MatchParticipant participant, VisualElement row, Vector2 position)
	{
		EventManager.Trigger(new ContextMenuOpenRequested(this, position, PlayerContextMenuUtils.CreateProfileMenu(participant.steamId), row));
	}

	private void OnClickClose()
	{
		EventManager.Trigger<MatchHistoryClickClose>();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<MatchHistoryReceived>(OnMatchHistoryReceived);
		Subscribe<MatchHistoryRequestFailed>(OnMatchHistoryRequestFailed);
		Subscribe<UINavigationChanged>(OnUINavigationChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
	}

	public override void OnDestroy()
	{
		detailsTransitionPlayer?.Kill();
		base.OnDestroy();
	}

	private void OnMatchHistoryReceived(MatchHistoryReceived message)
	{
		if (!(message.Filter != EndedMatches))
		{
			StoreMatches(message.Matches);
			loadPhase = LoadPhase.Loaded;
			MarkDirty();
		}
	}

	private void OnMatchHistoryRequestFailed(MatchHistoryRequestFailed message)
	{
		if (!(message.Filter != EndedMatches))
		{
			StoreMatches(null);
			loadPhase = LoadPhase.Failed;
			MarkDirty();
		}
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		matchRows.Reconcile(matchIds);
		matchRows.Sort(compareMatchIds);
		bool flag = matchIds.Count > 0;
		body.Paint(loadPhase);
		UIUtils.SetShown(matchesTable, flag);
		statusLabel.text = GetStatusText();
		UIUtils.SetShown(noMatches, (matches != null) ? (!flag) : (loadPhase == LoadPhase.Failed));
		MatchDetails shownMatch = ShownMatch;
		if (shownMatch != null)
		{
			RenderDetails(shownMatch);
		}
		PaintDetailsTransition(shownMatch?.id);
	}

	private void RenderDetails(MatchDetails match)
	{
		UpdateScore(result, match);
		UpdateTeamNameLabel(ownTeamLabel, GetFirstTeam(match));
		UpdateTeamNameLabel(opponentTeamLabel, GetSecondTeam(match));
		UpdateResultLabel(match);
		gameModeStat.Value = FormatGameMode(match);
		typeStat.Value = match.type?.ToUpperInvariant() ?? "-";
		durationStat.Value = FormatDuration(match);
		mmrColumn.Shown = match.gameMode == "competitive";
		playerRows.Reconcile(match.players);
		playerRows.Sort(compareParticipants);
		PlacePlayerStatisticsBelowShownPlayer();
		playerStatistics.Paint((ShownPlayer == null) ? null : match.GetSkaterStatistics(ShownPlayer), (ShownPlayer == null) ? null : match.GetGoalieStatistics(ShownPlayer));
	}
}
