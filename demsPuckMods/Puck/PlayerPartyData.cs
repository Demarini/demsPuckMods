using System;

// Token: 0x02000228 RID: 552
public class PlayerPartyData
{
	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00047BF4 File Offset: 0x00045DF4
	// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x00047BFC File Offset: 0x00045DFC
	public string id { get; set; }

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00047C05 File Offset: 0x00045E05
	// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x00047C0D File Offset: 0x00045E0D
	public string steamLobbyId { get; set; }

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00047C16 File Offset: 0x00045E16
	// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x00047C1E File Offset: 0x00045E1E
	public string ownerSteamId { get; set; }

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00047C27 File Offset: 0x00045E27
	// (set) Token: 0x06000FDB RID: 4059 RVA: 0x00047C2F File Offset: 0x00045E2F
	public string[] memberSteamIds { get; set; }
}
