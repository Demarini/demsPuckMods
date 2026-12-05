using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000460 RID: 1120
public readonly struct MinimapOpacityChanged : IEquatable<MinimapOpacityChanged>
{
	// Token: 0x0600272C RID: 10028 RVA: 0x0006AA0B File Offset: 0x00068C0B
	public MinimapOpacityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x0600272D RID: 10029 RVA: 0x0006AA1B File Offset: 0x00068C1B
	// (set) Token: 0x0600272E RID: 10030 RVA: 0x0006AA23 File Offset: 0x00068C23
	public float OldValue { get; set; }

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x0600272F RID: 10031 RVA: 0x0006AA2C File Offset: 0x00068C2C
	// (set) Token: 0x06002730 RID: 10032 RVA: 0x0006AA34 File Offset: 0x00068C34
	public float NewValue { get; set; }

	// Token: 0x06002731 RID: 10033 RVA: 0x0006AA40 File Offset: 0x00068C40
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapOpacityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002732 RID: 10034 RVA: 0x0006AA8C File Offset: 0x00068C8C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002733 RID: 10035 RVA: 0x0006AAE8 File Offset: 0x00068CE8
	[CompilerGenerated]
	public static bool operator !=(MinimapOpacityChanged left, MinimapOpacityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002734 RID: 10036 RVA: 0x0006AAF4 File Offset: 0x00068CF4
	[CompilerGenerated]
	public static bool operator ==(MinimapOpacityChanged left, MinimapOpacityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002735 RID: 10037 RVA: 0x0006AAFE File Offset: 0x00068CFE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002736 RID: 10038 RVA: 0x0006AB27 File Offset: 0x00068D27
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapOpacityChanged && this.Equals((MinimapOpacityChanged)obj);
	}

	// Token: 0x06002737 RID: 10039 RVA: 0x0006AB3F File Offset: 0x00068D3F
	[CompilerGenerated]
	public bool Equals(MinimapOpacityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002738 RID: 10040 RVA: 0x0006AB71 File Offset: 0x00068D71
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
