using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200046D RID: 1133
public readonly struct SettingsAmbientVolumeChangeRequested : IEquatable<SettingsAmbientVolumeChangeRequested>
{
	// Token: 0x060027D3 RID: 10195 RVA: 0x0006BC86 File Offset: 0x00069E86
	public SettingsAmbientVolumeChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000629 RID: 1577
	// (get) Token: 0x060027D4 RID: 10196 RVA: 0x0006BC8F File Offset: 0x00069E8F
	// (set) Token: 0x060027D5 RID: 10197 RVA: 0x0006BC86 File Offset: 0x00069E86
	public float Value { get; set; }

	// Token: 0x060027D6 RID: 10198 RVA: 0x0006BC98 File Offset: 0x00069E98
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsAmbientVolumeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027D7 RID: 10199 RVA: 0x0006BCE4 File Offset: 0x00069EE4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060027D8 RID: 10200 RVA: 0x0006BD19 File Offset: 0x00069F19
	[CompilerGenerated]
	public static bool operator !=(SettingsAmbientVolumeChangeRequested left, SettingsAmbientVolumeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060027D9 RID: 10201 RVA: 0x0006BD25 File Offset: 0x00069F25
	[CompilerGenerated]
	public static bool operator ==(SettingsAmbientVolumeChangeRequested left, SettingsAmbientVolumeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027DA RID: 10202 RVA: 0x0006BD2F File Offset: 0x00069F2F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060027DB RID: 10203 RVA: 0x0006BD41 File Offset: 0x00069F41
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsAmbientVolumeChangeRequested && this.Equals((SettingsAmbientVolumeChangeRequested)obj);
	}

	// Token: 0x060027DC RID: 10204 RVA: 0x0006BD59 File Offset: 0x00069F59
	[CompilerGenerated]
	public bool Equals(SettingsAmbientVolumeChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x0006BD71 File Offset: 0x00069F71
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
