using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200024D RID: 589
public readonly struct VoteBallotAdded : IEveryoneEvent, IEquatable<VoteBallotAdded>
{
	// Token: 0x060012A2 RID: 4770 RVA: 0x0002BBA3 File Offset: 0x00029DA3
	public VoteBallotAdded(VoteState Vote, VoteVoter Voter)
	{
		this.Vote = Vote;
		this.Voter = Voter;
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x060012A3 RID: 4771 RVA: 0x0002BBB3 File Offset: 0x00029DB3
	// (set) Token: 0x060012A4 RID: 4772 RVA: 0x0002BBBB File Offset: 0x00029DBB
	public VoteState Vote { get; set; }

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x060012A5 RID: 4773 RVA: 0x0002BBC4 File Offset: 0x00029DC4
	// (set) Token: 0x060012A6 RID: 4774 RVA: 0x0002BBCC File Offset: 0x00029DCC
	public VoteVoter Voter { get; set; }

	// Token: 0x060012A7 RID: 4775 RVA: 0x0002BBD8 File Offset: 0x00029DD8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteBallotAdded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x0002BC24 File Offset: 0x00029E24
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Vote = ");
		builder.Append(this.Vote.ToString());
		builder.Append(", Voter = ");
		builder.Append(this.Voter.ToString());
		return true;
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0002BC80 File Offset: 0x00029E80
	[CompilerGenerated]
	public static bool operator !=(VoteBallotAdded left, VoteBallotAdded right)
	{
		return !(left == right);
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x0002BC8C File Offset: 0x00029E8C
	[CompilerGenerated]
	public static bool operator ==(VoteBallotAdded left, VoteBallotAdded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x0002BC96 File Offset: 0x00029E96
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<VoteState>.Default.GetHashCode(this.<Vote>k__BackingField) * -1521134295 + EqualityComparer<VoteVoter>.Default.GetHashCode(this.<Voter>k__BackingField);
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x0002BCBF File Offset: 0x00029EBF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteBallotAdded && this.Equals((VoteBallotAdded)obj);
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x0002BCD7 File Offset: 0x00029ED7
	[CompilerGenerated]
	public bool Equals(VoteBallotAdded other)
	{
		return EqualityComparer<VoteState>.Default.Equals(this.<Vote>k__BackingField, other.<Vote>k__BackingField) && EqualityComparer<VoteVoter>.Default.Equals(this.<Voter>k__BackingField, other.<Voter>k__BackingField);
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x0002BD09 File Offset: 0x00029F09
	[CompilerGenerated]
	public void Deconstruct(out VoteState Vote, out VoteVoter Voter)
	{
		Vote = this.Vote;
		Voter = this.Voter;
	}
}
