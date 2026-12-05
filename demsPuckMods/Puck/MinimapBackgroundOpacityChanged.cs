using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200045E RID: 1118
public readonly struct MinimapBackgroundOpacityChanged : IEquatable<MinimapBackgroundOpacityChanged>
{
	// Token: 0x06002712 RID: 10002 RVA: 0x0006A71B File Offset: 0x0006891B
	public MinimapBackgroundOpacityChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700060C RID: 1548
	// (get) Token: 0x06002713 RID: 10003 RVA: 0x0006A72B File Offset: 0x0006892B
	// (set) Token: 0x06002714 RID: 10004 RVA: 0x0006A733 File Offset: 0x00068933
	public float OldValue { get; set; }

	// Token: 0x1700060D RID: 1549
	// (get) Token: 0x06002715 RID: 10005 RVA: 0x0006A73C File Offset: 0x0006893C
	// (set) Token: 0x06002716 RID: 10006 RVA: 0x0006A744 File Offset: 0x00068944
	public float NewValue { get; set; }

	// Token: 0x06002717 RID: 10007 RVA: 0x0006A750 File Offset: 0x00068950
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapBackgroundOpacityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002718 RID: 10008 RVA: 0x0006A79C File Offset: 0x0006899C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002719 RID: 10009 RVA: 0x0006A7F8 File Offset: 0x000689F8
	[CompilerGenerated]
	public static bool operator !=(MinimapBackgroundOpacityChanged left, MinimapBackgroundOpacityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600271A RID: 10010 RVA: 0x0006A804 File Offset: 0x00068A04
	[CompilerGenerated]
	public static bool operator ==(MinimapBackgroundOpacityChanged left, MinimapBackgroundOpacityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600271B RID: 10011 RVA: 0x0006A80E File Offset: 0x00068A0E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600271C RID: 10012 RVA: 0x0006A837 File Offset: 0x00068A37
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapBackgroundOpacityChanged && this.Equals((MinimapBackgroundOpacityChanged)obj);
	}

	// Token: 0x0600271D RID: 10013 RVA: 0x0006A84F File Offset: 0x00068A4F
	[CompilerGenerated]
	public bool Equals(MinimapBackgroundOpacityChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600271E RID: 10014 RVA: 0x0006A881 File Offset: 0x00068A81
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
