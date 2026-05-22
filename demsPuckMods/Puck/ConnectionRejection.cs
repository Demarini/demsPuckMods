using System;

// Token: 0x020000D9 RID: 217
public class ConnectionRejection
{
	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060006BC RID: 1724 RVA: 0x00022021 File Offset: 0x00020221
	// (set) Token: 0x060006BD RID: 1725 RVA: 0x00022029 File Offset: 0x00020229
	public ConnectionRejectionCode code { get; set; }

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060006BE RID: 1726 RVA: 0x00022032 File Offset: 0x00020232
	// (set) Token: 0x060006BF RID: 1727 RVA: 0x0002203A File Offset: 0x0002023A
	public string message { get; set; }

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00022043 File Offset: 0x00020243
	// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0002204B File Offset: 0x0002024B
	public ConnectionRejectionData data { get; set; }
}
