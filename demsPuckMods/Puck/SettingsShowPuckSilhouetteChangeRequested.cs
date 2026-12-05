using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000497 RID: 1175
public readonly struct SettingsShowPuckSilhouetteChangeRequested : IEquatable<SettingsShowPuckSilhouetteChangeRequested>
{
	// Token: 0x060029A1 RID: 10657 RVA: 0x0006E48F File Offset: 0x0006C68F
	public SettingsShowPuckSilhouetteChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x060029A2 RID: 10658 RVA: 0x0006E498 File Offset: 0x0006C698
	// (set) Token: 0x060029A3 RID: 10659 RVA: 0x0006E48F File Offset: 0x0006C68F
	public bool Value { get; set; }

	// Token: 0x060029A4 RID: 10660 RVA: 0x0006E4A0 File Offset: 0x0006C6A0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowPuckSilhouetteChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029A5 RID: 10661 RVA: 0x0006E4EC File Offset: 0x0006C6EC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029A6 RID: 10662 RVA: 0x0006E521 File Offset: 0x0006C721
	[CompilerGenerated]
	public static bool operator !=(SettingsShowPuckSilhouetteChangeRequested left, SettingsShowPuckSilhouetteChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029A7 RID: 10663 RVA: 0x0006E52D File Offset: 0x0006C72D
	[CompilerGenerated]
	public static bool operator ==(SettingsShowPuckSilhouetteChangeRequested left, SettingsShowPuckSilhouetteChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029A8 RID: 10664 RVA: 0x0006E537 File Offset: 0x0006C737
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x0006E549 File Offset: 0x0006C749
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowPuckSilhouetteChangeRequested && this.Equals((SettingsShowPuckSilhouetteChangeRequested)obj);
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x0006E561 File Offset: 0x0006C761
	[CompilerGenerated]
	public bool Equals(SettingsShowPuckSilhouetteChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x0006E579 File Offset: 0x0006C779
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
