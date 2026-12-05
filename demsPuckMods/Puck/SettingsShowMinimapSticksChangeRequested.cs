using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000493 RID: 1171
public readonly struct SettingsShowMinimapSticksChangeRequested : IEquatable<SettingsShowMinimapSticksChangeRequested>
{
	// Token: 0x06002975 RID: 10613 RVA: 0x0006E0BF File Offset: 0x0006C2BF
	public SettingsShowMinimapSticksChangeRequested(bool Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700064F RID: 1615
	// (get) Token: 0x06002976 RID: 10614 RVA: 0x0006E0C8 File Offset: 0x0006C2C8
	// (set) Token: 0x06002977 RID: 10615 RVA: 0x0006E0BF File Offset: 0x0006C2BF
	public bool Value { get; set; }

	// Token: 0x06002978 RID: 10616 RVA: 0x0006E0D0 File Offset: 0x0006C2D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsShowMinimapSticksChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002979 RID: 10617 RVA: 0x0006E11C File Offset: 0x0006C31C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x0006E151 File Offset: 0x0006C351
	[CompilerGenerated]
	public static bool operator !=(SettingsShowMinimapSticksChangeRequested left, SettingsShowMinimapSticksChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600297B RID: 10619 RVA: 0x0006E15D File Offset: 0x0006C35D
	[CompilerGenerated]
	public static bool operator ==(SettingsShowMinimapSticksChangeRequested left, SettingsShowMinimapSticksChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x0006E167 File Offset: 0x0006C367
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600297D RID: 10621 RVA: 0x0006E179 File Offset: 0x0006C379
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsShowMinimapSticksChangeRequested && this.Equals((SettingsShowMinimapSticksChangeRequested)obj);
	}

	// Token: 0x0600297E RID: 10622 RVA: 0x0006E191 File Offset: 0x0006C391
	[CompilerGenerated]
	public bool Equals(SettingsShowMinimapSticksChangeRequested other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600297F RID: 10623 RVA: 0x0006E1A9 File Offset: 0x0006C3A9
	[CompilerGenerated]
	public void Deconstruct(out bool Value)
	{
		Value = this.Value;
	}
}
