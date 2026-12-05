using System;
using System.Collections.Generic;
using System.Globalization;
using UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

public class UIMatchHistory : UIView
{
	[NoAutoStaticsCleanup]
	private static readonly StatisticRow<MatchRecord>[] DetailRows = new StatisticRow<MatchRecord>[4]
	{
		new StatisticRow<MatchRecord>("GAME MODE", FormatRankedGameMode),
		new StatisticRow<MatchRecord>("STARTED", (MatchRecord match) => FormatDateTime(match.startedAt)),
		new StatisticRow<MatchRecord>("ENDED", (MatchRecord match) => FormatDateTime(match.endedAt)),
		new StatisticRow<MatchRecord>("DURATION", FormatDuration)
	};

	private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset mmrAsset;

	private Window matchHistory;

	private VisualElement matchDetails;

	private VisualElement noMatches;

	private Label statusLabel;

	private LoadingBody body;

	private Table matchesTable;

	private VisualElement score;

	private Label winnerLabel;

	private TabView roleTabs;

	private Tab skaterTab;

	private Tab goalieTab;

	private TableRows<string> matchRows;

	private TableRows<StatisticRow<MatchRecord>> detailRows;

	private TableRows<MatchParticipant> playerRows;

	private TableRows<StatisticRow<SkaterStatistics>> skaterRows;

	private TableRows<StatisticRow<GoalieStatistics>> goalieRows;

	private readonly Dictionary<string, MatchDetails> matchesById = new Dictionary<string, MatchDetails>();

	private readonly List<string> matchIds = new List<string>();

	private MatchDetails[] matches;

	private LoadPhase loadPhase;

	private string selectedMatchId;

