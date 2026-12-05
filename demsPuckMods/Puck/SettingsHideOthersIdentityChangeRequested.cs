using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200047E RID: 1150
public readonly struct SettingsHideOthersIdentityChangeRequested : IEquatable<SettingsHideOthersIdentityChangeRequested>
{
	// Token: 0x0600288E RID: 10382 RVA: 0x0006CCBB File Offset: 0x0006AEBB
	public SettingsHideOthersIdentityChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700063A RID: 1594
	// (get) Token: 0x0600288F RID: 10383 RVA: 0x0006CCC4 File Offset: 0x0006AEC4
	// (set) Token: 0x06002890 RID: 10384 RVA: 0x0006CCBB File Offset: 0x0006AEBB
	public bool Value { get; set; }

	// Token: 0x06002891 RID: 10385 RVA: 0x0006CCCC File Offset: 0x0006AECC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHideOthersIdentityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002892 RID: 10386 RVA: 0x0006CD18 File Offset: 0x0006AF18
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002893 RID: 10387 RVA: 0x0006CD4D File Offset: 0x0006AF4D
	[CompilerGenerated]
	public static bool operator !=(SettingsHideOthersIdentityChangeRequested left, SettingsHideOthersIdentityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002894 RID: 10388 RVA: 0x0006CD59 File Offset: 0x0006AF59
	[CompilerGenerated]
	public static bool operator ==(SettingsHideOthersIdentityChangeRequested left, SettingsHideOthersIdentityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002895 RID: 10389 RVA: 0x0006CD63 File Offset: 0x0006AF63
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002896 RID: 10390 RVA: 0x0006CD75 File Offset: 0x0006AF75
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHideOthersIdentityChangeRequested && this.Equals((SettingsHideOthersIdentityChangeRequested)obj);
	}

	// Token: 0x06002897 RID: 10391 RVA: 0x0006CD8D File Offset: 0x0006AF8D
	[CompilerGenerated]
	public bool Equals(SettingsHideOthersIdentityChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002898 RID: 10392 RVA: 0x0006CDA5 File Offset: 0x0006AFA5
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
