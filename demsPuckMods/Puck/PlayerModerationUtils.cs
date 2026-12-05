using System;

// Token: 0x0200025E RID: 606
public static class PlayerModerationUtils
{
	// Token: 0x06001342 RID: 4930 RVA: 0x0002D444 File Offset: 0x0002B644
	public static ModerationRequestOutcome GetRequestOutcome(Player player, Player targetPlayer)
	{
		if (!targetPlayer)
		{
			return ModerationRequestOutcome.PlayerNotFound;
		}
		if (targetPlayer == player)
		{
			return ModerationRequestOutcome.TargetIsSelf;
		}
		if (PlayerModerationUtils.IsProtected(targetPlayer))
		{
			return ModerationRequestOutcome.TargetIsAdmin;
		}
		return ModerationRequestOutcome.Allowed;
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x0002D466 File Offset: 0x0002B666
	public static bool IsProtected(Player player)
	{
		return PlayerUtils.HasPermission(player, PlayerPermission.Moderator);
	}
}
