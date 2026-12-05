using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000032 RID: 50
public class Country
{
	// Token: 0x17000040 RID: 64
	// (get) Token: 0x06000179 RID: 377 RVA: 0x00005636 File Offset: 0x00003836
	// (set) Token: 0x0600017A RID: 378 RVA: 0x0000563E File Offset: 0x0000383E
	public string capital { get; set; }

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x0600017B RID: 379 RVA: 0x00005647 File Offset: 0x00003847
	// (set) Token: 0x0600017C RID: 380 RVA: 0x0000564F File Offset: 0x0000384F
	public string code { get; set; }

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x0600017D RID: 381 RVA: 0x00005658 File Offset: 0x00003858
	// (set) Token: 0x0600017E RID: 382 RVA: 0x00005660 File Offset: 0x00003860
	public string continent { get; set; }

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x0600017F RID: 383 RVA: 0x00005669 File Offset: 0x00003869
	// (set) Token: 0x06000180 RID: 384 RVA: 0x00005671 File Offset: 0x00003871
	public string name { get; set; }

	// Token: 0x040000C7 RID: 199
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Country");
}
