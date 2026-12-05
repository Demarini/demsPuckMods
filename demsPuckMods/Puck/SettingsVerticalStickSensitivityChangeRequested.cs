using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200049D RID: 1181
public readonly struct SettingsVerticalStickSensitivityChangeRequested : IEquatable<SettingsVerticalStickSensitivityChangeRequested>
{
	// Token: 0x060029E3 RID: 10723 RVA: 0x0006EA47 File Offset: 0x0006CC47
	public SettingsVerticalStickSensitivityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x060029E4 RID: 10724 RVA: 0x0006EA50 File Offset: 0x0006CC50
	// (set) Token: 0x060029E5 RID: 10725 RVA: 0x0006EA47 File Offset: 0x0006CC47
	public float Value { get; set; }

	// Token: 0x060029E6 RID: 10726 RVA: 0x0006EA58 File Offset: 0x0006CC58
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsVerticalStickSensitivityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x0006EAA4 File Offset: 0x0006CCA4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x0006EAD9 File Offset: 0x0006CCD9
	[CompilerGenerated]
	public static bool operator !=(SettingsVerticalStickSensitivityChangeRequested left, SettingsVerticalStickSensitivityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x0006EAE5 File Offset: 0x0006CCE5
	[CompilerGenerated]
	public static bool operator ==(SettingsVerticalStickSensitivityChangeRequested left, SettingsVerticalStickSensitivityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x0006EAEF File Offset: 0x0006CCEF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029EB RID: 10731 RVA: 0x0006EB01 File Offset: 0x0006CD01
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsVerticalStickSensitivityChangeRequested && this.Equals((SettingsVerticalStickSensitivityChangeRequested)obj);
	}

	// Token: 0x060029EC RID: 10732 RVA: 0x0006EB19 File Offset: 0x0006CD19
	[CompilerGenerated]
	public bool Equals(SettingsVerticalStickSensitivityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029ED RID: 10733 RVA: 0x0006EB31 File Offset: 0x0006CD31
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
