using System;
using System.Collections.Generic;

// Token: 0x0200007E RID: 126
public class GameResult
{
	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000447 RID: 1095 RVA: 0x00017400 File Offset: 0x00015600
	// (set) Token: 0x06000448 RID: 1096 RVA: 0x00017408 File Offset: 0x00015608
	public PlayerTeam winningTeam { get; set; }

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x06000449 RID: 1097 RVA: 0x00017411 File Offset: 0x00015611
	// (set) Token: 0x0600044A RID: 1098 RVA: 0x00017419 File Offset: 0x00015619
	public int blueScore { get; set; }

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x0600044B RID: 1099 RVA: 0x00017422 File Offset: 0x00015622
	// (set) Token: 0x0600044C RID: 1100 RVA: 0x0001742A File Offset: 0x0001562A
	public int redScore { get; set; }

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x0600044D RID: 1101 RVA: 0x00017433 File Offset: 0x00015633
	// (set) Token: 0x0600044E RID: 1102 RVA: 0x0001743B File Offset: 0x0001563B
	public bool forefeit { get; set; }

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x0600044F RID: 1103 RVA: 0x00017444 File Offset: 0x00015644
	// (set) Token: 0x06000450 RID: 1104 RVA: 0x0001744C File Offset: 0x0001564C
	public Dictionary<string, PlayerResult> playerResults { get; set; } = new Dictionary<string, PlayerResult>();
}
