using System;
using System.Collections.Generic;

// Token: 0x0200021F RID: 543
public class GameResult
{
	// Token: 0x170002CD RID: 717
	// (get) Token: 0x060010CF RID: 4303 RVA: 0x00026A70 File Offset: 0x00024C70
	// (set) Token: 0x060010D0 RID: 4304 RVA: 0x00026A78 File Offset: 0x00024C78
	public PlayerTeam winningTeam { get; set; }

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00026A81 File Offset: 0x00024C81
	// (set) Token: 0x060010D2 RID: 4306 RVA: 0x00026A89 File Offset: 0x00024C89
	public int blueScore { get; set; }

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00026A92 File Offset: 0x00024C92
	// (set) Token: 0x060010D4 RID: 4308 RVA: 0x00026A9A File Offset: 0x00024C9A
	public int redScore { get; set; }

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x060010D5 RID: 4309 RVA: 0x00026AA3 File Offset: 0x00024CA3
	// (set) Token: 0x060010D6 RID: 4310 RVA: 0x00026AAB File Offset: 0x00024CAB
	public bool forfeit { get; set; }

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x060010D7 RID: 4311 RVA: 0x00026AB4 File Offset: 0x00024CB4
	// (set) Token: 0x060010D8 RID: 4312 RVA: 0x00026ABC File Offset: 0x00024CBC
	public IReadOnlyCollection<PlayerResult> playerResults { get; set; } = new List<PlayerResult>();
}
