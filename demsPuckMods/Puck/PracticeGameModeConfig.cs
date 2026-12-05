using System;

// Token: 0x0200022C RID: 556
public class PracticeGameModeConfig : PublicGameModeConfig
{
	// Token: 0x0600114B RID: 4427 RVA: 0x00027AC2 File Offset: 0x00025CC2
	public PracticeGameModeConfig()
	{
		base.phaseDurationMap[GamePhase.Warmup] = 3600;
	}
}
