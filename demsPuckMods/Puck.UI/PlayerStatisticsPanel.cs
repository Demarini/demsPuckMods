using System;
using UnityEngine.UIElements;

public class PlayerStatisticsPanel
{
	public const string NoDataText = "NO DATA";

	private readonly TabView roleTabs;

	private readonly PlayerStatisticsRole<SkaterStatistics> skater;

	private readonly PlayerStatisticsRole<GoalieStatistics> goalie;

	private PlayerRole preferredRole = PlayerRole.Attacker;

	private Tab shownTab;

	public VisualElement Root { get; }

	public bool HasData
	{
		get
		{
			if (!skater.HasPlayed)
			{
				return goalie.HasPlayed;
			}
			return true;
		}
	}

	public event Action<PlayerRole> RoleSelected;

	public PlayerStatisticsPanel(VisualElement template)
	{
		Root = template.Q("PlayerStatisticsPanel");
		roleTabs = Root.Q<TabView>("RoleTabs");
		skater = new PlayerStatisticsRole<SkaterStatistics>(roleTabs.Q<Tab>("SkaterTab"), StatisticRows.SkaterHeadline, StatisticRows.SkaterList);
		goalie = new PlayerStatisticsRole<GoalieStatistics>(roleTabs.Q<Tab>("GoalieTab"), StatisticRows.GoalieHeadline, StatisticRows.GoalieList);
		skater.Tab.selected += OnTabSelected;
		goalie.Tab.selected += OnTabSelected;
	}

	public static bool HasPlayed(RoleStatistics statistics)
	{
		if (statistics != null)
		{
			return statistics.timeOnIce > 0f;
		}
		return false;
	}

	public static bool HasAnyData(SkaterStatistics skaterStatistics, GoalieStatistics goalieStatistics)
	{
		if (!HasPlayed(skaterStatistics))
		{
			return HasPlayed(goalieStatistics);
		}
		return true;
	}

	public void Paint(SkaterStatistics skaterStatistics, GoalieStatistics goalieStatistics)
	{
		skater.Paint(skaterStatistics);
		goalie.Paint(goalieStatistics);
		ShowPreferredRole();
	}

	public void PreferRole(PlayerRole role)
	{
		preferredRole = role;
		ShowPreferredRole();
	}

	private bool HasRoleData(PlayerRole role)
	{
		if (role != PlayerRole.Goalie)
		{
			return skater.HasPlayed;
		}
		return goalie.HasPlayed;
	}

	private void ShowPreferredRole()
	{
		PlayerRole playerRole = ((preferredRole == PlayerRole.Goalie) ? PlayerRole.Attacker : PlayerRole.Goalie);
		PlayerRole playerRole2 = ((!HasRoleData(preferredRole) && HasRoleData(playerRole)) ? playerRole : preferredRole);
		shownTab = ((playerRole2 == PlayerRole.Goalie) ? goalie.Tab : skater.Tab);
		roleTabs.activeTab = shownTab;
	}

	private void OnTabSelected(Tab tab)
	{
		if (tab != shownTab)
		{
			shownTab = tab;
			preferredRole = ((tab != goalie.Tab) ? PlayerRole.Attacker : PlayerRole.Goalie);
			this.RoleSelected?.Invoke(preferredRole);
		}
	}
}
