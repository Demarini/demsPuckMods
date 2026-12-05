using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200009F RID: 159
public readonly struct MatchHistoryRequested : IEquatable<MatchHistoryRequested>
{
	// Token: 0x06000517 RID: 1303 RVA: 0x0000D096 File Offset: 0x0000B296
	public MatchHistoryRequested(MatchFilter Filter)
	{
		this.Filter = Filter;
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000D09F File Offset: 0x0000B29F
	// (set) Token: 0x06000519 RID: 1305 RVA: 0x0000D096 File Offset: 0x0000B296
	public MatchFilter Filter { get; set; }

	// Token: 0x0600051A RID: 1306 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchHistoryRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Filter = ");
		builder.Append(this.Filter.ToString());
		return true;
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x0000D129 File Offset: 0x0000B329
	[CompilerGenerated]
	public static bool operator !=(MatchHistoryRequested left, MatchHistoryRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x0000D135 File Offset: 0x0000B335
	[CompilerGenerated]
	public static bool operator ==(MatchHistoryRequested left, MatchHistoryRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x0000D13F File Offset: 0x0000B33F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MatchFilter>.Default.GetHashCode(this.<Filter>k__BackingField);
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x0000D151 File Offset: 0x0000B351
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchHistoryRequested && this.Equals((MatchHistoryRequested)obj);
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x0000D169 File Offset: 0x0000B369
	[CompilerGenerated]
	public bool Equals(MatchHistoryRequested other)
	{
		return EqualityComparer<MatchFilter>.Default.Equals(this.<Filter>k__BackingField, other.<Filter>k__BackingField);
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x0000D181 File Offset: 0x0000B381
	[CompilerGenerated]
	public void Deconstruct(out MatchFilter Filter)
	{
		Filter = this.Filter;
	}
}
