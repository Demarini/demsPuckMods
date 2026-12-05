using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000357 RID: 855
public readonly struct PlayerIsServerAdminChanged : IEveryoneEvent, IEquatable<PlayerIsServerAdminChanged>
{
	// Token: 0x06001D6C RID: 7532 RVA: 0x0004B2C7 File Offset: 0x000494C7
	public PlayerIsServerAdminChanged(Player Player, bool OldIsServerAdmin, bool NewIsServerAdmin)
	{
		this.Player = Player;
		this.OldIsServerAdmin = OldIsServerAdmin;
		this.NewIsServerAdmin = NewIsServerAdmin;
	}

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x06001D6D RID: 7533 RVA: 0x0004B2DE File Offset: 0x000494DE
	// (set) Token: 0x06001D6E RID: 7534 RVA: 0x0004B2E6 File Offset: 0x000494E6
	public Player Player { get; set; }

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x06001D6F RID: 7535 RVA: 0x0004B2EF File Offset: 0x000494EF
	// (set) Token: 0x06001D70 RID: 7536 RVA: 0x0004B2F7 File Offset: 0x000494F7
	public bool OldIsServerAdmin { get; set; }

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0004B300 File Offset: 0x00049500
	// (set) Token: 0x06001D72 RID: 7538 RVA: 0x0004B308 File Offset: 0x00049508
	public bool NewIsServerAdmin { get; set; }

	// Token: 0x06001D73 RID: 7539 RVA: 0x0004B314 File Offset: 0x00049514
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerIsServerAdminChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x0004B360 File Offset: 0x00049560
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldIsServerAdmin = ");
		builder.Append(this.OldIsServerAdmin.ToString());
		builder.Append(", NewIsServerAdmin = ");
		builder.Append(this.NewIsServerAdmin.ToString());
		return true;
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x0004B3D5 File Offset: 0x000495D5
	[CompilerGenerated]
	public static bool operator !=(PlayerIsServerAdminChanged left, PlayerIsServerAdminChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x0004B3E1 File Offset: 0x000495E1
	[CompilerGenerated]
	public static bool operator ==(PlayerIsServerAdminChanged left, PlayerIsServerAdminChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x0004B3EB File Offset: 0x000495EB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsServerAdmin>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsServerAdmin>k__BackingField);
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x0004B42B File Offset: 0x0004962B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerIsServerAdminChanged && this.Equals((PlayerIsServerAdminChanged)obj);
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x0004B444 File Offset: 0x00049644
	[CompilerGenerated]
	public bool Equals(PlayerIsServerAdminChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsServerAdmin>k__BackingField, other.<OldIsServerAdmin>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsServerAdmin>k__BackingField, other.<NewIsServerAdmin>k__BackingField);
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x0004B499 File Offset: 0x00049699
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool OldIsServerAdmin, out bool NewIsServerAdmin)
	{
		Player = this.Player;
		OldIsServerAdmin = this.OldIsServerAdmin;
		NewIsServerAdmin = this.NewIsServerAdmin;
	}
}
