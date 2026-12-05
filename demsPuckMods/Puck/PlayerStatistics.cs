using System;

// Token: 0x0200007D RID: 125
public class PlayerStatistics
{
	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000BED4 File Offset: 0x0000A0D4
	// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0000BEDC File Offset: 0x0000A0DC
	public PlayerManagerStatistics playerManager { get; set; }

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060003F2 RID: 1010 RVA: 0x0000BEE5 File Offset: 0x0000A0E5
	// (set) Token: 0x060003F3 RID: 1011 RVA: 0x0000BEED File Offset: 0x0000A0ED
	public ServerManagerStatistics serverManager { get; set; }

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000BEF6 File Offset: 0x0000A0F6
	// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0000BEFE File Offset: 0x0000A0FE
	public MatchmakingManagerStatistics matchmakingManager { get; set; }
}
