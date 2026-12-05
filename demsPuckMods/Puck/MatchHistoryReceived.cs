using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A0 RID: 160
public readonly struct MatchHistoryReceived : IEquatable<MatchHistoryReceived>
{
	// Token: 0x06000522 RID: 1314 RVA: 0x0000D18F File Offset: 0x0000B38F
	public MatchHistoryReceived(MatchFilter Filter, MatchDetails[] Matches)
	{
		this.Filter = Filter;
		this.Matches = Matches;
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000523 RID: 1315 RVA: 0x0000D19F File Offset: 0x0000B39F
	// (set) Token: 0x06000524 RID: 1316 RVA: 0x0000D1A7 File Offset: 0x0000B3A7
	public MatchFilter Filter { get; set; }

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06000525 RID: 1317 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
	// (set) Token: 0x06000526 RID: 1318 RVA: 0x0000D1B8 File Offset: 0x0000B3B8
	public MatchDetails[] Matches { get; set; }

	// Token: 0x06000527 RID: 1319 RVA: 0x0000D1C4 File Offset: 0x0000B3C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchHistoryReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x0000D210 File Offset: 0x0000B410
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Filter = ");
		builder.Append(this.Filter.ToString());
		builder.Append(", Matches = ");
		builder.Append(this.Matches);
		return true;
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x0000D25E File Offset: 0x0000B45E
	[CompilerGenerated]
	public static bool operator !=(MatchHistoryReceived left, MatchHistoryReceived right)
	{
		return !(left == right);
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x0000D26A File Offset: 0x0000B46A
	[CompilerGenerated]
	public static bool operator ==(MatchHistoryReceived left, MatchHistoryReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x0000D274 File Offset: 0x0000B474
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MatchFilter>.Default.GetHashCode(this.<Filter>k__BackingField) * -1521134295 + EqualityComparer<MatchDetails[]>.Default.GetHashCode(this.<Matches>k__BackingField);
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x0000D29D File Offset: 0x0000B49D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchHistoryReceived && this.Equals((MatchHistoryReceived)obj);
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x0000D2B5 File Offset: 0x0000B4B5
	[CompilerGenerated]
	public bool Equals(MatchHistoryReceived other)
	{
		return EqualityComparer<MatchFilter>.Default.Equals(this.<Filter>k__BackingField, other.<Filter>k__BackingField) && EqualityComparer<MatchDetails[]>.Default.Equals(this.<Matches>k__BackingField, other.<Matches>k__BackingField);
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x0000D2E7 File Offset: 0x0000B4E7
	[CompilerGenerated]
	public void Deconstruct(out MatchFilter Filter, out MatchDetails[] Matches)
	{
		Filter = this.Filter;
		Matches = this.Matches;
	}
}
