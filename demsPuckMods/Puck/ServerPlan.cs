public class ServerPlan
{
	public string kind { get; set; }

	public string gameMode { get; set; }

	public bool isRanked { get; set; }

	public MatchLineup lineup { get; set; }
}
