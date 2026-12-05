using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200024B RID: 587
public readonly struct PlayerExitZone : IEveryoneEvent, IEquatable<PlayerExitZone>
{
	// Token: 0x0600128A RID: 4746 RVA: 0x0002B958 File Offset: 0x00029B58
	public PlayerExitZone(Zone Zone, PlayerBody PlayerBody)
	{
		this.Zone = Zone;
		this.PlayerBody = PlayerBody;
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x0600128B RID: 4747 RVA: 0x0002B968 File Offset: 0x00029B68
	// (set) Token: 0x0600128C RID: 4748 RVA: 0x0002B970 File Offset: 0x00029B70
	public Zone Zone { get; set; }

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x0600128D RID: 4749 RVA: 0x0002B979 File Offset: 0x00029B79
	// (set) Token: 0x0600128E RID: 4750 RVA: 0x0002B981 File Offset: 0x00029B81
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x0600128F RID: 4751 RVA: 0x0002B98C File Offset: 0x00029B8C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerExitZone");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x0002B9D8 File Offset: 0x00029BD8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Zone = ");
		builder.Append(this.Zone);
		builder.Append(", PlayerBody = ");
		builder.Append(this.PlayerBody);
		return true;
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x0002BA0D File Offset: 0x00029C0D
	[CompilerGenerated]
	public static bool operator !=(PlayerExitZone left, PlayerExitZone right)
	{
		return !(left == right);
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x0002BA19 File Offset: 0x00029C19
	[CompilerGenerated]
	public static bool operator ==(PlayerExitZone left, PlayerExitZone right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x0002BA23 File Offset: 0x00029C23
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Zone>.Default.GetHashCode(this.<Zone>k__BackingField) * -1521134295 + EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0002BA4C File Offset: 0x00029C4C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerExitZone && this.Equals((PlayerExitZone)obj);
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x0002BA64 File Offset: 0x00029C64
	[CompilerGenerated]
	public bool Equals(PlayerExitZone other)
	{
		return EqualityComparer<Zone>.Default.Equals(this.<Zone>k__BackingField, other.<Zone>k__BackingField) && EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x0002BA96 File Offset: 0x00029C96
	[CompilerGenerated]
	public void Deconstruct(out Zone Zone, out PlayerBody PlayerBody)
	{
		Zone = this.Zone;
		PlayerBody = this.PlayerBody;
	}
}
