using System;

// Token: 0x02000230 RID: 560
public class PlayerMute
{
	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000FFD RID: 4093 RVA: 0x00047D8C File Offset: 0x00045F8C
	// (set) Token: 0x06000FFE RID: 4094 RVA: 0x00047D94 File Offset: 0x00045F94
	public int id { get; set; }

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06000FFF RID: 4095 RVA: 0x00047D9D File Offset: 0x00045F9D
	// (set) Token: 0x06001000 RID: 4096 RVA: 0x00047DA5 File Offset: 0x00045FA5
	public double issuedAt { get; set; }

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06001001 RID: 4097 RVA: 0x00047DAE File Offset: 0x00045FAE
	// (set) Token: 0x06001002 RID: 4098 RVA: 0x00047DB6 File Offset: 0x00045FB6
	public double expiresAt { get; set; }

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06001003 RID: 4099 RVA: 0x00047DBF File Offset: 0x00045FBF
	// (set) Token: 0x06001004 RID: 4100 RVA: 0x00047DC7 File Offset: 0x00045FC7
	public string reason { get; set; }
}
