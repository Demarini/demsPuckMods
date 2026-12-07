public class LeaderboardData
{
	public string id { get; set; }

	public LeaderboardEntry[] entries { get; set; }

	public int playerCount { get; set; }

	public double updatedAt { get; set; }
}
