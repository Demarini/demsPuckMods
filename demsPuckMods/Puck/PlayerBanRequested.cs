using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200034C RID: 844
public readonly struct PlayerBanRequested : IServerEvent, IEquatable<PlayerBanRequested>
{
	// Token: 0x06001CC9 RID: 7369 RVA: 0x00049E40 File Offset: 0x00048040
	public PlayerBanRequested(Player Player, Player TargetPlayer)
	{
		this.Player = Player;
		this.TargetPlayer = TargetPlayer;
	}

	// Token: 0x170004A2 RID: 1186
	// (get) Token: 0x06001CCA RID: 7370 RVA: 0x00049E50 File Offset: 0x00048050
	// (set) Token: 0x06001CCB RID: 7371 RVA: 0x00049E58 File Offset: 0x00048058
	public Player Player { get; set; }

	// Token: 0x170004A3 RID: 1187
	// (get) Token: 0x06001CCC RID: 7372 RVA: 0x00049E61 File Offset: 0x00048061
	// (set) Token: 0x06001CCD RID: 7373 RVA: 0x00049E69 File Offset: 0x00048069
	public Player TargetPlayer { get; set; }

	// Token: 0x06001CCE RID: 7374 RVA: 0x00049E74 File Offset: 0x00048074
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBanRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x00049EC0 File Offset: 0x000480C0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", TargetPlayer = ");
		builder.Append(this.TargetPlayer);
		return true;
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x00049EF5 File Offset: 0x000480F5
	[CompilerGenerated]
	public static bool operator !=(PlayerBanRequested left, PlayerBanRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001CD1 RID: 7377 RVA: 0x00049F01 File Offset: 0x00048101
	[CompilerGenerated]
	public static bool operator ==(PlayerBanRequested left, PlayerBanRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x00049F0B File Offset: 0x0004810B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001CD3 RID: 7379 RVA: 0x00049F34 File Offset: 0x00048134
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBanRequested && this.Equals((PlayerBanRequested)obj);
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x00049F4C File Offset: 0x0004814C
	[CompilerGenerated]
	public bool Equals(PlayerBanRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<TargetPlayer>k__BackingField, other.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001CD5 RID: 7381 RVA: 0x00049F7E File Offset: 0x0004817E
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out Player TargetPlayer)
	{
		Player = this.Player;
		TargetPlayer = this.TargetPlayer;
	}
}
