using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200034D RID: 845
public readonly struct PlayerVoteCastRequested : IServerEvent, IEquatable<PlayerVoteCastRequested>
{
	// Token: 0x06001CD6 RID: 7382 RVA: 0x00049F90 File Offset: 0x00048190
	public PlayerVoteCastRequested(Player Player, int VoteId, bool InFavour)
	{
		this.Player = Player;
		this.VoteId = VoteId;
		this.InFavour = InFavour;
	}

	// Token: 0x170004A4 RID: 1188
	// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x00049FA7 File Offset: 0x000481A7
	// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x00049FAF File Offset: 0x000481AF
	public Player Player { get; set; }

	// Token: 0x170004A5 RID: 1189
	// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00049FB8 File Offset: 0x000481B8
	// (set) Token: 0x06001CDA RID: 7386 RVA: 0x00049FC0 File Offset: 0x000481C0
	public int VoteId { get; set; }

	// Token: 0x170004A6 RID: 1190
	// (get) Token: 0x06001CDB RID: 7387 RVA: 0x00049FC9 File Offset: 0x000481C9
	// (set) Token: 0x06001CDC RID: 7388 RVA: 0x00049FD1 File Offset: 0x000481D1
	public bool InFavour { get; set; }

	// Token: 0x06001CDD RID: 7389 RVA: 0x00049FDC File Offset: 0x000481DC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerVoteCastRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x0004A028 File Offset: 0x00048228
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", VoteId = ");
		builder.Append(this.VoteId.ToString());
		builder.Append(", InFavour = ");
		builder.Append(this.InFavour.ToString());
		return true;
	}

	// Token: 0x06001CDF RID: 7391 RVA: 0x0004A09D File Offset: 0x0004829D
	[CompilerGenerated]
	public static bool operator !=(PlayerVoteCastRequested left, PlayerVoteCastRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001CE0 RID: 7392 RVA: 0x0004A0A9 File Offset: 0x000482A9
	[CompilerGenerated]
	public static bool operator ==(PlayerVoteCastRequested left, PlayerVoteCastRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x0004A0B3 File Offset: 0x000482B3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<VoteId>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<InFavour>k__BackingField);
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x0004A0F3 File Offset: 0x000482F3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerVoteCastRequested && this.Equals((PlayerVoteCastRequested)obj);
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x0004A10C File Offset: 0x0004830C
	[CompilerGenerated]
	public bool Equals(PlayerVoteCastRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<VoteId>k__BackingField, other.<VoteId>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<InFavour>k__BackingField, other.<InFavour>k__BackingField);
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x0004A161 File Offset: 0x00048361
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int VoteId, out bool InFavour)
	{
		Player = this.Player;
		VoteId = this.VoteId;
		InFavour = this.InFavour;
	}
}
