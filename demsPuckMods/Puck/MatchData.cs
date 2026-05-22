using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

// Token: 0x02000239 RID: 569
public class MatchData
{
	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06001048 RID: 4168 RVA: 0x00047FBD File Offset: 0x000461BD
	// (set) Token: 0x06001049 RID: 4169 RVA: 0x00047FC5 File Offset: 0x000461C5
	public MatchPlayer[] homePlayers { get; set; }

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x0600104A RID: 4170 RVA: 0x00047FCE File Offset: 0x000461CE
	// (set) Token: 0x0600104B RID: 4171 RVA: 0x00047FD6 File Offset: 0x000461D6
	public MatchPlayer[] awayPlayers { get; set; }

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x0600104C RID: 4172 RVA: 0x00047FDF File Offset: 0x000461DF
	// (set) Token: 0x0600104D RID: 4173 RVA: 0x00047FE7 File Offset: 0x000461E7
	public double? startedAt { get; set; }

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x0600104E RID: 4174 RVA: 0x00047FF0 File Offset: 0x000461F0
	// (set) Token: 0x0600104F RID: 4175 RVA: 0x00047FF8 File Offset: 0x000461F8
	public EndPoint endPoint { get; set; }

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06001050 RID: 4176 RVA: 0x00048001 File Offset: 0x00046201
	[JsonIgnore]
	public Dictionary<PlayerTeam, string[]> TeamAssignments
	{
		get
		{
			return new Dictionary<PlayerTeam, string[]>
			{
				{
					PlayerTeam.Blue,
					this.HomeSteamIds
				},
				{
					PlayerTeam.Red,
					this.AwaySteamIds
				}
			};
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06001051 RID: 4177 RVA: 0x00048022 File Offset: 0x00046222
	[JsonIgnore]
	public MatchPlayer[] Players
	{
		get
		{
			return this.homePlayers.Concat(this.awayPlayers).ToArray<MatchPlayer>();
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06001052 RID: 4178 RVA: 0x0004803A File Offset: 0x0004623A
	[JsonIgnore]
	public string[] SteamIds
	{
		get
		{
			return (from p in this.Players
			select p.steamId).ToArray<string>();
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06001053 RID: 4179 RVA: 0x0004806B File Offset: 0x0004626B
	[JsonIgnore]
	public string[] HomeSteamIds
	{
		get
		{
			return (from p in this.homePlayers
			select p.steamId).ToArray<string>();
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06001054 RID: 4180 RVA: 0x0004809C File Offset: 0x0004629C
	[JsonIgnore]
	public string[] AwaySteamIds
	{
		get
		{
			return (from p in this.awayPlayers
			select p.steamId).ToArray<string>();
		}
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x000480D0 File Offset: 0x000462D0
	public MatchPlayer GetMatchPlayerBySteamId(string steamId)
	{
		return this.Players.FirstOrDefault((MatchPlayer p) => p.steamId == steamId);
	}
}
