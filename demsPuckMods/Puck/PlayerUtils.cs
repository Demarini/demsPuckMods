using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x02000367 RID: 871
public static class PlayerUtils
{
	// Token: 0x06001E80 RID: 7808 RVA: 0x0005197C File Offset: 0x0004FB7C
	public static Player GetContactPlayer(GameObject other, out Stick stick)
	{
		if (other.TryGetComponent<Stick>(out stick))
		{
			return stick.Player;
		}
		PlayerBody playerBody;
		if (!other.TryGetComponent<PlayerBody>(out playerBody))
		{
			return null;
		}
		return playerBody.Player;
	}

	// Token: 0x06001E81 RID: 7809 RVA: 0x000519AC File Offset: 0x0004FBAC
	public static List<string> GetTeamNames()
	{
		return new List<string>
		{
			"BLUE",
			"RED"
		};
	}

	// Token: 0x06001E82 RID: 7810 RVA: 0x000519CC File Offset: 0x0004FBCC
	public static PlayerTeam GetTeamFromName(string name)
	{
		PlayerTeam result;
		if (!(name == "BLUE"))
		{
			if (!(name == "RED"))
			{
				result = PlayerTeam.Blue;
			}
			else
			{
				result = PlayerTeam.Red;
			}
		}
		else
		{
			result = PlayerTeam.Blue;
		}
		return result;
	}

