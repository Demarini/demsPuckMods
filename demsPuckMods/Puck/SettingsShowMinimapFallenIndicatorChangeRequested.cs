using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000491 RID: 1169
public readonly struct SettingsShowMinimapFallenIndicatorChangeRequested : IEquatable<SettingsShowMinimapFallenIndicatorChangeRequested>
{
	// Token: 0x0600295F RID: 10591 RVA: 0x0006DED7 File Offset: 0x0006C0D7
	public SettingsShowMinimapFallenIndicatorChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700064D RID: 1613
	// (get) Token: 0x06002960 RID: 10592 RVA: 0x0006DEE0 File Offset: 0x0006C0E0
	// (set) Token: 0x06002961 RID: 10593 RVA: 0x0006DED7 File Offset: 0x0006C0D7
	public bool Value { get; set; }

	// Token: 0x06002962 RID: 10594 RVA: 0x0006DEE8 File Offset: 0x0006C0E8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowMinimapFallenIndicatorChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002963 RID: 10595 RVA: 0x0006DF34 File Offset: 0x0006C134
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x0006DF69 File Offset: 0x0006C169
	[CompilerGenerated]
	public static bool operator !=(SettingsShowMinimapFallenIndicatorChangeRequested left, SettingsShowMinimapFallenIndicatorChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002965 RID: 10597 RVA: 0x0006DF75 File Offset: 0x0006C175
	[CompilerGenerated]
	public static bool operator ==(SettingsShowMinimapFallenIndicatorChangeRequested left, SettingsShowMinimapFallenIndicatorChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002966 RID: 10598 RVA: 0x0006DF7F File Offset: 0x0006C17F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002967 RID: 10599 RVA: 0x0006DF91 File Offset: 0x0006C191
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowMinimapFallenIndicatorChangeRequested && this.Equals((SettingsShowMinimapFallenIndicatorChangeRequested)obj);
	}

	// Token: 0x06002968 RID: 10600 RVA: 0x0006DFA9 File Offset: 0x0006C1A9
	[CompilerGenerated]
	public bool Equals(SettingsShowMinimapFallenIndicatorChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002969 RID: 10601 RVA: 0x0006DFC1 File Offset: 0x0006C1C1
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
