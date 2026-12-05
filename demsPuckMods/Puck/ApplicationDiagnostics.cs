using System;

// Token: 0x02000012 RID: 18
public struct ApplicationDiagnostics
{
	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600006A RID: 106 RVA: 0x00002B3A File Offset: 0x00000D3A
	public float FramesPerSecond
	{
		get
		{
			if (this.WindowTime <= 0f)
			{
				return 0f;
			}
			return (float)this.FrameCount / this.WindowTime;
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00002B60 File Offset: 0x00000D60
	public static string DescribeHeader()
	{
		return string.Concat(new string[]
		{
			ApplicationDiagnostics.Column("uptime s"),
			ApplicationDiagnostics.Column("frames/s"),
			ApplicationDiagnostics.Column("frame time ms"),
			ApplicationDiagnostics.Column("p95 ms"),
			ApplicationDiagnostics.Column("max ms"),
			ApplicationDiagnostics.Column("GCs"),
			ApplicationDiagnostics.Column("max ms near GC"),
			ApplicationDiagnostics.Column("GC used MB"),
			ApplicationDiagnostics.Column("GC reserved MB"),
			ApplicationDiagnostics.Column("total used MB"),
			ApplicationDiagnostics.Column("system used MB"),
			ApplicationDiagnostics.Column("listeners"),
			ApplicationDiagnostics.Column("network objects"),
			ApplicationDiagnostics.Column("players")
		});
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00002C34 File Offset: 0x00000E34
	public string Describe()
	{
		return string.Concat(new string[]
		{
			ApplicationDiagnostics.Column(this.Uptime),
			ApplicationDiagnostics.Column(this.FramesPerSecond),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMilliseconds(this.AverageFrameTime)),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMilliseconds(this.P95FrameTime)),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMilliseconds(this.MaxFrameTime)),
			ApplicationDiagnostics.Column(this.GcCollectionCount),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMilliseconds(this.MaxFrameTimeNearGc)),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMegabytes(this.GcUsedBytes)),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMegabytes(this.GcReservedBytes)),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMegabytes(this.TotalUsedBytes)),
			ApplicationDiagnostics.Column(ApplicationDiagnostics.GetMegabytes(this.SystemUsedBytes)),
			ApplicationDiagnostics.Column(this.ListenerCount),
			ApplicationDiagnostics.Column(this.NetworkObjectCount),
			ApplicationDiagnostics.Column(this.PlayerCount)
		});
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00002D3E File Offset: 0x00000F3E
	private static string Column(string text)
	{
		return text.PadLeft(20);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00002D48 File Offset: 0x00000F48
	private static string Column(float value)
	{
		return ApplicationDiagnostics.Column(value.ToString("F1"));
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00002D5B File Offset: 0x00000F5B
	private static string Column(int value)
	{
		return ApplicationDiagnostics.Column(value.ToString());
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00002D69 File Offset: 0x00000F69
	private static float GetMilliseconds(double seconds)
	{
		return (float)(seconds * 1000.0);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00002D77 File Offset: 0x00000F77
	private static float GetMegabytes(long bytes)
	{
		return (float)bytes / 1048576f;
	}

	// Token: 0x04000014 RID: 20
	private const int ColumnWidth = 20;

	// Token: 0x04000015 RID: 21
	private const float BytesPerMegabyte = 1048576f;

	// Token: 0x04000016 RID: 22
	public float Uptime;

	// Token: 0x04000017 RID: 23
	public float WindowTime;

	// Token: 0x04000018 RID: 24
	public int FrameCount;

	// Token: 0x04000019 RID: 25
	public double AverageFrameTime;

	// Token: 0x0400001A RID: 26
	public double P95FrameTime;

	// Token: 0x0400001B RID: 27
	public double MaxFrameTime;

	// Token: 0x0400001C RID: 28
	public int GcCollectionCount;

	// Token: 0x0400001D RID: 29
	public double MaxFrameTimeNearGc;

	// Token: 0x0400001E RID: 30
	public long GcUsedBytes;

	// Token: 0x0400001F RID: 31
	public long GcReservedBytes;

	// Token: 0x04000020 RID: 32
	public long TotalUsedBytes;

	// Token: 0x04000021 RID: 33
	public long SystemUsedBytes;

	// Token: 0x04000022 RID: 34
	public int ListenerCount;

	// Token: 0x04000023 RID: 35
	public int NetworkObjectCount;

	// Token: 0x04000024 RID: 36
	public int PlayerCount;
}
