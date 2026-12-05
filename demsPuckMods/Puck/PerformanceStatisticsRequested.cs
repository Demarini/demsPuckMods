using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000AA RID: 170
public readonly struct PerformanceStatisticsRequested : IEquatable<PerformanceStatisticsRequested>
{
	// Token: 0x06000586 RID: 1414 RVA: 0x0000DB9A File Offset: 0x0000BD9A
	public PerformanceStatisticsRequested(MatchFilter Filter)
	{
		this.Filter = Filter;
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000DBA3 File Offset: 0x0000BDA3
	// (set) Token: 0x06000588 RID: 1416 RVA: 0x0000DB9A File Offset: 0x0000BD9A
	public MatchFilter Filter { get; set; }

	// Token: 0x06000589 RID: 1417 RVA: 0x0000DBAC File Offset: 0x0000BDAC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PerformanceStatisticsRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x0000DBF8 File Offset: 0x0000BDF8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Filter = ");
		builder.Append(this.Filter.ToString());
		return true;
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x0000DC2D File Offset: 0x0000BE2D
	[CompilerGenerated]
	public static bool operator !=(PerformanceStatisticsRequested left, PerformanceStatisticsRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x0000DC39 File Offset: 0x0000BE39
	[CompilerGenerated]
	public static bool operator ==(PerformanceStatisticsRequested left, PerformanceStatisticsRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x0000DC43 File Offset: 0x0000BE43
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MatchFilter>.Default.GetHashCode(this.<Filter>k__BackingField);
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x0000DC55 File Offset: 0x0000BE55
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PerformanceStatisticsRequested && this.Equals((PerformanceStatisticsRequested)obj);
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x0000DC6D File Offset: 0x0000BE6D
	[CompilerGenerated]
	public bool Equals(PerformanceStatisticsRequested other)
	{
		return EqualityComparer<MatchFilter>.Default.Equals(this.<Filter>k__BackingField, other.<Filter>k__BackingField);
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x0000DC85 File Offset: 0x0000BE85
	[CompilerGenerated]
	public void Deconstruct(out MatchFilter Filter)
	{
		Filter = this.Filter;
	}
}
