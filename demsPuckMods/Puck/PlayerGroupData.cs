using System;
using System.Linq;
using System.Text.Json.Serialization;

// Token: 0x02000074 RID: 116
public class PlayerGroupData
{
	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060003BD RID: 957 RVA: 0x0000BC76 File Offset: 0x00009E76
	// (set) Token: 0x060003BE RID: 958 RVA: 0x0000BC7E File Offset: 0x00009E7E
	public string id { get; set; }

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060003BF RID: 959 RVA: 0x0000BC87 File Offset: 0x00009E87
	// (set) Token: 0x060003C0 RID: 960 RVA: 0x0000BC8F File Offset: 0x00009E8F
	public PlayerGroupPoolData[] pools { get; set; }

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000BC98 File Offset: 0x00009E98
	// (set) Token: 0x060003C2 RID: 962 RVA: 0x0000BCA0 File Offset: 0x00009EA0
	public string ownerSteamId { get; set; }

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000BCA9 File Offset: 0x00009EA9
	// (set) Token: 0x060003C4 RID: 964 RVA: 0x0000BCB1 File Offset: 0x00009EB1
	public string[] memberSteamIds { get; set; }

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000BCBA File Offset: 0x00009EBA
	[JsonIgnore]
	public string MostHopefulQueueStatus
	{
		get
		{
			return PlayerGroupData.QueueStatusesByHope.FirstOrDefault((string status) => this.pools.Any((PlayerGroupPoolData pool) => pool.status == status));
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000BCD2 File Offset: 0x00009ED2
	[JsonIgnore]
	public bool IsUnreachable
	{
		get
		{
			if (this.pools.Length != 0)
			{
				return this.pools.All((PlayerGroupPoolData pool) => pool.status == "NoCommonProbe");
			}
			return false;
		}
	}

	// Token: 0x04000206 RID: 518
	private static readonly string[] QueueStatusesByHope = new string[]
	{
		"NoServer",
		"NoBalance",
		"NoPlayers",
		"Pending",
		"NoRttMap",
		"NoCommonProbe"
	};
}
