using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000476 RID: 1142
public readonly struct SettingsGameVolumeChangeRequested : IEquatable<SettingsGameVolumeChangeRequested>
{
	// Token: 0x06002836 RID: 10294 RVA: 0x0006C51B File Offset: 0x0006A71B
	public SettingsGameVolumeChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06002837 RID: 10295 RVA: 0x0006C524 File Offset: 0x0006A724
	// (set) Token: 0x06002838 RID: 10296 RVA: 0x0006C51B File Offset: 0x0006A71B
	public float Value { get; set; }

	// Token: 0x06002839 RID: 10297 RVA: 0x0006C52C File Offset: 0x0006A72C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsGameVolumeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600283A RID: 10298 RVA: 0x0006C578 File Offset: 0x0006A778
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600283B RID: 10299 RVA: 0x0006C5AD File Offset: 0x0006A7AD
	[CompilerGenerated]
	public static bool operator !=(SettingsGameVolumeChangeRequested left, SettingsGameVolumeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600283C RID: 10300 RVA: 0x0006C5B9 File Offset: 0x0006A7B9
	[CompilerGenerated]
	public static bool operator ==(SettingsGameVolumeChangeRequested left, SettingsGameVolumeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600283D RID: 10301 RVA: 0x0006C5C3 File Offset: 0x0006A7C3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600283E RID: 10302 RVA: 0x0006C5D5 File Offset: 0x0006A7D5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsGameVolumeChangeRequested && this.Equals((SettingsGameVolumeChangeRequested)obj);
	}

	// Token: 0x0600283F RID: 10303 RVA: 0x0006C5ED File Offset: 0x0006A7ED
	[CompilerGenerated]
	public bool Equals(SettingsGameVolumeChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002840 RID: 10304 RVA: 0x0006C605 File Offset: 0x0006A805
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
