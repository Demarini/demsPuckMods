using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000CB RID: 203
public readonly struct PlayerStateChanged : IEquatable<PlayerStateChanged>
{
	// Token: 0x060006BB RID: 1723 RVA: 0x0000FABC File Offset: 0x0000DCBC
	public PlayerStateChanged(PlayerState OldPlayerState, PlayerState NewPlayerState)
	{
		this.OldPlayerState = OldPlayerState;
		this.NewPlayerState = NewPlayerState;
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x060006BC RID: 1724 RVA: 0x0000FACC File Offset: 0x0000DCCC
	// (set) Token: 0x060006BD RID: 1725 RVA: 0x0000FAD4 File Offset: 0x0000DCD4
	public PlayerState OldPlayerState { get; set; }

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x060006BE RID: 1726 RVA: 0x0000FADD File Offset: 0x0000DCDD
	// (set) Token: 0x060006BF RID: 1727 RVA: 0x0000FAE5 File Offset: 0x0000DCE5
	public PlayerState NewPlayerState { get; set; }

	// Token: 0x060006C0 RID: 1728 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x0000FB3C File Offset: 0x0000DD3C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerState = ");
		builder.Append(this.OldPlayerState.ToString());
		builder.Append(", NewPlayerState = ");
		builder.Append(this.NewPlayerState.ToString());
		return true;
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x0000FB98 File Offset: 0x0000DD98
	[CompilerGenerated]
	public static bool operator !=(PlayerStateChanged left, PlayerStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x0000FBA4 File Offset: 0x0000DDA4
	[CompilerGenerated]
	public static bool operator ==(PlayerStateChanged left, PlayerStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0000FBAE File Offset: 0x0000DDAE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerState>.Default.GetHashCode(this.<OldPlayerState>k__BackingField) * -1521134295 + EqualityComparer<PlayerState>.Default.GetHashCode(this.<NewPlayerState>k__BackingField);
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x0000FBD7 File Offset: 0x0000DDD7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerStateChanged && this.Equals((PlayerStateChanged)obj);
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x0000FBEF File Offset: 0x0000DDEF
	[CompilerGenerated]
	public bool Equals(PlayerStateChanged other)
	{
		return EqualityComparer<PlayerState>.Default.Equals(this.<OldPlayerState>k__BackingField, other.<OldPlayerState>k__BackingField) && EqualityComparer<PlayerState>.Default.Equals(this.<NewPlayerState>k__BackingField, other.<NewPlayerState>k__BackingField);
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x0000FC21 File Offset: 0x0000DE21
	[CompilerGenerated]
	public void Deconstruct(out PlayerState OldPlayerState, out PlayerState NewPlayerState)
	{
		OldPlayerState = this.OldPlayerState;
		NewPlayerState = this.NewPlayerState;
	}
}
