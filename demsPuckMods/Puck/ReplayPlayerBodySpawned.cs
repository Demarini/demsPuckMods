using System;
using Unity.Collections;
using UnityEngine;

// Token: 0x020003C7 RID: 967
public struct ReplayPlayerBodySpawned
{
	// Token: 0x04000D5B RID: 3419
	public ulong OwnerClientId;

	// Token: 0x04000D5C RID: 3420
	public Vector3 Position;

	// Token: 0x04000D5D RID: 3421
	public Quaternion Rotation;

	// Token: 0x04000D5E RID: 3422
	public PlayerGameState GameState;

	// Token: 0x04000D5F RID: 3423
	public PlayerCustomizationState CustomizationState;

	// Token: 0x04000D60 RID: 3424
	public FixedString32Bytes Username;

	// Token: 0x04000D61 RID: 3425
	public int Number;

	// Token: 0x04000D62 RID: 3426
	public ReplayTrack<ReplayPoseSample> PoseTrack;

	// Token: 0x04000D63 RID: 3427
	public ReplayTrack<ReplayPlayerBodyStateSample> StateTrack;

	// Token: 0x04000D64 RID: 3428
	public ReplayTrack<ReplayPlayerInputSample> InputTrack;
}
