using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200034B RID: 843
public readonly struct PlayerKickRequested : IServerEvent, IEquatable<PlayerKickRequested>
{
	// Token: 0x06001CBC RID: 7356 RVA: 0x00049CF0 File Offset: 0x00047EF0
	public PlayerKickRequested(Player Player, Player TargetPlayer)
	{
		this.Player = Player;
		this.TargetPlayer = TargetPlayer;
	}

	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x06001CBD RID: 7357 RVA: 0x00049D00 File Offset: 0x00047F00
	// (set) Token: 0x06001CBE RID: 7358 RVA: 0x00049D08 File Offset: 0x00047F08
	public Player Player { get; set; }

	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x06001CBF RID: 7359 RVA: 0x00049D11 File Offset: 0x00047F11
	// (set) Token: 0x06001CC0 RID: 7360 RVA: 0x00049D19 File Offset: 0x00047F19
	public Player TargetPlayer { get; set; }

	// Token: 0x06001CC1 RID: 7361 RVA: 0x00049D24 File Offset: 0x00047F24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerKickRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x00049D70 File Offset: 0x00047F70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", TargetPlayer = ");
		builder.Append(this.TargetPlayer);
		return true;
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x00049DA5 File Offset: 0x00047FA5
	[CompilerGenerated]
	public static bool operator !=(PlayerKickRequested left, PlayerKickRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x00049DB1 File Offset: 0x00047FB1
	[CompilerGenerated]
	public static bool operator ==(PlayerKickRequested left, PlayerKickRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CC5 RID: 7365 RVA: 0x00049DBB File Offset: 0x00047FBB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001CC6 RID: 7366 RVA: 0x00049DE4 File Offset: 0x00047FE4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerKickRequested && this.Equals((PlayerKickRequested)obj);
	}

	// Token: 0x06001CC7 RID: 7367 RVA: 0x00049DFC File Offset: 0x00047FFC
	[CompilerGenerated]
	public bool Equals(PlayerKickRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<TargetPlayer>k__BackingField, other.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001CC8 RID: 7368 RVA: 0x00049E2E File Offset: 0x0004802E
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out Player TargetPlayer)
	{
		Player = this.Player;
		TargetPlayer = this.TargetPlayer;
	}
}
