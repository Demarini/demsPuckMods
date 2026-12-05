using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200044B RID: 1099
public readonly struct FlagIDChanged : IEquatable<FlagIDChanged>
{
	// Token: 0x06002613 RID: 9747 RVA: 0x0006892B File Offset: 0x00066B2B
	public FlagIDChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x06002614 RID: 9748 RVA: 0x0006893B File Offset: 0x00066B3B
	// (set) Token: 0x06002615 RID: 9749 RVA: 0x00068943 File Offset: 0x00066B43
	public int OldValue { get; set; }

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x06002616 RID: 9750 RVA: 0x0006894C File Offset: 0x00066B4C
	// (set) Token: 0x06002617 RID: 9751 RVA: 0x00068954 File Offset: 0x00066B54
	public int NewValue { get; set; }

	// Token: 0x06002618 RID: 9752 RVA: 0x00068960 File Offset: 0x00066B60
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FlagIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002619 RID: 9753 RVA: 0x000689AC File Offset: 0x00066BAC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600261A RID: 9754 RVA: 0x00068A08 File Offset: 0x00066C08
	[CompilerGenerated]
	public static bool operator !=(FlagIDChanged left, FlagIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600261B RID: 9755 RVA: 0x00068A14 File Offset: 0x00066C14
	[CompilerGenerated]
	public static bool operator ==(FlagIDChanged left, FlagIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600261C RID: 9756 RVA: 0x00068A1E File Offset: 0x00066C1E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600261D RID: 9757 RVA: 0x00068A47 File Offset: 0x00066C47
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FlagIDChanged && this.Equals((FlagIDChanged)obj);
	}

	// Token: 0x0600261E RID: 9758 RVA: 0x00068A5F File Offset: 0x00066C5F
	[CompilerGenerated]
	public bool Equals(FlagIDChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600261F RID: 9759 RVA: 0x00068A91 File Offset: 0x00066C91
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
