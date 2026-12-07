using System.Text.Json.Serialization;

public class MatchRecord
{
	public string id { get; set; }

	public string type { get; set; }

	public string gameMode { get; set; }

	public bool isRanked { get; set; }

	public double? startedAt { get; set; }

	public double? endedAt { get; set; }

	public double? cancelledAt { get; set; }

	public string winningTeam { get; set; }

	public int? homeScore { get; set; }

	public int? awayScore { get; set; }

	[JsonIgnore]
	public PlayerTeam WinningTeam => MatchTeamUtils.GetPlayerTeam(winningTeam);

	public int? GetScore(PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => homeScore, 
			PlayerTeam.Red => awayScore, 
			_ => null, 
		};
	}
}
