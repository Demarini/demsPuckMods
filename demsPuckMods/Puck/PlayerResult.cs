public class PlayerResult
{
	public string steamId { get; init; }

	public PlayerTeam team { get; init; }

	public SkaterStatistics skater { get; set; } = new SkaterStatistics();

	public GoalieStatistics goalie { get; set; } = new GoalieStatistics();

	public int GetTotalGoals()
	{
		return skater.goals + goalie.goals;
	}

	public int GetTotalAssists()
	{
		return skater.primaryAssists + skater.secondaryAssists + goalie.primaryAssists + goalie.secondaryAssists;
	}

	public int GetTotalShotsOnGoal()
	{
		return skater.shotsOnGoal + goalie.shotsOnGoal;
	}
}
