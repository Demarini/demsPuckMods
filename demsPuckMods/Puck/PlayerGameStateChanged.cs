using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200032E RID: 814
public readonly struct PlayerGameStateChanged : IEveryoneEvent, IEquatable<PlayerGameStateChanged>
{
	// Token: 0x06001B19 RID: 6937 RVA: 0x00046A5A File Offset: 0x00044C5A
	public PlayerGameStateChanged(Player Player, PlayerGameState OldGameState, PlayerGameState NewGameState)
	{
		this.Player = Player;
		this.OldGameState = OldGameState;
		this.NewGameState = NewGameState;
	}

	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x06001B1A RID: 6938 RVA: 0x00046A71 File Offset: 0x00044C71
	// (set) Token: 0x06001B1B RID: 6939 RVA: 0x00046A79 File Offset: 0x00044C79
	public Player Player { get; set; }

	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x06001B1C RID: 6940 RVA: 0x00046A82 File Offset: 0x00044C82
	// (set) Token: 0x06001B1D RID: 6941 RVA: 0x00046A8A File Offset: 0x00044C8A
	public PlayerGameState OldGameState { get; set; }

	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x06001B1E RID: 6942 RVA: 0x00046A93 File Offset: 0x00044C93
	// (set) Token: 0x06001B1F RID: 6943 RVA: 0x00046A9B File Offset: 0x00044C9B
	public PlayerGameState NewGameState { get; set; }

	// Token: 0x06001B20 RID: 6944 RVA: 0x00046AA4 File Offset: 0x00044CA4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGameStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B21 RID: 6945 RVA: 0x00046AF0 File Offset: 0x00044CF0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldGameState = ");
		builder.Append(this.OldGameState.ToString());
		builder.Append(", NewGameState = ");
		builder.Append(this.NewGameState.ToString());
		return true;
	}

	// Token: 0x06001B22 RID: 6946 RVA: 0x00046B65 File Offset: 0x00044D65
	[CompilerGenerated]
	public static bool operator !=(PlayerGameStateChanged left, PlayerGameStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B23 RID: 6947 RVA: 0x00046B71 File Offset: 0x00044D71
	[CompilerGenerated]
	public static bool operator ==(PlayerGameStateChanged left, PlayerGameStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B24 RID: 6948 RVA: 0x00046B7B File Offset: 0x00044D7B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerGameState>.Default.GetHashCode(this.<OldGameState>k__BackingField)) * -1521134295 + EqualityComparer<PlayerGameState>.Default.GetHashCode(this.<NewGameState>k__BackingField);
	}

	// Token: 0x06001B25 RID: 6949 RVA: 0x00046BBB File Offset: 0x00044DBB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGameStateChanged && this.Equals((PlayerGameStateChanged)obj);
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x00046BD4 File Offset: 0x00044DD4
	[CompilerGenerated]
	public bool Equals(PlayerGameStateChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerGameState>.Default.Equals(this.<OldGameState>k__BackingField, other.<OldGameState>k__BackingField) && EqualityComparer<PlayerGameState>.Default.Equals(this.<NewGameState>k__BackingField, other.<NewGameState>k__BackingField);
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x00046C29 File Offset: 0x00044E29
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerGameState OldGameState, out PlayerGameState NewGameState)
	{
		Player = this.Player;
		OldGameState = this.OldGameState;
		NewGameState = this.NewGameState;
	}
}
