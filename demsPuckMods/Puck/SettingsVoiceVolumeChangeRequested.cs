using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200049E RID: 1182
public readonly struct SettingsVoiceVolumeChangeRequested : IEquatable<SettingsVoiceVolumeChangeRequested>
{
	// Token: 0x060029EE RID: 10734 RVA: 0x0006EB3B File Offset: 0x0006CD3B
	public SettingsVoiceVolumeChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x060029EF RID: 10735 RVA: 0x0006EB44 File Offset: 0x0006CD44
	// (set) Token: 0x060029F0 RID: 10736 RVA: 0x0006EB3B File Offset: 0x0006CD3B
	public float Value { get; set; }

	// Token: 0x060029F1 RID: 10737 RVA: 0x0006EB4C File Offset: 0x0006CD4C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsVoiceVolumeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029F2 RID: 10738 RVA: 0x0006EB98 File Offset: 0x0006CD98
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x0006EBCD File Offset: 0x0006CDCD
	[CompilerGenerated]
	public static bool operator !=(SettingsVoiceVolumeChangeRequested left, SettingsVoiceVolumeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x0006EBD9 File Offset: 0x0006CDD9
	[CompilerGenerated]
	public static bool operator ==(SettingsVoiceVolumeChangeRequested left, SettingsVoiceVolumeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029F5 RID: 10741 RVA: 0x0006EBE3 File Offset: 0x0006CDE3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029F6 RID: 10742 RVA: 0x0006EBF5 File Offset: 0x0006CDF5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsVoiceVolumeChangeRequested && this.Equals((SettingsVoiceVolumeChangeRequested)obj);
	}

	// Token: 0x060029F7 RID: 10743 RVA: 0x0006EC0D File Offset: 0x0006CE0D
	[CompilerGenerated]
	public bool Equals(SettingsVoiceVolumeChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029F8 RID: 10744 RVA: 0x0006EC25 File Offset: 0x0006CE25
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
