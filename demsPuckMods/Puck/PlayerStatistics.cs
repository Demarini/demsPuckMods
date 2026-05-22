using System;

// Token: 0x0200022F RID: 559
public class PlayerStatistics
{
	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00047D59 File Offset: 0x00045F59
	// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00047D61 File Offset: 0x00045F61
	public PlayerManagerStatistics playerManager { get; set; }

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00047D6A File Offset: 0x00045F6A
	// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00047D72 File Offset: 0x00045F72
	public ServerManagerStatistics serverManager { get; set; }

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00047D7B File Offset: 0x00045F7B
	// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00047D83 File Offset: 0x00045F83
	public MatchmakingManagerStatistics matchmakingManager { get; set; }
}
