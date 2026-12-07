using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UI;
using Unity.Scripting.LifecycleManagement;

public static class StatisticRows
{
	private const float MetersPerKilometer = 1000f;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly StatisticRow<SkaterStatistics>[] SkaterHeadline = new StatisticRow<SkaterStatistics>[3]
	{
		Goals<SkaterStatistics>(),
		new StatisticRow<SkaterStatistics>("ASSISTS", (SkaterStatistics statistics) => UIUtils.FormatCount(GetAssists(statistics))),
		new StatisticRow<SkaterStatistics>("POINTS", (SkaterStatistics statistics) => UIUtils.FormatCount(statistics.goals + GetAssists(statistics)))
	};

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly StatisticRow<SkaterStatistics>[] SkaterList = RoleRows<SkaterStatistics>().Concat(new StatisticRow<SkaterStatistics>[3]
	{
		new StatisticRow<SkaterStatistics>("BLOCKED SHOTS", (SkaterStatistics statistics) => UIUtils.FormatCount(statistics.blockedShots)),
		new StatisticRow<SkaterStatistics>("FACEOFFS WON", (SkaterStatistics statistics) => UIUtils.FormatCount(statistics.faceoffsWon)),
		new StatisticRow<SkaterStatistics>("FACEOFFS LOST", (SkaterStatistics statistics) => UIUtils.FormatCount(statistics.faceoffsLost))
	}).ToArray();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly StatisticRow<GoalieStatistics>[] GoalieHeadline = new StatisticRow<GoalieStatistics>[3]
	{
		Saves(),
		new StatisticRow<GoalieStatistics>("SAVE %", (GoalieStatistics statistics) => UIUtils.FormatSavePercentage(statistics.saves, statistics.goalsAgainst)),
		GoalsAgainst()
	};

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly StatisticRow<GoalieStatistics>[] GoalieList = RoleRows<GoalieStatistics>().Concat(new StatisticRow<GoalieStatistics>[2]
	{
		Saves(),
		GoalsAgainst()
	}).ToArray();

	public static TableRows<StatisticRow<TStatistics>> Bind<TStatistics>(Table table, StatisticRow<TStatistics>[] statisticRows, Func<TStatistics> getStatistics) where TStatistics : class
	{
		TableRows<StatisticRow<TStatistics>> tableRows = new TableRows<StatisticRow<TStatistics>>(table);
		tableRows.BindText("Name", (StatisticRow<TStatistics> row) => row.Name);
		tableRows.BindText("Value", (StatisticRow<TStatistics> row) => Format(row, getStatistics()));
		tableRows.Reconcile(statisticRows);
		return tableRows;
	}

	public static string Format<TStatistics>(StatisticRow<TStatistics> row, TStatistics statistics) where TStatistics : class
	{
		if (statistics != null)
		{
			return row.Format(statistics);
		}
		return "-";
	}

	public static string FormatTimeOnIce(float seconds)
	{
		return TimeUtils.FormatClock((int)seconds);
	}

	private static int GetAssists(RoleStatistics statistics)
	{
		return statistics.primaryAssists + statistics.secondaryAssists;
	}

	private static IEnumerable<StatisticRow<T>> RoleRows<T>() where T : RoleStatistics
	{
		yield return Goals<T>();
		yield return new StatisticRow<T>("GAME-WINNING GOALS", (T statistics) => UIUtils.FormatCount(statistics.gameWinningGoals));
		yield return new StatisticRow<T>("PRIMARY ASSISTS", (T statistics) => UIUtils.FormatCount(statistics.primaryAssists));
		yield return new StatisticRow<T>("SECONDARY ASSISTS", (T statistics) => UIUtils.FormatCount(statistics.secondaryAssists));
		yield return new StatisticRow<T>("PASSES COMPLETED", (T statistics) => UIUtils.FormatCount(statistics.passesCompleted));
		yield return new StatisticRow<T>("PASSES ATTEMPTED", (T statistics) => UIUtils.FormatCount(statistics.passesAttempted));
		yield return new StatisticRow<T>("SHOTS ON GOAL", (T statistics) => UIUtils.FormatCount(statistics.shotsOnGoal));
		yield return new StatisticRow<T>("SHOT ATTEMPTS", (T statistics) => UIUtils.FormatCount(statistics.shotAttempts));
		yield return new StatisticRow<T>("HITS", (T statistics) => UIUtils.FormatCount(statistics.hits));
		yield return new StatisticRow<T>("TAKEAWAYS", (T statistics) => UIUtils.FormatCount(statistics.takeaways));
		yield return new StatisticRow<T>("GIVEAWAYS", (T statistics) => UIUtils.FormatCount(statistics.giveaways));
		yield return new StatisticRow<T>("TIME ON ICE", (T statistics) => FormatTimeOnIce(statistics.timeOnIce));
		yield return new StatisticRow<T>("DISTANCE SKATED", (T statistics) => FormatDistance(statistics.distanceSkated));
	}

	private static StatisticRow<T> Goals<T>() where T : RoleStatistics
	{
		return new StatisticRow<T>("GOALS", (T statistics) => UIUtils.FormatCount(statistics.goals));
	}

	private static StatisticRow<GoalieStatistics> Saves()
	{
		return new StatisticRow<GoalieStatistics>("SAVES", (GoalieStatistics statistics) => UIUtils.FormatCount(statistics.saves));
	}

	private static StatisticRow<GoalieStatistics> GoalsAgainst()
	{
		return new StatisticRow<GoalieStatistics>("GOALS AGAINST", (GoalieStatistics statistics) => UIUtils.FormatCount(statistics.goalsAgainst));
	}

	private static string FormatDistance(float meters)
	{
		return (meters / 1000f).ToString("0.0", CultureInfo.InvariantCulture) + " KM";
	}
}
