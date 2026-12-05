using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000479 RID: 1145
public readonly struct SettingsHandednessChangeRequested : IEquatable<SettingsHandednessChangeRequested>
{
	// Token: 0x06002857 RID: 10327 RVA: 0x0006C7F7 File Offset: 0x0006A9F7
	public SettingsHandednessChangeRequested(PlayerHandedness Handedness)
	{
		this.Handedness = Handedness;
	}

	// Token: 0x17000635 RID: 1589
	// (get) Token: 0x06002858 RID: 10328 RVA: 0x0006C800 File Offset: 0x0006AA00
	// (set) Token: 0x06002859 RID: 10329 RVA: 0x0006C7F7 File Offset: 0x0006A9F7
	public PlayerHandedness Handedness { get; set; }

	// Token: 0x0600285A RID: 10330 RVA: 0x0006C808 File Offset: 0x0006AA08
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsHandednessChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600285B RID: 10331 RVA: 0x0006C854 File Offset: 0x0006AA54
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Handedness = ");
		builder.Append(this.Handedness.ToString());
		return true;
	}

	// Token: 0x0600285C RID: 10332 RVA: 0x0006C889 File Offset: 0x0006AA89
	[CompilerGenerated]
	public static bool operator !=(SettingsHandednessChangeRequested left, SettingsHandednessChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600285D RID: 10333 RVA: 0x0006C895 File Offset: 0x0006AA95
	[CompilerGenerated]
	public static bool operator ==(SettingsHandednessChangeRequested left, SettingsHandednessChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x0006C89F File Offset: 0x0006AA9F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<Handedness>k__BackingField);
	}

	// Token: 0x0600285F RID: 10335 RVA: 0x0006C8B1 File Offset: 0x0006AAB1
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsHandednessChangeRequested && this.Equals((SettingsHandednessChangeRequested)obj);
	}

	// Token: 0x06002860 RID: 10336 RVA: 0x0006C8C9 File Offset: 0x0006AAC9
	[CompilerGenerated]
	public bool Equals(SettingsHandednessChangeRequested other)
	{
		return EqualityComparer<PlayerHandedness>.Default.Equals(this.<Handedness>k__BackingField, other.<Handedness>k__BackingField);
	}

	// Token: 0x06002861 RID: 10337 RVA: 0x0006C8E1 File Offset: 0x0006AAE1
	[CompilerGenerated]
	public void Deconstruct(out PlayerHandedness Handedness)
	{
		Handedness = this.Handedness;
	}
}
