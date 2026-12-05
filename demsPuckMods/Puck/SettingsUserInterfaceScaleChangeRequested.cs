using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200049B RID: 1179
public readonly struct SettingsUserInterfaceScaleChangeRequested : IEquatable<SettingsUserInterfaceScaleChangeRequested>
{
	// Token: 0x060029CD RID: 10701 RVA: 0x0006E85F File Offset: 0x0006CA5F
	public SettingsUserInterfaceScaleChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000657 RID: 1623
	// (get) Token: 0x060029CE RID: 10702 RVA: 0x0006E868 File Offset: 0x0006CA68
	// (set) Token: 0x060029CF RID: 10703 RVA: 0x0006E85F File Offset: 0x0006CA5F
	public float Value { get; set; }

	// Token: 0x060029D0 RID: 10704 RVA: 0x0006E870 File Offset: 0x0006CA70
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsUserInterfaceScaleChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x0006E8BC File Offset: 0x0006CABC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060029D2 RID: 10706 RVA: 0x0006E8F1 File Offset: 0x0006CAF1
	[CompilerGenerated]
	public static bool operator !=(SettingsUserInterfaceScaleChangeRequested left, SettingsUserInterfaceScaleChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060029D3 RID: 10707 RVA: 0x0006E8FD File Offset: 0x0006CAFD
	[CompilerGenerated]
	public static bool operator ==(SettingsUserInterfaceScaleChangeRequested left, SettingsUserInterfaceScaleChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060029D4 RID: 10708 RVA: 0x0006E907 File Offset: 0x0006CB07
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060029D5 RID: 10709 RVA: 0x0006E919 File Offset: 0x0006CB19
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsUserInterfaceScaleChangeRequested && this.Equals((SettingsUserInterfaceScaleChangeRequested)obj);
	}

	// Token: 0x060029D6 RID: 10710 RVA: 0x0006E931 File Offset: 0x0006CB31
	[CompilerGenerated]
	public bool Equals(SettingsUserInterfaceScaleChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060029D7 RID: 10711 RVA: 0x0006E949 File Offset: 0x0006CB49
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
