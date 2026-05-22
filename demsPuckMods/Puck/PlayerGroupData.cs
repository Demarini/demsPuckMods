using System;

// Token: 0x02000229 RID: 553
public class PlayerGroupData
{
	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000FDD RID: 4061 RVA: 0x00047C38 File Offset: 0x00045E38
	// (set) Token: 0x06000FDE RID: 4062 RVA: 0x00047C40 File Offset: 0x00045E40
	public string id { get; set; }

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000FDF RID: 4063 RVA: 0x00047C49 File Offset: 0x00045E49
	// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x00047C51 File Offset: 0x00045E51
	public string ownerSteamId { get; set; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x00047C5A File Offset: 0x00045E5A
	// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x00047C62 File Offset: 0x00045E62
	public string[] memberSteamIds { get; set; }
}
