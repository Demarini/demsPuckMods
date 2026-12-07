using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Scripting.LifecycleManagement;

public class Mod : BasePlugin<BasePluginState>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Mod");

	public readonly SteamWorkshopItem SteamWorkshopItem;

	public override string Id => SteamWorkshopItem.Id;

	public override string Title => SteamWorkshopItem?.Details?.Title ?? Id;

	public bool HasLocalFiles
	{
		get
		{
			if (!string.IsNullOrEmpty(base.Path) && Directory.Exists(base.Path))
			{
				return Directory.EnumerateFileSystemEntries(base.Path).Any();
			}
			return false;
		}
	}

	public Mod(SteamWorkshopItem steamWorkshopItem)
		: base(new BasePluginState
		{
			Path = null,
			IsReady = false,
			IsEnabled = false
		})
	{
		SteamWorkshopItem = steamWorkshopItem;
	}

	public override void Initialize()
	{
		base.Initialize();
		SteamWorkshopItem steamWorkshopItem = SteamWorkshopItem;
		steamWorkshopItem.StateChanged = (Action<SteamWorkshopItemState, SteamWorkshopItemState>)Delegate.Combine(steamWorkshopItem.StateChanged, new Action<SteamWorkshopItemState, SteamWorkshopItemState>(OnSteamWorkshopItemStateChanged));
		SteamWorkshopItem steamWorkshopItem2 = SteamWorkshopItem;
		steamWorkshopItem2.DetailsStateChanged = (Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>)Delegate.Combine(steamWorkshopItem2.DetailsStateChanged, new Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>(OnSteamWorkshopItemDetailsStateChanged));
		SetState(new Dictionary<string, object>
		{
			{ "path", SteamWorkshopItem.Path },
			{
				"isReady",
				SteamWorkshopItem.Phase == SteamWorkshopItemPhase.Installed
			}
		});
	}

	public override void OnEnableBlocked()
	{
		base.OnEnableBlocked();
		EventManager.Trigger(new ModEnableBlocked(this));
	}

	public override void OnEnableFailed(Exception exception)
	{
		base.OnEnableFailed(exception);
		Logger.Error("Failed to enable mod " + Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger(new ModEnableFailed(this));
	}

	public override void OnDisableFailed(Exception exception)
	{
		base.OnDisableFailed(exception);
		Logger.Error("Failed to disable mod " + Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger(new ModDisableFailed(this));
	}

	protected override void OnStateChanged(BasePluginState oldState, BasePluginState newState)
	{
		base.OnStateChanged(oldState, newState);
		EventManager.Trigger(new ModStateChanged(this, oldState, newState));
	}

	private void OnSteamWorkshopItemStateChanged(SteamWorkshopItemState oldState, SteamWorkshopItemState newState)
	{
		EventManager.Trigger(new ModSteamWorkshopItemStateChanged(this, oldState, newState));
		SetState(new Dictionary<string, object>
		{
			{ "path", newState.Path },
			{
				"isReady",
				newState.Phase == SteamWorkshopItemPhase.Installed
			}
		});
	}

	private void OnSteamWorkshopItemDetailsStateChanged(SteamWorkshopItemDetailsState oldState, SteamWorkshopItemDetailsState newState)
	{
		EventManager.Trigger(new ModSteamWorkshopItemDetailsStateChanged(this, oldState, newState));
	}
}
