using System;
using UnityEngine;

// Token: 0x020004F3 RID: 1267
public class SteamWorkshopItemDetailsState
{
	// Token: 0x06002E4F RID: 11855 RVA: 0x00078434 File Offset: 0x00076634
	public bool Equals(SteamWorkshopItemDetailsState other)
	{
		return this.Title == other.Title && this.Description == other.Description && this.PreviewUrl == other.PreviewUrl && this.Subscriptions == other.Subscriptions && this.Upvotes == other.Upvotes && this.Downvotes == other.Downvotes && this.Metadata == other.Metadata && this.PreviewTexture == other.PreviewTexture;
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x000784CC File Offset: 0x000766CC
	public override bool Equals(object obj)
	{
		SteamWorkshopItemDetailsState steamWorkshopItemDetailsState = obj as SteamWorkshopItemDetailsState;
		return steamWorkshopItemDetailsState != null && this.Equals(steamWorkshopItemDetailsState);
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x000784EC File Offset: 0x000766EC
	public override int GetHashCode()
	{
		return HashCode.Combine<string, string, string, int, int, int, string, Texture2D>(this.Title, this.Description, this.PreviewUrl, this.Subscriptions, this.Upvotes, this.Downvotes, this.Metadata, this.PreviewTexture);
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x00078524 File Offset: 0x00076724
	public override string ToString()
	{
		return string.Format("Title={0}, Description={1}, PreviewUrl={2}, Subscriptions={3}, Upvotes={4}, Downvotes={5}, Metadata={6}, PreviewTexture={7}", new object[]
		{
			this.Title,
			this.Description,
			this.PreviewUrl,
			this.Subscriptions,
			this.Upvotes,
			this.Downvotes,
			this.Metadata,
			this.PreviewTexture
		});
	}

	// Token: 0x04001190 RID: 4496
	public string Title;

	// Token: 0x04001191 RID: 4497
	public string Description;

	// Token: 0x04001192 RID: 4498
	public string PreviewUrl;

	// Token: 0x04001193 RID: 4499
	public int Subscriptions;

	// Token: 0x04001194 RID: 4500
	public int Upvotes;

	// Token: 0x04001195 RID: 4501
	public int Downvotes;

	// Token: 0x04001196 RID: 4502
	public string Metadata;

	// Token: 0x04001197 RID: 4503
	public Texture2D PreviewTexture;
}
