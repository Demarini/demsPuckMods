using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004BF RID: 1215
public readonly struct GameLobbyJoinRequested : IEquatable<GameLobbyJoinRequested>
{
	// Token: 0x06002C4B RID: 11339 RVA: 0x00073E3D File Offset: 0x0007203D
	public GameLobbyJoinRequested(string LobbyId)
	{
		this.LobbyId = LobbyId;
	}

	// Token: 0x170006C7 RID: 1735
	// (get) Token: 0x06002C4C RID: 11340 RVA: 0x00073E46 File Offset: 0x00072046
	// (set) Token: 0x06002C4D RID: 11341 RVA: 0x00073E3D File Offset: 0x0007203D
	public string LobbyId { get; set; }

	// Token: 0x06002C4E RID: 11342 RVA: 0x00073E50 File Offset: 0x00072050
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameLobbyJoinRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x00073E9C File Offset: 0x0007209C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LobbyId = ");
		builder.Append(this.LobbyId);
		return true;
	}

	// Token: 0x06002C50 RID: 11344 RVA: 0x00073EB8 File Offset: 0x000720B8
	[CompilerGenerated]
	public static bool operator !=(GameLobbyJoinRequested left, GameLobbyJoinRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002C51 RID: 11345 RVA: 0x00073EC4 File Offset: 0x000720C4
	[CompilerGenerated]
	public static bool operator ==(GameLobbyJoinRequested left, GameLobbyJoinRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C52 RID: 11346 RVA: 0x00073ECE File Offset: 0x000720CE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<LobbyId>k__BackingField);
	}

	// Token: 0x06002C53 RID: 11347 RVA: 0x00073EE0 File Offset: 0x000720E0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GameLobbyJoinRequested && this.Equals((GameLobbyJoinRequested)obj);
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x00073EF8 File Offset: 0x000720F8
	[CompilerGenerated]
	public bool Equals(GameLobbyJoinRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LobbyId>k__BackingField, other.<LobbyId>k__BackingField);
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x00073F10 File Offset: 0x00072110
	[CompilerGenerated]
	public void Deconstruct(out string LobbyId)
	{
		LobbyId = this.LobbyId;
	}
}
