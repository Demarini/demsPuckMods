using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000321 RID: 801
public readonly struct TeamChangeRequested : IEquatable<TeamChangeRequested>
{
	// Token: 0x06001A78 RID: 6776 RVA: 0x00045A4A File Offset: 0x00043C4A
	public TeamChangeRequested(PlayerTeam Team)
	{
		this.Team = Team;
	}

	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x06001A79 RID: 6777 RVA: 0x00045A53 File Offset: 0x00043C53
	// (set) Token: 0x06001A7A RID: 6778 RVA: 0x00045A4A File Offset: 0x00043C4A
	public PlayerTeam Team { get; set; }

	// Token: 0x06001A7B RID: 6779 RVA: 0x00045A5C File Offset: 0x00043C5C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001A7C RID: 6780 RVA: 0x00045AA8 File Offset: 0x00043CA8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Team = ");
		builder.Append(this.Team.ToString());
		return true;
	}

	// Token: 0x06001A7D RID: 6781 RVA: 0x00045ADD File Offset: 0x00043CDD
	[CompilerGenerated]
	public static bool operator !=(TeamChangeRequested left, TeamChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001A7E RID: 6782 RVA: 0x00045AE9 File Offset: 0x00043CE9
	[CompilerGenerated]
	public static bool operator ==(TeamChangeRequested left, TeamChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x00045AF3 File Offset: 0x00043CF3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField);
	}

	// Token: 0x06001A80 RID: 6784 RVA: 0x00045B05 File Offset: 0x00043D05
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TeamChangeRequested && this.Equals((TeamChangeRequested)obj);
	}

	// Token: 0x06001A81 RID: 6785 RVA: 0x00045B1D File Offset: 0x00043D1D
	[CompilerGenerated]
	public bool Equals(TeamChangeRequested other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField);
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x00045B35 File Offset: 0x00043D35
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team)
	{
		Team = this.Team;
	}
}
