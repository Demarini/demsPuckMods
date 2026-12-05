using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200044D RID: 1101
public readonly struct FpsLimitChanged : IEquatable<FpsLimitChanged>
{
	// Token: 0x0600262D RID: 9773 RVA: 0x00068C1B File Offset: 0x00066E1B
	public FpsLimitChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x0600262E RID: 9774 RVA: 0x00068C2B File Offset: 0x00066E2B
	// (set) Token: 0x0600262F RID: 9775 RVA: 0x00068C33 File Offset: 0x00066E33
	public int OldValue { get; set; }

	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x06002630 RID: 9776 RVA: 0x00068C3C File Offset: 0x00066E3C
	// (set) Token: 0x06002631 RID: 9777 RVA: 0x00068C44 File Offset: 0x00066E44
	public int NewValue { get; set; }

	// Token: 0x06002632 RID: 9778 RVA: 0x00068C50 File Offset: 0x00066E50
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FpsLimitChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002633 RID: 9779 RVA: 0x00068C9C File Offset: 0x00066E9C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002634 RID: 9780 RVA: 0x00068CF8 File Offset: 0x00066EF8
	[CompilerGenerated]
	public static bool operator !=(FpsLimitChanged left, FpsLimitChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002635 RID: 9781 RVA: 0x00068D04 File Offset: 0x00066F04
	[CompilerGenerated]
	public static bool operator ==(FpsLimitChanged left, FpsLimitChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002636 RID: 9782 RVA: 0x00068D0E File Offset: 0x00066F0E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002637 RID: 9783 RVA: 0x00068D37 File Offset: 0x00066F37
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FpsLimitChanged && this.Equals((FpsLimitChanged)obj);
	}

	// Token: 0x06002638 RID: 9784 RVA: 0x00068D4F File Offset: 0x00066F4F
	[CompilerGenerated]
	public bool Equals(FpsLimitChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002639 RID: 9785 RVA: 0x00068D81 File Offset: 0x00066F81
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
