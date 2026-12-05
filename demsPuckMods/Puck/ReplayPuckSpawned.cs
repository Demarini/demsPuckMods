using System;
using UnityEngine;

// Token: 0x020003CC RID: 972
public struct ReplayPuckSpawned
{
	// Token: 0x04000D76 RID: 3446
	public ulong NetworkObjectId;

	// Token: 0x04000D77 RID: 3447
	public Vector3 Position;

	// Token: 0x04000D78 RID: 3448
	public Quaternion Rotation;

	// Token: 0x04000D79 RID: 3449
	public ReplayTrack<ReplayPoseSample> PoseTrack;
}