	// Token: 0x06001E83 RID: 7811 RVA: 0x00051A00 File Offset: 0x0004FC00
	public static string GetNameFromTeam(PlayerTeam team)
	{
		string result;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				result = "UNKNOWN";
			}
			else
			{
				result = "RED";
			}
		}
		else
		{
			result = "BLUE";
		}
		return result;
	}

	// Token: 0x06001E84 RID: 7812 RVA: 0x00051A30 File Offset: 0x0004FC30
	public static Color GetTeamColor(PlayerTeam team)
	{
		Color result;
		ColorUtility.TryParseHtmlString(PlayerUtils.GetTeamColorHex(team), out result);
		return result;
	}

	// Token: 0x06001E85 RID: 7813 RVA: 0x00051A4C File Offset: 0x0004FC4C
	private static string GetTeamColorHex(PlayerTeam team)
	{
		string result;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				result = "#404040";
			}
			else
			{
				result = "#d13333";
			}
		}
		else
		{
			result = "#3b82f6";
		}
		return result;
	}

	// Token: 0x06001E86 RID: 7814 RVA: 0x00051A7A File Offset: 0x0004FC7A
	public static List<string> GetRoleNames()
	{
		return new List<string>
		{
			"SKATER",
			"GOALIE"
		};
	}

	// Token: 0x06001E87 RID: 7815 RVA: 0x00051A98 File Offset: 0x0004FC98
	public static PlayerRole GetRoleFromName(string name)
	{
		PlayerRole result;
		if (!(name == "SKATER"))
		{
			if (!(name == "GOALIE"))
			{
				result = PlayerRole.Attacker;
			}
			else
			{
				result = PlayerRole.Goalie;
			}
		}
		else
		{
			result = PlayerRole.Attacker;
		}
		return result;
	}

	// Token: 0x06001E88 RID: 7816 RVA: 0x00051ACC File Offset: 0x0004FCCC
	public static string GetNameFromRole(PlayerRole role)
	{
		string result;
		if (role != PlayerRole.Attacker)
		{
			if (role != PlayerRole.Goalie)
			{
				result = "UNKNOWN";
			}
			else
			{
				result = "GOALIE";
			}
		}
		else
		{
			result = "SKATER";
		}
		return result;
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x00051AFC File Offset: 0x0004FCFC
	public static PlayerHandedness GetHandednessFromName(string name)
	{
		PlayerHandedness result;
		if (!(name == "LEFT"))
		{
			if (!(name == "RIGHT"))
			{
				result = PlayerHandedness.Right;
			}
			else
			{
				result = PlayerHandedness.Right;
			}
		}
		else
		{
			result = PlayerHandedness.Left;
		}
		return result;
	}

	// Token: 0x06001E8A RID: 7818 RVA: 0x00051B30 File Offset: 0x0004FD30
	public static string GetNameFromHandedness(PlayerHandedness handedness)
	{
		string result;
		if (handedness != PlayerHandedness.Left)
		{
			if (handedness != PlayerHandedness.Right)
			{
				result = "UNKNOWN";
			}
			else
			{
				result = "RIGHT";
			}
		}
		else
		{
			result = "LEFT";
		}
		return result;
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x00051B60 File Offset: 0x0004FD60
	public static PlayerTeam? GetOpposingTeam(PlayerTeam team)
	{
		PlayerTeam? result;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				result = null;
			}
			else
			{
				result = new PlayerTeam?(PlayerTeam.Blue);
			}
		}
		else
		{
			result = new PlayerTeam?(PlayerTeam.Red);
		}
		return result;
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x00051B94 File Offset: 0x0004FD94
	public static string WrapInTeamColor(string text, PlayerTeam team)
	{
		return StringUtils.WrapInColor(text, PlayerUtils.GetTeamColorHex(team));
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x00051BA2 File Offset: 0x0004FDA2
	public static string GetTaggedUsername(Player player)
	{
		return string.Format("<player={0}:{1}>{2}</player>", player.SteamId, player.Number, player.Username);
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x00051BC5 File Offset: 0x0004FDC5
	public static string GetColoredUsername(Player player)
	{
		return PlayerUtils.WrapInTeamColor(PlayerUtils.GetTaggedUsername(player), player.Team);
	}

	// Token: 0x06001E8F RID: 7823 RVA: 0x00051BD8 File Offset: 0x0004FDD8
	public static bool IsIdentityHidden(string steamId)
	{
		if (!PlayerUtils.IsLocalPlayer(steamId))
		{
			return SettingsManager.HideOthersIdentity;
		}
		return SettingsManager.HideMyIdentity;
	}

	// Token: 0x06001E90 RID: 7824 RVA: 0x00051BED File Offset: 0x0004FDED
	public static string GetDisplayName(Player player)
	{
		return PlayerUtils.GetDisplayName(player.SteamId, player.Number, player.Username);
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x00051C06 File Offset: 0x0004FE06
	public static string GetDisplayName(PlayerIdentity player)
	{
		return PlayerUtils.GetDisplayName(player.steamId, player.number, player.username);
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x00051C1F File Offset: 0x0004FE1F
	public static string GetDisplayName(string steamId, int number, string username)
	{
		if (!PlayerUtils.IsIdentityHidden(steamId))
		{
			return string.Format("#{0} {1}", number, username);
		}
		return string.Format("#{0} {1}", PlayerAliasRegistry.GetAliasNumber(steamId), "PLAYER");
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x00051C55 File Offset: 0x0004FE55
	public static string GetDisplayJerseyName(Player player)
	{
		return PlayerUtils.GetDisplayJerseyName(player.SteamId, player.Username);
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x00051C68 File Offset: 0x0004FE68
	public static string GetDisplayJerseyName(string steamId, string username)
	{
		if (!PlayerUtils.IsIdentityHidden(steamId))
		{
			return username;
		}
		return "PLAYER";
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x00051C79 File Offset: 0x0004FE79
	public static string ResolvePlayerTags(string content)
	{
		return Regex.Replace(content, "<player=([^>:]+):(-?\\d+)>(.*?)</player>", (Match match) => PlayerUtils.GetDisplayName(match.Groups[1].Value, int.Parse(match.Groups[2].Value), match.Groups[3].Value));
	}

	// Token: 0x06001E96 RID: 7830 RVA: 0x00051CA5 File Offset: 0x0004FEA5
	public static int GetDisplayNumber(Player player)
	{
		return PlayerUtils.GetDisplayNumber(player.SteamId, player.Number);
	}

	// Token: 0x06001E97 RID: 7831 RVA: 0x00051CB8 File Offset: 0x0004FEB8
	public static int GetDisplayNumber(string steamId, int number)
	{
		if (!PlayerUtils.IsIdentityHidden(steamId))
		{
			return number;
		}
		return PlayerAliasRegistry.GetAliasNumber(steamId);
	}

	// Token: 0x06001E98 RID: 7832 RVA: 0x00051CCA File Offset: 0x0004FECA
	public static int GetDisplayPatreonLevel(Player player)
	{
		if (!player.IsPatreonLevelHidden)
		{
			return player.PatreonLevel;
		}
		return 0;
	}

	// Token: 0x06001E99 RID: 7833 RVA: 0x00051CDC File Offset: 0x0004FEDC
	public static int GetDisplayAdminLevel(Player player)
	{
		if (!player.IsAdminLevelHidden)
		{
			return player.AdminLevel;
		}
		return 0;
	}

	// Token: 0x06001E9A RID: 7834 RVA: 0x00051CF0 File Offset: 0x0004FEF0
	public static bool IsLocalPlayer(string steamId)
	{
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		return steamId == ((playerData != null) ? playerData.steamId : null);
	}

	// Token: 0x06001E9B RID: 7835 RVA: 0x00051D1C File Offset: 0x0004FF1C
	public static bool HasPermission(Player player, PlayerPermission permission)
	{
		if (permission != PlayerPermission.Moderator)
		{
			return permission != PlayerPermission.Developer || player.AdminLevel >= 3;
		}
		return player.AdminLevel >= 1 || player.IsServerAdmin;
	}

	// Token: 0x06001E9C RID: 7836 RVA: 0x00051D48 File Offset: 0x0004FF48
	public static bool IsPlayingTeam(PlayerTeam team)
	{
		return team == PlayerTeam.Blue || team == PlayerTeam.Red;
	}

	// Token: 0x06001E9D RID: 7837 RVA: 0x00051D54 File Offset: 0x0004FF54
	public static bool IsOpponent(PlayerBody playerBody, PlayerTeam team)
	{
		if (playerBody == null || playerBody.Player == null)
		{
			return false;
		}
		PlayerTeam team2 = playerBody.Player.Team;
		return PlayerUtils.IsPlayingTeam(team2) && team2 != team;
	}
}
