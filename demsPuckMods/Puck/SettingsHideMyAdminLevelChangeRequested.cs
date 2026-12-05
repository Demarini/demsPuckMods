using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200047B RID: 1147
public readonly struct SettingsHideMyAdminLevelChangeRequested : IEquatable<SettingsHideMyAdminLevelChangeRequested>
{
	// Token: 0x0600286D RID: 10349 RVA: 0x0006C9DF File Offset: 0x0006ABDF
	public SettingsHideMyAdminLevelChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000637 RID: 1591
	// (get) Token: 0x0600286E RID: 10350 RVA: 0x0006C9E8 File Offset: 0x0006ABE8
	// (set) Token: 0x0600286F RID: 10351 RVA: 0x0006C9DF File Offset: 0x0006ABDF
	public bool Value { get; set; }

	// Token: 0x06002870 RID: 10352 RVA: 0x0006C9F0 File Offset: 0x0006ABF0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHideMyAdminLevelChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x0006CA3C File Offset: 0x0006AC3C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x0006CA71 File Offset: 0x0006AC71
	[CompilerGenerated]
	public static bool operator !=(SettingsHideMyAdminLevelChangeRequested left, SettingsHideMyAdminLevelChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x0006CA7D File Offset: 0x0006AC7D
	[CompilerGenerated]
	public static bool operator ==(SettingsHideMyAdminLevelChangeRequested left, SettingsHideMyAdminLevelChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x0006CA87 File Offset: 0x0006AC87
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x0006CA99 File Offset: 0x0006AC99
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHideMyAdminLevelChangeRequested && this.Equals((SettingsHideMyAdminLevelChangeRequested)obj);
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x0006CAB1 File Offset: 0x0006ACB1
	[CompilerGenerated]
	public bool Equals(SettingsHideMyAdminLevelChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x0006CAC9 File Offset: 0x0006ACC9
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
