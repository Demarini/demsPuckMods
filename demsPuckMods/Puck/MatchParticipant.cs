using System;
using System.Text.Json.Serialization;

// Token: 0x0200008B RID: 139
public class MatchParticipant : PlayerIdentity
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000C4B3 File Offset: 0x0000A6B3
	// (set) Token: 0x06000474 RID: 1140 RVA: 0x0000C4BB File Offset: 0x0000A6BB
	public string team { get; set; }

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
	// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000C4CC File Offset: 0x0000A6CC
	public int? mmrChange { get; set; }

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000C4D5 File Offset: 0x0000A6D5
	[JsonIgnore]
	public PlayerTeam Team
	{
		get
		{
			return MatchTeamUtils.GetPlayerTeam(this.team);
		}
	}
}
