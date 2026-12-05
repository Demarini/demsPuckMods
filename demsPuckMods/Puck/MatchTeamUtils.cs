using System;

// Token: 0x0200017A RID: 378
public static class MatchTeamUtils
{
	// Token: 0x06000B28 RID: 2856 RVA: 0x00016F5C File Offset: 0x0001515C
	public static PlayerTeam GetPlayerTeam(string matchTeam)
	{
		if (matchTeam == "home")
		{
			return PlayerTeam.Blue;
		}
		if (!(matchTeam == "away"))
		{
			return PlayerTeam.None;
		}
		return PlayerTeam.Red;
	}
}
