using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A1 RID: 1185
public readonly struct ShowMinimapFallenIndicatorChanged : IEquatable<ShowMinimapFallenIndicatorChanged>
{
	// Token: 0x06002A13 RID: 10771 RVA: 0x0006EF1F File Offset: 0x0006D11F
	public ShowMinimapFallenIndicatorChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x06002A14 RID: 10772 RVA: 0x0006EF2F File Offset: 0x0006D12F
	// (set) Token: 0x06002A15 RID: 10773 RVA: 0x0006EF37 File Offset: 0x0006D137
	public bool OldValue { get; set; }

	// Token: 0x17000660 RID: 1632
	// (get) Token: 0x06002A16 RID: 10774 RVA: 0x0006EF40 File Offset: 0x0006D140
	// (set) Token: 0x06002A17 RID: 10775 RVA: 0x0006EF48 File Offset: 0x0006D148
	public bool NewValue { get; set; }

	// Token: 0x06002A18 RID: 10776 RVA: 0x0006EF54 File Offset: 0x0006D154
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowMinimapFallenIndicatorChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A19 RID: 10777 RVA: 0x0006EFA0 File Offset: 0x0006D1A0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A1A RID: 10778 RVA: 0x0006EFFC File Offset: 0x0006D1FC
	[CompilerGenerated]
	public static bool operator !=(ShowMinimapFallenIndicatorChanged left, ShowMinimapFallenIndicatorChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x0006F008 File Offset: 0x0006D208
	[CompilerGenerated]
	public static bool operator ==(ShowMinimapFallenIndicatorChanged left, ShowMinimapFallenIndicatorChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x0006F012 File Offset: 0x0006D212
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x0006F03B File Offset: 0x0006D23B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowMinimapFallenIndicatorChanged && this.Equals((ShowMinimapFallenIndicatorChanged)obj);
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x0006F053 File Offset: 0x0006D253
	[CompilerGenerated]
	public bool Equals(ShowMinimapFallenIndicatorChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x0006F085 File Offset: 0x0006D285
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
