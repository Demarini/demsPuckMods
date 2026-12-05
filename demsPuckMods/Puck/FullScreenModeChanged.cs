using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x0200044E RID: 1102
public readonly struct FullScreenModeChanged : IEquatable<FullScreenModeChanged>
{
	// Token: 0x0600263A RID: 9786 RVA: 0x00068D93 File Offset: 0x00066F93
	public FullScreenModeChanged(FullScreenMode OldValue, FullScreenMode NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x0600263B RID: 9787 RVA: 0x00068DA3 File Offset: 0x00066FA3
	// (set) Token: 0x0600263C RID: 9788 RVA: 0x00068DAB File Offset: 0x00066FAB
	public FullScreenMode OldValue { get; set; }

	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x0600263D RID: 9789 RVA: 0x00068DB4 File Offset: 0x00066FB4
	// (set) Token: 0x0600263E RID: 9790 RVA: 0x00068DBC File Offset: 0x00066FBC
	public FullScreenMode NewValue { get; set; }

	// Token: 0x0600263F RID: 9791 RVA: 0x00068DC8 File Offset: 0x00066FC8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FullScreenModeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002640 RID: 9792 RVA: 0x00068E14 File Offset: 0x00067014
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002641 RID: 9793 RVA: 0x00068E70 File Offset: 0x00067070
	[CompilerGenerated]
	public static bool operator !=(FullScreenModeChanged left, FullScreenModeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002642 RID: 9794 RVA: 0x00068E7C File Offset: 0x0006707C
	[CompilerGenerated]
	public static bool operator ==(FullScreenModeChanged left, FullScreenModeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x00068E86 File Offset: 0x00067086
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<FullScreenMode>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<FullScreenMode>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002644 RID: 9796 RVA: 0x00068EAF File Offset: 0x000670AF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FullScreenModeChanged && this.Equals((FullScreenModeChanged)obj);
	}

	// Token: 0x06002645 RID: 9797 RVA: 0x00068EC7 File Offset: 0x000670C7
	[CompilerGenerated]
	public bool Equals(FullScreenModeChanged other)
	{
		return EqualityComparer<FullScreenMode>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<FullScreenMode>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002646 RID: 9798 RVA: 0x00068EF9 File Offset: 0x000670F9
	[CompilerGenerated]
	public void Deconstruct(out FullScreenMode OldValue, out FullScreenMode NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
