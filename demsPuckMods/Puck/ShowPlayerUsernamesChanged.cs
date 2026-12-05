using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004A4 RID: 1188
public readonly struct ShowPlayerUsernamesChanged : IEquatable<ShowPlayerUsernamesChanged>
{
	// Token: 0x06002A3A RID: 10810 RVA: 0x0006F387 File Offset: 0x0006D587
	public ShowPlayerUsernamesChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000665 RID: 1637
	// (get) Token: 0x06002A3B RID: 10811 RVA: 0x0006F397 File Offset: 0x0006D597
	// (set) Token: 0x06002A3C RID: 10812 RVA: 0x0006F39F File Offset: 0x0006D59F
	public bool OldValue { get; set; }

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x06002A3D RID: 10813 RVA: 0x0006F3A8 File Offset: 0x0006D5A8
	// (set) Token: 0x06002A3E RID: 10814 RVA: 0x0006F3B0 File Offset: 0x0006D5B0
	public bool NewValue { get; set; }

	// Token: 0x06002A3F RID: 10815 RVA: 0x0006F3BC File Offset: 0x0006D5BC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowPlayerUsernamesChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x0006F408 File Offset: 0x0006D608
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x0006F464 File Offset: 0x0006D664
	[CompilerGenerated]
	public static bool operator !=(ShowPlayerUsernamesChanged left, ShowPlayerUsernamesChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x0006F470 File Offset: 0x0006D670
	[CompilerGenerated]
	public static bool operator ==(ShowPlayerUsernamesChanged left, ShowPlayerUsernamesChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x0006F47A File Offset: 0x0006D67A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x0006F4A3 File Offset: 0x0006D6A3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ShowPlayerUsernamesChanged && this.Equals((ShowPlayerUsernamesChanged)obj);
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x0006F4BB File Offset: 0x0006D6BB
	[CompilerGenerated]
	public bool Equals(ShowPlayerUsernamesChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002A46 RID: 10822 RVA: 0x0006F4ED File Offset: 0x0006D6ED
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
