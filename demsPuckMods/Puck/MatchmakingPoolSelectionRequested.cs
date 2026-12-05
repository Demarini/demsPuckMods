using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000D4 RID: 212
public readonly struct MatchmakingPoolSelectionRequested : IEquatable<MatchmakingPoolSelectionRequested>
{
	// Token: 0x060006F8 RID: 1784 RVA: 0x000100C2 File Offset: 0x0000E2C2
	public MatchmakingPoolSelectionRequested(string PoolId, bool IsSelected)
	{
		this.PoolId = PoolId;
		this.IsSelected = IsSelected;
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x060006F9 RID: 1785 RVA: 0x000100D2 File Offset: 0x0000E2D2
	// (set) Token: 0x060006FA RID: 1786 RVA: 0x000100DA File Offset: 0x0000E2DA
	public string PoolId { get; set; }

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x060006FB RID: 1787 RVA: 0x000100E3 File Offset: 0x0000E2E3
	// (set) Token: 0x060006FC RID: 1788 RVA: 0x000100EB File Offset: 0x0000E2EB
	public bool IsSelected { get; set; }

	// Token: 0x060006FD RID: 1789 RVA: 0x000100F4 File Offset: 0x0000E2F4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchmakingPoolSelectionRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x00010140 File Offset: 0x0000E340
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PoolId = ");
		builder.Append(this.PoolId);
		builder.Append(", IsSelected = ");
		builder.Append(this.IsSelected.ToString());
		return true;
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x0001018E File Offset: 0x0000E38E
	[CompilerGenerated]
	public static bool operator !=(MatchmakingPoolSelectionRequested left, MatchmakingPoolSelectionRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0001019A File Offset: 0x0000E39A
	[CompilerGenerated]
	public static bool operator ==(MatchmakingPoolSelectionRequested left, MatchmakingPoolSelectionRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x000101A4 File Offset: 0x0000E3A4
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<PoolId>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsSelected>k__BackingField);
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x000101CD File Offset: 0x0000E3CD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchmakingPoolSelectionRequested && this.Equals((MatchmakingPoolSelectionRequested)obj);
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x000101E5 File Offset: 0x0000E3E5
	[CompilerGenerated]
	public bool Equals(MatchmakingPoolSelectionRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<PoolId>k__BackingField, other.<PoolId>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsSelected>k__BackingField, other.<IsSelected>k__BackingField);
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00010217 File Offset: 0x0000E417
	[CompilerGenerated]
	public void Deconstruct(out string PoolId, out bool IsSelected)
	{
		PoolId = this.PoolId;
		IsSelected = this.IsSelected;
	}
}
