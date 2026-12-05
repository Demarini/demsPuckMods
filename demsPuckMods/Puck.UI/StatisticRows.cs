using System;
using System.Globalization;
using System.Linq;
using UI;
using Unity.Scripting.LifecycleManagement;

public static class StatisticRows
{
	private const float MetersPerKilometer = 1000f;

	[NoAutoStaticsCleanup]
	public static readonly StatisticRow<SkaterStatistics>[] Skater = WithRoleRows<SkaterStatistics>(new StatisticRow<SkaterStatistics>("BLOCKED SHOTS", (SkaterStatistics statistics) => FormatCount(statistics.blockedShots)), new StatisticRow<SkaterStatistics>("FACEOFFS WON", (SkaterStatistics statistics) => FormatCount(statistics.faceoffsWon)), new StatisticRow<SkaterStatistics>("FACEOFFS LOST", (SkaterStatistics statistics) => FormatCount(statistics.faceoffsLost)));

	[NoAutoStaticsCleanup]
	public static readonly StatisticRow<GoalieStatistics>[] Goalie = WithRoleRows<GoalieStatistics>(new StatisticRow<GoalieStatistics>("SAVES", (GoalieStatistics statistics) => FormatCount(statistics.saves)), new StatisticRow<GoalieStatistics>("GOALS AGAINST", (GoalieStatistics statistics) => FormatCount(statistics.goalsAgainst)));

	public static TableRows<StatisticRow<TStatistics>> Bind<TStatistics>(Table table, StatisticRow<TStatistics>[] statisticRows, Func<TStatistics> getStatistics) where TStatistics : class
	{
		TableRows<StatisticRow<TStatistics>> tableRows = new TableRows<StatisticRow<TStatistics>>(table);
		tableRows.BindText("Name", (StatisticRow<TStatistics> row) => row.Name);
		tableRows.BindText("Value", delegate(StatisticRow<TStatistics> row)
		{
			TStatistics val = getStatistics();
			return (val == null) ? "-" : row.Format(val);
		});
		tableRows.Reconcile(statisticRows);
		return tableRows;
	}

	private static StatisticRow<TStatistics>[] WithRoleRows<TStatistics>(params StatisticRow<TStatistics>[] roleRows) where TStatistics : RoleStatistics
	{
		return new StatisticRow<TStatistics>[13]
		{
			new StatisticRow<TStatistics>("GOALS", (TStatistics statistics) => FormatCount(statistics.goals)),
			new StatisticRow<TStatistics>("GAME-WINNING GOALS", (TStatistics statistics) => FormatCount(statistics.gameWinningGoals)),
			new StatisticRow<TStatistics>("PRIMARY ASSISTS", (TStatistics statistics) => FormatCount(statistics.primaryAssists)),
			new StatisticRow<TStatistics>("SECONDARY ASSISTS", (TStatistics statistics) => FormatCount(statistics.secondaryAssists)),
			new StatisticRow<TStatistics>("PASSES COMPLETED", (TStatistics statistics) => FormatCount(statistics.passesCompleted)),
			new StatisticRow<TStatistics>("PASSES ATTEMPTED", (TStatistics statistics) => FormatCount(statistics.passesAttempted)),
			new StatisticRow<TStatistics>("SHOTS ON GOAL", (TStatistics statistics) => FormatCount(statistics.shotsOnGoal)),
			new StatisticRow<TStatistics>("SHOT ATTEMPTS", (TStatistics statistics) => FormatCount(statistics.shotAttempts)),
			new StatisticRow<TStatistics>("TIME ON ICE", (TStatistics statistics) => FormatDuration(TimeSpan.FromSeconds(statistics.timeOnIce))),
			new StatisticRow<TStatistics>("HITS", (TStatistics statistics) => FormatCount(statistics.hits)),
			new StatisticRow<TStatistics>("TAKEAWAYS", (TStatistics statistics) => FormatCount(statistics.takeaways)),
			new StatisticRow<TStatistics>("GIVEAWAYS", (TStatistics statistics) => FormatCount(statistics.giveaways)),
			new StatisticRow<TStatistics>("DISTANCE SKATED", (TStatistics statistics) => FormatDistance(statistics.distanceSkated))
		}.Concat(roleRows).ToArray();
	}

	public static string FormatCount(int count)
	{
		return count.ToString(CultureInfo.InvariantCulture);
	}

	public static string FormatDuration(TimeSpan duration)
	{
		return TimeUtils.HumanizeDuration(duration).ToUpperInvariant();
	}

	private static string FormatDistance(float meters)
	{
		return (meters / 1000f).ToString("0.0", CultureInfo.InvariantCulture) + " KM";
	}
}
