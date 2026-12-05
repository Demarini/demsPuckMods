using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C2 RID: 194
public readonly struct PlayerBanned : IEquatable<PlayerBanned>
{
	// Token: 0x06000648 RID: 1608 RVA: 0x0000EEEB File Offset: 0x0000D0EB
	public PlayerBanned(string Reason, double ExpiresAt)
	{
		this.Reason = Reason;
		this.ExpiresAt = ExpiresAt;
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000EEFB File Offset: 0x0000D0FB
	// (set) Token: 0x0600064A RID: 1610 RVA: 0x0000EF03 File Offset: 0x0000D103
	public string Reason { get; set; }

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000EF0C File Offset: 0x0000D10C
	// (set) Token: 0x0600064C RID: 1612 RVA: 0x0000EF14 File Offset: 0x0000D114
	public double ExpiresAt { get; set; }

	// Token: 0x0600064D RID: 1613 RVA: 0x0000EF20 File Offset: 0x0000D120
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBanned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x0000EF6C File Offset: 0x0000D16C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Reason = ");
		builder.Append(this.Reason);
		builder.Append(", ExpiresAt = ");
		builder.Append(this.ExpiresAt.ToString());
		return true;
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0000EFBA File Offset: 0x0000D1BA
	[CompilerGenerated]
	public static bool operator !=(PlayerBanned left, PlayerBanned right)
	{
		return !(left == right);
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x0000EFC6 File Offset: 0x0000D1C6
	[CompilerGenerated]
	public static bool operator ==(PlayerBanned left, PlayerBanned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0000EFD0 File Offset: 0x0000D1D0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Reason>k__BackingField) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.<ExpiresAt>k__BackingField);
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x0000EFF9 File Offset: 0x0000D1F9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBanned && this.Equals((PlayerBanned)obj);
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0000F011 File Offset: 0x0000D211
	[CompilerGenerated]
	public bool Equals(PlayerBanned other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField) && EqualityComparer<double>.Default.Equals(this.<ExpiresAt>k__BackingField, other.<ExpiresAt>k__BackingField);
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x0000F043 File Offset: 0x0000D243
	[CompilerGenerated]
	public void Deconstruct(out string Reason, out double ExpiresAt)
	{
		Reason = this.Reason;
		ExpiresAt = this.ExpiresAt;
	}
}
