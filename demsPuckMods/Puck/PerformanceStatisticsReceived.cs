using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000AB RID: 171
public readonly struct PerformanceStatisticsReceived : IEquatable<PerformanceStatisticsReceived>
{
	// Token: 0x06000591 RID: 1425 RVA: 0x0000DC93 File Offset: 0x0000BE93
	public PerformanceStatisticsReceived(MatchFilter Filter, MatchResults Matches, SkaterStatistics Skater, GoalieStatistics Goalie)
	{
		this.Filter = Filter;
		this.Matches = Matches;
		this.Skater = Skater;
		this.Goalie = Goalie;
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000592 RID: 1426 RVA: 0x0000DCB2 File Offset: 0x0000BEB2
	// (set) Token: 0x06000593 RID: 1427 RVA: 0x0000DCBA File Offset: 0x0000BEBA
	public MatchFilter Filter { get; set; }

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000594 RID: 1428 RVA: 0x0000DCC3 File Offset: 0x0000BEC3
	// (set) Token: 0x06000595 RID: 1429 RVA: 0x0000DCCB File Offset: 0x0000BECB
	public MatchResults Matches { get; set; }

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000DCD4 File Offset: 0x0000BED4
	// (set) Token: 0x06000597 RID: 1431 RVA: 0x0000DCDC File Offset: 0x0000BEDC
	public SkaterStatistics Skater { get; set; }

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000598 RID: 1432 RVA: 0x0000DCE5 File Offset: 0x0000BEE5
	// (set) Token: 0x06000599 RID: 1433 RVA: 0x0000DCED File Offset: 0x0000BEED
	public GoalieStatistics Goalie { get; set; }

	// Token: 0x0600059A RID: 1434 RVA: 0x0000DCF8 File Offset: 0x0000BEF8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PerformanceStatisticsReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x0000DD44 File Offset: 0x0000BF44
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Filter = ");
		builder.Append(this.Filter.ToString());
		builder.Append(", Matches = ");
		builder.Append(this.Matches);
		builder.Append(", Skater = ");
		builder.Append(this.Skater);
		builder.Append(", Goalie = ");
		builder.Append(this.Goalie);
		return true;
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
	[CompilerGenerated]
	public static bool operator !=(PerformanceStatisticsReceived left, PerformanceStatisticsReceived right)
	{
		return !(left == right);
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x0000DDD0 File Offset: 0x0000BFD0
	[CompilerGenerated]
	public static bool operator ==(PerformanceStatisticsReceived left, PerformanceStatisticsReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0000DDDC File Offset: 0x0000BFDC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<MatchFilter>.Default.GetHashCode(this.<Filter>k__BackingField) * -1521134295 + EqualityComparer<MatchResults>.Default.GetHashCode(this.<Matches>k__BackingField)) * -1521134295 + EqualityComparer<SkaterStatistics>.Default.GetHashCode(this.<Skater>k__BackingField)) * -1521134295 + EqualityComparer<GoalieStatistics>.Default.GetHashCode(this.<Goalie>k__BackingField);
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0000DE3E File Offset: 0x0000C03E
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PerformanceStatisticsReceived && this.Equals((PerformanceStatisticsReceived)obj);
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0000DE58 File Offset: 0x0000C058
	[CompilerGenerated]
	public bool Equals(PerformanceStatisticsReceived other)
	{
		return EqualityComparer<MatchFilter>.Default.Equals(this.<Filter>k__BackingField, other.<Filter>k__BackingField) && EqualityComparer<MatchResults>.Default.Equals(this.<Matches>k__BackingField, other.<Matches>k__BackingField) && EqualityComparer<SkaterStatistics>.Default.Equals(this.<Skater>k__BackingField, other.<Skater>k__BackingField) && EqualityComparer<GoalieStatistics>.Default.Equals(this.<Goalie>k__BackingField, other.<Goalie>k__BackingField);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0000DEC5 File Offset: 0x0000C0C5
	[CompilerGenerated]
	public void Deconstruct(out MatchFilter Filter, out MatchResults Matches, out SkaterStatistics Skater, out GoalieStatistics Goalie)
	{
		Filter = this.Filter;
		Matches = this.Matches;
		Skater = this.Skater;
		Goalie = this.Goalie;
	}
}
