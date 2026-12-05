using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000495 RID: 1173
public readonly struct SettingsShowPuckElevationChangeRequested : IEquatable<SettingsShowPuckElevationChangeRequested>
{
	// Token: 0x0600298B RID: 10635 RVA: 0x0006E2A7 File Offset: 0x0006C4A7
	public SettingsShowPuckElevationChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x0600298C RID: 10636 RVA: 0x0006E2B0 File Offset: 0x0006C4B0
	// (set) Token: 0x0600298D RID: 10637 RVA: 0x0006E2A7 File Offset: 0x0006C4A7
	public bool Value { get; set; }

	// Token: 0x0600298E RID: 10638 RVA: 0x0006E2B8 File Offset: 0x0006C4B8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowPuckElevationChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600298F RID: 10639 RVA: 0x0006E304 File Offset: 0x0006C504
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002990 RID: 10640 RVA: 0x0006E339 File Offset: 0x0006C539
	[CompilerGenerated]
	public static bool operator !=(SettingsShowPuckElevationChangeRequested left, SettingsShowPuckElevationChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002991 RID: 10641 RVA: 0x0006E345 File Offset: 0x0006C545
	[CompilerGenerated]
	public static bool operator ==(SettingsShowPuckElevationChangeRequested left, SettingsShowPuckElevationChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002992 RID: 10642 RVA: 0x0006E34F File Offset: 0x0006C54F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002993 RID: 10643 RVA: 0x0006E361 File Offset: 0x0006C561
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowPuckElevationChangeRequested && this.Equals((SettingsShowPuckElevationChangeRequested)obj);
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x0006E379 File Offset: 0x0006C579
	[CompilerGenerated]
	public bool Equals(SettingsShowPuckElevationChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x0006E391 File Offset: 0x0006C591
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
