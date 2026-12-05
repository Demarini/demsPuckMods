using System;

// Token: 0x0200023E RID: 574
public enum VoteKickRequestOutcome
{
	// Token: 0x0400068D RID: 1677
	StartVote,
	// Token: 0x0400068E RID: 1678
	CastBallot,
	// Token: 0x0400068F RID: 1679
	Disabled,
	// Token: 0x04000690 RID: 1680
	PlayerNotFound,
	// Token: 0x04000691 RID: 1681
	TargetIsSelf,
	// Token: 0x04000692 RID: 1682
	TargetIsAdmin,
	// Token: 0x04000693 RID: 1683
	AnotherVoteInProgress,
	// Token: 0x04000694 RID: 1684
	AlreadyVoted
}
