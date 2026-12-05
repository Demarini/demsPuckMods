using System;
using System.Collections.Generic;

// Token: 0x020004F0 RID: 1264
public class SteamWorkshopItem
{
	// Token: 0x170006FC RID: 1788
	// (get) Token: 0x06002E2E RID: 11822 RVA: 0x00077D61 File Offset: 0x00075F61
	// (set) Token: 0x06002E2F RID: 11823 RVA: 0x00077D6C File Offset: 0x00075F6C
	public SteamWorkshopItemState State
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
			SteamWorkshopItemState oldState = this.state;
			this.state = value;
			this.OnStateChanged(oldState, this.state);
		}
	}

	// Token: 0x170006FD RID: 1789
	// (get) Token: 0x06002E30 RID: 11824 RVA: 0x00077DA3 File Offset: 0x00075FA3
	public string Path
	{
		get
		{
			return this.State.Path;
		}
	}

	// Token: 0x170006FE RID: 1790
	// (get) Token: 0x06002E31 RID: 11825 RVA: 0x00077DB0 File Offset: 0x00075FB0
	public SteamWorkshopItemDetails Details
	{
		get
		{
			return this.State.Details;
		}
	}

	// Token: 0x170006FF RID: 1791
	// (get) Token: 0x06002E32 RID: 11826 RVA: 0x00077DBD File Offset: 0x00075FBD
	public SteamWorkshopItemPhase Phase
	{
		get
		{
			return this.State.Phase;
		}
	}

	// Token: 0x06002E33 RID: 11827 RVA: 0x00077DCA File Offset: 0x00075FCA
	public SteamWorkshopItem(string id, string path = null)
	{
		this.Id = id;
		this.state = new SteamWorkshopItemState
		{
			Path = path
		};
	}

	// Token: 0x06002E34 RID: 11828 RVA: 0x00077DF6 File Offset: 0x00075FF6
	public virtual void Initialize()
	{
		this.eventListener.Subscribe<SteamWorkshopItemDetailsReceived>(new Action<SteamWorkshopItemDetailsReceived>(this.OnSteamWorkshopItemDetailsReceived));
		SteamWorkshopManager.GetItemDetails(new string[]
		{
			this.Id
		});
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x00077E23 File Offset: 0x00076023
	public virtual void Dispose()
	{
		if (this.State.Details != null)
		{
			this.State.Details.Dispose();
		}
		this.StateChanged = null;
		this.DetailsStateChanged = null;
		this.eventListener.Dispose();
	}

	// Token: 0x06002E36 RID: 11830 RVA: 0x00077E5C File Offset: 0x0007605C
	public void SetState(Dictionary<string, object> updates)
	{
		SteamWorkshopItemState steamWorkshopItemState = new SteamWorkshopItemState
		{
			Path = (updates.ContainsKey("path") ? ((string)updates["path"]) : this.State.Path),
			Details = (updates.ContainsKey("details") ? ((SteamWorkshopItemDetails)updates["details"]) : this.State.Details),
			Phase = (updates.ContainsKey("phase") ? ((SteamWorkshopItemPhase)updates["phase"]) : this.State.Phase)
		};
		this.State = steamWorkshopItemState;
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x00077F08 File Offset: 0x00076108
	private void OnSteamWorkshopItemDetailsReceived(SteamWorkshopItemDetailsReceived message)
	{
		string title = message.Title;
		string description = message.Description;
		string previewUrl = message.PreviewUrl;
		int subscriptions = message.Subscriptions;
		int upvotes = message.Upvotes;
		int downvotes = message.Downvotes;
		string metadata = message.Metadata;
		if (this.Id != message.Id)
		{
			return;
		}
		if (this.state.Details == null)
		{
			SteamWorkshopItemDetails steamWorkshopItemDetails = new SteamWorkshopItemDetails(title, description, previewUrl, subscriptions, upvotes, downvotes, metadata);
			this.SetState(new Dictionary<string, object>
			{
				{
					"details",
					steamWorkshopItemDetails
				}
			});
			SteamWorkshopItemDetails steamWorkshopItemDetails2 = steamWorkshopItemDetails;
			steamWorkshopItemDetails2.StateChanged = (Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>)Delegate.Combine(steamWorkshopItemDetails2.StateChanged, new Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>(this.OnDetailsStateChanged));
			steamWorkshopItemDetails.Initialize();
			return;
		}
		this.Details.SetState(new Dictionary<string, object>
		{
			{
				"title",
				title
			},
			{
				"description",
				description
			},
			{
				"previewUrl",
				previewUrl
			},
			{
				"subscriptions",
				subscriptions
			},
			{
				"upvotes",
				upvotes
			},
			{
				"downvotes",
				downvotes
			},
			{
				"metadata",
				metadata
			}
		});
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x0007803C File Offset: 0x0007623C
	private void OnStateChanged(SteamWorkshopItemState oldState, SteamWorkshopItemState newState)
	{
		Action<SteamWorkshopItemState, SteamWorkshopItemState> stateChanged = this.StateChanged;
		if (stateChanged == null)
		{
			return;
		}
		stateChanged(oldState, newState);
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x00078050 File Offset: 0x00076250
	private void OnDetailsStateChanged(SteamWorkshopItemDetailsState oldDetailsState, SteamWorkshopItemDetailsState newDetailsState)
	{
		Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> detailsStateChanged = this.DetailsStateChanged;
		if (detailsStateChanged == null)
		{
			return;
		}
		detailsStateChanged(oldDetailsState, newDetailsState);
	}

	// Token: 0x04001186 RID: 4486
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04001187 RID: 4487
	public readonly string Id;

	// Token: 0x04001188 RID: 4488
	private SteamWorkshopItemState state;

	// Token: 0x04001189 RID: 4489
	public Action<SteamWorkshopItemState, SteamWorkshopItemState> StateChanged;

	// Token: 0x0400118A RID: 4490
	public Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> DetailsStateChanged;
}
