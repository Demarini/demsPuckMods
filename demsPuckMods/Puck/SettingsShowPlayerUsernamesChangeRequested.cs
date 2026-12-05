using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000494 RID: 1172
public readonly struct SettingsShowPlayerUsernamesChangeRequested : IEquatable<SettingsShowPlayerUsernamesChangeRequested>
{
	// Token: 0x06002980 RID: 10624 RVA: 0x0006E1B3 File Offset: 0x0006C3B3
	public SettingsShowPlayerUsernamesChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x06002981 RID: 10625 RVA: 0x0006E1BC File Offset: 0x0006C3BC
	// (set) Token: 0x06002982 RID: 10626 RVA: 0x0006E1B3 File Offset: 0x0006C3B3
	public bool Value { get; set; }

	// Token: 0x06002983 RID: 10627 RVA: 0x0006E1C4 File Offset: 0x0006C3C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowPlayerUsernamesChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002984 RID: 10628 RVA: 0x0006E210 File Offset: 0x0006C410
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x0006E245 File Offset: 0x0006C445
	[CompilerGenerated]
	public static bool operator !=(SettingsShowPlayerUsernamesChangeRequested left, SettingsShowPlayerUsernamesChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x0006E251 File Offset: 0x0006C451
	[CompilerGenerated]
	public static bool operator ==(SettingsShowPlayerUsernamesChangeRequested left, SettingsShowPlayerUsernamesChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x0006E25B File Offset: 0x0006C45B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x0006E26D File Offset: 0x0006C46D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowPlayerUsernamesChangeRequested && this.Equals((SettingsShowPlayerUsernamesChangeRequested)obj);
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x0006E285 File Offset: 0x0006C485
	[CompilerGenerated]
	public bool Equals(SettingsShowPlayerUsernamesChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x0006E29D File Offset: 0x0006C49D
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
