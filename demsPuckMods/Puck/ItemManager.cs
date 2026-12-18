using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ItemManager
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ItemManager");

	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[NoAutoStaticsCleanup]
	private static readonly HashSet<int> drawableItemIds = new HashSet<int>();

	[AutoStaticsCleanup]
	private static readonly List<Item> items = new List<Item>();

	[AutoStaticsCleanup]
	private static readonly Dictionary<int, Item> itemsById = new Dictionary<int, Item>();

	[AutoStaticsCleanup]
	private static readonly Dictionary<int, ShopOffer> buyOffersByItemId = new Dictionary<int, ShopOffer>();

	[AutoStaticsCleanup]
	private static ItemAccess access = new ItemAccess();

	[AutoStaticsCleanup]
	private static ItemCatalogData catalog;

	[AutoStaticsCleanup]
	private static string catalogJson;

	[AutoStaticsCleanup]
	private static Item[] serverItems;

	[AutoStaticsCleanup]
	private static readonly Dictionary<int, Item> serverItemsById = new Dictionary<int, Item>();

	[AutoStaticsCleanup]
	private static ItemAccess serverAccess = new ItemAccess();

	[AutoStaticsCleanup]
	private static int requestedCatalogSequence;

	[AutoStaticsCleanup]
	private static int handledCatalogSequence;

	[AutoStaticsCleanup]
	private static Tween catalogRefresh;

	[AutoStaticsCleanup]
	private static Backoff catalogRefreshRetry = new Backoff();

	[AutoStaticsCleanup]
	private static SecondTicker shopTicker = new SecondTicker(Clock.Real);

	[AutoStaticsCleanup]
	private static readonly HashSet<string> shopWatchers = new HashSet<string>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		items.Clear();
		itemsById.Clear();
		buyOffersByItemId.Clear();
		access = new ItemAccess();
		catalog = null;
		catalogJson = null;
		serverItems = null;
		serverItemsById.Clear();
		serverAccess = new ItemAccess();
		requestedCatalogSequence = 0;
		handledCatalogSequence = 0;
		catalogRefresh = null;
		catalogRefreshRetry = new Backoff();
		shopTicker = new SecondTicker(Clock.Real);
		shopWatchers.Clear();
		CatalogPhase = ItemCatalogPhase.Idle;
	}, "ItemManager");

	public static ItemCatalogData Catalog => catalog;

	public static bool HasCatalog => catalog != null;

	[AutoStaticsCleanup]
	public static ItemCatalogPhase CatalogPhase { get; private set; }

	public static IReadOnlyList<Item> Items => items;

	public static bool HasServerItems => serverItems != null;

	public static void Initialize()
	{
		LoadDrawableItemIds();
		eventListener.Subscribe<ServerItemCatalogDataReceived>(OnServerItemCatalogDataReceived);
		eventListener.Subscribe<ItemShopWatchChangeRequested>(OnItemShopWatchChangeRequested);
		eventListener.Subscribe<PlayerGetItemCatalogResponded>(OnPlayerGetItemCatalogResponded);
		eventListener.Subscribe<PlayerStartTransactionResponded>(OnPlayerStartTransactionResponded);
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		ItemRevealQueue.Initialize();
		NewItemRevealer.Initialize();
	}

	public static void Dispose()
	{
		NewItemRevealer.Dispose();
		ItemRevealQueue.Dispose();
		shopTicker.Stop();
		StopCatalogRefresh();
		eventListener.Dispose();
	}

	public static void ClearCatalog()
	{
		if (catalog != null)
		{
			ItemCatalogData oldCatalog = catalog;
			catalog = null;
			catalogJson = null;
			items.Clear();
			itemsById.Clear();
			access.Clear();
			buyOffersByItemId.Clear();
			EventManager.Trigger(new ItemCatalogChanged(oldCatalog, null));
		}
	}

	public static void ClearServerItems()
	{
		serverItems = null;
		serverItemsById.Clear();
		serverAccess.Clear();
	}

	public static Item GetItemById(int id)
	{
		if (!itemsById.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public static bool IsDrawable(int itemId)
	{
		return drawableItemIds.Contains(itemId);
	}

	public static bool IsItemOwned(Item item, PlayerData playerData)
	{
		return IsItemOwned(item, playerData, access);
	}

	public static int? GetAccessSupporterLevel(int itemId)
	{
		return access.GetLowestSupporterLevel(itemId);
	}

	public static int? GetServerAccessSupporterLevel(int itemId)
	{
		return serverAccess.GetLowestSupporterLevel(itemId);
	}

	public static ShopOffer GetBuyOffer(Item item)
	{
		if (!buyOffersByItemId.TryGetValue(item.id, out var value))
		{
			return null;
		}
		return value;
	}

	public static List<ShopOffer> GetClaimOffers()
	{
		if (!HasCatalog)
		{
			return new List<ShopOffer>();
		}
		return catalog.shop.offers.Where((ShopOffer offer) => offer.price == 0L && offer.itemIds.Length == 1 && IsDrawable(offer.itemIds[0])).ToList();
	}

	public static bool IsItemForSale(Item item, PlayerData playerData)
	{
		if (GetBuyOffer(item) != null)
		{
			return !IsItemOwned(item, playerData);
		}
		return false;
	}

	public static bool IsShownInLockerRoom(Item item, PlayerData playerData)
	{
		if (!IsDrawable(item.id))
		{
			return false;
		}
		if (!IsItemOwned(item, playerData) && !GetAccessSupporterLevel(item.id).HasValue)
		{
			return GetBuyOffer(item) != null;
		}
		return true;
	}

	public static int ValidateEquippedItem(int itemId, int defaultItemId, Func<Item, bool> isValidForSlot, PlayerData playerData)
	{
		bool flag = defaultItemId == -1;
		if (itemId == -1)
		{
			if (flag)
			{
				return -1;
			}
		}
		else
		{
			if (!HasServerItems)
			{
				return defaultItemId;
			}
			Item value;
			Item item = (serverItemsById.TryGetValue(itemId, out value) ? value : null);
			if (item != null && IsDrawable(itemId) && isValidForSlot(item) && IsItemOwned(item, playerData, serverAccess))
			{
				return itemId;
			}
		}
		Logger.Warning($"Player {playerData?.steamId} equipped invalid or unowned item {itemId}, resetting to default {defaultItemId}");
		return defaultItemId;
	}

	public static List<Item> GetItemsBySubcategory(AppearanceSubcategory subcategory)
	{
		return FindBySubcategory(items, subcategory);
	}

	public static List<Item> GetServerItemsBySubcategory(AppearanceSubcategory subcategory)
	{
		return FindBySubcategory(serverItems ?? Array.Empty<Item>(), subcategory);
	}

	private static bool IsItemOwned(Item item, PlayerData playerData, ItemAccess itemAccess)
	{
		if (item.id == -1)
		{
			return true;
		}
		if (itemAccess.GetLowestSupporterLevel(item.id) <= (playerData?.supporterLevel ?? 0))
		{
			return true;
		}
		if (playerData?.items != null)
		{
			return Array.Exists(playerData.items, (PlayerItem playerItem) => playerItem.itemId == item.id);
		}
		return false;
	}

	private static List<Item> FindBySubcategory(IEnumerable<Item> source, AppearanceSubcategory subcategory)
	{
		return source.Where((Item item) => ItemUtils.IsForSubcategory(item, subcategory)).ToList();
	}

	private static void LoadDrawableItemIds()
	{
		try
		{
			int[] other = JsonSerializer.Deserialize<int[]>(Resources.Load<TextAsset>("drawable_item_ids").text);
			drawableItemIds.Clear();
			drawableItemIds.UnionWith(other);
			Logger.Info($"Loaded {drawableItemIds.Count} drawable item ids");
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to load the drawable item ids: " + ex.Message);
		}
	}

	private static void SetCatalog(ItemCatalogData newCatalog)
	{
		string text = JsonSerializer.Serialize(newCatalog, BackendTransportManager.JsonOptions);
		if (text == catalogJson)
		{
			return;
		}
		ItemCatalogData itemCatalogData = catalog;
		catalog = newCatalog;
		catalogJson = text;
		if (newCatalog.items != itemCatalogData?.items)
		{
			items.Clear();
			items.AddRange(newCatalog.items);
			itemsById.Clear();
			foreach (Item item in items)
			{
				itemsById[item.id] = item;
			}
			Logger.Info($"Received {items.Count} items (version {newCatalog.itemsVersion})");
		}
		access.SetRules(newCatalog.accessRules);
		buyOffersByItemId.Clear();
		ShopOffer[] offers = newCatalog.shop.offers;
		foreach (ShopOffer shopOffer in offers)
		{
			if (shopOffer.itemIds.Length == 1 && shopOffer.price > 0)
			{
				int key = shopOffer.itemIds[0];
				if (!buyOffersByItemId.TryGetValue(key, out var value) || IsCheaper(shopOffer, value))
				{
					buyOffersByItemId[key] = shopOffer;
				}
			}
		}
		Logger.Info($"Received {newCatalog.accessRules.Length} access rules and a shop of {newCatalog.shop.offers.Length} offers");
		EventManager.Trigger(new ItemCatalogChanged(itemCatalogData, newCatalog));
	}

	private static void SetServerItems(Item[] newServerItems, ItemAccessRule[] accessRules)
	{
		serverItems = newServerItems;
		serverItemsById.Clear();
		foreach (Item item in newServerItems)
		{
			serverItemsById[item.id] = item;
		}
		serverAccess.SetRules(accessRules);
		Logger.Info($"Received {newServerItems.Length} items and {accessRules.Length} access rules for the server");
	}

	private static void SetCatalogPhase(ItemCatalogPhase phase)
	{
		if (phase != CatalogPhase)
		{
			ItemCatalogPhase catalogPhase = CatalogPhase;
			CatalogPhase = phase;
			EventManager.Trigger(new ItemCatalogPhaseChanged(catalogPhase, phase));
		}
	}

	private static void RequestCatalog()
	{
		catalogRefresh?.Kill();
		catalogRefresh = null;
		SetCatalogPhase(ItemCatalogPhase.Requesting);
		BackendTransportManager.Send(new PlayerGetItemCatalogRequest
		{
			itemsVersion = catalog?.itemsVersion,
			Sequence = ++requestedCatalogSequence
		});
	}

	private static void ScheduleCatalogRefresh()
	{
		catalogRefresh?.Kill();
		catalogRefresh = null;
		double? changesAt = catalog.shop.changesAt;
		if (changesAt.HasValue)
		{
			double valueOrDefault = changesAt.GetValueOrDefault();
			double totalSeconds = TimeSpan.FromMilliseconds(valueOrDefault - SteamIntegrationManager.ServerTimestamp).TotalSeconds;
			if (totalSeconds <= 0.0)
			{
				Logger.Info("The shop's next change has already passed, asking again later");
				catalogRefreshRetry.Run(RequestCatalog, ItemTimings.Current.CatalogRefreshRetry);
			}
			else
			{
				catalogRefreshRetry.Reset();
				catalogRefresh = TimeManager.Delay((float)totalSeconds + ItemTimings.Current.CatalogRefreshDelaySeconds, RequestCatalog, Clock.Real);
			}
		}
		else
		{
			catalogRefreshRetry.Reset();
		}
	}

	private static void FailCatalogRequest(bool isNewestRequest)
	{
		if (isNewestRequest)
		{
			catalogRefreshRetry.Run(RequestCatalog, ItemTimings.Current.CatalogRefreshRetry);
		}
		SetCatalogPhase((!HasCatalog) ? ItemCatalogPhase.Failed : ItemCatalogPhase.Idle);
	}

	private static void StopCatalogRefresh()
	{
		catalogRefresh?.Kill();
		catalogRefresh = null;
		catalogRefreshRetry.Reset();
	}

	private static bool IsCheaper(ShopOffer offer, ShopOffer other)
	{
		if (offer.price == other.price)
		{
			return offer.id < other.id;
		}
		return offer.price < other.price;
	}

	private static ItemCatalogData ResolveCatalog(ItemCatalogData answer)
	{
		if (answer.items != null)
		{
			return answer;
		}
		if (catalog?.itemsVersion != answer.itemsVersion)
		{
			return null;
		}
		return new ItemCatalogData
		{
			itemsVersion = answer.itemsVersion,
			items = catalog.items,
			accessRules = answer.accessRules,
			shop = answer.shop
		};
	}

	private static void OnServerItemCatalogDataReceived(ServerItemCatalogDataReceived message)
	{
		SetServerItems(message.Message.items, message.Message.accessRules);
	}

	private static void OnItemShopWatchChangeRequested(ItemShopWatchChangeRequested message)
	{
		if (message.IsWatching)
		{
			if (!shopWatchers.Add(message.Source))
			{
				return;
			}
			if (!shopTicker.IsRunning)
			{
				shopTicker.Start(delegate
				{
					EventManager.Trigger<ItemShopTicked>();
				});
			}
			RequestCatalog();
		}
		else if (shopWatchers.Remove(message.Source) && shopWatchers.Count == 0)
		{
			shopTicker.Stop();
			StopCatalogRefresh();
			SetCatalogPhase(ItemCatalogPhase.Idle);
		}
	}

	private static void OnPlayerGetItemCatalogResponded(PlayerGetItemCatalogResponded message)
	{
		int sequence = message.Request.Sequence;
		if (shopWatchers.Count == 0)
		{
			Logger.Info("Ignored an item catalog answered after the shop closed");
			return;
		}
		if (sequence < handledCatalogSequence)
		{
			Logger.Info("Ignored an item catalog older than the one shown");
			return;
		}
		handledCatalogSequence = sequence;
		bool flag = sequence == requestedCatalogSequence;
		if (!message.Response.success)
		{
			Logger.Warning("Failed to get the item catalog, asking again later: " + message.Response.errorData.message);
			FailCatalogRequest(flag);
			return;
		}
		ItemCatalogData itemCatalogData = ResolveCatalog(message.Response.data);
		if (itemCatalogData == null)
		{
			Logger.Warning("Received no items for version " + message.Response.data.itemsVersion + " while holding " + (catalog?.itemsVersion ?? "none") + ", asking again later");
			FailCatalogRequest(flag);
		}
		else
		{
			SetCatalog(itemCatalogData);
			if (flag)
			{
				ScheduleCatalogRefresh();
			}
			SetCatalogPhase(ItemCatalogPhase.Idle);
		}
	}

	private static void OnPlayerStartTransactionResponded(PlayerStartTransactionResponded message)
	{
		if ((message.Response.IsOfferNotForSale || message.Response.IsOfferNotFound || message.Response.IsSupporterLevelTooLow || message.Response.IsOfferLimitReached) && shopWatchers.Count > 0)
		{
			RequestCatalog();
		}
	}

	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.OldPlayerData != null && message.NewPlayerData != null && shopWatchers.Count != 0 && message.OldPlayerData.supporterLevel != message.NewPlayerData.supporterLevel)
		{
			RequestCatalog();
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		items.Clear();
		itemsById.Clear();
		buyOffersByItemId.Clear();
		access = new ItemAccess();
		catalog = null;
		catalogJson = null;
		serverItems = null;
		serverItemsById.Clear();
		serverAccess = new ItemAccess();
		requestedCatalogSequence = 0;
		handledCatalogSequence = 0;
		catalogRefresh = null;
		catalogRefreshRetry = new Backoff();
		shopTicker = new SecondTicker(Clock.Real);
		shopWatchers.Clear();
		CatalogPhase = ItemCatalogPhase.Idle;
	}
}
