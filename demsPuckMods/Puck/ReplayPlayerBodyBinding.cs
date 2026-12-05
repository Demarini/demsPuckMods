using System;

// Token: 0x020003C5 RID: 965
public struct ReplayPlayerBodyBinding
{
	// Token: 0x04000D57 RID: 3415
	public PlayerBody PlayerBody;

	// Token: 0x04000D58 RID: 3416
	public ReplayTrack<ReplayPlayerBodyStateSample> StateTrack;

	// Token: 0x04000D59 RID: 3417
	public ReplayTrack<ReplayPlayerInputSample> InputTrack;
}
