using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000BE RID: 190
public readonly struct MatchingTickerTick : IEquatable<MatchingTickerTick>
{
	// Token: 0x06000623 RID: 1571 RVA: 0x0000EAFF File Offset: 0x0000CCFF
	public MatchingTickerTick(int Tick)
	{
		this.Tick = Tick;
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000624 RID: 1572 RVA: 0x0000EB08 File Offset: 0x0000CD08
	// (set) Token: 0x06000625 RID: 1573 RVA: 0x0000EAFF File Offset: 0x0000CCFF
	public int Tick { get; set; }

	// Token: 0x06000626 RID: 1574 RVA: 0x0000EB10 File Offset: 0x0000CD10
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchingTickerTick");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x0000EB5C File Offset: 0x0000CD5C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Tick = ");
		builder.Append(this.Tick.ToString());
		return true;
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x0000EB91 File Offset: 0x0000CD91
	[CompilerGenerated]
	public static bool operator !=(MatchingTickerTick left, MatchingTickerTick right)
	{
		return !(left == right);
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x0000EB9D File Offset: 0x0000CD9D
	[CompilerGenerated]
	public static bool operator ==(MatchingTickerTick left, MatchingTickerTick right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x0000EBA7 File Offset: 0x0000CDA7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Tick>k__BackingField);
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x0000EBB9 File Offset: 0x0000CDB9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchingTickerTick && this.Equals((MatchingTickerTick)obj);
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x0000EBD1 File Offset: 0x0000CDD1
	[CompilerGenerated]
	public bool Equals(MatchingTickerTick other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Tick>k__BackingField, other.<Tick>k__BackingField);
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x0000EBE9 File Offset: 0x0000CDE9
	[CompilerGenerated]
	public void Deconstruct(out int Tick)
	{
		Tick = this.Tick;
	}
}
