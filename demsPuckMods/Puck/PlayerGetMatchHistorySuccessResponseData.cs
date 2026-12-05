using System;

// Token: 0x02000124 RID: 292
public class PlayerGetMatchHistorySuccessResponseData
{
	// Token: 0x170001CE RID: 462
	// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0001539D File Offset: 0x0001359D
	// (set) Token: 0x060009D4 RID: 2516 RVA: 0x000153A5 File Offset: 0x000135A5
	public MatchDetails[] items { get; set; }

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x060009D5 RID: 2517 RVA: 0x000153AE File Offset: 0x000135AE
	// (set) Token: 0x060009D6 RID: 2518 RVA: 0x000153B6 File Offset: 0x000135B6
	public int total { get; set; }
}
