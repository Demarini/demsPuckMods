using System.Text.Json.Serialization;

public class ServerData
{
	public string ipAddress { get; set; }

	public ushort port { get; set; }

	public bool isTrusted { get; set; }

	public ServerPlan plan { get; set; }

	[JsonIgnore]
	public MatchLineup MatchmakingLineup
	{
		get
		{
			ServerPlan serverPlan = plan;
			if (serverPlan == null || !(serverPlan.kind == "matchmaking"))
			{
				return null;
			}
			return serverPlan.lineup;
		}
	}
}
