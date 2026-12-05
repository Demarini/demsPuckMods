using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200038D RID: 909
public readonly struct PlayerOwnPropKindDespawnRequested : IServerEvent, IEquatable<PlayerOwnPropKindDespawnRequested>
{
	// Token: 0x06001FD3 RID: 8147 RVA: 0x00055FC0 File Offset: 0x000541C0
	public PlayerOwnPropKindDespawnRequested(Player Player, PropType Type)
	{
		this.Player = Player;
		this.Type = Type;
	}

	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x00055FD0 File Offset: 0x000541D0
	// (set) Token: 0x06001FD5 RID: 8149 RVA: 0x00055FD8 File Offset: 0x000541D8
	public Player Player { get; set; }

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x00055FE1 File Offset: 0x000541E1
	// (set) Token: 0x06001FD7 RID: 8151 RVA: 0x00055FE9 File Offset: 0x000541E9
	public PropType Type { get; set; }

	// Token: 0x06001FD8 RID: 8152 RVA: 0x00055FF4 File Offset: 0x000541F4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerOwnPropKindDespawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x00056040 File Offset: 0x00054240
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Type = ");
		builder.Append(this.Type.ToString());
		return true;
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x0005608E File Offset: 0x0005428E
	[CompilerGenerated]
	public static bool operator !=(PlayerOwnPropKindDespawnRequested left, PlayerOwnPropKindDespawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x0005609A File Offset: 0x0005429A
	[CompilerGenerated]
	public static bool operator ==(PlayerOwnPropKindDespawnRequested left, PlayerOwnPropKindDespawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x000560A4 File Offset: 0x000542A4
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PropType>.Default.GetHashCode(this.<Type>k__BackingField);
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x000560CD File Offset: 0x000542CD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerOwnPropKindDespawnRequested && this.Equals((PlayerOwnPropKindDespawnRequested)obj);
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x000560E5 File Offset: 0x000542E5
	[CompilerGenerated]
	public bool Equals(PlayerOwnPropKindDespawnRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PropType>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField);
	}

	// Token: 0x06001FDF RID: 8159 RVA: 0x00056117 File Offset: 0x00054317
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PropType Type)
	{
		Player = this.Player;
		Type = this.Type;
	}
}
