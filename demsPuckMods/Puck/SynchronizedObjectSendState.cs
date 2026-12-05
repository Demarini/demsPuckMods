using System;

// Token: 0x020003F9 RID: 1017
public struct SynchronizedObjectSendState
{
	// Token: 0x04000E81 RID: 3713
	public SynchronizedObjectLodSelection LodSelection;

	// Token: 0x04000E82 RID: 3714
	public SynchronizedObjectData LastSentData;

	// Token: 0x04000E83 RID: 3715
	public bool HasLastSentData;

	// Token: 0x04000E84 RID: 3716
	public bool IsAwake;

	// Token: 0x04000E85 RID: 3717
	public uint LastFullSendTick;
}
