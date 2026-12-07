public class PlayerLineupServerData
{
	public string id { get; set; }

	public EndPoint endPoint { get; set; }

	public ServerPlan plan { get; set; }

	public PlayerMatchData match { get; set; }

	public bool hasClosedMatch { get; set; }
}
