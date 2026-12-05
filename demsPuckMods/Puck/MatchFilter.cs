using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000179 RID: 377
public readonly struct MatchFilter : IEquatable<MatchFilter>
{
	// Token: 0x06000B13 RID: 2835 RVA: 0x00016C03 File Offset: 0x00014E03
	public MatchFilter(string Type = null, string GameMode = null, bool? IsRanked = null, string Status = null, DateRange? StartedAt = null, DateRange? EndedAt = null)
	{
		this.Type = Type;
		this.GameMode = GameMode;
		this.IsRanked = IsRanked;
		this.Status = Status;
		this.StartedAt = StartedAt;
		this.EndedAt = EndedAt;
	}

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00016C32 File Offset: 0x00014E32
	// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00016C3A File Offset: 0x00014E3A
	public string Type { get; set; }

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00016C43 File Offset: 0x00014E43
	// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00016C4B File Offset: 0x00014E4B
	public string GameMode { get; set; }

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00016C54 File Offset: 0x00014E54
	// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00016C5C File Offset: 0x00014E5C
	public bool? IsRanked { get; set; }

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00016C65 File Offset: 0x00014E65
	// (set) Token: 0x06000B1B RID: 2843 RVA: 0x00016C6D File Offset: 0x00014E6D
	public string Status { get; set; }

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00016C76 File Offset: 0x00014E76
	// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00016C7E File Offset: 0x00014E7E
	public DateRange? StartedAt { get; set; }

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00016C87 File Offset: 0x00014E87
	// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00016C8F File Offset: 0x00014E8F
	public DateRange? EndedAt { get; set; }

	// Token: 0x06000B20 RID: 2848 RVA: 0x00016C98 File Offset: 0x00014E98
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchFilter");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x00016CE4 File Offset: 0x00014EE4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Type = ");
		builder.Append(this.Type);
		builder.Append(", GameMode = ");
		builder.Append(this.GameMode);
		builder.Append(", IsRanked = ");
		builder.Append(this.IsRanked.ToString());
		builder.Append(", Status = ");
		builder.Append(this.Status);
		builder.Append(", StartedAt = ");
		builder.Append(this.StartedAt.ToString());
		builder.Append(", EndedAt = ");
		builder.Append(this.EndedAt.ToString());
		return true;
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x00016DB2 File Offset: 0x00014FB2
	[CompilerGenerated]
	public static bool operator !=(MatchFilter left, MatchFilter right)
	{
		return !(left == right);
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x00016DBE File Offset: 0x00014FBE
	[CompilerGenerated]
	public static bool operator ==(MatchFilter left, MatchFilter right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x00016DC8 File Offset: 0x00014FC8
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<string>.Default.GetHashCode(this.<Type>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<GameMode>k__BackingField)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(this.<IsRanked>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Status>k__BackingField)) * -1521134295 + EqualityComparer<DateRange?>.Default.GetHashCode(this.<StartedAt>k__BackingField)) * -1521134295 + EqualityComparer<DateRange?>.Default.GetHashCode(this.<EndedAt>k__BackingField);
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x00016E58 File Offset: 0x00015058
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchFilter && this.Equals((MatchFilter)obj);
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x00016E70 File Offset: 0x00015070
	[CompilerGenerated]
	public bool Equals(MatchFilter other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<GameMode>k__BackingField, other.<GameMode>k__BackingField) && EqualityComparer<bool?>.Default.Equals(this.<IsRanked>k__BackingField, other.<IsRanked>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Status>k__BackingField, other.<Status>k__BackingField) && EqualityComparer<DateRange?>.Default.Equals(this.<StartedAt>k__BackingField, other.<StartedAt>k__BackingField) && EqualityComparer<DateRange?>.Default.Equals(this.<EndedAt>k__BackingField, other.<EndedAt>k__BackingField);
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x00016F10 File Offset: 0x00015110
	[CompilerGenerated]
	public void Deconstruct(out string Type, out string GameMode, out bool? IsRanked, out string Status, out DateRange? StartedAt, out DateRange? EndedAt)
	{
		Type = this.Type;
		GameMode = this.GameMode;
		IsRanked = this.IsRanked;
		Status = this.Status;
		StartedAt = this.StartedAt;
		EndedAt = this.EndedAt;
	}
}
