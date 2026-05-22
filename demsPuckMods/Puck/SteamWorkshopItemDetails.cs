using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000142 RID: 322
public class SteamWorkshopItemDetails
{
	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x0600098F RID: 2447 RVA: 0x0002DC6C File Offset: 0x0002BE6C
	// (set) Token: 0x06000990 RID: 2448 RVA: 0x0002DC74 File Offset: 0x0002BE74
	public SteamWorkshopItemDetailsState State
	{
		get
		{
			return this.state;
		}
		set
		{
			if (this.state.Equals(value))
			{
				return;
			}
			SteamWorkshopItemDetailsState oldState = this.state;
			this.state = value;
			this.OnStateChanged(oldState, this.state);
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000991 RID: 2449 RVA: 0x0002DCAB File Offset: 0x0002BEAB
	public string Title
	{
		get
		{
			return this.State.Title;
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06000992 RID: 2450 RVA: 0x0002DCB8 File Offset: 0x0002BEB8
	public string Description
	{
		get
		{
			return this.State.Description;
		}
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06000993 RID: 2451 RVA: 0x0002DCC5 File Offset: 0x0002BEC5
	public string PreviewUrl
	{
		get
		{
			return this.State.PreviewUrl;
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06000994 RID: 2452 RVA: 0x0002DCD2 File Offset: 0x0002BED2
	public int Subscriptions
	{
		get
		{
			return this.State.Subscriptions;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06000995 RID: 2453 RVA: 0x0002DCDF File Offset: 0x0002BEDF
	public int Upvotes
	{
		get
		{
			return this.State.Upvotes;
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06000996 RID: 2454 RVA: 0x0002DCEC File Offset: 0x0002BEEC
	public int Downvotes
	{
		get
		{
			return this.State.Downvotes;
		}
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000997 RID: 2455 RVA: 0x0002DCF9 File Offset: 0x0002BEF9
	public string Metadata
	{
		get
		{
			return this.State.Metadata;
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000998 RID: 2456 RVA: 0x0002DD06 File Offset: 0x0002BF06
	public Texture2D PreviewTexture
	{
		get
		{
			return this.State.PreviewTexture;
		}
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x0002DD14 File Offset: 0x0002BF14
	public SteamWorkshopItemDetails(string title, string description, string previewUrl, int subscriptions, int upvotes, int downvotes, string metadata)
	{
		this.state = new SteamWorkshopItemDetailsState
		{
			Title = title,
			Description = description,
			PreviewUrl = previewUrl,
			Subscriptions = subscriptions,
			Upvotes = upvotes,
			Downvotes = downvotes,
			Metadata = metadata
		};
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x0002DD67 File Offset: 0x0002BF67
	public void Initialize()
	{
		MonoBehaviourSingleton<ThreadManager>.Instance.Enqueue(this.DownloadPreviewTexture());
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0002DD79 File Offset: 0x0002BF79
	public void Dispose()
	{
		this.StateChanged = null;
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x0002DD84 File Offset: 0x0002BF84
	public void SetState(Dictionary<string, object> updates)
	{
		SteamWorkshopItemDetailsState steamWorkshopItemDetailsState = new SteamWorkshopItemDetailsState
		{
			Title = (updates.ContainsKey("title") ? ((string)updates["title"]) : this.State.Title),
			Description = (updates.ContainsKey("description") ? ((string)updates["description"]) : this.State.Description),
			PreviewUrl = (updates.ContainsKey("previewUrl") ? ((string)updates["previewUrl"]) : this.State.PreviewUrl),
			Subscriptions = (updates.ContainsKey("subscriptions") ? ((int)updates["subscriptions"]) : this.State.Subscriptions),
			Upvotes = (updates.ContainsKey("upvotes") ? ((int)updates["upvotes"]) : this.State.Upvotes),
			Downvotes = (updates.ContainsKey("downvotes") ? ((int)updates["downvotes"]) : this.State.Downvotes),
			Metadata = (updates.ContainsKey("metadata") ? ((string)updates["metadata"]) : this.State.Metadata),
			PreviewTexture = (updates.ContainsKey("previewTexture") ? ((Texture2D)updates["previewTexture"]) : this.State.PreviewTexture)
		};
		this.State = steamWorkshopItemDetailsState;
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x0002DF1E File Offset: 0x0002C11E
	private IEnumerator DownloadPreviewTexture()
	{
		SteamWorkshopItemDetails.<DownloadPreviewTexture>d__26 <DownloadPreviewTexture>d__ = new SteamWorkshopItemDetails.<DownloadPreviewTexture>d__26(0);
		<DownloadPreviewTexture>d__.<>4__this = this;
		return <DownloadPreviewTexture>d__;
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x0002DF2D File Offset: 0x0002C12D
	private void OnStateChanged(SteamWorkshopItemDetailsState oldState, SteamWorkshopItemDetailsState newState)
	{
		Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> stateChanged = this.StateChanged;
		if (stateChanged == null)
		{
			return;
		}
		stateChanged(oldState, newState);
	}

	// Token: 0x040005A0 RID: 1440
	private static readonly global::Logger Logger = new global::Logger("SteamWorkshopItemDetails");

	// Token: 0x040005A1 RID: 1441
	private SteamWorkshopItemDetailsState state;

	// Token: 0x040005A2 RID: 1442
	public Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> StateChanged;
}
