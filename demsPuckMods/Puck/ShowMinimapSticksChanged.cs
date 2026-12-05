using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A3 RID: 1187
public readonly struct ShowMinimapSticksChanged : IEquatable<ShowMinimapSticksChanged>
{
	// Token: 0x06002A2D RID: 10797 RVA: 0x0006F20F File Offset: 0x0006D40F
	public ShowMinimapSticksChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x06002A2E RID: 10798 RVA: 0x0006F21F File Offset: 0x0006D41F
	// (set) Token: 0x06002A2F RID: 10799 RVA: 0x0006F227 File Offset: 0x0006D427
	public bool OldValue { get; set; }

	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x06002A30 RID: 10800 RVA: 0x0006F230 File Offset: 0x0006D430
	// (set) Token: 0x06002A31 RID: 10801 RVA: 0x0006F238 File Offset: 0x0006D438
	public bool NewValue { get; set; }

	// Token: 0x06002A32 RID: 10802 RVA: 0x0006F244 File Offset: 0x0006D444
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowMinimapSticksChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x0006F290 File Offset: 0x0006D490
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A34 RID: 10804 RVA: 0x0006F2EC File Offset: 0x0006D4EC
	[CompilerGenerated]
	public static bool operator !=(ShowMinimapSticksChanged left, ShowMinimapSticksChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A35 RID: 10805 RVA: 0x0006F2F8 File Offset: 0x0006D4F8
	[CompilerGenerated]
	public static bool operator ==(ShowMinimapSticksChanged left, ShowMinimapSticksChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x0006F302 File Offset: 0x0006D502
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A37 RID: 10807 RVA: 0x0006F32B File Offset: 0x0006D52B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowMinimapSticksChanged && this.Equals((ShowMinimapSticksChanged)obj);
	}

	// Token: 0x06002A38 RID: 10808 RVA: 0x0006F343 File Offset: 0x0006D543
	[CompilerGenerated]
	public bool Equals(ShowMinimapSticksChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A39 RID: 10809 RVA: 0x0006F375 File Offset: 0x0006D575
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
