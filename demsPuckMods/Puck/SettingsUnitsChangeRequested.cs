using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200049A RID: 1178
public readonly struct SettingsUnitsChangeRequested : IEquatable<SettingsUnitsChangeRequested>
{
	// Token: 0x060029C2 RID: 10690 RVA: 0x0006E76B File Offset: 0x0006C96B
	public SettingsUnitsChangeRequested(Units Units)
	{
		this.Units = Units;
	}

	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x060029C3 RID: 10691 RVA: 0x0006E774 File Offset: 0x0006C974
	// (set) Token: 0x060029C4 RID: 10692 RVA: 0x0006E76B File Offset: 0x0006C96B
	public Units Units { get; set; }

	// Token: 0x060029C5 RID: 10693 RVA: 0x0006E77C File Offset: 0x0006C97C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsUnitsChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029C6 RID: 10694 RVA: 0x0006E7C8 File Offset: 0x0006C9C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Units = ");
		builder.Append(this.Units.ToString());
		return true;
	}

	// Token: 0x060029C7 RID: 10695 RVA: 0x0006E7FD File Offset: 0x0006C9FD
	[CompilerGenerated]
	public static bool operator !=(SettingsUnitsChangeRequested left, SettingsUnitsChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029C8 RID: 10696 RVA: 0x0006E809 File Offset: 0x0006CA09
	[CompilerGenerated]
	public static bool operator ==(SettingsUnitsChangeRequested left, SettingsUnitsChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029C9 RID: 10697 RVA: 0x0006E813 File Offset: 0x0006CA13
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Units>.Default.GetHashCode(this.<Units>k__BackingField);
	}

	// Token: 0x060029CA RID: 10698 RVA: 0x0006E825 File Offset: 0x0006CA25
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsUnitsChangeRequested && this.Equals((SettingsUnitsChangeRequested)obj);
	}

	// Token: 0x060029CB RID: 10699 RVA: 0x0006E83D File Offset: 0x0006CA3D
	[CompilerGenerated]
	public bool Equals(SettingsUnitsChangeRequested other)
	{
		return EqualityComparer<Units>.Default.Equals(this.<Units>k__BackingField, other.<Units>k__BackingField);
	}

	// Token: 0x060029CC RID: 10700 RVA: 0x0006E855 File Offset: 0x0006CA55
	[CompilerGenerated]
	public void Deconstruct(out Units Units)
	{
		Units = this.Units;
	}
}
