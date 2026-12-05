using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200046E RID: 1134
public readonly struct SettingsCameraAngleChangeRequested : IEquatable<SettingsCameraAngleChangeRequested>
{
	// Token: 0x060027DE RID: 10206 RVA: 0x0006BD7B File Offset: 0x00069F7B
	public SettingsCameraAngleChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700062A RID: 1578
	// (get) Token: 0x060027DF RID: 10207 RVA: 0x0006BD84 File Offset: 0x00069F84
	// (set) Token: 0x060027E0 RID: 10208 RVA: 0x0006BD7B File Offset: 0x00069F7B
	public float Value { get; set; }

	// Token: 0x060027E1 RID: 10209 RVA: 0x0006BD8C File Offset: 0x00069F8C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsCameraAngleChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x0006BDD8 File Offset: 0x00069FD8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x0006BE0D File Offset: 0x0006A00D
	[CompilerGenerated]
	public static bool operator !=(SettingsCameraAngleChangeRequested left, SettingsCameraAngleChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x0006BE19 File Offset: 0x0006A019
	[CompilerGenerated]
	public static bool operator ==(SettingsCameraAngleChangeRequested left, SettingsCameraAngleChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x0006BE23 File Offset: 0x0006A023
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x0006BE35 File Offset: 0x0006A035
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsCameraAngleChangeRequested && this.Equals((SettingsCameraAngleChangeRequested)obj);
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x0006BE4D File Offset: 0x0006A04D
	[CompilerGenerated]
	public bool Equals(SettingsCameraAngleChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x0006BE65 File Offset: 0x0006A065
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
