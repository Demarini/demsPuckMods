using System;
using System.Linq;
using UI;
using UnityEngine.UIElements;

public class UIStatistics : UIView
{
	private static readonly string[] MatchTypes = new string[2] { "official", "community" };

	private Window statistics;

	private VisualElement summary;

	private LoadingBody body;

	private VisualElement noStatistics;

	private DropdownField sourceDropdown;

	private TabView roleTabs;

	private Tab skaterTab;

	private Tab goalieTab;

	private TableRows<StatisticRow<SkaterStatistics>> skaterRows;

	private TableRows<StatisticRow<GoalieStatistics>> goalieRows;

	private StatBlock matchesPlayedStat;

	private StatBlock winRateStat;

	private StatBlock timeOnIceStat;

	private PerformanceStatisticsReceived? shownStatistics;

	private MatchFilter SelectedFilter => new MatchFilter(MatchTypes[sourceDropdown.index], null, null, "ended");

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Statistics;

	protected override void Initialize()
	{
		statistics = base.View.Q<Window>("Statistics");
		statistics.CloseClicked += OnClickClose;
		sourceDropdown = statistics.Q("SourceInput").Q<DropdownField>();
		sourceDropdown.choices = MatchTypes.Select((string type) => type.ToUpperInvariant()).ToList();
		sourceDropdown.index = 0;
		sourceDropdown.RegisterValueChangedCallback(OnSourceChanged);
		summary = statistics.Query<VisualElement>("Summary");
		body = statistics.Q<LoadingBody>("Body");
		noStatistics = statistics.Query<VisualElement>("NoStatistics");
		matchesPlayedStat = statistics.Q<StatBlock>("MatchesPlayedStat");
		winRateStat = statistics.Q<StatBlock>("WinRateStat");
		timeOnIceStat = statistics.Q<StatBlock>("TimeOnIceStat");
		PaintSummary();
		roleTabs = statistics.Q<TabView>("RoleTabs");
		skaterTab = roleTabs.Q<Tab>("SkaterTab");
		goalieTab = roleTabs.Q<Tab>("GoalieTab");
		roleTabs.activeTabChanged += OnRoleTabChanged;
		skaterRows = StatisticRows.Bind(statistics.Q<Table>("SkaterTable"), StatisticRows.Skater, () => shownStatistics?.Skater);
		goalieRows = StatisticRows.Bind(statistics.Q<Table>("GoalieTable"), StatisticRows.Goalie, () => shownStatistics?.Goalie);
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		RequestStatistics(shownStatistics);
	}

	private void RequestStatistics(PerformanceStatisticsReceived? keptStatistics)
	{
		Show(LoadPhase.Loading, keptStatistics);
		EventManager.Trigger(new PerformanceStatisticsRequested(SelectedFilter));
	}

	private void Show(LoadPhase phase, PerformanceStatisticsReceived? statistics)
	{
		bool hasValue = statistics.HasValue;
		shownStatistics = statistics;
		skaterRows.UpdateAll();
		goalieRows.UpdateAll();
		PaintSummary();
		body.Paint(phase);
		UIUtils.SetShown(summary, hasValue);
		UIUtils.SetShown(roleTabs, hasValue);
		UIUtils.SetShown(noStatistics, !hasValue && phase == LoadPhase.Failed);
	}

	private void PaintSummary()
	{
		MatchResults matchResults = shownStatistics?.Matches;
		SkaterStatistics skaterStatistics = shownStatistics?.Skater;
		GoalieStatistics goalieStatistics = shownStatistics?.Goalie;
		int num = ((matchResults != null) ? (matchResults.wins + matchResults.losses) : 0);
		matchesPlayedStat.Value = ((matchResults == null) ? "-" : StatisticRows.FormatCount(num));
		winRateStat.Value = UIUtils.FormatPercentage(matchResults?.wins ?? 0, num);
		timeOnIceStat.Value = ((skaterStatistics == null || goalieStatistics == null) ? "-" : StatisticRows.FormatDuration(TimeSpan.FromSeconds(skaterStatistics.timeOnIce + goalieStatistics.timeOnIce)));
	}

	private void OnSourceChanged(ChangeEvent<string> changeEvent)
	{
		RequestStatistics(null);
	}

	private void OnClickClose()
	{
		EventManager.Trigger<StatisticsClickClose>();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PerformanceStatisticsReceived>(OnPerformanceStatisticsReceived);
		Subscribe<PerformanceStatisticsRequestFailed>(OnPerformanceStatisticsRequestFailed);
		Subscribe<RoleChanged>(OnRoleChanged);
	}

	private void OnRoleTabChanged(Tab oldTab, Tab newTab)
	{
		PlayerRole playerRole = ((newTab != goalieTab) ? PlayerRole.Attacker : PlayerRole.Goalie);
		if (playerRole != SettingsManager.Role)
		{
			EventManager.Trigger(new AppearanceRoleChangeRequested(playerRole));
		}
	}

	private void OnRoleChanged(RoleChanged message)
	{
		MarkDirty();
	}

	private void OnPerformanceStatisticsReceived(PerformanceStatisticsReceived message)
	{
		if (!(message.Filter != SelectedFilter))
		{
			Show(LoadPhase.Loaded, message);
		}
	}

	private void OnPerformanceStatisticsRequestFailed(PerformanceStatisticsRequestFailed message)
	{
		if (!(message.Filter != SelectedFilter))
		{
			Show(LoadPhase.Failed, null);
		}
	}

	protected override void Render()
	{
		roleTabs.activeTab = ((SettingsManager.Role == PlayerRole.Goalie) ? goalieTab : skaterTab);
	}
}
