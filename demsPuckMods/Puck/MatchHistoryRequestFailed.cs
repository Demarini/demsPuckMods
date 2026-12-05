using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A1 RID: 161
public readonly struct MatchHistoryRequestFailed : IEquatable<MatchHistoryRequestFailed>
{
	// Token: 0x0600052F RID: 1327 RVA: 0x0000D2FD File Offset: 0x0000B4FD
	public MatchHistoryRequestFailed(MatchFilter Filter, string Error)
	{
		this.Filter = Filter;
		this.Error = Error;
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000D30D File Offset: 0x0000B50D
	// (set) Token: 0x06000531 RID: 1329 RVA: 0x0000D315 File Offset: 0x0000B515
	public MatchFilter Filter { get; set; }

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000D31E File Offset: 0x0000B51E
	// (set) Token: 0x06000533 RID: 1331 RVA: 0x0000D326 File Offset: 0x0000B526
	public string Error { get; set; }

	// Token: 0x06000534 RID: 1332 RVA: 0x0000D330 File Offset: 0x0000B530
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchHistoryRequestFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x0000D37C File Offset: 0x0000B57C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Filter = ");
		builder.Append(this.Filter.ToString());
		builder.Append(", Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x0000D3CA File Offset: 0x0000B5CA
	[CompilerGenerated]
	public static bool operator !=(MatchHistoryRequestFailed left, MatchHistoryRequestFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x0000D3D6 File Offset: 0x0000B5D6
	[CompilerGenerated]
	public static bool operator ==(MatchHistoryRequestFailed left, MatchHistoryRequestFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MatchFilter>.Default.GetHashCode(this.<Filter>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x0000D409 File Offset: 0x0000B609
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchHistoryRequestFailed && this.Equals((MatchHistoryRequestFailed)obj);
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x0000D421 File Offset: 0x0000B621
	[CompilerGenerated]
	public bool Equals(MatchHistoryRequestFailed other)
	{
		return EqualityComparer<MatchFilter>.Default.Equals(this.<Filter>k__BackingField, other.<Filter>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x0000D453 File Offset: 0x0000B653
	[CompilerGenerated]
	public void Deconstruct(out MatchFilter Filter, out string Error)
	{
		Filter = this.Filter;
		Error = this.Error;
	}
}
