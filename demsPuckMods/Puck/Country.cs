using System;

// Token: 0x020001E1 RID: 481
public class Country
{
	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0004421C File Offset: 0x0004241C
	// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00044224 File Offset: 0x00042424
	public string capital { get; set; }

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0004422D File Offset: 0x0004242D
	// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00044235 File Offset: 0x00042435
	public string code { get; set; }

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0004423E File Offset: 0x0004243E
	// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00044246 File Offset: 0x00042446
	public string continent { get; set; }

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000E6E RID: 3694 RVA: 0x0004424F File Offset: 0x0004244F
	// (set) Token: 0x06000E6F RID: 3695 RVA: 0x00044257 File Offset: 0x00042457
	public string name { get; set; }

	// Token: 0x040008DC RID: 2268
	private static readonly Logger Logger = new Logger("Country");
}
