using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000241 RID: 577
public readonly struct GameStateChanged : IEveryoneEvent, IEquatable<GameStateChanged>
{
	// Token: 0x0600120D RID: 4621 RVA: 0x0002AA9F File Offset: 0x00028C9F
	public GameStateChanged(GameState OldGameState, GameState NewGameState)
	{
		this.OldGameState = OldGameState;
		this.NewGameState = NewGameState;
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x0600120E RID: 4622 RVA: 0x0002AAAF File Offset: 0x00028CAF
	// (set) Token: 0x0600120F RID: 4623 RVA: 0x0002AAB7 File Offset: 0x00028CB7
	public GameState OldGameState { get; set; }

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x06001210 RID: 4624 RVA: 0x0002AAC0 File Offset: 0x00028CC0
	// (set) Token: 0x06001211 RID: 4625 RVA: 0x0002AAC8 File Offset: 0x00028CC8
	public GameState NewGameState { get; set; }

	// Token: 0x06001212 RID: 4626 RVA: 0x0002AAD4 File Offset: 0x00028CD4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x0002AB20 File Offset: 0x00028D20
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldGameState = ");
		builder.Append(this.OldGameState.ToString());
		builder.Append(", NewGameState = ");
		builder.Append(this.NewGameState.ToString());
		return true;
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0002AB7C File Offset: 0x00028D7C
	[CompilerGenerated]
	public static bool operator !=(GameStateChanged left, GameStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x0002AB88 File Offset: 0x00028D88
	[CompilerGenerated]
	public static bool operator ==(GameStateChanged left, GameStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x0002AB92 File Offset: 0x00028D92
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<GameState>.Default.GetHashCode(this.<OldGameState>k__BackingField) * -1521134295 + EqualityComparer<GameState>.Default.GetHashCode(this.<NewGameState>k__BackingField);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x0002ABBB File Offset: 0x00028DBB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GameStateChanged && this.Equals((GameStateChanged)obj);
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0002ABD3 File Offset: 0x00028DD3
	[CompilerGenerated]
	public bool Equals(GameStateChanged other)
	{
		return EqualityComparer<GameState>.Default.Equals(this.<OldGameState>k__BackingField, other.<OldGameState>k__BackingField) && EqualityComparer<GameState>.Default.Equals(this.<NewGameState>k__BackingField, other.<NewGameState>k__BackingField);
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0002AC05 File Offset: 0x00028E05
	[CompilerGenerated]
	public void Deconstruct(out GameState OldGameState, out GameState NewGameState)
	{
		OldGameState = this.OldGameState;
		NewGameState = this.NewGameState;
	}
}
