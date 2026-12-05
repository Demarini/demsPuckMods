using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000444 RID: 1092
public readonly struct BeardIDChanged : IEquatable<BeardIDChanged>
{
	// Token: 0x060025B8 RID: 9656 RVA: 0x00067EE3 File Offset: 0x000660E3
	public BeardIDChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x060025B9 RID: 9657 RVA: 0x00067EF3 File Offset: 0x000660F3
	// (set) Token: 0x060025BA RID: 9658 RVA: 0x00067EFB File Offset: 0x000660FB
	public int OldValue { get; set; }

	// Token: 0x170005D5 RID: 1493
	// (get) Token: 0x060025BB RID: 9659 RVA: 0x00067F04 File Offset: 0x00066104
	// (set) Token: 0x060025BC RID: 9660 RVA: 0x00067F0C File Offset: 0x0006610C
	public int NewValue { get; set; }

	// Token: 0x060025BD RID: 9661 RVA: 0x00067F18 File Offset: 0x00066118
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BeardIDChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x00067F64 File Offset: 0x00066164
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025BF RID: 9663 RVA: 0x00067FC0 File Offset: 0x000661C0
	[CompilerGenerated]
	public static bool operator !=(BeardIDChanged left, BeardIDChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025C0 RID: 9664 RVA: 0x00067FCC File Offset: 0x000661CC
	[CompilerGenerated]
	public static bool operator ==(BeardIDChanged left, BeardIDChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025C1 RID: 9665 RVA: 0x00067FD6 File Offset: 0x000661D6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025C2 RID: 9666 RVA: 0x00067FFF File Offset: 0x000661FF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BeardIDChanged && this.Equals((BeardIDChanged)obj);
	}

	// Token: 0x060025C3 RID: 9667 RVA: 0x00068017 File Offset: 0x00066217
	[CompilerGenerated]
	public bool Equals(BeardIDChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025C4 RID: 9668 RVA: 0x00068049 File Offset: 0x00066249
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
