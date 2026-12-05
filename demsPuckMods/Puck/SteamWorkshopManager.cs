using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Steamworks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020004F6 RID: 1270
public static class SteamWorkshopManager
{
	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x06002E58 RID: 11864 RVA: 0x00078628 File Offset: 0x00076828
	public static IReadOnlyList<SteamWorkshopItem> Items
	{
		get
		{
			return SteamWorkshopManager.items;
		}
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x00078630 File Offset: 0x00076830
	public static void Initialize()
	{
		SteamWorkshopManager.RegisterCallbacks();
		SteamWorkshopManager.eventListener.Subscribe<SteamConnected>(new Action<SteamConnected>(SteamWorkshopManager.OnSteamConnected));
		SteamWorkshopManager.eventListener.Subscribe<SteamWorkshopSubscribedItemsListChanged>(new Action<SteamWorkshopSubscribedItemsListChanged>(SteamWorkshopManager.OnSteamWorkshopSubscribedItemsListChanged));
		SteamWorkshopManager.eventListener.Subscribe<SteamWorkshopItemDownloaded>(new Action<SteamWorkshopItemDownloaded>(SteamWorkshopManager.OnSteamWorkshopItemDownloaded));
		SteamWorkshopManager.eventListener.Subscribe<ModsRefreshRequested>(new Action<ModsRefreshRequested>(SteamWorkshopManager.OnModsRefreshRequested));
		SteamWorkshopManager.eventListener.Subscribe<WorkshopItemsSubscribeRequested>(new Action<WorkshopItemsSubscribeRequested>(SteamWorkshopManager.OnWorkshopItemsSubscribeRequested));
		SteamWorkshopManager.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(SteamWorkshopManager.OnServerStarted));
	}

