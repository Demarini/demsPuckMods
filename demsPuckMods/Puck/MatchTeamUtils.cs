public static class MatchTeamUtils
{
	public static PlayerTeam GetPlayerTeam(string matchTeam)
	{
		if (!(matchTeam == "home"))
		{
			if (matchTeam == "away")
			{
				return PlayerTeam.Red;
			}
			return PlayerTeam.None;
		}
		return PlayerTeam.Blue;
	}
}
