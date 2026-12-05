using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000475 RID: 1141
public readonly struct SettingsFullScreenModeChangeRequested : IEquatable<SettingsFullScreenModeChangeRequested>
{
	// Token: 0x0600282B RID: 10283 RVA: 0x0006C427 File Offset: 0x0006A627
	public SettingsFullScreenModeChangeRequested(FullScreenMode FullScreenMode)
	{
		this.FullScreenMode = FullScreenMode;
	}

	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x0600282C RID: 10284 RVA: 0x0006C430 File Offset: 0x0006A630
	// (set) Token: 0x0600282D RID: 10285 RVA: 0x0006C427 File Offset: 0x0006A627
	public FullScreenMode FullScreenMode { get; set; }

	// Token: 0x0600282E RID: 10286 RVA: 0x0006C438 File Offset: 0x0006A638
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsFullScreenModeChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600282F RID: 10287 RVA: 0x0006C484 File Offset: 0x0006A684
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("FullScreenMode = ");
		builder.Append(this.FullScreenMode.ToString());
		return true;
	}

	// Token: 0x06002830 RID: 10288 RVA: 0x0006C4B9 File Offset: 0x0006A6B9
	[CompilerGenerated]
	public static bool operator !=(SettingsFullScreenModeChangeRequested left, SettingsFullScreenModeChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002831 RID: 10289 RVA: 0x0006C4C5 File Offset: 0x0006A6C5
	[CompilerGenerated]
	public static bool operator ==(SettingsFullScreenModeChangeRequested left, SettingsFullScreenModeChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002832 RID: 10290 RVA: 0x0006C4CF File Offset: 0x0006A6CF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<FullScreenMode>.Default.GetHashCode(this.<FullScreenMode>k__BackingField);
	}

	// Token: 0x06002833 RID: 10291 RVA: 0x0006C4E1 File Offset: 0x0006A6E1
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsFullScreenModeChangeRequested && this.Equals((SettingsFullScreenModeChangeRequested)obj);
	}

	// Token: 0x06002834 RID: 10292 RVA: 0x0006C4F9 File Offset: 0x0006A6F9
	[CompilerGenerated]
	public bool Equals(SettingsFullScreenModeChangeRequested other)
	{
		return EqualityComparer<FullScreenMode>.Default.Equals(this.<FullScreenMode>k__BackingField, other.<FullScreenMode>k__BackingField);
	}

	// Token: 0x06002835 RID: 10293 RVA: 0x0006C511 File Offset: 0x0006A711
	[CompilerGenerated]
	public void Deconstruct(out FullScreenMode FullScreenMode)
	{
		FullScreenMode = this.FullScreenMode;
	}
}