	// Token: 0x06002E5A RID: 11866 RVA: 0x000786C8 File Offset: 0x000768C8
	public static void Dispose()
	{
		SteamWorkshopManager.ugcQueryCompletedCallResultMap.Values.ToList<CallResult<SteamUGCQueryCompleted_t>>().ForEach(delegate(CallResult<SteamUGCQueryCompleted_t> callResult)
		{
			callResult.Dispose();
		});
		SteamWorkshopManager.ugcQueryCompletedCallResultMap.Clear();
		SteamWorkshopManager.debouncedGetItemDetailsItemIds.Clear();
		SteamWorkshopManager.getItemDetailsDebouncer.Cancel();
		SteamWorkshopManager.UnregisterCallbacks();
		SteamWorkshopManager.eventListener.Dispose();
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x00078738 File Offset: 0x00076938
	private static void RegisterCallbacks()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamWorkshopManager.DownloadItemResult = Callback<DownloadItemResult_t>.CreateGameServer(new Callback<DownloadItemResult_t>.DispatchDelegate(SteamWorkshopManager.OnDownloadItemResult));
			SteamWorkshopManager.UserSubscribedItemsListChanged = Callback<UserSubscribedItemsListChanged_t>.CreateGameServer(new Callback<UserSubscribedItemsListChanged_t>.DispatchDelegate(SteamWorkshopManager.OnUserSubscribedItemsListChanged));
			SteamWorkshopManager.RemoteStorageSubscribePublishedFileResult = Callback<RemoteStorageSubscribePublishedFileResult_t>.CreateGameServer(new Callback<RemoteStorageSubscribePublishedFileResult_t>.DispatchDelegate(SteamWorkshopManager.OnRemoteStorageSubscribePublishedFileResult));
			SteamWorkshopManager.RemoteStorageUnsubscribePublishedFileResult = Callback<RemoteStorageUnsubscribePublishedFileResult_t>.CreateGameServer(new Callback<RemoteStorageUnsubscribePublishedFileResult_t>.DispatchDelegate(SteamWorkshopManager.OnRemoteStorageUnsubscribePublishedFileResult));
			return;
		}
		SteamWorkshopManager.DownloadItemResult = Callback<DownloadItemResult_t>.Create(new Callback<DownloadItemResult_t>.DispatchDelegate(SteamWorkshopManager.OnDownloadItemResult));
		SteamWorkshopManager.UserSubscribedItemsListChanged = Callback<UserSubscribedItemsListChanged_t>.Create(new Callback<UserSubscribedItemsListChanged_t>.DispatchDelegate(SteamWorkshopManager.OnUserSubscribedItemsListChanged));
		SteamWorkshopManager.RemoteStorageSubscribePublishedFileResult = Callback<RemoteStorageSubscribePublishedFileResult_t>.Create(new Callback<RemoteStorageSubscribePublishedFileResult_t>.DispatchDelegate(SteamWorkshopManager.OnRemoteStorageSubscribePublishedFileResult));
		SteamWorkshopManager.RemoteStorageUnsubscribePublishedFileResult = Callback<RemoteStorageUnsubscribePublishedFileResult_t>.Create(new Callback<RemoteStorageUnsubscribePublishedFileResult_t>.DispatchDelegate(SteamWorkshopManager.OnRemoteStorageUnsubscribePublishedFileResult));
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x00078805 File Offset: 0x00076A05
	private static void UnregisterCallbacks()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamWorkshopManager.DownloadItemResult.Unregister();
		SteamWorkshopManager.UserSubscribedItemsListChanged.Unregister();
		SteamWorkshopManager.RemoteStorageSubscribePublishedFileResult.Unregister();
		SteamWorkshopManager.RemoteStorageUnsubscribePublishedFileResult.Unregister();
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x00078838 File Offset: 0x00076A38
	public static void UnloadItems()
	{
		foreach (SteamWorkshopItem steamWorkshopItem in SteamWorkshopManager.items.ToList<SteamWorkshopItem>())
		{
			SteamWorkshopManager.RemoveItem(steamWorkshopItem.Id);
		}
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x00078894 File Offset: 0x00076A94
	private static SteamWorkshopItem AddItem(string id, string path = null)
	{
		if (SteamWorkshopManager.GetItemById(id) != null)
		{
			return null;
		}
		SteamWorkshopItem steamWorkshopItem = new SteamWorkshopItem(id, path);
		SteamWorkshopManager.items.Add(steamWorkshopItem);
		steamWorkshopItem.Initialize();
		EventManager.Trigger<SteamWorkshopItemAdded>(new SteamWorkshopItemAdded(steamWorkshopItem));
		return steamWorkshopItem;
	}

	// Token: 0x06002E5F RID: 11871 RVA: 0x000788D0 File Offset: 0x00076AD0
	private static SteamWorkshopItem RemoveItem(string id)
	{
		SteamWorkshopItem itemById = SteamWorkshopManager.GetItemById(id);
		if (itemById == null)
		{
			return null;
		}
		SteamWorkshopManager.items.Remove(itemById);
		EventManager.Trigger<SteamWorkshopItemRemoved>(new SteamWorkshopItemRemoved(itemById));
		itemById.Dispose();
		return itemById;
	}

	// Token: 0x06002E60 RID: 11872 RVA: 0x00078907 File Offset: 0x00076B07
	public static string[] GetItemIds()
	{
		return (from item in SteamWorkshopManager.items
		select item.Id).ToArray<string>();
	}

	// Token: 0x06002E61 RID: 11873 RVA: 0x00078938 File Offset: 0x00076B38
	public static SteamWorkshopItem GetItemById(string id)
	{
		return SteamWorkshopManager.items.Find((SteamWorkshopItem item) => item.Id == id);
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x00078968 File Offset: 0x00076B68
	private static void VerifyIntegrity()
	{
		string[] subscribedItemIds = SteamWorkshopManager.GetSubscribedItemIds();
		string[] array = SteamWorkshopManager.GetItemIds().Union(subscribedItemIds).ToArray<string>();
		for (int i = 0; i < array.Length; i++)
		{
			SteamWorkshopManager.VerifyItemIntegrity(array[i]);
		}
	}

	// Token: 0x06002E63 RID: 11875 RVA: 0x000789A4 File Offset: 0x00076BA4
	private static void VerifyItemIntegrity(string itemId)
	{
		SteamWorkshopItem steamWorkshopItem = SteamWorkshopManager.GetItemById(itemId);
		if (!SteamWorkshopManager.IsItemSubscribed(itemId) && !ApplicationManager.IsDedicatedGameServer)
		{
			if (!SteamWorkshopManager.IsItemSubscribed(itemId) && !ApplicationManager.IsDedicatedGameServer && steamWorkshopItem != null)
			{
				SteamWorkshopManager.RemoveItem(itemId);
			}
			return;
		}
		if (steamWorkshopItem == null)
		{
			steamWorkshopItem = SteamWorkshopManager.AddItem(itemId, null);
		}
		if (!SteamWorkshopManager.IsItemInstalled(itemId))
		{
			steamWorkshopItem.SetState(new Dictionary<string, object>
			{
				{
					"phase",
					SteamWorkshopItemPhase.Downloading
				}
			});
			SteamWorkshopManager.DownloadItem(itemId);
			return;
		}
		if (SteamWorkshopManager.IsItemNeedsUpdate(itemId))
		{
			steamWorkshopItem.SetState(new Dictionary<string, object>
			{
				{
					"phase",
					SteamWorkshopItemPhase.Updating
				}
			});
			SteamWorkshopManager.DownloadItem(itemId);
			return;
		}
		string value;
		if (SteamWorkshopManager.GetItemInstallInfo(itemId, out value))
		{
			steamWorkshopItem.SetState(new Dictionary<string, object>
			{
				{
					"path",
					value
				},
				{
					"phase",
					SteamWorkshopItemPhase.Installed
				}
			});
			return;
		}
		SteamWorkshopManager.Logger.Error("Failed to get install info for item " + itemId);
	}

	// Token: 0x06002E64 RID: 11876 RVA: 0x00078A8F File Offset: 0x00076C8F
	private static bool IsItemInstalled(string itemId)
	{
		return SteamManager.IsInitialized && (SteamWorkshopManager.GetItemState(itemId) & 4U) > 0U;
	}

	// Token: 0x06002E65 RID: 11877 RVA: 0x00078AA5 File Offset: 0x00076CA5
	private static bool IsItemSubscribed(string itemId)
	{
		return SteamManager.IsInitialized && (SteamWorkshopManager.GetItemState(itemId) & 1U) > 0U;
	}

	// Token: 0x06002E66 RID: 11878 RVA: 0x00078ABB File Offset: 0x00076CBB
	private static bool IsItemNeedsUpdate(string itemId)
	{
		return SteamManager.IsInitialized && (SteamWorkshopManager.GetItemState(itemId) & 8U) > 0U;
	}

	// Token: 0x06002E67 RID: 11879 RVA: 0x00078AD1 File Offset: 0x00076CD1
	private static uint GetNumSubscribedItems()
	{
		if (!SteamManager.IsInitialized)
		{
			return 0U;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetNumSubscribedItems(false);
		}
		return SteamUGC.GetNumSubscribedItems(false);
	}

	// Token: 0x06002E68 RID: 11880 RVA: 0x00078AF0 File Offset: 0x00076CF0
	private static string[] GetSubscribedItemIds()
	{
		if (!SteamManager.IsInitialized)
		{
			return new string[0];
		}
		uint numSubscribedItems = SteamWorkshopManager.GetNumSubscribedItems();
		PublishedFileId_t[] array = new PublishedFileId_t[numSubscribedItems];
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamGameServerUGC.GetSubscribedItems(array, numSubscribedItems, false);
		}
		else
		{
			SteamUGC.GetSubscribedItems(array, numSubscribedItems, false);
		}
		return (from id in array
		select id.m_PublishedFileId.ToString()).ToArray<string>();
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x00078B60 File Offset: 0x00076D60
	private static bool GetItemInstallInfo(string itemId, out string path)
	{
		path = null;
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(ulong.Parse(itemId));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			ulong num;
			uint num2;
			return SteamGameServerUGC.GetItemInstallInfo(nPublishedFileID, out num, out path, 4096U, out num2);
		}
		ulong num3;
		uint num4;
		return SteamUGC.GetItemInstallInfo(nPublishedFileID, out num3, out path, 4096U, out num4);
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x00078BB0 File Offset: 0x00076DB0
	public static bool GetItemDownloadInfo(string itemId, out ulong bytesDownloaded, out ulong bytesTotal)
	{
		bytesDownloaded = 0UL;
		bytesTotal = 0UL;
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(ulong.Parse(itemId));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetItemDownloadInfo(nPublishedFileID, out bytesDownloaded, out bytesTotal);
		}
		return SteamUGC.GetItemDownloadInfo(nPublishedFileID, out bytesDownloaded, out bytesTotal);
	}

	// Token: 0x06002E6B RID: 11883 RVA: 0x00078BF4 File Offset: 0x00076DF4
	private static uint GetItemState(string itemId)
	{
		if (!SteamManager.IsInitialized)
		{
			return 0U;
		}
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(ulong.Parse(itemId));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetItemState(nPublishedFileID);
		}
		return SteamUGC.GetItemState(nPublishedFileID);
	}

