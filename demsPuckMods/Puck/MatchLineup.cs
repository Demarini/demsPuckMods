using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

// Token: 0x02000085 RID: 133
public class MatchLineup
{
	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000445 RID: 1093 RVA: 0x0000C25C File Offset: 0x0000A45C
	// (set) Token: 0x06000446 RID: 1094 RVA: 0x0000C264 File Offset: 0x0000A464
	public PlayerIdentity[] homePlayers { get; set; }

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000C26D File Offset: 0x0000A46D
	// (set) Token: 0x06000448 RID: 1096 RVA: 0x0000C275 File Offset: 0x0000A475
	public PlayerIdentity[] awayPlayers { get; set; }

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000C27E File Offset: 0x0000A47E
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

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x0600044A RID: 1098 RVA: 0x0000C29F File Offset: 0x0000A49F
	[JsonIgnore]
	public PlayerIdentity[] Players
	{
		get
		{
			return this.homePlayers.Concat(this.awayPlayers).ToArray<PlayerIdentity>();
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000C2B7 File Offset: 0x0000A4B7
	[JsonIgnore]
	public string[] SteamIds
	{
		get
		{
			return (from p in this.Players
			select p.steamId).ToArray<string>();
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000C2E8 File Offset: 0x0000A4E8
	[JsonIgnore]
	public string[] HomeSteamIds
	{
		get
		{
			return (from p in this.homePlayers
			select p.steamId).ToArray<string>();
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000C319 File Offset: 0x0000A519
	[JsonIgnore]
	public string[] AwaySteamIds
	{
		get
		{
			return (from p in this.awayPlayers
			select p.steamId).ToArray<string>();
		}
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x0000C34C File Offset: 0x0000A54C
	public PlayerIdentity GetPlayerBySteamId(string steamId)
	{
		return this.Players.FirstOrDefault((PlayerIdentity p) => p.steamId == steamId);
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x0000C380 File Offset: 0x0000A580
	public PlayerTeam? GetTeamBySteamId(string steamId)
	{
		if (this.HomeSteamIds.Contains(steamId))
		{
			return new PlayerTeam?(PlayerTeam.Blue);
		}
		if (this.AwaySteamIds.Contains(steamId))
		{
			return new PlayerTeam?(PlayerTeam.Red);
		}
		return null;
	}
}
