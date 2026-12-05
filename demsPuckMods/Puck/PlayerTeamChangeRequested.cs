using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000348 RID: 840
public readonly struct PlayerTeamChangeRequested : IServerEvent, IEquatable<PlayerTeamChangeRequested>
{
	// Token: 0x06001C97 RID: 7319 RVA: 0x0004995E File Offset: 0x00047B5E
	public PlayerTeamChangeRequested(Player Player, PlayerTeam Team)
	{
		this.Player = Player;
		this.Team = Team;
	}

	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0004996E File Offset: 0x00047B6E
	// (set) Token: 0x06001C99 RID: 7321 RVA: 0x00049976 File Offset: 0x00047B76
	public Player Player { get; set; }

	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0004997F File Offset: 0x00047B7F
	// (set) Token: 0x06001C9B RID: 7323 RVA: 0x00049987 File Offset: 0x00047B87
	public PlayerTeam Team { get; set; }

	// Token: 0x06001C9C RID: 7324 RVA: 0x00049990 File Offset: 0x00047B90
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerTeamChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C9D RID: 7325 RVA: 0x000499DC File Offset: 0x00047BDC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Team = ");
		builder.Append(this.Team.ToString());
		return true;
	}

	// Token: 0x06001C9E RID: 7326 RVA: 0x00049A2A File Offset: 0x00047C2A
	[CompilerGenerated]
	public static bool operator !=(PlayerTeamChangeRequested left, PlayerTeamChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C9F RID: 7327 RVA: 0x00049A36 File Offset: 0x00047C36
	[CompilerGenerated]
	public static bool operator ==(PlayerTeamChangeRequested left, PlayerTeamChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CA0 RID: 7328 RVA: 0x00049A40 File Offset: 0x00047C40
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField);
	}

	// Token: 0x06001CA1 RID: 7329 RVA: 0x00049A69 File Offset: 0x00047C69
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerTeamChangeRequested && this.Equals((PlayerTeamChangeRequested)obj);
	}

	// Token: 0x06001CA2 RID: 7330 RVA: 0x00049A81 File Offset: 0x00047C81
	[CompilerGenerated]
	public bool Equals(PlayerTeamChangeRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField);
	}

	// Token: 0x06001CA3 RID: 7331 RVA: 0x00049AB3 File Offset: 0x00047CB3
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out PlayerTeam Team)
	{
		Player = this.Player;
		Team = this.Team;
	}
}
