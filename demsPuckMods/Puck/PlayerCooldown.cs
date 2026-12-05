using System;

// Token: 0x02000080 RID: 128
public class PlayerCooldown
{
	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000BF8F File Offset: 0x0000A18F
	// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000BF97 File Offset: 0x0000A197
	public int id { get; set; }

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
	// (set) Token: 0x0600040C RID: 1036 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
	public string matchId { get; set; }

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000BFB1 File Offset: 0x0000A1B1
	// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000BFB9 File Offset: 0x0000A1B9
	public double issuedAt { get; set; }

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000BFC2 File Offset: 0x0000A1C2
	// (set) Token: 0x06000410 RID: 1040 RVA: 0x0000BFCA File Offset: 0x0000A1CA
	public double expiresAt { get; set; }
}
