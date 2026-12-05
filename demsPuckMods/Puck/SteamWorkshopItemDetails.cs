using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020004F1 RID: 1265
public class SteamWorkshopItemDetails
{
	// Token: 0x17000700 RID: 1792
	// (get) Token: 0x06002E3A RID: 11834 RVA: 0x00078064 File Offset: 0x00076264
	// (set) Token: 0x06002E3B RID: 11835 RVA: 0x0007806C File Offset: 0x0007626C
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

	// Token: 0x17000701 RID: 1793
	// (get) Token: 0x06002E3C RID: 11836 RVA: 0x000780A3 File Offset: 0x000762A3
	public string Title
	{
		get
		{
			return this.State.Title;
		}
	}

	// Token: 0x17000702 RID: 1794
	// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000780B0 File Offset: 0x000762B0
	public string Description
	{
		get
		{
			return this.State.Description;
		}
	}

	// Token: 0x17000703 RID: 1795
	// (get) Token: 0x06002E3E RID: 11838 RVA: 0x000780BD File Offset: 0x000762BD
	public string PreviewUrl
	{
		get
		{
			return this.State.PreviewUrl;
		}
	}

	// Token: 0x17000704 RID: 1796
	// (get) Token: 0x06002E3F RID: 11839 RVA: 0x000780CA File Offset: 0x000762CA
	public int Subscriptions
	{
		get
		{
			return this.State.Subscriptions;
		}
	}

	// Token: 0x17000705 RID: 1797
	// (get) Token: 0x06002E40 RID: 11840 RVA: 0x000780D7 File Offset: 0x000762D7
	public int Upvotes
	{
		get
		{
			return this.State.Upvotes;
		}
	}

	// Token: 0x17000706 RID: 1798
	// (get) Token: 0x06002E41 RID: 11841 RVA: 0x000780E4 File Offset: 0x000762E4
	public int Downvotes
	{
		get
		{
			return this.State.Downvotes;
		}
	}

	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x06002E42 RID: 11842 RVA: 0x000780F1 File Offset: 0x000762F1
	public string Metadata
	{
		get
		{
			return this.State.Metadata;
		}
	}

	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x06002E43 RID: 11843 RVA: 0x000780FE File Offset: 0x000762FE
	public Texture2D PreviewTexture
	{
		get
		{
			return this.State.PreviewTexture;
		}
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x0007810C File Offset: 0x0007630C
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

	// Token: 0x06002E45 RID: 11845 RVA: 0x0007815F File Offset: 0x0007635F
	public void Initialize()
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		this.DownloadPreviewTexture();
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x0007816F File Offset: 0x0007636F
	public void Dispose()
	{
		this.StateChanged = null;
	}

	// Token: 0x06002E47 RID: 11847 RVA: 0x00078178 File Offset: 0x00076378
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

	// Token: 0x06002E48 RID: 11848 RVA: 0x00078314 File Offset: 0x00076514
	private void DownloadPreviewTexture()
	{
		SteamWorkshopItemDetails.Logger.Info("Downloading preview texture from " + this.State.PreviewUrl);
		UnityWebRequest request = UnityWebRequestTexture.GetTexture(this.State.PreviewUrl);
		request.SendWebRequest().completed += delegate(AsyncOperation _)
		{
			this.OnPreviewTextureRequestCompleted(request);
		};
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x00078380 File Offset: 0x00076580
	private void OnPreviewTextureRequestCompleted(UnityWebRequest request)
	{
		try
		{
			if (request.result != UnityWebRequest.Result.Success)
			{
				SteamWorkshopItemDetails.Logger.Error("Failed to download preview texture from " + this.State.PreviewUrl + ": " + request.error);
			}
			else
			{
				this.SetState(new Dictionary<string, object>
				{
					{
						"previewTexture",
						DownloadHandlerTexture.GetContent(request)
					}
				});
			}
		}
		finally
		{
			if (request != null)
			{
				((IDisposable)request).Dispose();
			}
		}
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x000783FC File Offset: 0x000765FC
	private void OnStateChanged(SteamWorkshopItemDetailsState oldState, SteamWorkshopItemDetailsState newState)
	{
		Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> stateChanged = this.StateChanged;
		if (stateChanged == null)
		{
			return;
		}
		stateChanged(oldState, newState);
	}

	// Token: 0x0400118B RID: 4491
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SteamWorkshopItemDetails");

	// Token: 0x0400118C RID: 4492
	private SteamWorkshopItemDetailsState state;

	// Token: 0x0400118D RID: 4493
	public Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> StateChanged;
}
