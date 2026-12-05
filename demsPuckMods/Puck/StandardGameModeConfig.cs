using System;
using System.Collections.Generic;

// Token: 0x02000233 RID: 563
public class StandardGameModeConfig : BaseGameModeConfig
{
	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x060011D6 RID: 4566 RVA: 0x0002A2BF File Offset: 0x000284BF
	// (set) Token: 0x060011D7 RID: 4567 RVA: 0x0002A2C7 File Offset: 0x000284C7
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
			4
		},
		{
			GamePhase.Play,
			300
		},
		{
			GamePhase.BlueScore,
			4
		},
		{
			GamePhase.RedScore,
			4
		},
		{
			GamePhase.Replay,
			9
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

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x060011D8 RID: 4568 RVA: 0x0002A2D0 File Offset: 0x000284D0
	// (set) Token: 0x060011D9 RID: 4569 RVA: 0x0002A2D8 File Offset: 0x000284D8
	public float spawnDelay { get; set; } = 10f;

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x060011DA RID: 4570 RVA: 0x0002A2E1 File Offset: 0x000284E1
	// (set) Token: 0x060011DB RID: 4571 RVA: 0x0002A2E9 File Offset: 0x000284E9
	public int maxPeriods { get; set; } = 3;

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x060011DC RID: 4572 RVA: 0x0002A2F2 File Offset: 0x000284F2
	// (set) Token: 0x060011DD RID: 4573 RVA: 0x0002A2FA File Offset: 0x000284FA
	public bool goalSlowMotion { get; set; } = true;

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x060011DE RID: 4574 RVA: 0x0002A303 File Offset: 0x00028503
	// (set) Token: 0x060011DF RID: 4575 RVA: 0x0002A30B File Offset: 0x0002850B
	public bool goalieCreaseProtection { get; set; } = true;
}
