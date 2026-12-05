using System;

// Token: 0x0200007F RID: 127
public class PlayerBan
{
	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x0000BF4B File Offset: 0x0000A14B
	// (set) Token: 0x06000401 RID: 1025 RVA: 0x0000BF53 File Offset: 0x0000A153
	public int id { get; set; }

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000BF5C File Offset: 0x0000A15C
	// (set) Token: 0x06000403 RID: 1027 RVA: 0x0000BF64 File Offset: 0x0000A164
	public double issuedAt { get; set; }

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000BF6D File Offset: 0x0000A16D
	// (set) Token: 0x06000405 RID: 1029 RVA: 0x0000BF75 File Offset: 0x0000A175
	public double expiresAt { get; set; }

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000BF7E File Offset: 0x0000A17E
	// (set) Token: 0x06000407 RID: 1031 RVA: 0x0000BF86 File Offset: 0x0000A186
	public string reason { get; set; }
}
