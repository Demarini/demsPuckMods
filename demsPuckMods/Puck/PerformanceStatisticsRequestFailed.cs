using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000AC RID: 172
public readonly struct PerformanceStatisticsRequestFailed : IEquatable<PerformanceStatisticsRequestFailed>
{
	// Token: 0x060005A2 RID: 1442 RVA: 0x0000DEEC File Offset: 0x0000C0EC
	public PerformanceStatisticsRequestFailed(MatchFilter Filter, string Error)
	{
		this.Filter = Filter;
		this.Error = Error;
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000DEFC File Offset: 0x0000C0FC
	// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0000DF04 File Offset: 0x0000C104
	public MatchFilter Filter { get; set; }

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0000DF0D File Offset: 0x0000C10D
	// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0000DF15 File Offset: 0x0000C115
	public string Error { get; set; }

	// Token: 0x060005A7 RID: 1447 RVA: 0x0000DF20 File Offset: 0x0000C120
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PerformanceStatisticsRequestFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x0000DF6C File Offset: 0x0000C16C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Filter = ");
		builder.Append(this.Filter.ToString());
		builder.Append(", Error = ");
		builder.Append(this.Error);
		return true;
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x0000DFBA File Offset: 0x0000C1BA
	[CompilerGenerated]
	public static bool operator !=(PerformanceStatisticsRequestFailed left, PerformanceStatisticsRequestFailed right)
	{
		return !(left == right);
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x0000DFC6 File Offset: 0x0000C1C6
	[CompilerGenerated]
	public static bool operator ==(PerformanceStatisticsRequestFailed left, PerformanceStatisticsRequestFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MatchFilter>.Default.GetHashCode(this.<Filter>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Error>k__BackingField);
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x0000DFF9 File Offset: 0x0000C1F9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PerformanceStatisticsRequestFailed && this.Equals((PerformanceStatisticsRequestFailed)obj);
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x0000E011 File Offset: 0x0000C211
	[CompilerGenerated]
	public bool Equals(PerformanceStatisticsRequestFailed other)
	{
		return EqualityComparer<MatchFilter>.Default.Equals(this.<Filter>k__BackingField, other.<Filter>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Error>k__BackingField, other.<Error>k__BackingField);
	}

	// Token: 0x060005AE RID: 1454 RVA: 0x0000E043 File Offset: 0x0000C243
	[CompilerGenerated]
	public void Deconstruct(out MatchFilter Filter, out string Error)
	{
		Filter = this.Filter;
		Error = this.Error;
	}
}
