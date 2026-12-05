using System;

// Token: 0x02000072 RID: 114
public class PlayerPartyData
{
	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x060003AF RID: 943 RVA: 0x0000BC10 File Offset: 0x00009E10
	// (set) Token: 0x060003B0 RID: 944 RVA: 0x0000BC18 File Offset: 0x00009E18
	public string id { get; set; }

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000BC21 File Offset: 0x00009E21
	// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000BC29 File Offset: 0x00009E29
	public string steamLobbyId { get; set; }

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000BC32 File Offset: 0x00009E32
	// (set) Token: 0x060003B4 RID: 948 RVA: 0x0000BC3A File Offset: 0x00009E3A
	public string ownerSteamId { get; set; }

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000BC43 File Offset: 0x00009E43
	// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000BC4B File Offset: 0x00009E4B
	public string[] memberSteamIds { get; set; }
}
