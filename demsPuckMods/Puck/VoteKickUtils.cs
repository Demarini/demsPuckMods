using System;

// Token: 0x02000278 RID: 632
public static class VoteKickUtils
{
	// Token: 0x0600144D RID: 5197 RVA: 0x00030308 File Offset: 0x0002E508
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
			return VoteKickUtils.GetRunningVoteOutcome(player, targetPlayer, kickVote);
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

	// Token: 0x0600144E RID: 5198 RVA: 0x0003036B File Offset: 0x0002E56B
	private static VoteKickRequestOutcome GetRunningVoteOutcome(Player player, Player targetPlayer, VoteState kickVote)
	{
		if (targetPlayer && kickVote.Data != targetPlayer.SteamId)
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
