using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000457 RID: 1111
public readonly struct HideMyPatreonLevelChanged : IEquatable<HideMyPatreonLevelChanged>
{
	// Token: 0x060026B3 RID: 9907 RVA: 0x00069BCF File Offset: 0x00067DCF
	public HideMyPatreonLevelChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005FC RID: 1532
	// (get) Token: 0x060026B4 RID: 9908 RVA: 0x00069BDF File Offset: 0x00067DDF
	// (set) Token: 0x060026B5 RID: 9909 RVA: 0x00069BE7 File Offset: 0x00067DE7
	public bool OldValue { get; set; }

	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x060026B6 RID: 9910 RVA: 0x00069BF0 File Offset: 0x00067DF0
	// (set) Token: 0x060026B7 RID: 9911 RVA: 0x00069BF8 File Offset: 0x00067DF8
	public bool NewValue { get; set; }

	// Token: 0x060026B8 RID: 9912 RVA: 0x00069C04 File Offset: 0x00067E04
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HideMyPatreonLevelChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026B9 RID: 9913 RVA: 0x00069C50 File Offset: 0x00067E50
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x00069CAC File Offset: 0x00067EAC
	[CompilerGenerated]
	public static bool operator !=(HideMyPatreonLevelChanged left, HideMyPatreonLevelChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x00069CB8 File Offset: 0x00067EB8
	[CompilerGenerated]
	public static bool operator ==(HideMyPatreonLevelChanged left, HideMyPatreonLevelChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x00069CC2 File Offset: 0x00067EC2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026BD RID: 9917 RVA: 0x00069CEB File Offset: 0x00067EEB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HideMyPatreonLevelChanged && this.Equals((HideMyPatreonLevelChanged)obj);
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x00069D03 File Offset: 0x00067F03
	[CompilerGenerated]
	public bool Equals(HideMyPatreonLevelChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x00069D35 File Offset: 0x00067F35
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
