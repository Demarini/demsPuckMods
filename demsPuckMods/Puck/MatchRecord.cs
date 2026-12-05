using System;
using System.Text.Json.Serialization;

// Token: 0x02000091 RID: 145
public class MatchRecord
{
	// Token: 0x17000108 RID: 264
	// (get) Token: 0x06000495 RID: 1173 RVA: 0x0000C5F9 File Offset: 0x0000A7F9
	// (set) Token: 0x06000496 RID: 1174 RVA: 0x0000C601 File Offset: 0x0000A801
	public string id { get; set; }

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000C60A File Offset: 0x0000A80A
	// (set) Token: 0x06000498 RID: 1176 RVA: 0x0000C612 File Offset: 0x0000A812
	public string type { get; set; }

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x06000499 RID: 1177 RVA: 0x0000C61B File Offset: 0x0000A81B
	// (set) Token: 0x0600049A RID: 1178 RVA: 0x0000C623 File Offset: 0x0000A823
	public string gameMode { get; set; }

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x0600049B RID: 1179 RVA: 0x0000C62C File Offset: 0x0000A82C
	// (set) Token: 0x0600049C RID: 1180 RVA: 0x0000C634 File Offset: 0x0000A834
	public bool isRanked { get; set; }

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000C63D File Offset: 0x0000A83D
	// (set) Token: 0x0600049E RID: 1182 RVA: 0x0000C645 File Offset: 0x0000A845
	public double? startedAt { get; set; }

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x0600049F RID: 1183 RVA: 0x0000C64E File Offset: 0x0000A84E
	// (set) Token: 0x060004A0 RID: 1184 RVA: 0x0000C656 File Offset: 0x0000A856
	public double? endedAt { get; set; }

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000C65F File Offset: 0x0000A85F
	// (set) Token: 0x060004A2 RID: 1186 RVA: 0x0000C667 File Offset: 0x0000A867
	public double? cancelledAt { get; set; }

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000C670 File Offset: 0x0000A870
	// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0000C678 File Offset: 0x0000A878
	public string winningTeam { get; set; }

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000C681 File Offset: 0x0000A881
	// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0000C689 File Offset: 0x0000A889
	public int? homeScore { get; set; }

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000C692 File Offset: 0x0000A892
	// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0000C69A File Offset: 0x0000A89A
	public int? awayScore { get; set; }

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0000C6A3 File Offset: 0x0000A8A3
	[JsonIgnore]
	public PlayerTeam WinningTeam
	{
		get
		{
			return MatchTeamUtils.GetPlayerTeam(this.winningTeam);
		}
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x0000C6B0 File Offset: 0x0000A8B0
	public int? GetScore(PlayerTeam team)
	{
		int? result;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				result = null;
			}
			else
			{
				result = this.awayScore;
			}
		}
		else
		{
			result = this.homeScore;
		}
		return result;
	}
}
