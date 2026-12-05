using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000330 RID: 816
public readonly struct PlayerGoalsAgainstChanged : IEveryoneEvent, IEquatable<PlayerGoalsAgainstChanged>
{
	// Token: 0x06001B37 RID: 6967 RVA: 0x00046E37 File Offset: 0x00045037
	public PlayerGoalsAgainstChanged(Player Player, int OldGoalsAgainst, int NewGoalsAgainst)
	{
		this.Player = Player;
		this.OldGoalsAgainst = OldGoalsAgainst;
		this.NewGoalsAgainst = NewGoalsAgainst;
	}

	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06001B38 RID: 6968 RVA: 0x00046E4E File Offset: 0x0004504E
	// (set) Token: 0x06001B39 RID: 6969 RVA: 0x00046E56 File Offset: 0x00045056
	public Player Player { get; set; }

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06001B3A RID: 6970 RVA: 0x00046E5F File Offset: 0x0004505F
	// (set) Token: 0x06001B3B RID: 6971 RVA: 0x00046E67 File Offset: 0x00045067
	public int OldGoalsAgainst { get; set; }

	// Token: 0x17000459 RID: 1113
	// (get) Token: 0x06001B3C RID: 6972 RVA: 0x00046E70 File Offset: 0x00045070
	// (set) Token: 0x06001B3D RID: 6973 RVA: 0x00046E78 File Offset: 0x00045078
	public int NewGoalsAgainst { get; set; }

	// Token: 0x06001B3E RID: 6974 RVA: 0x00046E84 File Offset: 0x00045084
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerGoalsAgainstChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001B3F RID: 6975 RVA: 0x00046ED0 File Offset: 0x000450D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldGoalsAgainst = ");
		builder.Append(this.OldGoalsAgainst.ToString());
		builder.Append(", NewGoalsAgainst = ");
		builder.Append(this.NewGoalsAgainst.ToString());
		return true;
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x00046F45 File Offset: 0x00045145
	[CompilerGenerated]
	public static bool operator !=(PlayerGoalsAgainstChanged left, PlayerGoalsAgainstChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x00046F51 File Offset: 0x00045151
	[CompilerGenerated]
	public static bool operator ==(PlayerGoalsAgainstChanged left, PlayerGoalsAgainstChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001B42 RID: 6978 RVA: 0x00046F5B File Offset: 0x0004515B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<OldGoalsAgainst>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewGoalsAgainst>k__BackingField);
	}

	// Token: 0x06001B43 RID: 6979 RVA: 0x00046F9B File Offset: 0x0004519B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerGoalsAgainstChanged && this.Equals((PlayerGoalsAgainstChanged)obj);
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x00046FB4 File Offset: 0x000451B4
	[CompilerGenerated]
	public bool Equals(PlayerGoalsAgainstChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<OldGoalsAgainst>k__BackingField, other.<OldGoalsAgainst>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewGoalsAgainst>k__BackingField, other.<NewGoalsAgainst>k__BackingField);
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x00047009 File Offset: 0x00045209
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out int OldGoalsAgainst, out int NewGoalsAgainst)
	{
		Player = this.Player;
		OldGoalsAgainst = this.OldGoalsAgainst;
		NewGoalsAgainst = this.NewGoalsAgainst;
	}
}
