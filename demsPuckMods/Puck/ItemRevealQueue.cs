using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ItemRevealQueue
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ItemRevealQueue");

	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[AutoStaticsCleanup]
	private static readonly Queue<int> waitingItemIds = new Queue<int>();

	[AutoStaticsCleanup]
	private static bool isLoadingItems;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		waitingItemIds.Clear();
		isLoadingItems = false;
	}, "ItemRevealQueue");

	public static void Initialize()
	{
		eventListener.Subscribe<ItemRevealRequested>(OnItemRevealRequested);
		eventListener.Subscribe<ItemRevealDismissRequested>(OnItemRevealDismissRequested);
		eventListener.Subscribe<ItemCatalogPhaseChanged>(OnItemCatalogPhaseChanged);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static bool HasModel(int itemId)
	{
		if (ItemManager.IsDrawable(itemId))
		{
			return ItemModelCatalog.GetPrefab(ItemManager.GetItemById(itemId));
		}
		return false;
	}

	private static void SetLoadingItems(bool isLoading)
	{
		if (isLoadingItems != isLoading)
		{
			isLoadingItems = isLoading;
			EventManager.Trigger(new ItemShopWatchChangeRequested("ItemRevealQueue", isLoading));
		}
	}

	private static void RevealNext()
	{
		GlobalStateManager.RevealedItemId = null;
		if (!isLoadingItems)
		{
			GlobalStateManager.RevealedItemId = TakeNextItemId();
		}
	}

	private static int? TakeNextItemId()
	{
		int result;
		while (waitingItemIds.TryDequeue(out result))
		{
			if (HasModel(result))
			{
				return result;
			}
			Logger.Warning($"No model to reveal item {result}, leaving it out");
		}
		return null;
	}

	private static void OnItemRevealRequested(ItemRevealRequested message)
	{
		foreach (int itemId in message.ItemIds)
		{
			waitingItemIds.Enqueue(itemId);
		}
		if (waitingItemIds.Any((int itemId) => ItemManager.GetItemById(itemId) == null))
		{
			SetLoadingItems(isLoading: true);
		}
		if (!GlobalStateManager.RevealedItemId.HasValue)
		{
			RevealNext();
		}
	}

	private static void OnItemRevealDismissRequested(ItemRevealDismissRequested message)
	{
		RevealNext();
	}

	private static void OnItemCatalogPhaseChanged(ItemCatalogPhaseChanged message)
	{
		if (isLoadingItems && message.NewItemCatalogPhase == ItemCatalogPhase.Idle)
		{
			SetLoadingItems(isLoading: false);
			if (!GlobalStateManager.RevealedItemId.HasValue)
			{
				RevealNext();
			}
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		waitingItemIds.Clear();
		isLoadingItems = false;
	}
}
