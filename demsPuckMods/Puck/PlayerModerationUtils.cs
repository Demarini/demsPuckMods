public static class PlayerModerationUtils
{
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
		if (IsProtected(targetPlayer))
		{
			return ModerationRequestOutcome.TargetIsAdmin;
		}
		return ModerationRequestOutcome.Allowed;
	}

	public static bool IsProtected(Player player)
	{
		return PlayerUtils.HasPermission(player, PlayerPermission.Moderator);
	}
}
