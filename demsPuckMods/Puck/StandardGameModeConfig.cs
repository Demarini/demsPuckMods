using System;
using System.Collections.Generic;

// Token: 0x0200007D RID: 125
public class StandardGameModeConfig : BaseGameModeConfig
{
	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000440 RID: 1088 RVA: 0x00017339 File Offset: 0x00015539
	// (set) Token: 0x06000441 RID: 1089 RVA: 0x00017341 File Offset: 0x00015541
	public Dictionary<GamePhase, int> phaseDurationMap { get; set; } = new Dictionary<GamePhase, int>
	{
		{
			GamePhase.None,
			0
		},
		{
			GamePhase.Warmup,
			60
		},
		{
			GamePhase.PreGame,
			10
		},
		{
			GamePhase.FaceOff,
			5
		},
		{
			GamePhase.Play,
			300
		},
		{
			GamePhase.BlueScore,
			5
		},
		{
			GamePhase.RedScore,
			5
		},
		{
			GamePhase.Replay,
			10
		},
		{
			GamePhase.Intermission,
			10
		},
		{
			GamePhase.GameOver,
			30
		},
		{
			GamePhase.PostGame,
			10
		}
	};

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001734A File Offset: 0x0001554A
	// (set) Token: 0x06000443 RID: 1091 RVA: 0x00017352 File Offset: 0x00015552
	public float spawnDelay { get; set; } = 5f;

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000444 RID: 1092 RVA: 0x0001735B File Offset: 0x0001555B
	// (set) Token: 0x06000445 RID: 1093 RVA: 0x00017363 File Offset: 0x00015563
	public int maxPeriods { get; set; } = 3;
}
