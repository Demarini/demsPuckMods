using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000498 RID: 1176
public readonly struct SettingsShowTeamColorBarChangeRequested : IEquatable<SettingsShowTeamColorBarChangeRequested>
{
	// Token: 0x060029AC RID: 10668 RVA: 0x0006E583 File Offset: 0x0006C783
	public SettingsShowTeamColorBarChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000654 RID: 1620
	// (get) Token: 0x060029AD RID: 10669 RVA: 0x0006E58C File Offset: 0x0006C78C
	// (set) Token: 0x060029AE RID: 10670 RVA: 0x0006E583 File Offset: 0x0006C783
	public bool Value { get; set; }

	// Token: 0x060029AF RID: 10671 RVA: 0x0006E594 File Offset: 0x0006C794
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowTeamColorBarChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029B0 RID: 10672 RVA: 0x0006E5E0 File Offset: 0x0006C7E0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029B1 RID: 10673 RVA: 0x0006E615 File Offset: 0x0006C815
	[CompilerGenerated]
	public static bool operator !=(SettingsShowTeamColorBarChangeRequested left, SettingsShowTeamColorBarChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029B2 RID: 10674 RVA: 0x0006E621 File Offset: 0x0006C821
	[CompilerGenerated]
	public static bool operator ==(SettingsShowTeamColorBarChangeRequested left, SettingsShowTeamColorBarChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029B3 RID: 10675 RVA: 0x0006E62B File Offset: 0x0006C82B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029B4 RID: 10676 RVA: 0x0006E63D File Offset: 0x0006C83D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowTeamColorBarChangeRequested && this.Equals((SettingsShowTeamColorBarChangeRequested)obj);
	}

	// Token: 0x060029B5 RID: 10677 RVA: 0x0006E655 File Offset: 0x0006C855
	[CompilerGenerated]
	public bool Equals(SettingsShowTeamColorBarChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029B6 RID: 10678 RVA: 0x0006E66D File Offset: 0x0006C86D
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
