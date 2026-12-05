using System;
using UnityEngine;

// Token: 0x02000300 RID: 768
public struct BotContext
{
	// Token: 0x040009B3 RID: 2483
	public Puck TargetPuck;

	// Token: 0x040009B4 RID: 2484
	public bool IsClosestTeammateToPuck;

	// Token: 0x040009B5 RID: 2485
	public Vector3 HomePosition;

	// Token: 0x040009B6 RID: 2486
	public bool HasHomePosition;

	// Token: 0x040009B7 RID: 2487
	public float Seed;

	// Token: 0x040009B8 RID: 2488
	public PlayerBody TargetPlayerBody;
}
