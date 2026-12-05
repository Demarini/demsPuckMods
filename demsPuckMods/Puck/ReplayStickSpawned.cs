using System;
using UnityEngine;

// Token: 0x020003D1 RID: 977
public struct ReplayStickSpawned
{
	// Token: 0x04000D8A RID: 3466
	public ulong OwnerClientId;

	// Token: 0x04000D8B RID: 3467
	public Vector3 Position;

	// Token: 0x04000D8C RID: 3468
	public Quaternion Rotation;

	// Token: 0x04000D8D RID: 3469
	public ReplayTrack<ReplayPoseSample> PoseTrack;
}
