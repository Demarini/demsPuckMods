using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000B9 RID: 185
public readonly struct MatchJoinTimeoutTickerStarted : IEquatable<MatchJoinTimeoutTickerStarted>
{
	// Token: 0x06000602 RID: 1538 RVA: 0x0000E823 File Offset: 0x0000CA23
	public MatchJoinTimeoutTickerStarted(int StartingTick)
	{
		this.StartingTick = StartingTick;
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000603 RID: 1539 RVA: 0x0000E82C File Offset: 0x0000CA2C
	// (set) Token: 0x06000604 RID: 1540 RVA: 0x0000E823 File Offset: 0x0000CA23
	public int StartingTick { get; set; }

	// Token: 0x06000605 RID: 1541 RVA: 0x0000E834 File Offset: 0x0000CA34
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchJoinTimeoutTickerStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x0000E880 File Offset: 0x0000CA80
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("StartingTick = ");
		builder.Append(this.StartingTick.ToString());
		return true;
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x0000E8B5 File Offset: 0x0000CAB5
	[CompilerGenerated]
	public static bool operator !=(MatchJoinTimeoutTickerStarted left, MatchJoinTimeoutTickerStarted right)
	{
		return !(left == right);
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x0000E8C1 File Offset: 0x0000CAC1
	[CompilerGenerated]
	public static bool operator ==(MatchJoinTimeoutTickerStarted left, MatchJoinTimeoutTickerStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x0000E8CB File Offset: 0x0000CACB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<StartingTick>k__BackingField);
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x0000E8DD File Offset: 0x0000CADD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchJoinTimeoutTickerStarted && this.Equals((MatchJoinTimeoutTickerStarted)obj);
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x0000E8F5 File Offset: 0x0000CAF5
	[CompilerGenerated]
	public bool Equals(MatchJoinTimeoutTickerStarted other)
	{
		return EqualityComparer<int>.Default.Equals(this.<StartingTick>k__BackingField, other.<StartingTick>k__BackingField);
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x0000E90D File Offset: 0x0000CB0D
	[CompilerGenerated]
	public void Deconstruct(out int StartingTick)
	{
		StartingTick = this.StartingTick;
	}
}
