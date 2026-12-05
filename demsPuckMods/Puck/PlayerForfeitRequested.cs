using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000342 RID: 834
public readonly struct PlayerForfeitRequested : IServerEvent, IEquatable<PlayerForfeitRequested>
{
	// Token: 0x06001C4D RID: 7245 RVA: 0x0004921E File Offset: 0x0004741E
	public PlayerForfeitRequested(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x06001C4E RID: 7246 RVA: 0x00049227 File Offset: 0x00047427
	// (set) Token: 0x06001C4F RID: 7247 RVA: 0x0004921E File Offset: 0x0004741E
	public Player Player { get; set; }

	// Token: 0x06001C50 RID: 7248 RVA: 0x00049230 File Offset: 0x00047430
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerForfeitRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C51 RID: 7249 RVA: 0x0004927C File Offset: 0x0004747C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001C52 RID: 7250 RVA: 0x00049298 File Offset: 0x00047498
	[CompilerGenerated]
	public static bool operator !=(PlayerForfeitRequested left, PlayerForfeitRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C53 RID: 7251 RVA: 0x000492A4 File Offset: 0x000474A4
	[CompilerGenerated]
	public static bool operator ==(PlayerForfeitRequested left, PlayerForfeitRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C54 RID: 7252 RVA: 0x000492AE File Offset: 0x000474AE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x000492C0 File Offset: 0x000474C0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerForfeitRequested && this.Equals((PlayerForfeitRequested)obj);
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x000492D8 File Offset: 0x000474D8
	[CompilerGenerated]
	public bool Equals(PlayerForfeitRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x000492F0 File Offset: 0x000474F0
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
