using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000BB RID: 187
public readonly struct MatchJoinTimeoutTickerTick : IEquatable<MatchJoinTimeoutTickerTick>
{
	// Token: 0x0600060D RID: 1549 RVA: 0x0000E917 File Offset: 0x0000CB17
	public MatchJoinTimeoutTickerTick(int Tick)
	{
		this.Tick = Tick;
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000E920 File Offset: 0x0000CB20
	// (set) Token: 0x0600060F RID: 1551 RVA: 0x0000E917 File Offset: 0x0000CB17
	public int Tick { get; set; }

	// Token: 0x06000610 RID: 1552 RVA: 0x0000E928 File Offset: 0x0000CB28
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchJoinTimeoutTickerTick");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x0000E974 File Offset: 0x0000CB74
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Tick = ");
		builder.Append(this.Tick.ToString());
		return true;
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x0000E9A9 File Offset: 0x0000CBA9
	[CompilerGenerated]
	public static bool operator !=(MatchJoinTimeoutTickerTick left, MatchJoinTimeoutTickerTick right)
	{
		return !(left == right);
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x0000E9B5 File Offset: 0x0000CBB5
	[CompilerGenerated]
	public static bool operator ==(MatchJoinTimeoutTickerTick left, MatchJoinTimeoutTickerTick right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0000E9BF File Offset: 0x0000CBBF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Tick>k__BackingField);
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x0000E9D1 File Offset: 0x0000CBD1
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchJoinTimeoutTickerTick && this.Equals((MatchJoinTimeoutTickerTick)obj);
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x0000E9E9 File Offset: 0x0000CBE9
	[CompilerGenerated]
	public bool Equals(MatchJoinTimeoutTickerTick other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Tick>k__BackingField, other.<Tick>k__BackingField);
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x0000EA01 File Offset: 0x0000CC01
	[CompilerGenerated]
	public void Deconstruct(out int Tick)
	{
		Tick = this.Tick;
	}
}
