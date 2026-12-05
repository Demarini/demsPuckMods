using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000478 RID: 1144
public readonly struct SettingsGlobalVolumeChangeRequested : IEquatable<SettingsGlobalVolumeChangeRequested>
{
	// Token: 0x0600284C RID: 10316 RVA: 0x0006C703 File Offset: 0x0006A903
	public SettingsGlobalVolumeChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x0600284D RID: 10317 RVA: 0x0006C70C File Offset: 0x0006A90C
	// (set) Token: 0x0600284E RID: 10318 RVA: 0x0006C703 File Offset: 0x0006A903
	public float Value { get; set; }

	// Token: 0x0600284F RID: 10319 RVA: 0x0006C714 File Offset: 0x0006A914
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsGlobalVolumeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x0006C760 File Offset: 0x0006A960
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x0006C795 File Offset: 0x0006A995
	[CompilerGenerated]
	public static bool operator !=(SettingsGlobalVolumeChangeRequested left, SettingsGlobalVolumeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x0006C7A1 File Offset: 0x0006A9A1
	[CompilerGenerated]
	public static bool operator ==(SettingsGlobalVolumeChangeRequested left, SettingsGlobalVolumeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x0006C7AB File Offset: 0x0006A9AB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x0006C7BD File Offset: 0x0006A9BD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsGlobalVolumeChangeRequested && this.Equals((SettingsGlobalVolumeChangeRequested)obj);
	}

	// Token: 0x06002855 RID: 10325 RVA: 0x0006C7D5 File Offset: 0x0006A9D5
	[CompilerGenerated]
	public bool Equals(SettingsGlobalVolumeChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002856 RID: 10326 RVA: 0x0006C7ED File Offset: 0x0006A9ED
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
