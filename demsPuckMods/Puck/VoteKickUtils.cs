public static class VoteKickUtils
{
	public static VoteKickRequestOutcome GetRequestOutcome(Player player, Player targetPlayer, out VoteState kickVote)
	{
		kickVote = default(VoteState);
		if (!GlobalStateManager.GameModeClientConfig.AllowVoteKick)
		{
			return VoteKickRequestOutcome.Disabled;
		}
		if (targetPlayer == player)
		{
			return VoteKickRequestOutcome.TargetIsSelf;
		}
		if (VoteRegistry.TryGetTeamVoteByName("kick", player.Team, out kickVote))
		{
			return GetRunningVoteOutcome(player, targetPlayer, kickVote);
		}
		if (!targetPlayer)
		{
			return VoteKickRequestOutcome.PlayerNotFound;
		}
		if (PlayerModerationUtils.IsProtected(targetPlayer))
		{
			return VoteKickRequestOutcome.TargetIsAdmin;
		}
		return VoteKickRequestOutcome.StartVote;
	}

	private static VoteKickRequestOutcome GetRunningVoteOutcome(Player player, Player targetPlayer, VoteState kickVote)
	{
		if ((bool)targetPlayer && kickVote.Data != targetPlayer.SteamId)
		{
			return VoteKickRequestOutcome.AnotherVoteInProgress;
		}
		if (VoteRegistry.HasVoted(kickVote.Id, player.SteamId))
		{
			return VoteKickRequestOutcome.AlreadyVoted;
		}
		return VoteKickRequestOutcome.CastBallot;
	}
}
