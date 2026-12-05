using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200024C RID: 588
public readonly struct VoteStarted : IEveryoneEvent, IEquatable<VoteStarted>
{
	// Token: 0x06001297 RID: 4759 RVA: 0x0002BAA8 File Offset: 0x00029CA8
	public VoteStarted(VoteState Vote)
	{
		this.Vote = Vote;
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06001298 RID: 4760 RVA: 0x0002BAB1 File Offset: 0x00029CB1
	// (set) Token: 0x06001299 RID: 4761 RVA: 0x0002BAA8 File Offset: 0x00029CA8
	public VoteState Vote { get; set; }

	// Token: 0x0600129A RID: 4762 RVA: 0x0002BABC File Offset: 0x00029CBC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x0002BB08 File Offset: 0x00029D08
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Vote = ");
		builder.Append(this.Vote.ToString());
		return true;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x0002BB3D File Offset: 0x00029D3D
	[CompilerGenerated]
	public static bool operator !=(VoteStarted left, VoteStarted right)
	{
		return !(left == right);
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0002BB49 File Offset: 0x00029D49
	[CompilerGenerated]
	public static bool operator ==(VoteStarted left, VoteStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x0002BB53 File Offset: 0x00029D53
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<VoteState>.Default.GetHashCode(this.<Vote>k__BackingField);
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x0002BB65 File Offset: 0x00029D65
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteStarted && this.Equals((VoteStarted)obj);
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x0002BB7D File Offset: 0x00029D7D
	[CompilerGenerated]
	public bool Equals(VoteStarted other)
	{
		return EqualityComparer<VoteState>.Default.Equals(this.<Vote>k__BackingField, other.<Vote>k__BackingField);
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x0002BB95 File Offset: 0x00029D95
	[CompilerGenerated]
	public void Deconstruct(out VoteState Vote)
	{
		Vote = this.Vote;
	}
}
