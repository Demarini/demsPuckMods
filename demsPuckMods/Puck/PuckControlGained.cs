using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B0 RID: 944
public readonly struct PuckControlGained : IServerEvent, IEquatable<PuckControlGained>
{
	// Token: 0x06002120 RID: 8480 RVA: 0x0005A441 File Offset: 0x00058641
	public PuckControlGained(Puck Puck, Player Player)
	{
		this.Puck = Puck;
		this.Player = Player;
	}

	// Token: 0x17000545 RID: 1349
	// (get) Token: 0x06002121 RID: 8481 RVA: 0x0005A451 File Offset: 0x00058651
	// (set) Token: 0x06002122 RID: 8482 RVA: 0x0005A459 File Offset: 0x00058659
	public Puck Puck { get; set; }

	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x06002123 RID: 8483 RVA: 0x0005A462 File Offset: 0x00058662
	// (set) Token: 0x06002124 RID: 8484 RVA: 0x0005A46A File Offset: 0x0005866A
	public Player Player { get; set; }

	// Token: 0x06002125 RID: 8485 RVA: 0x0005A474 File Offset: 0x00058674
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckControlGained");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002126 RID: 8486 RVA: 0x0005A4C0 File Offset: 0x000586C0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		builder.Append(", Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06002127 RID: 8487 RVA: 0x0005A4F5 File Offset: 0x000586F5
	[CompilerGenerated]
	public static bool operator !=(PuckControlGained left, PuckControlGained right)
	{
		return !(left == right);
	}

	// Token: 0x06002128 RID: 8488 RVA: 0x0005A501 File Offset: 0x00058701
	[CompilerGenerated]
	public static bool operator ==(PuckControlGained left, PuckControlGained right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002129 RID: 8489 RVA: 0x0005A50B File Offset: 0x0005870B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x0600212A RID: 8490 RVA: 0x0005A534 File Offset: 0x00058734
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckControlGained && this.Equals((PuckControlGained)obj);
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x0005A54C File Offset: 0x0005874C
	[CompilerGenerated]
	public bool Equals(PuckControlGained other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x0600212C RID: 8492 RVA: 0x0005A57E File Offset: 0x0005877E
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck, out Player Player)
	{
		Puck = this.Puck;
		Player = this.Player;
	}
}
