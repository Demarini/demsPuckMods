using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200024E RID: 590
public readonly struct VoteBallotRemoved : IEveryoneEvent, IEquatable<VoteBallotRemoved>
{
	// Token: 0x060012AF RID: 4783 RVA: 0x0002BD23 File Offset: 0x00029F23
	public VoteBallotRemoved(VoteState Vote, VoteVoter Voter)
	{
		this.Vote = Vote;
		this.Voter = Voter;
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x060012B0 RID: 4784 RVA: 0x0002BD33 File Offset: 0x00029F33
	// (set) Token: 0x060012B1 RID: 4785 RVA: 0x0002BD3B File Offset: 0x00029F3B
	public VoteState Vote { get; set; }

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0002BD44 File Offset: 0x00029F44
	// (set) Token: 0x060012B3 RID: 4787 RVA: 0x0002BD4C File Offset: 0x00029F4C
	public VoteVoter Voter { get; set; }

	// Token: 0x060012B4 RID: 4788 RVA: 0x0002BD58 File Offset: 0x00029F58
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteBallotRemoved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0002BDA4 File Offset: 0x00029FA4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Vote = ");
		builder.Append(this.Vote.ToString());
		builder.Append(", Voter = ");
		builder.Append(this.Voter.ToString());
		return true;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0002BE00 File Offset: 0x0002A000
	[CompilerGenerated]
	public static bool operator !=(VoteBallotRemoved left, VoteBallotRemoved right)
	{
		return !(left == right);
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x0002BE0C File Offset: 0x0002A00C
	[CompilerGenerated]
	public static bool operator ==(VoteBallotRemoved left, VoteBallotRemoved right)
	{
		return left.Equals(right);
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x0002BE16 File Offset: 0x0002A016
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<VoteState>.Default.GetHashCode(this.<Vote>k__BackingField) * -1521134295 + EqualityComparer<VoteVoter>.Default.GetHashCode(this.<Voter>k__BackingField);
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0002BE3F File Offset: 0x0002A03F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteBallotRemoved && this.Equals((VoteBallotRemoved)obj);
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x0002BE57 File Offset: 0x0002A057
	[CompilerGenerated]
	public bool Equals(VoteBallotRemoved other)
	{
		return EqualityComparer<VoteState>.Default.Equals(this.<Vote>k__BackingField, other.<Vote>k__BackingField) && EqualityComparer<VoteVoter>.Default.Equals(this.<Voter>k__BackingField, other.<Voter>k__BackingField);
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x0002BE89 File Offset: 0x0002A089
	[CompilerGenerated]
	public void Deconstruct(out VoteState Vote, out VoteVoter Voter)
	{
		Vote = this.Vote;
		Voter = this.Voter;
	}
}
