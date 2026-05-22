using System;
using System.Linq;

// Token: 0x020001DA RID: 474
public static class BackendUtils
{
	// Token: 0x06000E4C RID: 3660 RVA: 0x00043C03 File Offset: 0x00041E03
	public static PlayerBan GetActivePlayerDataBan(PlayerData playerData)
	{
		if (playerData == null)
		{
			return null;
		}
		return playerData.bans.FirstOrDefault((PlayerBan ban) => Utils.GetTimestamp() <= ban.expiresAt);
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x00043C34 File Offset: 0x00041E34
	public static PlayerMute GetActivePlayerDataMute(PlayerData playerData)
	{
		if (playerData == null)
		{
			return null;
		}
		return playerData.mutes.FirstOrDefault((PlayerMute mute) => Utils.GetTimestamp() <= mute.expiresAt);
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x00043C65 File Offset: 0x00041E65
	public static PlayerCooldown GetActivePlayerDataCooldown(PlayerData playerData)
	{
		if (playerData == null)
		{
			return null;
		}
		return playerData.cooldowns.FirstOrDefault((PlayerCooldown cooldown) => Utils.GetTimestamp() <= cooldown.expiresAt);
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x00043C98 File Offset: 0x00041E98
	public static bool IsConnectedToMatchEndPoint()
	{
		Connection connection = GlobalStateManager.ConnectionState.Connection;
		EndPoint a = (connection != null) ? connection.EndPoint : null;
		PlayerMatchData matchData = BackendManager.PlayerState.MatchData;
		EndPoint b = (matchData != null) ? matchData.endPoint : null;
		return a != null && a == b;
	}
}
