using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Collections;

// Token: 0x0200033F RID: 831
public readonly struct PlayerUsernameChanged : IEveryoneEvent, IEquatable<PlayerUsernameChanged>
{
	// Token: 0x06001C28 RID: 7208 RVA: 0x00048E73 File Offset: 0x00047073
	public PlayerUsernameChanged(Player Player, FixedString32Bytes OldUsername, FixedString32Bytes NewUsername)
	{
		this.Player = Player;
		this.OldUsername = OldUsername;
		this.NewUsername = NewUsername;
	}

	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x06001C29 RID: 7209 RVA: 0x00048E8A File Offset: 0x0004708A
	// (set) Token: 0x06001C2A RID: 7210 RVA: 0x00048E92 File Offset: 0x00047092
	public Player Player { get; set; }

	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x06001C2B RID: 7211 RVA: 0x00048E9B File Offset: 0x0004709B
	// (set) Token: 0x06001C2C RID: 7212 RVA: 0x00048EA3 File Offset: 0x000470A3
	public FixedString32Bytes OldUsername { get; set; }

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x06001C2D RID: 7213 RVA: 0x00048EAC File Offset: 0x000470AC
	// (set) Token: 0x06001C2E RID: 7214 RVA: 0x00048EB4 File Offset: 0x000470B4
	public FixedString32Bytes NewUsername { get; set; }

	// Token: 0x06001C2F RID: 7215 RVA: 0x00048EC0 File Offset: 0x000470C0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerUsernameChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x00048F0C File Offset: 0x0004710C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldUsername = ");
		builder.Append(this.OldUsername.ToString());
		builder.Append(", NewUsername = ");
		builder.Append(this.NewUsername.ToString());
		return true;
	}

	// Token: 0x06001C31 RID: 7217 RVA: 0x00048F81 File Offset: 0x00047181
	[CompilerGenerated]
	public static bool operator !=(PlayerUsernameChanged left, PlayerUsernameChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001C32 RID: 7218 RVA: 0x00048F8D File Offset: 0x0004718D
	[CompilerGenerated]
	public static bool operator ==(PlayerUsernameChanged left, PlayerUsernameChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x00048F97 File Offset: 0x00047197
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<FixedString32Bytes>.Default.GetHashCode(this.<OldUsername>k__BackingField)) * -1521134295 + EqualityComparer<FixedString32Bytes>.Default.GetHashCode(this.<NewUsername>k__BackingField);
	}

	// Token: 0x06001C34 RID: 7220 RVA: 0x00048FD7 File Offset: 0x000471D7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerUsernameChanged && this.Equals((PlayerUsernameChanged)obj);
	}

	// Token: 0x06001C35 RID: 7221 RVA: 0x00048FF0 File Offset: 0x000471F0
	[CompilerGenerated]
	public bool Equals(PlayerUsernameChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<FixedString32Bytes>.Default.Equals(this.<OldUsername>k__BackingField, other.<OldUsername>k__BackingField) && EqualityComparer<FixedString32Bytes>.Default.Equals(this.<NewUsername>k__BackingField, other.<NewUsername>k__BackingField);
	}

	// Token: 0x06001C36 RID: 7222 RVA: 0x00049045 File Offset: 0x00047245
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out FixedString32Bytes OldUsername, out FixedString32Bytes NewUsername)
	{
		Player = this.Player;
		OldUsername = this.OldUsername;
		NewUsername = this.NewUsername;
	}
}
