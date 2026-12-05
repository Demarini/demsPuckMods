using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000182 RID: 386
public static class ModerationUtils
{
	// Token: 0x06000B74 RID: 2932 RVA: 0x00017BB7 File Offset: 0x00015DB7
	public static PlayerBan GetActivePlayerDataBan(PlayerData playerData)
	{
		return ModerationUtils.GetLatestActive<PlayerBan>((playerData != null) ? playerData.bans : null, (PlayerBan ban) => ban.expiresAt);
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x00017BE9 File Offset: 0x00015DE9
	public static PlayerMute GetActivePlayerDataMute(PlayerData playerData)
	{
		return ModerationUtils.GetLatestActive<PlayerMute>((playerData != null) ? playerData.mutes : null, (PlayerMute mute) => mute.expiresAt);
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00017C1B File Offset: 0x00015E1B
	public static PlayerCooldown GetActivePlayerDataCooldown(PlayerData playerData)
	{
		return ModerationUtils.GetLatestActive<PlayerCooldown>((playerData != null) ? playerData.cooldowns : null, (PlayerCooldown cooldown) => cooldown.expiresAt);
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x00017C50 File Offset: 0x00015E50
	private static T GetLatestActive<T>(IEnumerable<T> penalties, Func<T, double> getExpiresAt) where T : class
	{
		if (penalties == null)
		{
			return default(!!0);
		}
		double now = TimeUtils.GetTimestamp();
		return (from penalty in penalties
		where now <= getExpiresAt(penalty)
		select penalty).OrderByDescending(getExpiresAt).FirstOrDefault<T>();
	}
}
