using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000487 RID: 1159
public readonly struct SettingsMinimapVerticalPositionChangeRequested : IEquatable<SettingsMinimapVerticalPositionChangeRequested>
{
	// Token: 0x060028F1 RID: 10481 RVA: 0x0006D54F File Offset: 0x0006B74F
	public SettingsMinimapVerticalPositionChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x060028F2 RID: 10482 RVA: 0x0006D558 File Offset: 0x0006B758
	// (set) Token: 0x060028F3 RID: 10483 RVA: 0x0006D54F File Offset: 0x0006B74F
	public float Value { get; set; }

	// Token: 0x060028F4 RID: 10484 RVA: 0x0006D560 File Offset: 0x0006B760
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsMinimapVerticalPositionChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060028F5 RID: 10485 RVA: 0x0006D5AC File Offset: 0x0006B7AC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060028F6 RID: 10486 RVA: 0x0006D5E1 File Offset: 0x0006B7E1
	[CompilerGenerated]
	public static bool operator !=(SettingsMinimapVerticalPositionChangeRequested left, SettingsMinimapVerticalPositionChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060028F7 RID: 10487 RVA: 0x0006D5ED File Offset: 0x0006B7ED
	[CompilerGenerated]
	public static bool operator ==(SettingsMinimapVerticalPositionChangeRequested left, SettingsMinimapVerticalPositionChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060028F8 RID: 10488 RVA: 0x0006D5F7 File Offset: 0x0006B7F7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060028F9 RID: 10489 RVA: 0x0006D609 File Offset: 0x0006B809
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsMinimapVerticalPositionChangeRequested && this.Equals((SettingsMinimapVerticalPositionChangeRequested)obj);
	}

	// Token: 0x060028FA RID: 10490 RVA: 0x0006D621 File Offset: 0x0006B821
	[CompilerGenerated]
	public bool Equals(SettingsMinimapVerticalPositionChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060028FB RID: 10491 RVA: 0x0006D639 File Offset: 0x0006B839
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
