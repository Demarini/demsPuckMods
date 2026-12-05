using System;

// Token: 0x020003FB RID: 1019
public struct SynchronizedObjectServerDiagnosticsData
{
	// Token: 0x06002342 RID: 9026 RVA: 0x000612DC File Offset: 0x0005F4DC
	public string DescribeHeader()
	{
		string str = "player".PadRight(24) + SynchronizedObjectPlayerDiagnosticsData.Column("default");
		for (int i = 0; i < this.BandMinDistances.Length; i++)
		{
			str += SynchronizedObjectPlayerDiagnosticsData.Column(string.Format("{0} m", this.BandMinDistances[i]));
		}
		return str + SynchronizedObjectPlayerDiagnosticsData.Column("culled") + SynchronizedObjectPlayerDiagnosticsData.Column("noOrigin");
	}

	// Token: 0x04000E8C RID: 3724
	public float[] BandMinDistances;

	// Token: 0x04000E8D RID: 3725
	public SynchronizedObjectPlayerDiagnosticsData[] Players;
}
