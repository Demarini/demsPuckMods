using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000BC RID: 188
public readonly struct MatchingTickerStarted : IEquatable<MatchingTickerStarted>
{
	// Token: 0x06000618 RID: 1560 RVA: 0x0000EA0B File Offset: 0x0000CC0B
	public MatchingTickerStarted(int StartingTick)
	{
		this.StartingTick = StartingTick;
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000619 RID: 1561 RVA: 0x0000EA14 File Offset: 0x0000CC14
	// (set) Token: 0x0600061A RID: 1562 RVA: 0x0000EA0B File Offset: 0x0000CC0B
	public int StartingTick { get; set; }

	// Token: 0x0600061B RID: 1563 RVA: 0x0000EA1C File Offset: 0x0000CC1C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchingTickerStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0000EA68 File Offset: 0x0000CC68
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("StartingTick = ");
		builder.Append(this.StartingTick.ToString());
		return true;
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x0000EA9D File Offset: 0x0000CC9D
	[CompilerGenerated]
	public static bool operator !=(MatchingTickerStarted left, MatchingTickerStarted right)
	{
		return !(left == right);
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x0000EAA9 File Offset: 0x0000CCA9
	[CompilerGenerated]
	public static bool operator ==(MatchingTickerStarted left, MatchingTickerStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x0000EAB3 File Offset: 0x0000CCB3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<StartingTick>k__BackingField);
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x0000EAC5 File Offset: 0x0000CCC5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchingTickerStarted && this.Equals((MatchingTickerStarted)obj);
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x0000EADD File Offset: 0x0000CCDD
	[CompilerGenerated]
	public bool Equals(MatchingTickerStarted other)
	{
		return EqualityComparer<int>.Default.Equals(this.<StartingTick>k__BackingField, other.<StartingTick>k__BackingField);
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x0000EAF5 File Offset: 0x0000CCF5
	[CompilerGenerated]
	public void Deconstruct(out int StartingTick)
	{
		StartingTick = this.StartingTick;
	}
}
