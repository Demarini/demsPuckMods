using System;
using System.Collections.Generic;

// Token: 0x020003FA RID: 1018
public class SynchronizedObjectServerDiagnostics
{
	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x06002338 RID: 9016 RVA: 0x00061094 File Offset: 0x0005F294
	private bool IsEnabled
	{
		get
		{
			return this.reportInterval > 0f;
		}
	}

	// Token: 0x06002339 RID: 9017 RVA: 0x000610A3 File Offset: 0x0005F2A3
	public void Configure(float reportInterval, SynchronizedObjectBandSettings[] lodBands)
	{
		this.reportInterval = reportInterval;
		this.lodBands = lodBands;
		this.lodCounts.Configure((lodBands != null) ? lodBands.Length : 0);
	}

	// Token: 0x0600233A RID: 9018 RVA: 0x000610C8 File Offset: 0x0005F2C8
	public void Step(float deltaTime)
	{
		this.isReportDue = false;
		if (!this.IsEnabled)
		{
			return;
		}
		this.reportTimer += deltaTime;
		if (this.reportTimer < this.reportInterval)
		{
			return;
		}
		this.reportTimer = 0f;
		this.isReportDue = true;
		this.playersData.Clear();
	}

	// Token: 0x0600233B RID: 9019 RVA: 0x0006111F File Offset: 0x0005F31F
	public SynchronizedObjectLodCounts BeginPlayer()
	{
		if (!this.isReportDue)
		{
			return null;
		}
		this.lodCounts.Clear();
		return this.lodCounts;
	}

	// Token: 0x0600233C RID: 9020 RVA: 0x0006113C File Offset: 0x0005F33C
	public void EndPlayer(SynchronizedPlayerState playerState)
	{
		if (!this.isReportDue)
		{
			return;
		}
		this.playersData.Add(this.BuildPlayerData(playerState.Player));
	}

	// Token: 0x0600233D RID: 9021 RVA: 0x00061160 File Offset: 0x0005F360
	public bool TryGetData(out SynchronizedObjectServerDiagnosticsData data)
	{
		data = default(SynchronizedObjectServerDiagnosticsData);
		if (!this.isReportDue || this.playersData.Count == 0)
		{
			return false;
		}
		data = new SynchronizedObjectServerDiagnosticsData
		{
			BandMinDistances = this.TakeBandMinDistances(),
			Players = this.playersData.ToArray()
		};
		return true;
	}

	// Token: 0x0600233E RID: 9022 RVA: 0x000611BA File Offset: 0x0005F3BA
	public void Reset()
	{
		this.reportTimer = 0f;
		this.isReportDue = false;
		this.playersData.Clear();
	}

	// Token: 0x0600233F RID: 9023 RVA: 0x000611DC File Offset: 0x0005F3DC
	private float[] TakeBandMinDistances()
	{
		float[] array = new float[(this.lodBands != null) ? this.lodBands.Length : 0];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = this.lodBands[i].MinDistance;
		}
		return array;
	}

	// Token: 0x06002340 RID: 9024 RVA: 0x00061228 File Offset: 0x0005F428
	private SynchronizedObjectPlayerDiagnosticsData BuildPlayerData(Player player)
	{
		return new SynchronizedObjectPlayerDiagnosticsData
		{
			ClientId = (player ? player.OwnerClientId : 0UL),
			Username = (player ? player.Username : "unknown"),
			DefaultCount = this.lodCounts.DefaultCount,
			CulledCount = this.lodCounts.CulledCount,
			NoOriginCount = this.lodCounts.NoOriginCount,
			BandCounts = this.lodCounts.TakeBandCounts()
		};
	}

	// Token: 0x04000E86 RID: 3718
	private SynchronizedObjectLodCounts lodCounts = new SynchronizedObjectLodCounts();

	// Token: 0x04000E87 RID: 3719
	private List<SynchronizedObjectPlayerDiagnosticsData> playersData = new List<SynchronizedObjectPlayerDiagnosticsData>();

	// Token: 0x04000E88 RID: 3720
	private SynchronizedObjectBandSettings[] lodBands;

	// Token: 0x04000E89 RID: 3721
	private float reportInterval;

	// Token: 0x04000E8A RID: 3722
	private float reportTimer;

	// Token: 0x04000E8B RID: 3723
	private bool isReportDue;
}
