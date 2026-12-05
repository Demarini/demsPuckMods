using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000455 RID: 1109
public readonly struct HideMyAdminLevelChanged : IEquatable<HideMyAdminLevelChanged>
{
	// Token: 0x06002699 RID: 9881 RVA: 0x000698E0 File Offset: 0x00067AE0
	public HideMyAdminLevelChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005F8 RID: 1528
	// (get) Token: 0x0600269A RID: 9882 RVA: 0x000698F0 File Offset: 0x00067AF0
	// (set) Token: 0x0600269B RID: 9883 RVA: 0x000698F8 File Offset: 0x00067AF8
	public bool OldValue { get; set; }

	// Token: 0x170005F9 RID: 1529
	// (get) Token: 0x0600269C RID: 9884 RVA: 0x00069901 File Offset: 0x00067B01
	// (set) Token: 0x0600269D RID: 9885 RVA: 0x00069909 File Offset: 0x00067B09
	public bool NewValue { get; set; }

	// Token: 0x0600269E RID: 9886 RVA: 0x00069914 File Offset: 0x00067B14
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HideMyAdminLevelChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600269F RID: 9887 RVA: 0x00069960 File Offset: 0x00067B60
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026A0 RID: 9888 RVA: 0x000699BC File Offset: 0x00067BBC
	[CompilerGenerated]
	public static bool operator !=(HideMyAdminLevelChanged left, HideMyAdminLevelChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026A1 RID: 9889 RVA: 0x000699C8 File Offset: 0x00067BC8
	[CompilerGenerated]
	public static bool operator ==(HideMyAdminLevelChanged left, HideMyAdminLevelChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x000699D2 File Offset: 0x00067BD2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026A3 RID: 9891 RVA: 0x000699FB File Offset: 0x00067BFB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HideMyAdminLevelChanged && this.Equals((HideMyAdminLevelChanged)obj);
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x00069A13 File Offset: 0x00067C13
	[CompilerGenerated]
	public bool Equals(HideMyAdminLevelChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x00069A45 File Offset: 0x00067C45
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
