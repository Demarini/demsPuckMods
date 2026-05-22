using System;

// Token: 0x02000231 RID: 561
public class PlayerBan
{
	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06001006 RID: 4102 RVA: 0x00047DD0 File Offset: 0x00045FD0
	// (set) Token: 0x06001007 RID: 4103 RVA: 0x00047DD8 File Offset: 0x00045FD8
	public int id { get; set; }

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06001008 RID: 4104 RVA: 0x00047DE1 File Offset: 0x00045FE1
	// (set) Token: 0x06001009 RID: 4105 RVA: 0x00047DE9 File Offset: 0x00045FE9
	public double issuedAt { get; set; }

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x0600100A RID: 4106 RVA: 0x00047DF2 File Offset: 0x00045FF2
	// (set) Token: 0x0600100B RID: 4107 RVA: 0x00047DFA File Offset: 0x00045FFA
	public double expiresAt { get; set; }

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x0600100C RID: 4108 RVA: 0x00047E03 File Offset: 0x00046003
	// (set) Token: 0x0600100D RID: 4109 RVA: 0x00047E0B File Offset: 0x0004600B
	public string reason { get; set; }
}
