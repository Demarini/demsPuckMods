using System;

// Token: 0x020003F6 RID: 1014
public struct SynchronizedObjectPlayerDiagnosticsData
{
	// Token: 0x06002324 RID: 8996 RVA: 0x00060CB4 File Offset: 0x0005EEB4
	public string Describe()
	{
		string str = this.DescribePlayer() + SynchronizedObjectPlayerDiagnosticsData.Column(this.DefaultCount);
		for (int i = 0; i < this.BandCounts.Length; i++)
		{
			str += SynchronizedObjectPlayerDiagnosticsData.Column(this.BandCounts[i]);
		}
		return str + SynchronizedObjectPlayerDiagnosticsData.Column(this.CulledCount) + SynchronizedObjectPlayerDiagnosticsData.Column(this.NoOriginCount);
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x00060D1B File Offset: 0x0005EF1B
	public static string Column(string text)
	{
		return text.PadLeft(10);
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x00060D25 File Offset: 0x0005EF25
	private static string Column(int value)
	{
		return SynchronizedObjectPlayerDiagnosticsData.Column(value.ToString());
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x00060D34 File Offset: 0x0005EF34
	private string DescribePlayer()
	{
		string text = string.Format("{0} ({1})", this.Username, this.ClientId);
		if (text.Length >= 24)
		{
			text = text.Substring(0, 23);
		}
		return text.PadRight(24);
	}

	// Token: 0x04000E73 RID: 3699
	public const int PLAYER_COLUMN_WIDTH = 24;

	// Token: 0x04000E74 RID: 3700
	public const int COLUMN_WIDTH = 10;

	// Token: 0x04000E75 RID: 3701
	public ulong ClientId;

	// Token: 0x04000E76 RID: 3702
	public string Username;

	// Token: 0x04000E77 RID: 3703
	public int DefaultCount;

	// Token: 0x04000E78 RID: 3704
	public int CulledCount;

	// Token: 0x04000E79 RID: 3705
	public int NoOriginCount;

	// Token: 0x04000E7A RID: 3706
	public int[] BandCounts;
}
