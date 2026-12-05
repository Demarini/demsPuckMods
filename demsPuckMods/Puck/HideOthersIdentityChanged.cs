using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000458 RID: 1112
public readonly struct HideOthersIdentityChanged : IEquatable<HideOthersIdentityChanged>
{
	// Token: 0x060026C0 RID: 9920 RVA: 0x00069D47 File Offset: 0x00067F47
	public HideOthersIdentityChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005FE RID: 1534
	// (get) Token: 0x060026C1 RID: 9921 RVA: 0x00069D57 File Offset: 0x00067F57
	// (set) Token: 0x060026C2 RID: 9922 RVA: 0x00069D5F File Offset: 0x00067F5F
	public bool OldValue { get; set; }

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x060026C3 RID: 9923 RVA: 0x00069D68 File Offset: 0x00067F68
	// (set) Token: 0x060026C4 RID: 9924 RVA: 0x00069D70 File Offset: 0x00067F70
	public bool NewValue { get; set; }

	// Token: 0x060026C5 RID: 9925 RVA: 0x00069D7C File Offset: 0x00067F7C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HideOthersIdentityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026C6 RID: 9926 RVA: 0x00069DC8 File Offset: 0x00067FC8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026C7 RID: 9927 RVA: 0x00069E24 File Offset: 0x00068024
	[CompilerGenerated]
	public static bool operator !=(HideOthersIdentityChanged left, HideOthersIdentityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026C8 RID: 9928 RVA: 0x00069E30 File Offset: 0x00068030
	[CompilerGenerated]
	public static bool operator ==(HideOthersIdentityChanged left, HideOthersIdentityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026C9 RID: 9929 RVA: 0x00069E3A File Offset: 0x0006803A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026CA RID: 9930 RVA: 0x00069E63 File Offset: 0x00068063
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HideOthersIdentityChanged && this.Equals((HideOthersIdentityChanged)obj);
	}

	// Token: 0x060026CB RID: 9931 RVA: 0x00069E7B File Offset: 0x0006807B
	[CompilerGenerated]
	public bool Equals(HideOthersIdentityChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026CC RID: 9932 RVA: 0x00069EAD File Offset: 0x000680AD
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
