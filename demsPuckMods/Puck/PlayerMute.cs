using System;

// Token: 0x0200007E RID: 126
public class PlayerMute
{
	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060003F7 RID: 1015 RVA: 0x0000BF07 File Offset: 0x0000A107
	// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0000BF0F File Offset: 0x0000A10F
	public int id { get; set; }

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000BF18 File Offset: 0x0000A118
	// (set) Token: 0x060003FA RID: 1018 RVA: 0x0000BF20 File Offset: 0x0000A120
	public double issuedAt { get; set; }

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000BF29 File Offset: 0x0000A129
	// (set) Token: 0x060003FC RID: 1020 RVA: 0x0000BF31 File Offset: 0x0000A131
	public double expiresAt { get; set; }

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000BF3A File Offset: 0x0000A13A
	// (set) Token: 0x060003FE RID: 1022 RVA: 0x0000BF42 File Offset: 0x0000A142
	public string reason { get; set; }
}
