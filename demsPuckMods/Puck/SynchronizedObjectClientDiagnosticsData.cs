using System;

// Token: 0x020003DF RID: 991
public struct SynchronizedObjectClientDiagnosticsData
{
	// Token: 0x04000DCE RID: 3534
	public float WindowTime;

	// Token: 0x04000DCF RID: 3535
	public int TickCount;

	// Token: 0x04000DD0 RID: 3536
	public double AverageTickDeltaTime;

	// Token: 0x04000DD1 RID: 3537
	public double P95TickDeltaTime;

	// Token: 0x04000DD2 RID: 3538
	public double MaxTickDeltaTime;

	// Token: 0x04000DD3 RID: 3539
	public float TickLossPercentage;

	// Token: 0x04000DD4 RID: 3540
	public int OutOfOrderTickCount;

	// Token: 0x04000DD5 RID: 3541
	public float TickInterval;

	// Token: 0x04000DD6 RID: 3542
	public double TargetTimelinePosition;

	// Token: 0x04000DD7 RID: 3543
	public double AverageTimelinePosition;

	// Token: 0x04000DD8 RID: 3544
	public double AverageTimelineTimescale;

	// Token: 0x04000DD9 RID: 3545
	public int SnapCount;

	// Token: 0x04000DDA RID: 3546
	public float ExtrapolationPercentage;
}
