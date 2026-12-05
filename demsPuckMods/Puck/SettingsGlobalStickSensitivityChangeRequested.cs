using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000477 RID: 1143
public readonly struct SettingsGlobalStickSensitivityChangeRequested : IEquatable<SettingsGlobalStickSensitivityChangeRequested>
{
	// Token: 0x06002841 RID: 10305 RVA: 0x0006C60F File Offset: 0x0006A80F
	public SettingsGlobalStickSensitivityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x06002842 RID: 10306 RVA: 0x0006C618 File Offset: 0x0006A818
	// (set) Token: 0x06002843 RID: 10307 RVA: 0x0006C60F File Offset: 0x0006A80F
	public float Value { get; set; }

	// Token: 0x06002844 RID: 10308 RVA: 0x0006C620 File Offset: 0x0006A820
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsGlobalStickSensitivityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x0006C66C File Offset: 0x0006A86C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x0006C6A1 File Offset: 0x0006A8A1
	[CompilerGenerated]
	public static bool operator !=(SettingsGlobalStickSensitivityChangeRequested left, SettingsGlobalStickSensitivityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x0006C6AD File Offset: 0x0006A8AD
	[CompilerGenerated]
	public static bool operator ==(SettingsGlobalStickSensitivityChangeRequested left, SettingsGlobalStickSensitivityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x0006C6B7 File Offset: 0x0006A8B7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x0006C6C9 File Offset: 0x0006A8C9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsGlobalStickSensitivityChangeRequested && this.Equals((SettingsGlobalStickSensitivityChangeRequested)obj);
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x0006C6E1 File Offset: 0x0006A8E1
	[CompilerGenerated]
	public bool Equals(SettingsGlobalStickSensitivityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600284B RID: 10315 RVA: 0x0006C6F9 File Offset: 0x0006A8F9
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
