using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public static class PlayerUtils
{
	public static Player GetContactPlayer(GameObject other, out Stick stick)
	{
		if (other.TryGetComponent<Stick>(out stick))
		{
			return stick.Player;
		}
		if (!other.TryGetComponent<PlayerBody>(out var component))
		{
			return null;
		}
		return component.Player;
	}

	public static List<string> GetTeamNames()
	{
		return new List<string> { "BLUE", "RED" };
	}

	public static PlayerTeam GetTeamFromName(string name)
	{
		if (!(name == "BLUE"))
		{
			if (name == "RED")
			{
				return PlayerTeam.Red;
			}
			return PlayerTeam.Blue;
		}
		return PlayerTeam.Blue;
	}

	public static string GetNameFromTeam(PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => "BLUE", 
			PlayerTeam.Red => "RED", 
			_ => "UNKNOWN", 
		};
	}

	public static Color GetTeamColor(PlayerTeam team)
	{
		ColorUtility.TryParseHtmlString(GetTeamColorHex(team), out var color);
		return color;
	}

	private static string GetTeamColorHex(PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => "#3b82f6", 
			PlayerTeam.Red => "#d13333", 
			_ => "#404040", 
		};
	}

	public static List<string> GetRoleNames()
	{
		return new List<string> { "SKATER", "GOALIE" };
	}

	public static PlayerRole GetRoleFromName(string name)
	{
		if (!(name == "SKATER"))
		{
			if (name == "GOALIE")
			{
				return PlayerRole.Goalie;
			}
			return PlayerRole.Attacker;
		}
		return PlayerRole.Attacker;
	}

	public static string GetNameFromRole(PlayerRole role)
	{
		return role switch
		{
			PlayerRole.Attacker => "SKATER", 
			PlayerRole.Goalie => "GOALIE", 
			_ => "UNKNOWN", 
		};
	}

	public static PlayerHandedness GetHandednessFromName(string name)
	{
		if (!(name == "LEFT"))
		{
			if (name == "RIGHT")
			{
				return PlayerHandedness.Right;
			}
			return PlayerHandedness.Right;
		}
		return PlayerHandedness.Left;
	}

	public static string GetNameFromHandedness(PlayerHandedness handedness)
	{
		return handedness switch
		{
			PlayerHandedness.Left => "LEFT", 
			PlayerHandedness.Right => "RIGHT", 
			_ => "UNKNOWN", 
		};
	}

	public static PlayerTeam? GetOpposingTeam(PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => PlayerTeam.Red, 
			PlayerTeam.Red => PlayerTeam.Blue, 
			_ => null, 
		};
	}

	public static bool IsOpposingGoalie(Player player, PlayerTeam team)
	{
		if (player.Role == PlayerRole.Goalie)
		{
			return player.Team == GetOpposingTeam(team);
		}
		return false;
	}

	public static string WrapInTeamColor(string text, PlayerTeam team)
	{
		return StringUtils.WrapInColor(text, GetTeamColorHex(team));
	}

	public static string GetTaggedUsername(Player player)
	{
		return $"<player={player.SteamId}:{player.Number}>{player.Username}</player>";
	}

	public static string GetColoredUsername(Player player)
	{
		return WrapInTeamColor(GetTaggedUsername(player), player.Team);
	}

	public static bool IsIdentityHidden(string steamId)
	{
		if (!IsLocalPlayer(steamId))
		{
			return SettingsManager.HideOthersIdentity;
		}
		return SettingsManager.HideMyIdentity;
	}

	public static string GetDisplayName(Player player)
	{
		return GetDisplayName(player.SteamId, player.Number, player.Username);
	}

	public static string GetDisplayName(PlayerIdentity player)
	{
		return GetDisplayName(player.steamId, player.number, player.username);
	}

	public static string GetDisplayName(string steamId, int number, string username)
	{
		if (!IsIdentityHidden(steamId))
		{
			return $"#{number} {username}";
		}
		return string.Format("#{0} {1}", PlayerAliasRegistry.GetAliasNumber(steamId), "PLAYER");
	}

	public static string GetDisplayJerseyName(Player player)
	{
		return GetDisplayJerseyName(player.SteamId, player.Username);
	}

	public static string GetDisplayJerseyName(string steamId, string username)
	{
		if (!IsIdentityHidden(steamId))
		{
			return username;
		}
		return "PLAYER";
	}

	public static string ResolvePlayerTags(string content)
	{
		return Regex.Replace(content, "<player=([^>:]+):(-?\\d+)>(.*?)</player>", (Match match) => GetDisplayName(match.Groups[1].Value, int.Parse(match.Groups[2].Value), match.Groups[3].Value));
	}

	public static int GetDisplayNumber(Player player)
	{
		return GetDisplayNumber(player.SteamId, player.Number);
	}

	public static int GetDisplayNumber(string steamId, int number)
	{
		if (!IsIdentityHidden(steamId))
		{
			return number;
		}
		return PlayerAliasRegistry.GetAliasNumber(steamId);
	}

	public static int GetDisplaySupporterLevel(Player player)
	{
		return GetDisplaySupporterLevel(player.SupporterLevel, player.IsSupporterLevelHidden);
	}

	public static int GetDisplaySupporterLevel(int supporterLevel, bool isHidden)
	{
		if (!isHidden)
		{
			return supporterLevel;
		}
		return 0;
	}

	public static bool IsSupporter(int supporterLevel)
	{
		return supporterLevel >= 1;
	}

	public static string GetSupporterLevelName(int supporterLevel)
	{
		return supporterLevel switch
		{
			1 => "Bronze", 
			2 => "Silver", 
			3 => "Gold", 
			_ => $"Level {supporterLevel}", 
		};
	}

	public static int GetDisplayAdminLevel(Player player)
	{
		return GetDisplayAdminLevel(player.AdminLevel, player.IsAdminLevelHidden);
	}

	public static int GetDisplayAdminLevel(int adminLevel, bool isHidden)
	{
		if (!isHidden)
		{
			return adminLevel;
		}
		return 0;
	}

	public static bool IsLocalPlayer(string steamId)
	{
		return steamId == GlobalStateManager.PlayerState.PlayerData?.steamId;
	}

	public static bool HasPermission(Player player, PlayerPermission permission)
	{
		switch (permission)
		{
		case PlayerPermission.Moderator:
			if (player.AdminLevel < 1)
			{
				return player.IsServerAdmin;
			}
			return true;
		case PlayerPermission.Developer:
			return player.AdminLevel >= 3;
		default:
			return true;
		}
	}

	public static bool IsPlayingTeam(PlayerTeam team)
	{
		if (team != PlayerTeam.Blue)
		{
			return team == PlayerTeam.Red;
		}
		return true;
	}

	public static bool IsOpponent(PlayerBody playerBody, PlayerTeam team)
	{
		if (playerBody == null || playerBody.Player == null)
		{
			return false;
		}
		PlayerTeam team2 = playerBody.Player.Team;
		if (IsPlayingTeam(team2))
		{
			return team2 != team;
		}
		return false;
	}
}
