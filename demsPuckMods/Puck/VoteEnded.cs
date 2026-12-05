using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200024F RID: 591
public readonly struct VoteEnded : IEveryoneEvent, IEquatable<VoteEnded>
{
	// Token: 0x060012BC RID: 4796 RVA: 0x0002BEA3 File Offset: 0x0002A0A3
	public VoteEnded(VoteState Vote)
	{
		this.Vote = Vote;
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x060012BD RID: 4797 RVA: 0x0002BEAC File Offset: 0x0002A0AC
	// (set) Token: 0x060012BE RID: 4798 RVA: 0x0002BEA3 File Offset: 0x0002A0A3
	public VoteState Vote { get; set; }

	// Token: 0x060012BF RID: 4799 RVA: 0x0002BEB4 File Offset: 0x0002A0B4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteEnded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0002BF00 File Offset: 0x0002A100
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Vote = ");
		builder.Append(this.Vote.ToString());
		return true;
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x0002BF35 File Offset: 0x0002A135
	[CompilerGenerated]
	public static bool operator !=(VoteEnded left, VoteEnded right)
	{
		return !(left == right);
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x0002BF41 File Offset: 0x0002A141
	[CompilerGenerated]
	public static bool operator ==(VoteEnded left, VoteEnded right)
	{
		return left.Equals(right);
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x0002BF4B File Offset: 0x0002A14B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<VoteState>.Default.GetHashCode(this.<Vote>k__BackingField);
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x0002BF5D File Offset: 0x0002A15D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteEnded && this.Equals((VoteEnded)obj);
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0002BF75 File Offset: 0x0002A175
	[CompilerGenerated]
	public bool Equals(VoteEnded other)
	{
		return EqualityComparer<VoteState>.Default.Equals(this.<Vote>k__BackingField, other.<Vote>k__BackingField);
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x0002BF8D File Offset: 0x0002A18D
	[CompilerGenerated]
	public void Deconstruct(out VoteState Vote)
	{
		Vote = this.Vote;
	}
}
