using System;

// Token: 0x020003DE RID: 990
public class SynchronizedObjectClientDiagnostics
{
	// Token: 0x1700056A RID: 1386
	// (get) Token: 0x06002269 RID: 8809 RVA: 0x0005E11F File Offset: 0x0005C31F
	public bool IsEnabled
	{
		get
		{
			return this.reportInterval > 0f;
		}
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x0005E12E File Offset: 0x0005C32E
	public void Configure(float reportInterval)
	{
		this.reportInterval = reportInterval;
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x0005E137 File Offset: 0x0005C337
	public void RecordTick(float tickDeltaTime, int lostTickCount)
	{
		if (!this.IsEnabled)
		{
			return;
		}
		this.tickCount++;
		this.lostTickCount += lostTickCount;
		if (tickDeltaTime <= 0f)
		{
			return;
		}
		this.tickDeltaTimeHistogram.Add(tickDeltaTime);
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x0005E173 File Offset: 0x0005C373
	public void RecordOutOfOrderTick()
	{
		if (!this.IsEnabled)
		{
			return;
		}
		this.outOfOrderTickCount++;
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x0005E18C File Offset: 0x0005C38C
	public void RecordTimeline(double timelinePosition, double timelineTimescale)
	{
		if (!this.IsEnabled)
		{
			return;
		}
		this.timelinePositionSum += timelinePosition;
		this.timelineTimescaleSum += timelineTimescale;
		this.timelineSampleCount++;
	}

	// Token: 0x0600226E RID: 8814 RVA: 0x0005E1C1 File Offset: 0x0005C3C1
	public void RecordSnap()
	{
		if (!this.IsEnabled)
		{
			return;
		}
		this.snapCount++;
	}

	// Token: 0x0600226F RID: 8815 RVA: 0x0005E1DA File Offset: 0x0005C3DA
	public void RecordPlayback(SynchronizedObjectPlayback playback)
	{
		if (!this.IsEnabled || playback == SynchronizedObjectPlayback.None)
		{
			return;
		}
		this.playbackSampleCount++;
		if (playback == SynchronizedObjectPlayback.Extrapolated)
		{
			this.extrapolatedPlaybackCount++;
		}
	}

	// Token: 0x06002270 RID: 8816 RVA: 0x0005E208 File Offset: 0x0005C408
	public bool TryGetData(float deltaTime, out SynchronizedObjectClientDiagnosticsData data)
	{
		data = default(SynchronizedObjectClientDiagnosticsData);
		if (!this.IsEnabled)
		{
			return false;
		}
		this.reportTimer += deltaTime;
		if (this.reportTimer < this.reportInterval)
		{
			return false;
		}
		if (this.tickCount == 0)
		{
			this.Reset();
			return false;
		}
		data = this.BuildData();
		this.Reset();
		return true;
	}

	// Token: 0x06002271 RID: 8817 RVA: 0x0005E268 File Offset: 0x0005C468
	public void Reset()
	{
		this.reportTimer = 0f;
		this.tickCount = 0;
		this.lostTickCount = 0;
		this.outOfOrderTickCount = 0;
		this.tickDeltaTimeHistogram.Reset();
		this.timelinePositionSum = 0.0;
		this.timelineTimescaleSum = 0.0;
		this.timelineSampleCount = 0;
		this.snapCount = 0;
		this.playbackSampleCount = 0;
		this.extrapolatedPlaybackCount = 0;
	}

	// Token: 0x06002272 RID: 8818 RVA: 0x0005E2DC File Offset: 0x0005C4DC
	private SynchronizedObjectClientDiagnosticsData BuildData()
	{
		int num = Math.Max(0, this.lostTickCount - this.outOfOrderTickCount);
		int num2 = this.tickCount + num;
		return new SynchronizedObjectClientDiagnosticsData
		{
			WindowTime = this.reportTimer,
			TickCount = this.tickCount,
			AverageTickDeltaTime = this.tickDeltaTimeHistogram.Average,
			P95TickDeltaTime = this.tickDeltaTimeHistogram.GetPercentile(0.95),
			MaxTickDeltaTime = this.tickDeltaTimeHistogram.Max,
			TickLossPercentage = ((num2 > 0) ? (100f * (float)num / (float)num2) : 0f),
			OutOfOrderTickCount = this.outOfOrderTickCount,
			AverageTimelinePosition = ((this.timelineSampleCount > 0) ? (this.timelinePositionSum / (double)this.timelineSampleCount) : 0.0),
			AverageTimelineTimescale = ((this.timelineSampleCount > 0) ? (this.timelineTimescaleSum / (double)this.timelineSampleCount) : 1.0),
			SnapCount = this.snapCount,
			ExtrapolationPercentage = ((this.playbackSampleCount > 0) ? (100f * (float)this.extrapolatedPlaybackCount / (float)this.playbackSampleCount) : 0f)
		};
	}

	// Token: 0x04000DC2 RID: 3522
	private float reportInterval;

	// Token: 0x04000DC3 RID: 3523
	private float reportTimer;

	// Token: 0x04000DC4 RID: 3524
	private int tickCount;

	// Token: 0x04000DC5 RID: 3525
	private int lostTickCount;

	// Token: 0x04000DC6 RID: 3526
	private int outOfOrderTickCount;

	// Token: 0x04000DC7 RID: 3527
	private TimeHistogram tickDeltaTimeHistogram = new TimeHistogram(0.0005f, 101);

	// Token: 0x04000DC8 RID: 3528
	private double timelinePositionSum;

	// Token: 0x04000DC9 RID: 3529
	private double timelineTimescaleSum;

	// Token: 0x04000DCA RID: 3530
	private int timelineSampleCount;

	// Token: 0x04000DCB RID: 3531
	private int snapCount;

	// Token: 0x04000DCC RID: 3532
	private int playbackSampleCount;

	// Token: 0x04000DCD RID: 3533
	private int extrapolatedPlaybackCount;
}
