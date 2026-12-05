using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200038B RID: 907
public readonly struct PlayerOwnPropSpawnRequested : IServerEvent, IEquatable<PlayerOwnPropSpawnRequested>
{
	// Token: 0x06001FB9 RID: 8121 RVA: 0x00055D07 File Offset: 0x00053F07
	public PlayerOwnPropSpawnRequested(Player Player, PropType Type)
	{
		this.Player = Player;
		this.Type = Type;
	}

	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x06001FBA RID: 8122 RVA: 0x00055D17 File Offset: 0x00053F17
	// (set) Token: 0x06001FBB RID: 8123 RVA: 0x00055D1F File Offset: 0x00053F1F
	public Player Player { get; set; }

	// Token: 0x17000504 RID: 1284
	// (get) Token: 0x06001FBC RID: 8124 RVA: 0x00055D28 File Offset: 0x00053F28
	// (set) Token: 0x06001FBD RID: 8125 RVA: 0x00055D30 File Offset: 0x00053F30
	public PropType Type { get; set; }

	// Token: 0x06001FBE RID: 8126 RVA: 0x00055D3C File Offset: 0x00053F3C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerOwnPropSpawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x00055D88 File Offset: 0x00053F88
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Type = ");
		builder.Append(this.Type.ToString());
		return true;
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x00055DD6 File Offset: 0x00053FD6
	[CompilerGenerated]
	public static bool operator !=(PlayerOwnPropSpawnRequested left, PlayerOwnPropSpawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001FC1 RID: 8129 RVA: 0x00055DE2 File Offset: 0x00053FE2
	[CompilerGenerated]
	public static bool operator ==(PlayerOwnPropSpawnRequested left, PlayerOwnPropSpawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x00055DEC File Offset: 0x00053FEC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PropType>.Default.GetHashCode(this.<Type>k__BackingField);
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x00055E15 File Offset: 0x00054015
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerOwnPropSpawnRequested && this.Equals((PlayerOwnPropSpawnRequested)obj);
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x00055E2D File Offset: 0x0005402D
	[CompilerGenerated]
	public bool Equals(PlayerOwnPropSpawnRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PropType>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField);
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x00055E5F File Offset: 0x0005405F
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PropType Type)
	{
		Player = this.Player;
		Type = this.Type;
	}
}
