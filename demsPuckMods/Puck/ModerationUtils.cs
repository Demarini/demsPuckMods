using System;
using System.Collections.Generic;
using System.Linq;

public static class ModerationUtils
{
	public static PlayerBan GetActivePlayerDataBan(PlayerData playerData)
	{
		return GetLatestActive(playerData?.bans, (PlayerBan ban) => ban.expiresAt);
	}

	public static PlayerMute GetActivePlayerDataMute(PlayerData playerData)
	{
		return GetLatestActive(playerData?.mutes, (PlayerMute mute) => mute.expiresAt);
	}

	public static PlayerCooldown GetActivePlayerDataCooldown(PlayerData playerData)
	{
		return GetLatestActive(playerData?.cooldowns, (PlayerCooldown cooldown) => cooldown.expiresAt);
	}

	private static T GetLatestActive<T>(IEnumerable<T> penalties, Func<T, double> getExpiresAt) where T : class
	{
		if (penalties == null)
		{
			return null;
		}
		double now = TimeUtils.GetTimestamp();
		return penalties.Where((T penalty) => now <= getExpiresAt(penalty)).OrderByDescending(getExpiresAt).FirstOrDefault();
	}
}
