using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200047D RID: 1149
public readonly struct SettingsHideMyPatreonLevelChangeRequested : IEquatable<SettingsHideMyPatreonLevelChangeRequested>
{
	// Token: 0x06002883 RID: 10371 RVA: 0x0006CBC7 File Offset: 0x0006ADC7
	public SettingsHideMyPatreonLevelChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000639 RID: 1593
	// (get) Token: 0x06002884 RID: 10372 RVA: 0x0006CBD0 File Offset: 0x0006ADD0
	// (set) Token: 0x06002885 RID: 10373 RVA: 0x0006CBC7 File Offset: 0x0006ADC7
	public bool Value { get; set; }

	// Token: 0x06002886 RID: 10374 RVA: 0x0006CBD8 File Offset: 0x0006ADD8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHideMyPatreonLevelChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002887 RID: 10375 RVA: 0x0006CC24 File Offset: 0x0006AE24
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002888 RID: 10376 RVA: 0x0006CC59 File Offset: 0x0006AE59
	[CompilerGenerated]
	public static bool operator !=(SettingsHideMyPatreonLevelChangeRequested left, SettingsHideMyPatreonLevelChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002889 RID: 10377 RVA: 0x0006CC65 File Offset: 0x0006AE65
	[CompilerGenerated]
	public static bool operator ==(SettingsHideMyPatreonLevelChangeRequested left, SettingsHideMyPatreonLevelChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600288A RID: 10378 RVA: 0x0006CC6F File Offset: 0x0006AE6F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x0006CC81 File Offset: 0x0006AE81
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHideMyPatreonLevelChangeRequested && this.Equals((SettingsHideMyPatreonLevelChangeRequested)obj);
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x0006CC99 File Offset: 0x0006AE99
	[CompilerGenerated]
	public bool Equals(SettingsHideMyPatreonLevelChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600288D RID: 10381 RVA: 0x0006CCB1 File Offset: 0x0006AEB1
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
