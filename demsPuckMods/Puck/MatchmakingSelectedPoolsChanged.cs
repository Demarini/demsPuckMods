using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000D5 RID: 213
public readonly struct MatchmakingSelectedPoolsChanged : IEquatable<MatchmakingSelectedPoolsChanged>
{
	// Token: 0x06000705 RID: 1797 RVA: 0x00010229 File Offset: 0x0000E429
	public MatchmakingSelectedPoolsChanged(IReadOnlyList<string> OldPoolIds, IReadOnlyList<string> NewPoolIds)
	{
		this.OldPoolIds = OldPoolIds;
		this.NewPoolIds = NewPoolIds;
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000706 RID: 1798 RVA: 0x00010239 File Offset: 0x0000E439
	// (set) Token: 0x06000707 RID: 1799 RVA: 0x00010241 File Offset: 0x0000E441
	public IReadOnlyList<string> OldPoolIds { get; set; }

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06000708 RID: 1800 RVA: 0x0001024A File Offset: 0x0000E44A
	// (set) Token: 0x06000709 RID: 1801 RVA: 0x00010252 File Offset: 0x0000E452
	public IReadOnlyList<string> NewPoolIds { get; set; }

	// Token: 0x0600070A RID: 1802 RVA: 0x0001025C File Offset: 0x0000E45C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchmakingSelectedPoolsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x000102A8 File Offset: 0x0000E4A8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPoolIds = ");
		builder.Append(this.OldPoolIds);
		builder.Append(", NewPoolIds = ");
		builder.Append(this.NewPoolIds);
		return true;
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x000102DD File Offset: 0x0000E4DD
	[CompilerGenerated]
	public static bool operator !=(MatchmakingSelectedPoolsChanged left, MatchmakingSelectedPoolsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x000102E9 File Offset: 0x0000E4E9
	[CompilerGenerated]
	public static bool operator ==(MatchmakingSelectedPoolsChanged left, MatchmakingSelectedPoolsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x000102F3 File Offset: 0x0000E4F3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.<OldPoolIds>k__BackingField) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.<NewPoolIds>k__BackingField);
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x0001031C File Offset: 0x0000E51C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchmakingSelectedPoolsChanged && this.Equals((MatchmakingSelectedPoolsChanged)obj);
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x00010334 File Offset: 0x0000E534
	[CompilerGenerated]
	public bool Equals(MatchmakingSelectedPoolsChanged other)
	{
		return EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.<OldPoolIds>k__BackingField, other.<OldPoolIds>k__BackingField) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.<NewPoolIds>k__BackingField, other.<NewPoolIds>k__BackingField);
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00010366 File Offset: 0x0000E566
	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<string> OldPoolIds, out IReadOnlyList<string> NewPoolIds)
	{
		OldPoolIds = this.OldPoolIds;
		NewPoolIds = this.NewPoolIds;
	}
}
