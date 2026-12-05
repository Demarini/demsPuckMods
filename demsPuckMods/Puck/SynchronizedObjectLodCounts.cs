using System;

// Token: 0x020003F2 RID: 1010
public class SynchronizedObjectLodCounts
{
	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x0600230F RID: 8975 RVA: 0x0006089F File Offset: 0x0005EA9F
	public int DefaultCount
	{
		get
		{
			return this.defaultCount;
		}
	}

	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x06002310 RID: 8976 RVA: 0x000608A7 File Offset: 0x0005EAA7
	public int CulledCount
	{
		get
		{
			return this.culledCount;
		}
	}

	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06002311 RID: 8977 RVA: 0x000608AF File Offset: 0x0005EAAF
	public int NoOriginCount
	{
		get
		{
			return this.noOriginCount;
		}
	}

	// Token: 0x06002312 RID: 8978 RVA: 0x000608B7 File Offset: 0x0005EAB7
	public void Configure(int bandCount)
	{
		if (this.bandCounts.Length != bandCount)
		{
			this.bandCounts = new int[bandCount];
		}
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x000608D0 File Offset: 0x0005EAD0
	public void Clear()
	{
		for (int i = 0; i < this.bandCounts.Length; i++)
		{
			this.bandCounts[i] = 0;
		}
		this.defaultCount = 0;
		this.culledCount = 0;
		this.noOriginCount = 0;
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x00060910 File Offset: 0x0005EB10
	public void Add(in SynchronizedObjectLodSelection selection)
	{
		switch (selection.Source)
		{
		case SynchronizedObjectLodSource.Band:
			this.AddBand(selection.BandIndex);
			return;
		case SynchronizedObjectLodSource.Culled:
			this.culledCount++;
			return;
		case SynchronizedObjectLodSource.NoOrigin:
			this.noOriginCount++;
			return;
		default:
			this.defaultCount++;
			return;
		}
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x00060973 File Offset: 0x0005EB73
	public int[] TakeBandCounts()
	{
		return (int[])this.bandCounts.Clone();
	}

	// Token: 0x06002316 RID: 8982 RVA: 0x00060985 File Offset: 0x0005EB85
	private void AddBand(int bandIndex)
	{
		if (bandIndex < 0 || bandIndex >= this.bandCounts.Length)
		{
			return;
		}
		this.bandCounts[bandIndex]++;
	}

	// Token: 0x04000E5C RID: 3676
	private int[] bandCounts = new int[0];

	// Token: 0x04000E5D RID: 3677
	private int defaultCount;

	// Token: 0x04000E5E RID: 3678
	private int culledCount;

	// Token: 0x04000E5F RID: 3679
	private int noOriginCount;
}
