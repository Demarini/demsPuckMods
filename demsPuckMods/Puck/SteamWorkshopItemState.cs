using System;

// Token: 0x020004F5 RID: 1269
public class SteamWorkshopItemState
{
	// Token: 0x06002E54 RID: 11860 RVA: 0x00078598 File Offset: 0x00076798
	public bool Equals(SteamWorkshopItemState other)
	{
		return this.Path == other.Path && this.Details == other.Details && this.Phase == other.Phase;
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x000785CC File Offset: 0x000767CC
	public override bool Equals(object obj)
	{
		SteamWorkshopItemState steamWorkshopItemState = obj as SteamWorkshopItemState;
		return steamWorkshopItemState != null && this.Equals(steamWorkshopItemState);
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x000785EC File Offset: 0x000767EC
	public override int GetHashCode()
	{
		return HashCode.Combine<string, SteamWorkshopItemDetails, SteamWorkshopItemPhase>(this.Path, this.Details, this.Phase);
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x00078605 File Offset: 0x00076805
	public override string ToString()
	{
		return string.Format("Path={0}, Details={1}, Phase={2}", this.Path, this.Details, this.Phase);
	}

	// Token: 0x0400119D RID: 4509
	public string Path;

	// Token: 0x0400119E RID: 4510
	public SteamWorkshopItemDetails Details;

	// Token: 0x0400119F RID: 4511
	public SteamWorkshopItemPhase Phase;
}
