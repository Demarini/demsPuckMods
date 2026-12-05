using System;

// Token: 0x02000512 RID: 1298
public class SaveShot
{
	// Token: 0x1700071C RID: 1820
	// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x0007A3FB File Offset: 0x000785FB
	public Puck Puck { get; }

	// Token: 0x1700071D RID: 1821
	// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x0007A403 File Offset: 0x00078603
	// (set) Token: 0x06002EEA RID: 12010 RVA: 0x0007A40B File Offset: 0x0007860B
	public float Seconds { get; set; }

	// Token: 0x1700071E RID: 1822
	// (get) Token: 0x06002EEB RID: 12011 RVA: 0x0007A414 File Offset: 0x00078614
	// (set) Token: 0x06002EEC RID: 12012 RVA: 0x0007A41C File Offset: 0x0007861C
	public float? SavedAtSeconds { get; set; }

	// Token: 0x06002EED RID: 12013 RVA: 0x0007A425 File Offset: 0x00078625
	public SaveShot(Puck puck)
	{
		this.Puck = puck;
	}
}
