using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C3 RID: 195
public readonly struct PlayerCooldownStarted : IEquatable<PlayerCooldownStarted>
{
	// Token: 0x06000655 RID: 1621 RVA: 0x0000F055 File Offset: 0x0000D255
	public PlayerCooldownStarted(double ExpiresAt)
	{
		this.ExpiresAt = ExpiresAt;
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000656 RID: 1622 RVA: 0x0000F05E File Offset: 0x0000D25E
	// (set) Token: 0x06000657 RID: 1623 RVA: 0x0000F055 File Offset: 0x0000D255
	public double ExpiresAt { get; set; }

	// Token: 0x06000658 RID: 1624 RVA: 0x0000F068 File Offset: 0x0000D268
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCooldownStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x0000F0B4 File Offset: 0x0000D2B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ExpiresAt = ");
		builder.Append(this.ExpiresAt.ToString());
		return true;
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0000F0E9 File Offset: 0x0000D2E9
	[CompilerGenerated]
	public static bool operator !=(PlayerCooldownStarted left, PlayerCooldownStarted right)
	{
		return !(left == right);
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x0000F0F5 File Offset: 0x0000D2F5
	[CompilerGenerated]
	public static bool operator ==(PlayerCooldownStarted left, PlayerCooldownStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0000F0FF File Offset: 0x0000D2FF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<double>.Default.GetHashCode(this.<ExpiresAt>k__BackingField);
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0000F111 File Offset: 0x0000D311
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCooldownStarted && this.Equals((PlayerCooldownStarted)obj);
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x0000F129 File Offset: 0x0000D329
	[CompilerGenerated]
	public bool Equals(PlayerCooldownStarted other)
	{
		return EqualityComparer<double>.Default.Equals(this.<ExpiresAt>k__BackingField, other.<ExpiresAt>k__BackingField);
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x0000F141 File Offset: 0x0000D341
	[CompilerGenerated]
	public void Deconstruct(out double ExpiresAt)
	{
		ExpiresAt = this.ExpiresAt;
	}
}
