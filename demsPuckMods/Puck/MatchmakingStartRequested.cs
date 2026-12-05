using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000D3 RID: 211
public readonly struct MatchmakingStartRequested : IEquatable<MatchmakingStartRequested>
{
	// Token: 0x060006ED RID: 1773 RVA: 0x0000FFE6 File Offset: 0x0000E1E6
	public MatchmakingStartRequested(string[] PoolIds)
	{
		this.PoolIds = PoolIds;
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x060006EE RID: 1774 RVA: 0x0000FFEF File Offset: 0x0000E1EF
	// (set) Token: 0x060006EF RID: 1775 RVA: 0x0000FFE6 File Offset: 0x0000E1E6
	public string[] PoolIds { get; set; }

	// Token: 0x060006F0 RID: 1776 RVA: 0x0000FFF8 File Offset: 0x0000E1F8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchmakingStartRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x00010044 File Offset: 0x0000E244
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PoolIds = ");
		builder.Append(this.PoolIds);
		return true;
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x00010060 File Offset: 0x0000E260
	[CompilerGenerated]
	public static bool operator !=(MatchmakingStartRequested left, MatchmakingStartRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x0001006C File Offset: 0x0000E26C
	[CompilerGenerated]
	public static bool operator ==(MatchmakingStartRequested left, MatchmakingStartRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x00010076 File Offset: 0x0000E276
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string[]>.Default.GetHashCode(this.<PoolIds>k__BackingField);
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x00010088 File Offset: 0x0000E288
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchmakingStartRequested && this.Equals((MatchmakingStartRequested)obj);
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x000100A0 File Offset: 0x0000E2A0
	[CompilerGenerated]
	public bool Equals(MatchmakingStartRequested other)
	{
		return EqualityComparer<string[]>.Default.Equals(this.<PoolIds>k__BackingField, other.<PoolIds>k__BackingField);
	}

	// Token: 0x060006F7 RID: 1783 RVA: 0x000100B8 File Offset: 0x0000E2B8
	[CompilerGenerated]
	public void Deconstruct(out string[] PoolIds)
	{
		PoolIds = this.PoolIds;
	}
}
