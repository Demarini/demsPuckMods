using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004B5 RID: 1205
public readonly struct AppearanceTeamChangeRequested : IEquatable<AppearanceTeamChangeRequested>
{
	// Token: 0x06002B1F RID: 11039 RVA: 0x00070E83 File Offset: 0x0006F083
	public AppearanceTeamChangeRequested(PlayerTeam Team)
	{
		this.Team = Team;
	}

	// Token: 0x1700068B RID: 1675
	// (get) Token: 0x06002B20 RID: 11040 RVA: 0x00070E8C File Offset: 0x0006F08C
	// (set) Token: 0x06002B21 RID: 11041 RVA: 0x00070E83 File Offset: 0x0006F083
	public PlayerTeam Team { get; set; }

	// Token: 0x06002B22 RID: 11042 RVA: 0x00070E94 File Offset: 0x0006F094
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AppearanceTeamChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002B23 RID: 11043 RVA: 0x00070EE0 File Offset: 0x0006F0E0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Team = ");
		builder.Append(this.Team.ToString());
		return true;
	}

	// Token: 0x06002B24 RID: 11044 RVA: 0x00070F15 File Offset: 0x0006F115
	[CompilerGenerated]
	public static bool operator !=(AppearanceTeamChangeRequested left, AppearanceTeamChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002B25 RID: 11045 RVA: 0x00070F21 File Offset: 0x0006F121
	[CompilerGenerated]
	public static bool operator ==(AppearanceTeamChangeRequested left, AppearanceTeamChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002B26 RID: 11046 RVA: 0x00070F2B File Offset: 0x0006F12B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField);
	}

	// Token: 0x06002B27 RID: 11047 RVA: 0x00070F3D File Offset: 0x0006F13D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearanceTeamChangeRequested && this.Equals((AppearanceTeamChangeRequested)obj);
	}

	// Token: 0x06002B28 RID: 11048 RVA: 0x00070F55 File Offset: 0x0006F155
	[CompilerGenerated]
	public bool Equals(AppearanceTeamChangeRequested other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField);
	}

	// Token: 0x06002B29 RID: 11049 RVA: 0x00070F6D File Offset: 0x0006F16D
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam Team)
	{
		Team = this.Team;
	}
}
