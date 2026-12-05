using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C9 RID: 201
public readonly struct PlayerMuted : IEquatable<PlayerMuted>
{
	// Token: 0x060006A1 RID: 1697 RVA: 0x0000F804 File Offset: 0x0000DA04
	public PlayerMuted(string Reason, double ExpiresAt)
	{
		this.Reason = Reason;
		this.ExpiresAt = ExpiresAt;
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0000F814 File Offset: 0x0000DA14
	// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0000F81C File Offset: 0x0000DA1C
	public string Reason { get; set; }

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0000F825 File Offset: 0x0000DA25
	// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0000F82D File Offset: 0x0000DA2D
	public double ExpiresAt { get; set; }

	// Token: 0x060006A6 RID: 1702 RVA: 0x0000F838 File Offset: 0x0000DA38
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerMuted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x0000F884 File Offset: 0x0000DA84
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Reason = ");
		builder.Append(this.Reason);
		builder.Append(", ExpiresAt = ");
		builder.Append(this.ExpiresAt.ToString());
		return true;
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x0000F8D2 File Offset: 0x0000DAD2
	[CompilerGenerated]
	public static bool operator !=(PlayerMuted left, PlayerMuted right)
	{
		return !(left == right);
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x0000F8DE File Offset: 0x0000DADE
	[CompilerGenerated]
	public static bool operator ==(PlayerMuted left, PlayerMuted right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Reason>k__BackingField) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(this.<ExpiresAt>k__BackingField);
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0000F911 File Offset: 0x0000DB11
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerMuted && this.Equals((PlayerMuted)obj);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0000F929 File Offset: 0x0000DB29
	[CompilerGenerated]
	public bool Equals(PlayerMuted other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField) && EqualityComparer<double>.Default.Equals(this.<ExpiresAt>k__BackingField, other.<ExpiresAt>k__BackingField);
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x0000F95B File Offset: 0x0000DB5B
	[CompilerGenerated]
	public void Deconstruct(out string Reason, out double ExpiresAt)
	{
		Reason = this.Reason;
		ExpiresAt = this.ExpiresAt;
	}
}
