using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200038C RID: 908
public readonly struct PlayerOwnPropDespawnRequested : IServerEvent, IEquatable<PlayerOwnPropDespawnRequested>
{
	// Token: 0x06001FC6 RID: 8134 RVA: 0x00055E71 File Offset: 0x00054071
	public PlayerOwnPropDespawnRequested(Player Player, Prop Prop)
	{
		this.Player = Player;
		this.Prop = Prop;
	}

	// Token: 0x17000505 RID: 1285
	// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x00055E81 File Offset: 0x00054081
	// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x00055E89 File Offset: 0x00054089
	public Player Player { get; set; }

	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x00055E92 File Offset: 0x00054092
	// (set) Token: 0x06001FCA RID: 8138 RVA: 0x00055E9A File Offset: 0x0005409A
	public Prop Prop { get; set; }

	// Token: 0x06001FCB RID: 8139 RVA: 0x00055EA4 File Offset: 0x000540A4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerOwnPropDespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x00055EF0 File Offset: 0x000540F0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Prop = ");
		builder.Append(this.Prop);
		return true;
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x00055F25 File Offset: 0x00054125
	[CompilerGenerated]
	public static bool operator !=(PlayerOwnPropDespawnRequested left, PlayerOwnPropDespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x00055F31 File Offset: 0x00054131
	[CompilerGenerated]
	public static bool operator ==(PlayerOwnPropDespawnRequested left, PlayerOwnPropDespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FCF RID: 8143 RVA: 0x00055F3B File Offset: 0x0005413B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<Prop>.Default.GetHashCode(this.<Prop>k__BackingField);
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x00055F64 File Offset: 0x00054164
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerOwnPropDespawnRequested && this.Equals((PlayerOwnPropDespawnRequested)obj);
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x00055F7C File Offset: 0x0005417C
	[CompilerGenerated]
	public bool Equals(PlayerOwnPropDespawnRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<Prop>.Default.Equals(this.<Prop>k__BackingField, other.<Prop>k__BackingField);
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x00055FAE File Offset: 0x000541AE
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out Prop Prop)
	{
		Player = this.Player;
		Prop = this.Prop;
	}
}
