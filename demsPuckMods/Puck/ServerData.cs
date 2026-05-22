using System;

// Token: 0x02000234 RID: 564
public class ServerData
{
	// Token: 0x1700016D RID: 365
	// (get) Token: 0x0600101D RID: 4125 RVA: 0x00047E7A File Offset: 0x0004607A
	// (set) Token: 0x0600101E RID: 4126 RVA: 0x00047E82 File Offset: 0x00046082
	public string id { get; set; }

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x0600101F RID: 4127 RVA: 0x00047E8B File Offset: 0x0004608B
	// (set) Token: 0x06001020 RID: 4128 RVA: 0x00047E93 File Offset: 0x00046093
	public string ipAddress { get; set; }

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06001021 RID: 4129 RVA: 0x00047E9C File Offset: 0x0004609C
	// (set) Token: 0x06001022 RID: 4130 RVA: 0x00047EA4 File Offset: 0x000460A4
	public ushort port { get; set; }
}
