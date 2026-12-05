using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000CC RID: 204
public readonly struct PlayerStatisticsChanged : IEquatable<PlayerStatisticsChanged>
{
	// Token: 0x060006C8 RID: 1736 RVA: 0x0000FC3B File Offset: 0x0000DE3B
	public PlayerStatisticsChanged(PlayerStatistics OldPlayerStatistics, PlayerStatistics NewPlayerStatistics)
	{
		this.OldPlayerStatistics = OldPlayerStatistics;
		this.NewPlayerStatistics = NewPlayerStatistics;
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0000FC4B File Offset: 0x0000DE4B
	// (set) Token: 0x060006CA RID: 1738 RVA: 0x0000FC53 File Offset: 0x0000DE53
	public PlayerStatistics OldPlayerStatistics { get; set; }

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x060006CB RID: 1739 RVA: 0x0000FC5C File Offset: 0x0000DE5C
	// (set) Token: 0x060006CC RID: 1740 RVA: 0x0000FC64 File Offset: 0x0000DE64
	public PlayerStatistics NewPlayerStatistics { get; set; }

	// Token: 0x060006CD RID: 1741 RVA: 0x0000FC70 File Offset: 0x0000DE70
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerStatisticsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x0000FCBC File Offset: 0x0000DEBC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPlayerStatistics = ");
		builder.Append(this.OldPlayerStatistics);
		builder.Append(", NewPlayerStatistics = ");
		builder.Append(this.NewPlayerStatistics);
		return true;
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0000FCF1 File Offset: 0x0000DEF1
	[CompilerGenerated]
	public static bool operator !=(PlayerStatisticsChanged left, PlayerStatisticsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0000FCFD File Offset: 0x0000DEFD
	[CompilerGenerated]
	public static bool operator ==(PlayerStatisticsChanged left, PlayerStatisticsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0000FD07 File Offset: 0x0000DF07
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerStatistics>.Default.GetHashCode(this.<OldPlayerStatistics>k__BackingField) * -1521134295 + EqualityComparer<PlayerStatistics>.Default.GetHashCode(this.<NewPlayerStatistics>k__BackingField);
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0000FD30 File Offset: 0x0000DF30
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerStatisticsChanged && this.Equals((PlayerStatisticsChanged)obj);
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x0000FD48 File Offset: 0x0000DF48
	[CompilerGenerated]
	public bool Equals(PlayerStatisticsChanged other)
	{
		return EqualityComparer<PlayerStatistics>.Default.Equals(this.<OldPlayerStatistics>k__BackingField, other.<OldPlayerStatistics>k__BackingField) && EqualityComparer<PlayerStatistics>.Default.Equals(this.<NewPlayerStatistics>k__BackingField, other.<NewPlayerStatistics>k__BackingField);
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x0000FD7A File Offset: 0x0000DF7A
	[CompilerGenerated]
	public void Deconstruct(out PlayerStatistics OldPlayerStatistics, out PlayerStatistics NewPlayerStatistics)
	{
		OldPlayerStatistics = this.OldPlayerStatistics;
		NewPlayerStatistics = this.NewPlayerStatistics;
	}
}
