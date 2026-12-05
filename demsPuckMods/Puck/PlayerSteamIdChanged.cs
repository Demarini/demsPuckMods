using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Collections;

// Token: 0x0200033E RID: 830
public readonly struct PlayerSteamIdChanged : IEveryoneEvent, IEquatable<PlayerSteamIdChanged>
{
	// Token: 0x06001C19 RID: 7193 RVA: 0x00048C7F File Offset: 0x00046E7F
	public PlayerSteamIdChanged(Player Player, FixedString32Bytes OldSteamId, FixedString32Bytes NewSteamId)
	{
		this.Player = Player;
		this.OldSteamId = OldSteamId;
		this.NewSteamId = NewSteamId;
	}

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x06001C1A RID: 7194 RVA: 0x00048C96 File Offset: 0x00046E96
	// (set) Token: 0x06001C1B RID: 7195 RVA: 0x00048C9E File Offset: 0x00046E9E
	public Player Player { get; set; }

	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x06001C1C RID: 7196 RVA: 0x00048CA7 File Offset: 0x00046EA7
	// (set) Token: 0x06001C1D RID: 7197 RVA: 0x00048CAF File Offset: 0x00046EAF
	public FixedString32Bytes OldSteamId { get; set; }

	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x06001C1E RID: 7198 RVA: 0x00048CB8 File Offset: 0x00046EB8
	// (set) Token: 0x06001C1F RID: 7199 RVA: 0x00048CC0 File Offset: 0x00046EC0
	public FixedString32Bytes NewSteamId { get; set; }

	// Token: 0x06001C20 RID: 7200 RVA: 0x00048CCC File Offset: 0x00046ECC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSteamIdChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x00048D18 File Offset: 0x00046F18
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldSteamId = ");
		builder.Append(this.OldSteamId.ToString());
		builder.Append(", NewSteamId = ");
		builder.Append(this.NewSteamId.ToString());
		return true;
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x00048D8D File Offset: 0x00046F8D
	[CompilerGenerated]
	public static bool operator !=(PlayerSteamIdChanged left, PlayerSteamIdChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001C23 RID: 7203 RVA: 0x00048D99 File Offset: 0x00046F99
	[CompilerGenerated]
	public static bool operator ==(PlayerSteamIdChanged left, PlayerSteamIdChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C24 RID: 7204 RVA: 0x00048DA3 File Offset: 0x00046FA3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<FixedString32Bytes>.Default.GetHashCode(this.<OldSteamId>k__BackingField)) * -1521134295 + EqualityComparer<FixedString32Bytes>.Default.GetHashCode(this.<NewSteamId>k__BackingField);
	}

	// Token: 0x06001C25 RID: 7205 RVA: 0x00048DE3 File Offset: 0x00046FE3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSteamIdChanged && this.Equals((PlayerSteamIdChanged)obj);
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x00048DFC File Offset: 0x00046FFC
	[CompilerGenerated]
	public bool Equals(PlayerSteamIdChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<FixedString32Bytes>.Default.Equals(this.<OldSteamId>k__BackingField, other.<OldSteamId>k__BackingField) && EqualityComparer<FixedString32Bytes>.Default.Equals(this.<NewSteamId>k__BackingField, other.<NewSteamId>k__BackingField);
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x00048E51 File Offset: 0x00047051
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out FixedString32Bytes OldSteamId, out FixedString32Bytes NewSteamId)
	{
		Player = this.Player;
		OldSteamId = this.OldSteamId;
		NewSteamId = this.NewSteamId;
	}
}
