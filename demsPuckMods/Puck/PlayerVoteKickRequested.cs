using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200034A RID: 842
public readonly struct PlayerVoteKickRequested : IServerEvent, IEquatable<PlayerVoteKickRequested>
{
	// Token: 0x06001CAF RID: 7343 RVA: 0x00049BA2 File Offset: 0x00047DA2
	public PlayerVoteKickRequested(Player Player, Player TargetPlayer)
	{
		this.Player = Player;
		this.TargetPlayer = TargetPlayer;
	}

	// Token: 0x1700049E RID: 1182
	// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x00049BB2 File Offset: 0x00047DB2
	// (set) Token: 0x06001CB1 RID: 7345 RVA: 0x00049BBA File Offset: 0x00047DBA
	public Player Player { get; set; }

	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x00049BC3 File Offset: 0x00047DC3
	// (set) Token: 0x06001CB3 RID: 7347 RVA: 0x00049BCB File Offset: 0x00047DCB
	public Player TargetPlayer { get; set; }

	// Token: 0x06001CB4 RID: 7348 RVA: 0x00049BD4 File Offset: 0x00047DD4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerVoteKickRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x00049C20 File Offset: 0x00047E20
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", TargetPlayer = ");
		builder.Append(this.TargetPlayer);
		return true;
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x00049C55 File Offset: 0x00047E55
	[CompilerGenerated]
	public static bool operator !=(PlayerVoteKickRequested left, PlayerVoteKickRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001CB7 RID: 7351 RVA: 0x00049C61 File Offset: 0x00047E61
	[CompilerGenerated]
	public static bool operator ==(PlayerVoteKickRequested left, PlayerVoteKickRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CB8 RID: 7352 RVA: 0x00049C6B File Offset: 0x00047E6B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001CB9 RID: 7353 RVA: 0x00049C94 File Offset: 0x00047E94
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerVoteKickRequested && this.Equals((PlayerVoteKickRequested)obj);
	}

	// Token: 0x06001CBA RID: 7354 RVA: 0x00049CAC File Offset: 0x00047EAC
	[CompilerGenerated]
	public bool Equals(PlayerVoteKickRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<TargetPlayer>k__BackingField, other.<TargetPlayer>k__BackingField);
	}

	// Token: 0x06001CBB RID: 7355 RVA: 0x00049CDE File Offset: 0x00047EDE
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out Player TargetPlayer)
	{
		Player = this.Player;
		TargetPlayer = this.TargetPlayer;
	}
}
