using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000481 RID: 1153
public readonly struct SettingsLookSensitivityChangeRequested : IEquatable<SettingsLookSensitivityChangeRequested>
{
	// Token: 0x060028AF RID: 10415 RVA: 0x0006CF97 File Offset: 0x0006B197
	public SettingsLookSensitivityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x060028B0 RID: 10416 RVA: 0x0006CFA0 File Offset: 0x0006B1A0
	// (set) Token: 0x060028B1 RID: 10417 RVA: 0x0006CF97 File Offset: 0x0006B197
	public float Value { get; set; }

	// Token: 0x060028B2 RID: 10418 RVA: 0x0006CFA8 File Offset: 0x0006B1A8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsLookSensitivityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x0006CFF4 File Offset: 0x0006B1F4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028B4 RID: 10420 RVA: 0x0006D029 File Offset: 0x0006B229
	[CompilerGenerated]
	public static bool operator !=(SettingsLookSensitivityChangeRequested left, SettingsLookSensitivityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x0006D035 File Offset: 0x0006B235
	[CompilerGenerated]
	public static bool operator ==(SettingsLookSensitivityChangeRequested left, SettingsLookSensitivityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028B6 RID: 10422 RVA: 0x0006D03F File Offset: 0x0006B23F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x0006D051 File Offset: 0x0006B251
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsLookSensitivityChangeRequested && this.Equals((SettingsLookSensitivityChangeRequested)obj);
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x0006D069 File Offset: 0x0006B269
	[CompilerGenerated]
	public bool Equals(SettingsLookSensitivityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028B9 RID: 10425 RVA: 0x0006D081 File Offset: 0x0006B281
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
