using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A0 RID: 1184
public readonly struct ShowGameUserInterfaceChanged : IEquatable<ShowGameUserInterfaceChanged>
{
	// Token: 0x06002A06 RID: 10758 RVA: 0x0006EDA7 File Offset: 0x0006CFA7
	public ShowGameUserInterfaceChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x06002A07 RID: 10759 RVA: 0x0006EDB7 File Offset: 0x0006CFB7
	// (set) Token: 0x06002A08 RID: 10760 RVA: 0x0006EDBF File Offset: 0x0006CFBF
	public bool OldValue { get; set; }

	// Token: 0x1700065E RID: 1630
	// (get) Token: 0x06002A09 RID: 10761 RVA: 0x0006EDC8 File Offset: 0x0006CFC8
	// (set) Token: 0x06002A0A RID: 10762 RVA: 0x0006EDD0 File Offset: 0x0006CFD0
	public bool NewValue { get; set; }

	// Token: 0x06002A0B RID: 10763 RVA: 0x0006EDDC File Offset: 0x0006CFDC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowGameUserInterfaceChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A0C RID: 10764 RVA: 0x0006EE28 File Offset: 0x0006D028
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A0D RID: 10765 RVA: 0x0006EE84 File Offset: 0x0006D084
	[CompilerGenerated]
	public static bool operator !=(ShowGameUserInterfaceChanged left, ShowGameUserInterfaceChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A0E RID: 10766 RVA: 0x0006EE90 File Offset: 0x0006D090
	[CompilerGenerated]
	public static bool operator ==(ShowGameUserInterfaceChanged left, ShowGameUserInterfaceChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A0F RID: 10767 RVA: 0x0006EE9A File Offset: 0x0006D09A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A10 RID: 10768 RVA: 0x0006EEC3 File Offset: 0x0006D0C3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowGameUserInterfaceChanged && this.Equals((ShowGameUserInterfaceChanged)obj);
	}

	// Token: 0x06002A11 RID: 10769 RVA: 0x0006EEDB File Offset: 0x0006D0DB
	[CompilerGenerated]
	public bool Equals(ShowGameUserInterfaceChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A12 RID: 10770 RVA: 0x0006EF0D File Offset: 0x0006D10D
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
