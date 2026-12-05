using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000485 RID: 1157
public readonly struct SettingsMinimapOpacityChangeRequested : IEquatable<SettingsMinimapOpacityChangeRequested>
{
	// Token: 0x060028DB RID: 10459 RVA: 0x0006D367 File Offset: 0x0006B567
	public SettingsMinimapOpacityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x060028DC RID: 10460 RVA: 0x0006D370 File Offset: 0x0006B570
	// (set) Token: 0x060028DD RID: 10461 RVA: 0x0006D367 File Offset: 0x0006B567
	public float Value { get; set; }

	// Token: 0x060028DE RID: 10462 RVA: 0x0006D378 File Offset: 0x0006B578
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMinimapOpacityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x0006D3C4 File Offset: 0x0006B5C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x0006D3F9 File Offset: 0x0006B5F9
	[CompilerGenerated]
	public static bool operator !=(SettingsMinimapOpacityChangeRequested left, SettingsMinimapOpacityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028E1 RID: 10465 RVA: 0x0006D405 File Offset: 0x0006B605
	[CompilerGenerated]
	public static bool operator ==(SettingsMinimapOpacityChangeRequested left, SettingsMinimapOpacityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028E2 RID: 10466 RVA: 0x0006D40F File Offset: 0x0006B60F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028E3 RID: 10467 RVA: 0x0006D421 File Offset: 0x0006B621
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMinimapOpacityChangeRequested && this.Equals((SettingsMinimapOpacityChangeRequested)obj);
	}

	// Token: 0x060028E4 RID: 10468 RVA: 0x0006D439 File Offset: 0x0006B639
	[CompilerGenerated]
	public bool Equals(SettingsMinimapOpacityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028E5 RID: 10469 RVA: 0x0006D451 File Offset: 0x0006B651
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
