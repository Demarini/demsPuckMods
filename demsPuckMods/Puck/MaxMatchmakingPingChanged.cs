using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200045D RID: 1117
public readonly struct MaxMatchmakingPingChanged : IEquatable<MaxMatchmakingPingChanged>
{
	// Token: 0x06002705 RID: 9989 RVA: 0x0006A5A3 File Offset: 0x000687A3
	public MaxMatchmakingPingChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700060A RID: 1546
	// (get) Token: 0x06002706 RID: 9990 RVA: 0x0006A5B3 File Offset: 0x000687B3
	// (set) Token: 0x06002707 RID: 9991 RVA: 0x0006A5BB File Offset: 0x000687BB
	public int OldValue { get; set; }

	// Token: 0x1700060B RID: 1547
	// (get) Token: 0x06002708 RID: 9992 RVA: 0x0006A5C4 File Offset: 0x000687C4
	// (set) Token: 0x06002709 RID: 9993 RVA: 0x0006A5CC File Offset: 0x000687CC
	public int NewValue { get; set; }

	// Token: 0x0600270A RID: 9994 RVA: 0x0006A5D8 File Offset: 0x000687D8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MaxMatchmakingPingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600270B RID: 9995 RVA: 0x0006A624 File Offset: 0x00068824
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x0006A680 File Offset: 0x00068880
	[CompilerGenerated]
	public static bool operator !=(MaxMatchmakingPingChanged left, MaxMatchmakingPingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x0006A68C File Offset: 0x0006888C
	[CompilerGenerated]
	public static bool operator ==(MaxMatchmakingPingChanged left, MaxMatchmakingPingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x0006A696 File Offset: 0x00068896
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600270F RID: 9999 RVA: 0x0006A6BF File Offset: 0x000688BF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MaxMatchmakingPingChanged && this.Equals((MaxMatchmakingPingChanged)obj);
	}

	// Token: 0x06002710 RID: 10000 RVA: 0x0006A6D7 File Offset: 0x000688D7
	[CompilerGenerated]
	public bool Equals(MaxMatchmakingPingChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002711 RID: 10001 RVA: 0x0006A709 File Offset: 0x00068909
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
