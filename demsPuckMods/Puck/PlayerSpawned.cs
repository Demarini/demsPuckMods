using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200033C RID: 828
public readonly struct PlayerSpawned : IEveryoneEvent, IEquatable<PlayerSpawned>
{
	// Token: 0x06001BE3 RID: 7139 RVA: 0x000482EB File Offset: 0x000464EB
	public PlayerSpawned(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x000482F4 File Offset: 0x000464F4
	// (set) Token: 0x06001BE5 RID: 7141 RVA: 0x000482EB File Offset: 0x000464EB
	public Player Player { get; set; }

	// Token: 0x06001BE6 RID: 7142 RVA: 0x000482FC File Offset: 0x000464FC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001BE7 RID: 7143 RVA: 0x00048348 File Offset: 0x00046548
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x00048364 File Offset: 0x00046564
	[CompilerGenerated]
	public static bool operator !=(PlayerSpawned left, PlayerSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x00048370 File Offset: 0x00046570
	[CompilerGenerated]
	public static bool operator ==(PlayerSpawned left, PlayerSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x0004837A File Offset: 0x0004657A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x0004838C File Offset: 0x0004658C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSpawned && this.Equals((PlayerSpawned)obj);
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x000483A4 File Offset: 0x000465A4
	[CompilerGenerated]
	public bool Equals(PlayerSpawned other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000483BC File Offset: 0x000465BC
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
