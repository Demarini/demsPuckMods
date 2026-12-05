using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000346 RID: 838
public readonly struct PlayerPositionClaimRequested : IServerEvent, IEquatable<PlayerPositionClaimRequested>
{
	// Token: 0x06001C7F RID: 7295 RVA: 0x00049731 File Offset: 0x00047931
	public PlayerPositionClaimRequested(Player Player, PlayerPosition PlayerPosition)
	{
		this.Player = Player;
		this.PlayerPosition = PlayerPosition;
	}

	// Token: 0x17000498 RID: 1176
	// (get) Token: 0x06001C80 RID: 7296 RVA: 0x00049741 File Offset: 0x00047941
	// (set) Token: 0x06001C81 RID: 7297 RVA: 0x00049749 File Offset: 0x00047949
	public Player Player { get; set; }

	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x06001C82 RID: 7298 RVA: 0x00049752 File Offset: 0x00047952
	// (set) Token: 0x06001C83 RID: 7299 RVA: 0x0004975A File Offset: 0x0004795A
	public PlayerPosition PlayerPosition { get; set; }

	// Token: 0x06001C84 RID: 7300 RVA: 0x00049764 File Offset: 0x00047964
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPositionClaimRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C85 RID: 7301 RVA: 0x000497B0 File Offset: 0x000479B0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", PlayerPosition = ");
		builder.Append(this.PlayerPosition);
		return true;
	}

	// Token: 0x06001C86 RID: 7302 RVA: 0x000497E5 File Offset: 0x000479E5
	[CompilerGenerated]
	public static bool operator !=(PlayerPositionClaimRequested left, PlayerPositionClaimRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C87 RID: 7303 RVA: 0x000497F1 File Offset: 0x000479F1
	[CompilerGenerated]
	public static bool operator ==(PlayerPositionClaimRequested left, PlayerPositionClaimRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C88 RID: 7304 RVA: 0x000497FB File Offset: 0x000479FB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001C89 RID: 7305 RVA: 0x00049824 File Offset: 0x00047A24
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPositionClaimRequested && this.Equals((PlayerPositionClaimRequested)obj);
	}

	// Token: 0x06001C8A RID: 7306 RVA: 0x0004983C File Offset: 0x00047A3C
	[CompilerGenerated]
	public bool Equals(PlayerPositionClaimRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerPosition>.Default.Equals(this.<PlayerPosition>k__BackingField, other.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001C8B RID: 7307 RVA: 0x0004986E File Offset: 0x00047A6E
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerPosition PlayerPosition)
	{
		Player = this.Player;
		PlayerPosition = this.PlayerPosition;
	}
}
