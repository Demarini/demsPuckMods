using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

public class MatchLineup
{
	public PlayerIdentity[] homePlayers { get; set; }

	public PlayerIdentity[] awayPlayers { get; set; }

	[JsonIgnore]
	public Dictionary<PlayerTeam, string[]> TeamAssignments => new Dictionary<PlayerTeam, string[]>
	{
		{
			PlayerTeam.Blue,
			HomeSteamIds
		},
		{
			PlayerTeam.Red,
			AwaySteamIds
		}
	};

	[JsonIgnore]
	public PlayerIdentity[] Players => homePlayers.Concat(awayPlayers).ToArray();

	[JsonIgnore]
	public string[] SteamIds => Players.Select((PlayerIdentity p) => p.steamId).ToArray();

	[JsonIgnore]
	public string[] HomeSteamIds => homePlayers.Select((PlayerIdentity p) => p.steamId).ToArray();

	[JsonIgnore]
	public string[] AwaySteamIds => awayPlayers.Select((PlayerIdentity p) => p.steamId).ToArray();

	public PlayerIdentity GetPlayerBySteamId(string steamId)
	{
		return Players.FirstOrDefault((PlayerIdentity p) => p.steamId == steamId);
	}

	public PlayerTeam? GetTeamBySteamId(string steamId)
	{
		if (HomeSteamIds.Contains(steamId))
		{
			return PlayerTeam.Blue;
		}
		if (AwaySteamIds.Contains(steamId))
		{
			return PlayerTeam.Red;
		}
		return null;
	}
}
