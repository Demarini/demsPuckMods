using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020003F3 RID: 1011
public struct SynchronizedObjectLodSelection
{
	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x06002318 RID: 8984 RVA: 0x000609BC File Offset: 0x0005EBBC
	public bool IsCulled
	{
		get
		{
			return this.Source == SynchronizedObjectLodSource.Culled;
		}
	}

	// Token: 0x04000E60 RID: 3680
	public const int NO_BAND_INDEX = -1;

	// Token: 0x04000E61 RID: 3681
	[NoAutoStaticsCleanup]
	public static readonly SynchronizedObjectLodSelection Default = new SynchronizedObjectLodSelection
	{
		BandIndex = -1,
		TickRateDivisor = 1
	};

	// Token: 0x04000E62 RID: 3682
	public int BandIndex;

	// Token: 0x04000E63 RID: 3683
	public SynchronizedObjectLodSource Source;

	// Token: 0x04000E64 RID: 3684
	public byte TickRateDivisor;

	// Token: 0x04000E65 RID: 3685
	public bool UseHighPrecisionRotation;
}
