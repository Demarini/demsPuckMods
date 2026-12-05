using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000492 RID: 1170
public readonly struct SettingsShowMinimapPuckElevationChangeRequested : IEquatable<SettingsShowMinimapPuckElevationChangeRequested>
{
	// Token: 0x0600296A RID: 10602 RVA: 0x0006DFCB File Offset: 0x0006C1CB
	public SettingsShowMinimapPuckElevationChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700064E RID: 1614
	// (get) Token: 0x0600296B RID: 10603 RVA: 0x0006DFD4 File Offset: 0x0006C1D4
	// (set) Token: 0x0600296C RID: 10604 RVA: 0x0006DFCB File Offset: 0x0006C1CB
	public bool Value { get; set; }

	// Token: 0x0600296D RID: 10605 RVA: 0x0006DFDC File Offset: 0x0006C1DC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowMinimapPuckElevationChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600296E RID: 10606 RVA: 0x0006E028 File Offset: 0x0006C228
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600296F RID: 10607 RVA: 0x0006E05D File Offset: 0x0006C25D
	[CompilerGenerated]
	public static bool operator !=(SettingsShowMinimapPuckElevationChangeRequested left, SettingsShowMinimapPuckElevationChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002970 RID: 10608 RVA: 0x0006E069 File Offset: 0x0006C269
	[CompilerGenerated]
	public static bool operator ==(SettingsShowMinimapPuckElevationChangeRequested left, SettingsShowMinimapPuckElevationChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002971 RID: 10609 RVA: 0x0006E073 File Offset: 0x0006C273
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002972 RID: 10610 RVA: 0x0006E085 File Offset: 0x0006C285
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowMinimapPuckElevationChangeRequested && this.Equals((SettingsShowMinimapPuckElevationChangeRequested)obj);
	}

	// Token: 0x06002973 RID: 10611 RVA: 0x0006E09D File Offset: 0x0006C29D
	[CompilerGenerated]
	public bool Equals(SettingsShowMinimapPuckElevationChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002974 RID: 10612 RVA: 0x0006E0B5 File Offset: 0x0006C2B5
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
