using System;
using UnityEngine;

// Token: 0x020003F1 RID: 1009
[Serializable]
public struct SynchronizedObjectBandSettings
{
	// Token: 0x04000E5A RID: 3674
	[Tooltip("Distance from the player beyond which this band applies.")]
	public float MinDistance;

	// Token: 0x04000E5B RID: 3675
	[Range(1f, 16f)]
	[Tooltip("Objects in this band update every TickRateDivisor ticks, so 2 sends at 50 Hz from a 100 Hz tick rate. A value of 1 disables throttling for the band.")]
	public byte TickRateDivisor;
}
