using System;

// Token: 0x020003E7 RID: 999
public class SynchronizedObjectTimeline
{
	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x060022B2 RID: 8882 RVA: 0x0005F4C1 File Offset: 0x0005D6C1
	// (set) Token: 0x060022B3 RID: 8883 RVA: 0x0005F4C9 File Offset: 0x0005D6C9
	public bool IsInitialized { get; private set; }

	// Token: 0x17000577 RID: 1399
	// (get) Token: 0x060022B4 RID: 8884 RVA: 0x0005F4D2 File Offset: 0x0005D6D2
	public double Time
	{
		get
		{
			return this.localTimeline;
		}
	}

	// Token: 0x17000578 RID: 1400
	// (get) Token: 0x060022B5 RID: 8885 RVA: 0x0005F4DA File Offset: 0x0005D6DA
	public double Timescale
	{
		get
		{
			return this.localTimescale;
		}
	}

	// Token: 0x060022B6 RID: 8886 RVA: 0x0005F4E2 File Offset: 0x0005D6E2
	public void Configure(int sampleRate, float timescaleCorrectionGain, float maxTimescaleCorrection, int driftEmaDuration, float maxDriftTime)
	{
		this.timescaleCorrectionGain = timescaleCorrectionGain;
		this.maxTimescaleCorrection = maxTimescaleCorrection;
		this.maxDriftTime = maxDriftTime;
		this.driftEma = new ExponentialMovingAverage(Math.Max(1, sampleRate * driftEmaDuration));
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x0005F510 File Offset: 0x0005D710
	public bool Adjust(double serverTime)
	{
		if (!this.IsInitialized)
		{
			this.localTimeline = serverTime;
			this.IsInitialized = true;
		}
		double num = serverTime - this.localTimeline;
		if (this.IsBeyondSnapThreshold(num))
		{
			this.Snap(serverTime);
			return true;
		}
		this.driftEma.Add(num);
		double num2 = Math.Clamp(this.driftEma.Value * (double)this.timescaleCorrectionGain, (double)(-(double)this.maxTimescaleCorrection), (double)this.maxTimescaleCorrection);
		this.localTimescale = 1.0 + num2;
		return false;
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x0005F594 File Offset: 0x0005D794
	private bool IsBeyondSnapThreshold(double driftTime)
	{
		return this.maxDriftTime > 0f && Math.Abs(driftTime) > (double)this.maxDriftTime;
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x0005F5B4 File Offset: 0x0005D7B4
	private void Snap(double serverTime)
	{
		this.localTimeline = serverTime;
		this.localTimescale = 1.0;
		this.driftEma.Reset();
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x0005F5D7 File Offset: 0x0005D7D7
	public void Step(double deltaTime)
	{
		NetworkUtils.StepTime(deltaTime, ref this.localTimeline, this.localTimescale);
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x0005F5EB File Offset: 0x0005D7EB
	public void Reset()
	{
		this.localTimeline = 0.0;
		this.localTimescale = 1.0;
		this.IsInitialized = false;
		this.driftEma.Reset();
	}

	// Token: 0x04000E0A RID: 3594
	private double localTimeline;

	// Token: 0x04000E0B RID: 3595
	private double localTimescale = 1.0;

	// Token: 0x04000E0C RID: 3596
	private float timescaleCorrectionGain = 2f;

	// Token: 0x04000E0D RID: 3597
	private float maxTimescaleCorrection = 0.04f;

	// Token: 0x04000E0E RID: 3598
	private float maxDriftTime;

	// Token: 0x04000E0F RID: 3599
	private ExponentialMovingAverage driftEma;
}
