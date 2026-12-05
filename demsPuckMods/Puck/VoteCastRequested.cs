using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000325 RID: 805
public readonly struct VoteCastRequested : IEquatable<VoteCastRequested>
{
	// Token: 0x06001AA4 RID: 6820 RVA: 0x00045DD2 File Offset: 0x00043FD2
	public VoteCastRequested(int VoteId, bool InFavour)
	{
		this.VoteId = VoteId;
		this.InFavour = InFavour;
	}

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x00045DE2 File Offset: 0x00043FE2
	// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x00045DEA File Offset: 0x00043FEA
	public int VoteId { get; set; }

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x00045DF3 File Offset: 0x00043FF3
	// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x00045DFB File Offset: 0x00043FFB
	public bool InFavour { get; set; }

	// Token: 0x06001AA9 RID: 6825 RVA: 0x00045E04 File Offset: 0x00044004
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteCastRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x00045E50 File Offset: 0x00044050
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("VoteId = ");
		builder.Append(this.VoteId.ToString());
		builder.Append(", InFavour = ");
		builder.Append(this.InFavour.ToString());
		return true;
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x00045EAC File Offset: 0x000440AC
	[CompilerGenerated]
	public static bool operator !=(VoteCastRequested left, VoteCastRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x00045EB8 File Offset: 0x000440B8
	[CompilerGenerated]
	public static bool operator ==(VoteCastRequested left, VoteCastRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x00045EC2 File Offset: 0x000440C2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<VoteId>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<InFavour>k__BackingField);
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x00045EEB File Offset: 0x000440EB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteCastRequested && this.Equals((VoteCastRequested)obj);
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x00045F03 File Offset: 0x00044103
	[CompilerGenerated]
	public bool Equals(VoteCastRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<VoteId>k__BackingField, other.<VoteId>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<InFavour>k__BackingField, other.<InFavour>k__BackingField);
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x00045F35 File Offset: 0x00044135
	[CompilerGenerated]
	public void Deconstruct(out int VoteId, out bool InFavour)
	{
		VoteId = this.VoteId;
		InFavour = this.InFavour;
	}
}