	private MatchParticipant selectedPlayer;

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
		matchDetails = base.View.Query<VisualElement>("MatchDetails");
		matchHistory.CloseClicked += OnClickClose;
		noMatches = matchHistory.Query<VisualElement>("NoMatches");
		statusLabel = noMatches.Query<Label>("StatusLabel");
		body = matchHistory.Q<LoadingBody>("Body");
		matchesTable = matchHistory.Q<Table>("Matches");
		matchRows = new TableRows<string>(matchesTable, UpdateMatchRow);
		matchRows.BindCell("Match", BuildMatchCell, UpdateMatchCell);
		matchRows.BindText("Mode", (string matchId) => FormatGameMode(GetMatch(matchId)));
		matchRows.BindText("Played", (string matchId) => FormatDateTime(GetMatch(matchId).startedAt));
		matchRows.RowClicked += OnMatchClicked;
		compareMatchIds = CompareMatchIds;
		score = matchDetails.Query<VisualElement>("Score");
		winnerLabel = matchDetails.Query<Label>("WinnerLabel");
		detailRows = StatisticRows.Bind(matchDetails.Q<Table>("Details"), DetailRows, () => ShownMatch);
		playerRows = new TableRows<MatchParticipant>(matchDetails.Q<Table>("Players"), UpdatePlayerRow);
		playerRows.BindText("Username", PlayerUtils.GetDisplayName);
		playerRows.BindCell("Rating", delegate(VisualElement cell)
		{
			Mmr.AddSmall(cell, mmrAsset);
		}, UpdateMmrCell);
		playerRows.BindText("Goals", (MatchParticipant participant) => StatisticRows.FormatCount(GetGoals(participant)));
		playerRows.BindText("Assists", (MatchParticipant participant) => StatisticRows.FormatCount(GetAssists(participant)));
		playerRows.BindText("Points", (MatchParticipant participant) => StatisticRows.FormatCount(GetPoints(participant)));
		playerRows.RowClicked += OnPlayerClicked;
		compareParticipants = CompareParticipants;
		roleTabs = matchDetails.Q<TabView>("RoleTabs");
		skaterTab = roleTabs.Q<Tab>("SkaterTab");
		goalieTab = roleTabs.Q<Tab>("GoalieTab");
		skaterRows = StatisticRows.Bind(matchDetails.Q<Table>("SkaterTable"), StatisticRows.Skater, GetShownSkaterStatistics);
		goalieRows = StatisticRows.Bind(matchDetails.Q<Table>("GoalieTable"), StatisticRows.Goalie, GetShownGoalieStatistics);
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		loadPhase = LoadPhase.Loading;
		MarkDirty();
		EventManager.Trigger(new MatchHistoryRequested(EndedMatches));
	}

	private MatchDetails GetMatch(string matchId)
	{
		return matchesById[matchId];
	}

	private void UpdateMatchRow(string matchId, VisualElement row)
	{
		row.EnableInClassList("selected", matchId == ShownMatch?.id);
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
			text = "-"
		});
		childClassifier.Add(new Label
		{
			name = "OpponentScoreLabel"
		});
		cell.Add(childClassifier);
		cell.Add(new Label
		{
			name = "ResultLabel"
		});
	}

	private void UpdateMatchCell(string matchId, VisualElement cell)
	{
		MatchDetails match = GetMatch(matchId);
		UpdateScore(cell.Q("Score"), match);
		UpdateResultLabel(cell.Q<Label>("ResultLabel"), HasWon(match));
	}

	private static void UpdateScore(VisualElement score, MatchDetails match)
	{
		PlayerTeam firstTeam = GetFirstTeam(match);
		PlayerTeam valueOrDefault = PlayerUtils.GetOpposingTeam(firstTeam).GetValueOrDefault();
		UpdateTeamScoreLabel(score.Q<Label>("OwnScoreLabel"), match, firstTeam);
		UpdateTeamScoreLabel(score.Q<Label>("OpponentScoreLabel"), match, valueOrDefault);
	}

	private static void UpdateResultLabel(Label label, bool? hasWon)
	{
		string text = ((!hasWon.HasValue) ? string.Empty : ((hasWon != true) ? "LOSS" : "WIN"));
		label.text = text;
		label.EnableInClassList("win", hasWon == true);
		label.EnableInClassList("loss", hasWon == false);
	}

	private static bool? HasWon(MatchDetails match)
	{
		PlayerTeam? ownTeam = GetOwnTeam(match);
		if (!ownTeam.HasValue || !PlayerUtils.IsPlayingTeam(match.WinningTeam))
		{
			return null;
		}
		return match.WinningTeam == ownTeam;
	}

	private static void UpdateTeamScoreLabel(Label label, MatchRecord match, PlayerTeam team)
	{
		label.text = FormatScore(match.GetScore(team));
		UIUtils.SetTeamClass(label, team);
	}

	private static PlayerTeam? GetOwnTeam(MatchDetails match)
	{
		return Array.Find(match.players, (MatchParticipant participant) => PlayerUtils.IsLocalPlayer(participant.steamId))?.Team;
	}

	private static PlayerTeam GetFirstTeam(MatchDetails match)
	{
		return GetOwnTeam(match) ?? PlayerTeam.Blue;
	}

	private static void UpdateMmrCell(MatchParticipant participant, VisualElement cell)
	{
		Mmr mmr = cell.Q<Mmr>();
		mmr.Value = participant.mmr;
		mmr.Change = participant.mmrChange;
	}

	private void UpdatePlayerRow(MatchParticipant participant, VisualElement row)
	{
		UIUtils.SetTeamClass(row, participant.Team);
		row.EnableInClassList("local", PlayerUtils.IsLocalPlayer(participant.steamId));
		row.EnableInClassList("selected", participant == ShownPlayer);
	}

	private SkaterStatistics GetShownSkaterStatistics()
	{
		if (ShownPlayer != null)
		{
			return ShownMatch.GetSkaterStatistics(ShownPlayer);
		}
		return null;
	}

	private GoalieStatistics GetShownGoalieStatistics()
	{
		if (ShownPlayer != null)
		{
			return ShownMatch.GetGoalieStatistics(ShownPlayer);
		}
		return null;
	}

	private Tab GetPlayedRoleTab(MatchDetails match, MatchParticipant participant)
	{
		float num = match.GetSkaterStatistics(participant)?.timeOnIce ?? 0f;
		if (!((match.GetGoalieStatistics(participant)?.timeOnIce ?? 0f) > num))
		{
			return skaterTab;
		}
		return goalieTab;
	}

	private int GetGoals(MatchParticipant participant)
	{
		return ShownMatch.GetGoals(participant);
	}

	private int GetAssists(MatchParticipant participant)
	{
		return ShownMatch.GetAssists(participant);
	}

	private int GetPoints(MatchParticipant participant)
	{
		return GetGoals(participant) + GetAssists(participant);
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
			return StatisticRows.FormatCount(valueOrDefault);
		}
		return "-";
	}

	private static string FormatGameMode(MatchRecord match)
	{
		return match.gameMode.ToUpperInvariant();
	}

	private static string FormatRankedGameMode(MatchRecord match)
	{
		if (!match.isRanked)
		{
			return FormatGameMode(match);
		}
		return FormatGameMode(match) + " (RANKED)";
	}

	private static string FormatDateTime(double? unixMilliseconds)
	{
		if (unixMilliseconds.HasValue)
		{
			double valueOrDefault = unixMilliseconds.GetValueOrDefault();
			return DateTimeOffset.FromUnixTimeMilliseconds((long)valueOrDefault).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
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
				return StatisticRows.FormatDuration(TimeSpan.FromMilliseconds(valueOrDefault2 - valueOrDefault));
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
		}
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

	private void PlaceRoleTabsBelowShownPlayer()
	{
		if (ShownPlayer == null || !playerRows.TryGetRow(ShownPlayer, out var row))
		{
			roleTabs.style.display = DisplayStyle.None;
			return;
		}
		VisualElement parent = row.parent;
		if (parent.IndexOf(roleTabs) != parent.IndexOf(row) + 1)
		{
			parent.Add(roleTabs);
			roleTabs.PlaceInFront(row);
		}
		roleTabs.style.display = DisplayStyle.Flex;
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
			roleTabs.activeTab = GetPlayedRoleTab(ShownMatch, participant);
			MarkDirty();
		}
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
		matchDetails.EnableInClassList("open", shownMatch != null);
		if (shownMatch != null)
		{
			RenderDetails(shownMatch);
		}
	}

	private void RenderDetails(MatchDetails match)
	{
		UpdateScore(score, match);
		winnerLabel.text = GetWinnerText(match.WinningTeam);
		UIUtils.SetTeamClass(winnerLabel, match.WinningTeam);
		detailRows.UpdateAll();
		playerRows.Reconcile(match.players);
		playerRows.Sort(compareParticipants);
		PlaceRoleTabsBelowShownPlayer();
		skaterRows.UpdateAll();
		goalieRows.UpdateAll();
	}
}
