using System;

// Token: 0x020001F8 RID: 504
public struct NetworkDiagnostics
{
	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06000F0E RID: 3854 RVA: 0x0002083F File Offset: 0x0001EA3F
	public float SentKilobytesPerSecond
	{
		get
		{
			return this.GetKilobytesPerSecond(this.SentWireByteCount);
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0002084D File Offset: 0x0001EA4D
	public float ReceivedKilobytesPerSecond
	{
		get
		{
			return this.GetKilobytesPerSecond(this.ReceivedWireByteCount);
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06000F10 RID: 3856 RVA: 0x0002085B File Offset: 0x0001EA5B
	public float SentPacketsPerSecond
	{
		get
		{
			return this.GetPerSecond(this.SentPacketCount);
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00020869 File Offset: 0x0001EA69
	public float ReceivedPacketsPerSecond
	{
		get
		{
			return this.GetPerSecond(this.ReceivedPacketCount);
		}
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x00020878 File Offset: 0x0001EA78
	public static string DescribeHeader()
	{
		return string.Concat(new string[]
		{
			NetworkDiagnostics.Column("sent KB/s"),
			NetworkDiagnostics.Column("sent packets/s"),
			NetworkDiagnostics.Column("received KB/s"),
			NetworkDiagnostics.Column("received packets/s"),
			NetworkDiagnostics.Column("max stall ms")
		});
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x000208D4 File Offset: 0x0001EAD4
	public string Describe()
	{
		return string.Concat(new string[]
		{
			NetworkDiagnostics.Column(this.SentKilobytesPerSecond),
			NetworkDiagnostics.Column(this.SentPacketsPerSecond),
			NetworkDiagnostics.Column(this.ReceivedKilobytesPerSecond),
			NetworkDiagnostics.Column(this.ReceivedPacketsPerSecond),
			NetworkDiagnostics.Column((float)(this.MaxStallTime * 1000.0))
		});
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00002D3E File Offset: 0x00000F3E
	private static string Column(string text)
	{
		return text.PadLeft(20);
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x0002093D File Offset: 0x0001EB3D
	private static string Column(float value)
	{
		return NetworkDiagnostics.Column(value.ToString("F1"));
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x00020950 File Offset: 0x0001EB50
	private float GetKilobytesPerSecond(ulong byteCount)
	{
		return this.GetPerSecond(byteCount) / 1024f;
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x0002095F File Offset: 0x0001EB5F
	private float GetPerSecond(ulong count)
	{
		if (this.WindowTime <= 0f)
		{
			return 0f;
		}
		return count / this.WindowTime;
	}

	// Token: 0x04000537 RID: 1335
	private const int ColumnWidth = 20;

	// Token: 0x04000538 RID: 1336
	public float WindowTime;

	// Token: 0x04000539 RID: 1337
	public double MaxStallTime;

	// Token: 0x0400053A RID: 1338
	public ulong SentWireByteCount;

	// Token: 0x0400053B RID: 1339
	public ulong ReceivedWireByteCount;

	// Token: 0x0400053C RID: 1340
	public ulong SentPacketCount;

	// Token: 0x0400053D RID: 1341
	public ulong ReceivedPacketCount;
}
