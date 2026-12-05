using System;

// Token: 0x0200050E RID: 1294
public class RespawnPuckObjectiveTracker : TutorialObjectiveTracker
{
	// Token: 0x06002ED4 RID: 11988 RVA: 0x00079F41 File Offset: 0x00078141
	public override void HandlePuckRespawned()
	{
		base.HandlePuckRespawned();
		base.Complete();
	}
}
