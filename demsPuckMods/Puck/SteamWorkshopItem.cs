using System;
using System.Collections.Generic;

public class SteamWorkshopItem
{
	private readonly EventListener eventListener = new EventListener();

	public readonly string Id;

	private SteamWorkshopItemState state;

	public Action<SteamWorkshopItemState, SteamWorkshopItemState> StateChanged;

	public Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState> DetailsStateChanged;

	public SteamWorkshopItemState State
	{
		get
		{
			return state;
		}
		set
		{
			if (!state.Equals(value))
			{
				SteamWorkshopItemState oldState = state;
				state = value;
				OnStateChanged(oldState, state);
			}
		}
	}

	public string Path => State.Path;

	public SteamWorkshopItemDetails Details => State.Details;

	public SteamWorkshopItemPhase Phase => State.Phase;

	public SteamWorkshopItem(string id, string path = null)
	{
		Id = id;
		state = new SteamWorkshopItemState
		{
			Path = path
		};
	}

	public virtual void Initialize()
	{
		eventListener.Subscribe<SteamWorkshopItemDetailsReceived>(OnSteamWorkshopItemDetailsReceived);
		SteamWorkshopManager.GetItemDetails(Id);
	}

	public virtual void Dispose()
	{
		if (State.Details != null)
		{
			State.Details.Dispose();
		}
		StateChanged = null;
		DetailsStateChanged = null;
		eventListener.Dispose();
	}

	public void SetState(Dictionary<string, object> updates)
	{
		SteamWorkshopItemState steamWorkshopItemState = new SteamWorkshopItemState
		{
			Path = (updates.ContainsKey("path") ? ((string)updates["path"]) : State.Path),
			Details = (updates.ContainsKey("details") ? ((SteamWorkshopItemDetails)updates["details"]) : State.Details),
			Phase = (updates.ContainsKey("phase") ? ((SteamWorkshopItemPhase)updates["phase"]) : State.Phase)
		};
		State = steamWorkshopItemState;
	}

	private void OnSteamWorkshopItemDetailsReceived(SteamWorkshopItemDetailsReceived message)
	{
		string title = message.Title;
		string description = message.Description;
		string previewUrl = message.PreviewUrl;
		int subscriptions = message.Subscriptions;
		int upvotes = message.Upvotes;
		int downvotes = message.Downvotes;
		string metadata = message.Metadata;
		if (!(Id != message.Id))
		{
			if (state.Details == null)
			{
				SteamWorkshopItemDetails steamWorkshopItemDetails = new SteamWorkshopItemDetails(title, description, previewUrl, subscriptions, upvotes, downvotes, metadata);
				SetState(new Dictionary<string, object> { { "details", steamWorkshopItemDetails } });
				steamWorkshopItemDetails.StateChanged = (Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>)Delegate.Combine(steamWorkshopItemDetails.StateChanged, new Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>(OnDetailsStateChanged));
				steamWorkshopItemDetails.Initialize();
			}
			else
			{
				Details.SetState(new Dictionary<string, object>
				{
					{ "title", title },
					{ "description", description },
					{ "previewUrl", previewUrl },
					{ "subscriptions", subscriptions },
					{ "upvotes", upvotes },
					{ "downvotes", downvotes },
					{ "metadata", metadata }
				});
			}
		}
	}

	private void OnStateChanged(SteamWorkshopItemState oldState, SteamWorkshopItemState newState)
	{
		StateChanged?.Invoke(oldState, newState);
	}

	private void OnDetailsStateChanged(SteamWorkshopItemDetailsState oldDetailsState, SteamWorkshopItemDetailsState newDetailsState)
	{
		DetailsStateChanged?.Invoke(oldDetailsState, newDetailsState);
	}
}
