using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000347 RID: 839
public readonly struct PlayerPositionSelectRequested : IServerEvent, IEquatable<PlayerPositionSelectRequested>
{
	// Token: 0x06001C8C RID: 7308 RVA: 0x00049880 File Offset: 0x00047A80
	public PlayerPositionSelectRequested(Player Player)
	{
		this.Player = Player;
	}

	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x06001C8D RID: 7309 RVA: 0x00049889 File Offset: 0x00047A89
	// (set) Token: 0x06001C8E RID: 7310 RVA: 0x00049880 File Offset: 0x00047A80
	public Player Player { get; set; }

	// Token: 0x06001C8F RID: 7311 RVA: 0x00049894 File Offset: 0x00047A94
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPositionSelectRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C90 RID: 7312 RVA: 0x000498E0 File Offset: 0x00047AE0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		return true;
	}

	// Token: 0x06001C91 RID: 7313 RVA: 0x000498FC File Offset: 0x00047AFC
	[CompilerGenerated]
	public static bool operator !=(PlayerPositionSelectRequested left, PlayerPositionSelectRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C92 RID: 7314 RVA: 0x00049908 File Offset: 0x00047B08
	[CompilerGenerated]
	public static bool operator ==(PlayerPositionSelectRequested left, PlayerPositionSelectRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C93 RID: 7315 RVA: 0x00049912 File Offset: 0x00047B12
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField);
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x00049924 File Offset: 0x00047B24
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerPositionSelectRequested && this.Equals((PlayerPositionSelectRequested)obj);
	}

	// Token: 0x06001C95 RID: 7317 RVA: 0x0004993C File Offset: 0x00047B3C
	[CompilerGenerated]
	public bool Equals(PlayerPositionSelectRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField);
	}

	// Token: 0x06001C96 RID: 7318 RVA: 0x00049954 File Offset: 0x00047B54
	[CompilerGenerated]
	public void Deconstruct(out Player Player)
	{
		Player = this.Player;
	}
}
