using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200026B RID: 619
public readonly struct PlayerSnapshot : IEquatable<PlayerSnapshot>
{
	// Token: 0x060013C8 RID: 5064 RVA: 0x0002EE49 File Offset: 0x0002D049
	public PlayerSnapshot(string SteamId, PlayerTeam Team, PlayerRole Role)
	{
		this.SteamId = SteamId;
		this.Team = Team;
		this.Role = Role;
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x060013C9 RID: 5065 RVA: 0x0002EE60 File Offset: 0x0002D060
	// (set) Token: 0x060013CA RID: 5066 RVA: 0x0002EE68 File Offset: 0x0002D068
	public string SteamId { get; set; }

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x060013CB RID: 5067 RVA: 0x0002EE71 File Offset: 0x0002D071
	// (set) Token: 0x060013CC RID: 5068 RVA: 0x0002EE79 File Offset: 0x0002D079
	public PlayerTeam Team { get; set; }

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x060013CD RID: 5069 RVA: 0x0002EE82 File Offset: 0x0002D082
	// (set) Token: 0x060013CE RID: 5070 RVA: 0x0002EE8A File Offset: 0x0002D08A
	public PlayerRole Role { get; set; }

	// Token: 0x060013CF RID: 5071 RVA: 0x0002EE93 File Offset: 0x0002D093
	public static PlayerSnapshot From(Player player)
	{
		return new PlayerSnapshot(player.SteamId, player.Team, player.Role);
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x0002EEAC File Offset: 0x0002D0AC
	public static string Describe(PlayerSnapshot? player)
	{
		if (player != null)
		{
			PlayerSnapshot valueOrDefault = player.GetValueOrDefault();
			Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(valueOrDefault.SteamId);
			string arg = playerBySteamId ? playerBySteamId.Username : valueOrDefault.SteamId;
			return string.Format("{0} ({1} {2})", arg, valueOrDefault.Team, valueOrDefault.Role);
		}
		return "nobody";
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x0002EF1C File Offset: 0x0002D11C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSnapshot");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x0002EF68 File Offset: 0x0002D168
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SteamId = ");
		builder.Append(this.SteamId);
		builder.Append(", Team = ");
		builder.Append(this.Team.ToString());
		builder.Append(", Role = ");
		builder.Append(this.Role.ToString());
		return true;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x0002EFDD File Offset: 0x0002D1DD
	[CompilerGenerated]
	public static bool operator !=(PlayerSnapshot left, PlayerSnapshot right)
	{
		return !(left == right);
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x0002EFE9 File Offset: 0x0002D1E9
	[CompilerGenerated]
	public static bool operator ==(PlayerSnapshot left, PlayerSnapshot right)
	{
		return left.Equals(right);
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x0002EFF3 File Offset: 0x0002D1F3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField) * -1521134295 + EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField)) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField);
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x0002F033 File Offset: 0x0002D233
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSnapshot && this.Equals((PlayerSnapshot)obj);
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x0002F04C File Offset: 0x0002D24C
	[CompilerGenerated]
	public bool Equals(PlayerSnapshot other)
	{
		return EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField) && EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField);
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x0002F0A1 File Offset: 0x0002D2A1
	[CompilerGenerated]
	public void Deconstruct(out string SteamId, out PlayerTeam Team, out PlayerRole Role)
	{
		SteamId = this.SteamId;
		Team = this.Team;
		Role = this.Role;
	}
}
