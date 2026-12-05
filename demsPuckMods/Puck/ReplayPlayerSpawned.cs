using System;
using Unity.Collections;

// Token: 0x020003C9 RID: 969
public struct ReplayPlayerSpawned
{
	// Token: 0x04000D66 RID: 3430
	public ulong OwnerClientId;

	// Token: 0x04000D67 RID: 3431
	public PlayerGameState GameState;

	// Token: 0x04000D68 RID: 3432
	public PlayerCustomizationState CustomizationState;

	// Token: 0x04000D69 RID: 3433
	public PlayerHandedness Handedness;

	// Token: 0x04000D6A RID: 3434
	public FixedString32Bytes SteamId;

	// Token: 0x04000D6B RID: 3435
	public FixedString32Bytes Username;

	// Token: 0x04000D6C RID: 3436
	public int Number;

	// Token: 0x04000D6D RID: 3437
	public int PatreonLevel;

	// Token: 0x04000D6E RID: 3438
	public int AdminLevel;

	// Token: 0x04000D6F RID: 3439
	public int Mmr;

	// Token: 0x04000D70 RID: 3440
	public bool IsPatreonLevelHidden;

	// Token: 0x04000D71 RID: 3441
	public bool IsAdminLevelHidden;

	// Token: 0x04000D72 RID: 3442
	public bool IsMuted;
}