	// Token: 0x06002E6C RID: 11884 RVA: 0x00078C2C File Offset: 0x00076E2C
	public static void GetItemDetails(params string[] itemIds)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		if (itemIds == null || itemIds.Length == 0)
		{
			return;
		}
		SteamWorkshopManager.debouncedGetItemDetailsItemIds.AddRange(from id in itemIds
		where !SteamWorkshopManager.debouncedGetItemDetailsItemIds.Contains(id)
		select id);
		SteamWorkshopManager.getItemDetailsDebouncer.Run(delegate
		{
			UGCQueryHandle_t ugcqueryHandle_t = SteamWorkshopManager.CreateQueryUGCDetailsRequest(SteamWorkshopManager.debouncedGetItemDetailsItemIds.ToArray());
			SteamWorkshopManager.debouncedGetItemDetailsItemIds.Clear();
			CallResult<SteamUGCQueryCompleted_t> callResult = CallResult<SteamUGCQueryCompleted_t>.Create(new CallResult<SteamUGCQueryCompleted_t>.APIDispatchDelegate(SteamWorkshopManager.OnUGCQueryCompleted));
			SteamWorkshopManager.ugcQueryCompletedCallResultMap[ugcqueryHandle_t] = callResult;
			SteamAPICall_t steamAPICall_t = SteamWorkshopManager.SendQueryUGCRequest(ugcqueryHandle_t);
			if (steamAPICall_t == SteamAPICall_t.Invalid)
			{
				return;
			}
			callResult.Set(steamAPICall_t, null);
		});
	}

	// Token: 0x06002E6D RID: 11885 RVA: 0x00078CA4 File Offset: 0x00076EA4
	private static UGCQueryHandle_t CreateQueryUGCDetailsRequest(string[] itemIds)
	{
		if (!SteamManager.IsInitialized)
		{
			return UGCQueryHandle_t.Invalid;
		}
		PublishedFileId_t[] array = new PublishedFileId_t[itemIds.Length];
		for (int i = 0; i < itemIds.Length; i++)
		{
			array[i] = new PublishedFileId_t(ulong.Parse(itemIds[i]));
		}
		UGCQueryHandle_t ugcqueryHandle_t;
		if (ApplicationManager.IsDedicatedGameServer)
		{
			ugcqueryHandle_t = SteamGameServerUGC.CreateQueryUGCDetailsRequest(array, (uint)array.Length);
			SteamGameServerUGC.SetReturnLongDescription(ugcqueryHandle_t, true);
		}
		else
		{
			ugcqueryHandle_t = SteamUGC.CreateQueryUGCDetailsRequest(array, (uint)array.Length);
			SteamUGC.SetReturnLongDescription(ugcqueryHandle_t, true);
		}
		return ugcqueryHandle_t;
	}

	// Token: 0x06002E6E RID: 11886 RVA: 0x00078D17 File Offset: 0x00076F17
	private static SteamAPICall_t SendQueryUGCRequest(UGCQueryHandle_t queryHandle)
	{
		if (!SteamManager.IsInitialized)
		{
			return SteamAPICall_t.Invalid;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.SendQueryUGCRequest(queryHandle);
		}
		return SteamUGC.SendQueryUGCRequest(queryHandle);
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x00078D3A File Offset: 0x00076F3A
	private static bool GetQueryUGCResult(UGCQueryHandle_t queryHandle, uint index, out SteamUGCDetails_t details)
	{
		details = default(SteamUGCDetails_t);
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetQueryUGCResult(queryHandle, index, out details);
		}
		return SteamUGC.GetQueryUGCResult(queryHandle, index, out details);
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x00078D64 File Offset: 0x00076F64
	private static bool GetQueryUGCPreviewURL(UGCQueryHandle_t queryHandle, uint index, out string previewUrl)
	{
		previewUrl = null;
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetQueryUGCPreviewURL(queryHandle, index, out previewUrl, 2048U);
		}
		return SteamUGC.GetQueryUGCPreviewURL(queryHandle, index, out previewUrl, 2048U);
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x00078D94 File Offset: 0x00076F94
	private static bool GetQueryUGCMetadata(UGCQueryHandle_t queryHandle, uint index, out string metadata)
	{
		metadata = null;
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetQueryUGCMetadata(queryHandle, index, out metadata, 8000U);
		}
		return SteamUGC.GetQueryUGCMetadata(queryHandle, index, out metadata, 8000U);
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x00078DC4 File Offset: 0x00076FC4
	private static bool GetQueryUGCStatistic(UGCQueryHandle_t queryHandle, uint index, EItemStatistic eStatType, out ulong statValue)
	{
		statValue = 0UL;
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.GetQueryUGCStatistic(queryHandle, index, eStatType, out statValue);
		}
		return SteamUGC.GetQueryUGCStatistic(queryHandle, index, eStatType, out statValue);
	}

	// Token: 0x06002E73 RID: 11891 RVA: 0x00078DF0 File Offset: 0x00076FF0
	private static bool DownloadItem(string itemId)
	{
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		SteamWorkshopManager.Logger.Info("Downloading item " + itemId);
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(ulong.Parse(itemId));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return SteamGameServerUGC.DownloadItem(nPublishedFileID, true);
		}
		return SteamUGC.DownloadItem(nPublishedFileID, true);
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x00078E40 File Offset: 0x00077040
	private static void SubscribeItem(string itemId)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamWorkshopManager.Logger.Info("Subscribing item " + itemId);
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(ulong.Parse(itemId));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamGameServerUGC.SubscribeItem(nPublishedFileID);
			return;
		}
		SteamUGC.SubscribeItem(nPublishedFileID);
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x00078E90 File Offset: 0x00077090
	private static void UnsubscribeItem(string itemId)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamWorkshopManager.Logger.Info("Unsubscribing item " + itemId);
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(ulong.Parse(itemId));
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamGameServerUGC.UnsubscribeItem(nPublishedFileID);
			return;
		}
		SteamUGC.UnsubscribeItem(nPublishedFileID);
	}

	// Token: 0x06002E76 RID: 11894 RVA: 0x00078EDD File Offset: 0x000770DD
	private static void OnDownloadItemResult(DownloadItemResult_t response)
	{
		if (response.m_unAppID != new AppId_t(2994020U))
		{
			return;
		}
		if (response.m_eResult != EResult.k_EResultOK)
		{
			return;
		}
		EventManager.Trigger<SteamWorkshopItemDownloaded>(new SteamWorkshopItemDownloaded(response.m_nPublishedFileId.ToString()));
	}

	// Token: 0x06002E77 RID: 11895 RVA: 0x00078F1D File Offset: 0x0007711D
	private static void OnUserSubscribedItemsListChanged(UserSubscribedItemsListChanged_t response)
	{
		if (response.m_nAppID != new AppId_t(2994020U))
		{
			return;
		}
		EventManager.Trigger<SteamWorkshopSubscribedItemsListChanged>();
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x00078F3C File Offset: 0x0007713C
	private static void OnRemoteStorageSubscribePublishedFileResult(RemoteStorageSubscribePublishedFileResult_t response)
	{
		if (response.m_eResult != EResult.k_EResultOK)
		{
			return;
		}
		EventManager.Trigger<SteamWorkshopItemSubscribed>(new SteamWorkshopItemSubscribed(response.m_nPublishedFileId.ToString()));
	}

	// Token: 0x06002E79 RID: 11897 RVA: 0x00078F64 File Offset: 0x00077164
	private static void OnRemoteStorageUnsubscribePublishedFileResult(RemoteStorageUnsubscribePublishedFileResult_t response)
	{
		if (response.m_eResult != EResult.k_EResultOK)
		{
			return;
		}
		EventManager.Trigger<SteamWorkshopItemUnsubscribed>(new SteamWorkshopItemUnsubscribed(response.m_nPublishedFileId.ToString()));
	}

	// Token: 0x06002E7A RID: 11898 RVA: 0x00078F8C File Offset: 0x0007718C
	private static void OnUGCQueryCompleted(SteamUGCQueryCompleted_t response, bool bIOFailure)
	{
		if (response.m_eResult != EResult.k_EResultOK)
		{
			return;
		}
		for (uint num = 0U; num < response.m_unNumResultsReturned; num += 1U)
		{
			SteamUGCDetails_t steamUGCDetails_t;
			if (SteamWorkshopManager.GetQueryUGCResult(response.m_handle, num, out steamUGCDetails_t) && steamUGCDetails_t.m_eResult == EResult.k_EResultOK)
			{
				PublishedFileId_t nPublishedFileId = steamUGCDetails_t.m_nPublishedFileId;
				string rgchTitle = steamUGCDetails_t.m_rgchTitle;
				string rgchDescription = steamUGCDetails_t.m_rgchDescription;
				int unVotesUp = (int)steamUGCDetails_t.m_unVotesUp;
				int unVotesDown = (int)steamUGCDetails_t.m_unVotesDown;
				string previewUrl;
				SteamWorkshopManager.GetQueryUGCPreviewURL(response.m_handle, num, out previewUrl);
				ulong num2;
				SteamWorkshopManager.GetQueryUGCStatistic(response.m_handle, num, EItemStatistic.k_EItemStatistic_NumSubscriptions, out num2);
				string metadata;
				SteamWorkshopManager.GetQueryUGCMetadata(response.m_handle, num, out metadata);
				EventManager.Trigger<SteamWorkshopItemDetailsReceived>(new SteamWorkshopItemDetailsReceived(nPublishedFileId.ToString(), rgchTitle, rgchDescription, previewUrl, (int)num2, unVotesUp, unVotesDown, metadata));
			}
		}
		if (SteamWorkshopManager.ugcQueryCompletedCallResultMap.ContainsKey(response.m_handle))
		{
			SteamWorkshopManager.ugcQueryCompletedCallResultMap[response.m_handle].Dispose();
			SteamWorkshopManager.ugcQueryCompletedCallResultMap.Remove(response.m_handle);
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamGameServerUGC.ReleaseQueryUGCRequest(response.m_handle);
			return;
		}
		SteamUGC.ReleaseQueryUGCRequest(response.m_handle);
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x000790A9 File Offset: 0x000772A9
	private static void OnSteamConnected(SteamConnected message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			SteamWorkshopManager.VerifyIntegrity();
		}
	}

	// Token: 0x06002E7C RID: 11900 RVA: 0x000790B7 File Offset: 0x000772B7
	private static void OnSteamWorkshopSubscribedItemsListChanged(SteamWorkshopSubscribedItemsListChanged message)
	{
		SteamWorkshopManager.VerifyIntegrity();
	}

	// Token: 0x06002E7D RID: 11901 RVA: 0x000790BE File Offset: 0x000772BE
	private static void OnSteamWorkshopItemDownloaded(SteamWorkshopItemDownloaded message)
	{
		SteamWorkshopManager.VerifyItemIntegrity(message.ItemId);
	}

	// Token: 0x06002E7E RID: 11902 RVA: 0x000790B7 File Offset: 0x000772B7
	private static void OnModsRefreshRequested(ModsRefreshRequested message)
	{
		SteamWorkshopManager.VerifyIntegrity();
	}

	// Token: 0x06002E7F RID: 11903 RVA: 0x000790CC File Offset: 0x000772CC
	private static void OnWorkshopItemsSubscribeRequested(WorkshopItemsSubscribeRequested message)
	{
		foreach (string text in message.ModIds)
		{
			if (SteamWorkshopManager.GetItemById(text) == null)
			{
				SteamWorkshopManager.SubscribeItem(text);
			}
		}
	}

	// Token: 0x06002E80 RID: 11904 RVA: 0x00079104 File Offset: 0x00077304
	private static void OnServerStarted(ServerStarted message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		string[] enabledModIds = message.ServerConfig.EnabledModIds;
		for (int i = 0; i < enabledModIds.Length; i++)
		{
			SteamWorkshopManager.DownloadItem(enabledModIds[i]);
		}
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x0007913D File Offset: 0x0007733D
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		SteamWorkshopManager.getItemDetailsDebouncer = new Debouncer(0f);
	}

	// Token: 0x040011A0 RID: 4512
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SteamWorkshopManager");

	// Token: 0x040011A1 RID: 4513
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x040011A2 RID: 4514
	[NoAutoStaticsCleanup]
	private static readonly List<SteamWorkshopItem> items = new List<SteamWorkshopItem>();

	// Token: 0x040011A3 RID: 4515
	[NoAutoStaticsCleanup]
	private static Callback<DownloadItemResult_t> DownloadItemResult;

	// Token: 0x040011A4 RID: 4516
	[NoAutoStaticsCleanup]
	private static Callback<UserSubscribedItemsListChanged_t> UserSubscribedItemsListChanged;

	// Token: 0x040011A5 RID: 4517
	[NoAutoStaticsCleanup]
	private static Callback<RemoteStorageSubscribePublishedFileResult_t> RemoteStorageSubscribePublishedFileResult;

	// Token: 0x040011A6 RID: 4518
	[NoAutoStaticsCleanup]
	private static Callback<RemoteStorageUnsubscribePublishedFileResult_t> RemoteStorageUnsubscribePublishedFileResult;

	// Token: 0x040011A7 RID: 4519
	[NoAutoStaticsCleanup]
	private static Dictionary<UGCQueryHandle_t, CallResult<SteamUGCQueryCompleted_t>> ugcQueryCompletedCallResultMap = new Dictionary<UGCQueryHandle_t, CallResult<SteamUGCQueryCompleted_t>>();

	// Token: 0x040011A8 RID: 4520
	[NoAutoStaticsCleanup]
	private static List<string> debouncedGetItemDetailsItemIds = new List<string>();

	// Token: 0x040011A9 RID: 4521
	[AutoStaticsCleanup]
	private static Debouncer getItemDetailsDebouncer = new Debouncer(0f);

	// Token: 0x040011AA RID: 4522
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(SteamWorkshopManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "SteamWorkshopManager");
}
