using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003AF RID: 943
public readonly struct PlayerPuckRespawnRequested : IServerEvent, IEquatable<PlayerPuckRespawnRequested>
{
	// Token: 0x06002113 RID: 8467 RVA: 0x0005A2DA File Offset: 0x000584DA
	public PlayerPuckRespawnRequested(Player Player, PuckSpawnLocation Location)
	{
		this.Player = Player;
		this.Location = Location;
	}

	// Token: 0x17000543 RID: 1347
	// (get) Token: 0x06002114 RID: 8468 RVA: 0x0005A2EA File Offset: 0x000584EA
	// (set) Token: 0x06002115 RID: 8469 RVA: 0x0005A2F2 File Offset: 0x000584F2
	public Player Player { get; set; }

	// Token: 0x17000544 RID: 1348
	// (get) Token: 0x06002116 RID: 8470 RVA: 0x0005A2FB File Offset: 0x000584FB
	// (set) Token: 0x06002117 RID: 8471 RVA: 0x0005A303 File Offset: 0x00058503
	public PuckSpawnLocation Location { get; set; }

	// Token: 0x06002118 RID: 8472 RVA: 0x0005A30C File Offset: 0x0005850C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPuckRespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002119 RID: 8473 RVA: 0x0005A358 File Offset: 0x00058558
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Location = ");
		builder.Append(this.Location.ToString());
		return true;
	}

	// Token: 0x0600211A RID: 8474 RVA: 0x0005A3A6 File Offset: 0x000585A6
	[CompilerGenerated]
	public static bool operator !=(PlayerPuckRespawnRequested left, PlayerPuckRespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600211B RID: 8475 RVA: 0x0005A3B2 File Offset: 0x000585B2
	[CompilerGenerated]
	public static bool operator ==(PlayerPuckRespawnRequested left, PlayerPuckRespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600211C RID: 8476 RVA: 0x0005A3BC File Offset: 0x000585BC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PuckSpawnLocation>.Default.GetHashCode(this.<Location>k__BackingField);
	}

	// Token: 0x0600211D RID: 8477 RVA: 0x0005A3E5 File Offset: 0x000585E5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPuckRespawnRequested && this.Equals((PlayerPuckRespawnRequested)obj);
	}

	// Token: 0x0600211E RID: 8478 RVA: 0x0005A3FD File Offset: 0x000585FD
	[CompilerGenerated]
	public bool Equals(PlayerPuckRespawnRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PuckSpawnLocation>.Default.Equals(this.<Location>k__BackingField, other.<Location>k__BackingField);
	}

	// Token: 0x0600211F RID: 8479 RVA: 0x0005A42F File Offset: 0x0005862F
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PuckSpawnLocation Location)
	{
		Player = this.Player;
		Location = this.Location;
	}
}
