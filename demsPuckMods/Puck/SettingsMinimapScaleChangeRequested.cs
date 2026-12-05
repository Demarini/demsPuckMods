using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000486 RID: 1158
public readonly struct SettingsMinimapScaleChangeRequested : IEquatable<SettingsMinimapScaleChangeRequested>
{
	// Token: 0x060028E6 RID: 10470 RVA: 0x0006D45B File Offset: 0x0006B65B
	public SettingsMinimapScaleChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x060028E7 RID: 10471 RVA: 0x0006D464 File Offset: 0x0006B664
	// (set) Token: 0x060028E8 RID: 10472 RVA: 0x0006D45B File Offset: 0x0006B65B
	public float Value { get; set; }

	// Token: 0x060028E9 RID: 10473 RVA: 0x0006D46C File Offset: 0x0006B66C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMinimapScaleChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028EA RID: 10474 RVA: 0x0006D4B8 File Offset: 0x0006B6B8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028EB RID: 10475 RVA: 0x0006D4ED File Offset: 0x0006B6ED
	[CompilerGenerated]
	public static bool operator !=(SettingsMinimapScaleChangeRequested left, SettingsMinimapScaleChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028EC RID: 10476 RVA: 0x0006D4F9 File Offset: 0x0006B6F9
	[CompilerGenerated]
	public static bool operator ==(SettingsMinimapScaleChangeRequested left, SettingsMinimapScaleChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x0006D503 File Offset: 0x0006B703
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x0006D515 File Offset: 0x0006B715
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMinimapScaleChangeRequested && this.Equals((SettingsMinimapScaleChangeRequested)obj);
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x0006D52D File Offset: 0x0006B72D
	[CompilerGenerated]
	public bool Equals(SettingsMinimapScaleChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028F0 RID: 10480 RVA: 0x0006D545 File Offset: 0x0006B745
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
