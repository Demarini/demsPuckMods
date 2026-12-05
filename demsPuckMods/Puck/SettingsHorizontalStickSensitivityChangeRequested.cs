using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000480 RID: 1152
public readonly struct SettingsHorizontalStickSensitivityChangeRequested : IEquatable<SettingsHorizontalStickSensitivityChangeRequested>
{
	// Token: 0x060028A4 RID: 10404 RVA: 0x0006CEA3 File Offset: 0x0006B0A3
	public SettingsHorizontalStickSensitivityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700063C RID: 1596
	// (get) Token: 0x060028A5 RID: 10405 RVA: 0x0006CEAC File Offset: 0x0006B0AC
	// (set) Token: 0x060028A6 RID: 10406 RVA: 0x0006CEA3 File Offset: 0x0006B0A3
	public float Value { get; set; }

	// Token: 0x060028A7 RID: 10407 RVA: 0x0006CEB4 File Offset: 0x0006B0B4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHorizontalStickSensitivityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x0006CF00 File Offset: 0x0006B100
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x0006CF35 File Offset: 0x0006B135
	[CompilerGenerated]
	public static bool operator !=(SettingsHorizontalStickSensitivityChangeRequested left, SettingsHorizontalStickSensitivityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028AA RID: 10410 RVA: 0x0006CF41 File Offset: 0x0006B141
	[CompilerGenerated]
	public static bool operator ==(SettingsHorizontalStickSensitivityChangeRequested left, SettingsHorizontalStickSensitivityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x0006CF4B File Offset: 0x0006B14B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028AC RID: 10412 RVA: 0x0006CF5D File Offset: 0x0006B15D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHorizontalStickSensitivityChangeRequested && this.Equals((SettingsHorizontalStickSensitivityChangeRequested)obj);
	}

	// Token: 0x060028AD RID: 10413 RVA: 0x0006CF75 File Offset: 0x0006B175
	[CompilerGenerated]
	public bool Equals(SettingsHorizontalStickSensitivityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x0006CF8D File Offset: 0x0006B18D
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
