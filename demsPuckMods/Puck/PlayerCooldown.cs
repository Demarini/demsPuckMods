using System;

// Token: 0x02000232 RID: 562
public class PlayerCooldown
{
	// Token: 0x17000167 RID: 359
	// (get) Token: 0x0600100F RID: 4111 RVA: 0x00047E14 File Offset: 0x00046014
	// (set) Token: 0x06001010 RID: 4112 RVA: 0x00047E1C File Offset: 0x0004601C
	public int id { get; set; }

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06001011 RID: 4113 RVA: 0x00047E25 File Offset: 0x00046025
	// (set) Token: 0x06001012 RID: 4114 RVA: 0x00047E2D File Offset: 0x0004602D
	public string matchId { get; set; }

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06001013 RID: 4115 RVA: 0x00047E36 File Offset: 0x00046036
	// (set) Token: 0x06001014 RID: 4116 RVA: 0x00047E3E File Offset: 0x0004603E
	public double issuedAt { get; set; }

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06001015 RID: 4117 RVA: 0x00047E47 File Offset: 0x00046047
	// (set) Token: 0x06001016 RID: 4118 RVA: 0x00047E4F File Offset: 0x0004604F
	public double expiresAt { get; set; }
}
