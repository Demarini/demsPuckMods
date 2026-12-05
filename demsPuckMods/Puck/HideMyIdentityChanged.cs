using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000456 RID: 1110
public readonly struct HideMyIdentityChanged : IEquatable<HideMyIdentityChanged>
{
	// Token: 0x060026A6 RID: 9894 RVA: 0x00069A57 File Offset: 0x00067C57
	public HideMyIdentityChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005FA RID: 1530
	// (get) Token: 0x060026A7 RID: 9895 RVA: 0x00069A67 File Offset: 0x00067C67
	// (set) Token: 0x060026A8 RID: 9896 RVA: 0x00069A6F File Offset: 0x00067C6F
	public bool OldValue { get; set; }

	// Token: 0x170005FB RID: 1531
	// (get) Token: 0x060026A9 RID: 9897 RVA: 0x00069A78 File Offset: 0x00067C78
	// (set) Token: 0x060026AA RID: 9898 RVA: 0x00069A80 File Offset: 0x00067C80
	public bool NewValue { get; set; }

	// Token: 0x060026AB RID: 9899 RVA: 0x00069A8C File Offset: 0x00067C8C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HideMyIdentityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x00069AD8 File Offset: 0x00067CD8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026AD RID: 9901 RVA: 0x00069B34 File Offset: 0x00067D34
	[CompilerGenerated]
	public static bool operator !=(HideMyIdentityChanged left, HideMyIdentityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026AE RID: 9902 RVA: 0x00069B40 File Offset: 0x00067D40
	[CompilerGenerated]
	public static bool operator ==(HideMyIdentityChanged left, HideMyIdentityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x00069B4A File Offset: 0x00067D4A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x00069B73 File Offset: 0x00067D73
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HideMyIdentityChanged && this.Equals((HideMyIdentityChanged)obj);
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x00069B8B File Offset: 0x00067D8B
	[CompilerGenerated]
	public bool Equals(HideMyIdentityChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026B2 RID: 9906 RVA: 0x00069BBD File Offset: 0x00067DBD
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
