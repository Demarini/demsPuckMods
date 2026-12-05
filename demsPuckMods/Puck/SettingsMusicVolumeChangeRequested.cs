using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000489 RID: 1161
public readonly struct SettingsMusicVolumeChangeRequested : IEquatable<SettingsMusicVolumeChangeRequested>
{
	// Token: 0x06002907 RID: 10503 RVA: 0x0006D737 File Offset: 0x0006B937
	public SettingsMusicVolumeChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000645 RID: 1605
	// (get) Token: 0x06002908 RID: 10504 RVA: 0x0006D740 File Offset: 0x0006B940
	// (set) Token: 0x06002909 RID: 10505 RVA: 0x0006D737 File Offset: 0x0006B937
	public float Value { get; set; }

	// Token: 0x0600290A RID: 10506 RVA: 0x0006D748 File Offset: 0x0006B948
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMusicVolumeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600290B RID: 10507 RVA: 0x0006D794 File Offset: 0x0006B994
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x0006D7C9 File Offset: 0x0006B9C9
	[CompilerGenerated]
	public static bool operator !=(SettingsMusicVolumeChangeRequested left, SettingsMusicVolumeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x0006D7D5 File Offset: 0x0006B9D5
	[CompilerGenerated]
	public static bool operator ==(SettingsMusicVolumeChangeRequested left, SettingsMusicVolumeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600290E RID: 10510 RVA: 0x0006D7DF File Offset: 0x0006B9DF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600290F RID: 10511 RVA: 0x0006D7F1 File Offset: 0x0006B9F1
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMusicVolumeChangeRequested && this.Equals((SettingsMusicVolumeChangeRequested)obj);
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x0006D809 File Offset: 0x0006BA09
	[CompilerGenerated]
	public bool Equals(SettingsMusicVolumeChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002911 RID: 10513 RVA: 0x0006D821 File Offset: 0x0006BA21
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
