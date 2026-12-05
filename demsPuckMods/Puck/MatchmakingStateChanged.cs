using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000C0 RID: 192
public readonly struct MatchmakingStateChanged : IEquatable<MatchmakingStateChanged>
{
	// Token: 0x0600062E RID: 1582 RVA: 0x0000EBF3 File Offset: 0x0000CDF3
	public MatchmakingStateChanged(MatchmakingState OldMatchmakingState, MatchmakingState NewMatchmakingState)
	{
		this.OldMatchmakingState = OldMatchmakingState;
		this.NewMatchmakingState = NewMatchmakingState;
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000EC03 File Offset: 0x0000CE03
	// (set) Token: 0x06000630 RID: 1584 RVA: 0x0000EC0B File Offset: 0x0000CE0B
	public MatchmakingState OldMatchmakingState { get; set; }

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000EC14 File Offset: 0x0000CE14
	// (set) Token: 0x06000632 RID: 1586 RVA: 0x0000EC1C File Offset: 0x0000CE1C
	public MatchmakingState NewMatchmakingState { get; set; }

	// Token: 0x06000633 RID: 1587 RVA: 0x0000EC28 File Offset: 0x0000CE28
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchmakingStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x0000EC74 File Offset: 0x0000CE74
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldMatchmakingState = ");
		builder.Append(this.OldMatchmakingState.ToString());
		builder.Append(", NewMatchmakingState = ");
		builder.Append(this.NewMatchmakingState.ToString());
		return true;
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0000ECD0 File Offset: 0x0000CED0
	[CompilerGenerated]
	public static bool operator !=(MatchmakingStateChanged left, MatchmakingStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x0000ECDC File Offset: 0x0000CEDC
	[CompilerGenerated]
	public static bool operator ==(MatchmakingStateChanged left, MatchmakingStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0000ECE6 File Offset: 0x0000CEE6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MatchmakingState>.Default.GetHashCode(this.<OldMatchmakingState>k__BackingField) * -1521134295 + EqualityComparer<MatchmakingState>.Default.GetHashCode(this.<NewMatchmakingState>k__BackingField);
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x0000ED0F File Offset: 0x0000CF0F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MatchmakingStateChanged && this.Equals((MatchmakingStateChanged)obj);
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x0000ED27 File Offset: 0x0000CF27
	[CompilerGenerated]
	public bool Equals(MatchmakingStateChanged other)
	{
		return EqualityComparer<MatchmakingState>.Default.Equals(this.<OldMatchmakingState>k__BackingField, other.<OldMatchmakingState>k__BackingField) && EqualityComparer<MatchmakingState>.Default.Equals(this.<NewMatchmakingState>k__BackingField, other.<NewMatchmakingState>k__BackingField);
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x0000ED59 File Offset: 0x0000CF59
	[CompilerGenerated]
	public void Deconstruct(out MatchmakingState OldMatchmakingState, out MatchmakingState NewMatchmakingState)
	{
		OldMatchmakingState = this.OldMatchmakingState;
		NewMatchmakingState = this.NewMatchmakingState;
	}
}
