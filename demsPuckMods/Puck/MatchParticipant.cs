using System.Text.Json.Serialization;

public class MatchParticipant : PlayerIdentity
{
	public string team { get; set; }

	public int? mmrChange { get; set; }

	[JsonIgnore]
	public PlayerTeam Team => MatchTeamUtils.GetPlayerTeam(team);
}
