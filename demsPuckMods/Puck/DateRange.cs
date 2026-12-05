using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000174 RID: 372
public readonly struct DateRange : IEquatable<DateRange>
{
	// Token: 0x06000AE8 RID: 2792 RVA: 0x000166F5 File Offset: 0x000148F5
	public DateRange(double? From = null, double? To = null)
	{
		this.From = From;
		this.To = To;
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00016705 File Offset: 0x00014905
	// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0001670D File Offset: 0x0001490D
	public double? From { get; set; }

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00016716 File Offset: 0x00014916
	// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0001671E File Offset: 0x0001491E
	public double? To { get; set; }

	// Token: 0x06000AED RID: 2797 RVA: 0x00016728 File Offset: 0x00014928
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DateRange");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x00016774 File Offset: 0x00014974
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("From = ");
		builder.Append(this.From.ToString());
		builder.Append(", To = ");
		builder.Append(this.To.ToString());
		return true;
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x000167D0 File Offset: 0x000149D0
	[CompilerGenerated]
	public static bool operator !=(DateRange left, DateRange right)
	{
		return !(left == right);
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x000167DC File Offset: 0x000149DC
	[CompilerGenerated]
	public static bool operator ==(DateRange left, DateRange right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x000167E6 File Offset: 0x000149E6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<double?>.Default.GetHashCode(this.<From>k__BackingField) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(this.<To>k__BackingField);
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x0001680F File Offset: 0x00014A0F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is DateRange && this.Equals((DateRange)obj);
	}

	// Token: 0x06000AF3 RID: 2803 RVA: 0x00016827 File Offset: 0x00014A27
	[CompilerGenerated]
	public bool Equals(DateRange other)
	{
		return EqualityComparer<double?>.Default.Equals(this.<From>k__BackingField, other.<From>k__BackingField) && EqualityComparer<double?>.Default.Equals(this.<To>k__BackingField, other.<To>k__BackingField);
	}

	// Token: 0x06000AF4 RID: 2804 RVA: 0x00016859 File Offset: 0x00014A59
	[CompilerGenerated]
	public void Deconstruct(out double? From, out double? To)
	{
		From = this.From;
		To = this.To;
	}
}
