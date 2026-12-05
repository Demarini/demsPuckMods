using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200003A RID: 58
public static class ItemManager
{
	// Token: 0x1700005B RID: 91
	// (get) Token: 0x060001AE RID: 430 RVA: 0x00005A16 File Offset: 0x00003C16
	public static IReadOnlyList<Item> Items
	{
		get
		{
			return ItemManager.items;
		}
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00005A1D File Offset: 0x00003C1D
	public static void Initialize()
	{
		ItemManager.LoadItems();
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x00005A24 File Offset: 0x00003C24
	public static void Dispose()
	{
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x00005A28 File Offset: 0x00003C28
	public static Item GetItemById(int id)
	{
		Item result;
		if (!ItemManager.itemsById.TryGetValue(id, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x00005A48 File Offset: 0x00003C48
	private static bool IsItemOwned(int itemId, PlayerData playerData)
	{
		Item itemById = ItemManager.GetItemById(itemId);
		return itemById == null || itemById.price == 0 || (((playerData != null) ? playerData.items : null) != null && playerData.items.Any((PlayerItem ownedItem) => ownedItem.itemId == itemId));
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x00005AA4 File Offset: 0x00003CA4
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
			Item itemById = ItemManager.GetItemById(itemId);
			if (itemById != null && isValidForSlot(itemById) && ItemManager.IsItemOwned(itemId, playerData))
			{
				return itemId;
			}
		}
		ItemManager.Logger.Warning(string.Format("Player {0} equipped invalid or unowned item {1}, resetting to default {2}", (playerData != null) ? playerData.steamId : null, itemId, defaultItemId));
		return defaultItemId;
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00005B0C File Offset: 0x00003D0C
	public static List<Item> GetItemsByCategories(string[] categories)
	{
		Predicate<string> <>9__1;
		return ItemManager.items.FindAll(delegate(Item item)
		{
			string[] categories2 = item.categories;
			Predicate<string> match;
			if ((match = <>9__1) == null)
			{
				match = (<>9__1 = ((string itemCategory) => Array.IndexOf<string>(categories, itemCategory) >= 0));
			}
			return Array.Exists<string>(categories2, match);
		});
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00005B3C File Offset: 0x00003D3C
	private static void LoadItems()
	{
		try
		{
			List<Item> collection = JsonSerializer.Deserialize<List<Item>>(Resources.Load<TextAsset>("items").text, null);
			ItemManager.items.Clear();
			ItemManager.items.AddRange(collection);
			ItemManager.itemsById.Clear();
			foreach (Item item in ItemManager.items)
			{
				ItemManager.itemsById[item.id] = item;
			}
			ItemManager.Logger.Info(string.Format("Loaded {0} items", ItemManager.items.Count));
		}
		catch (Exception ex)
		{
			ItemManager.Logger.Error("Error loading items asset: " + ex.Message);
		}
	}

	// Token: 0x040000E0 RID: 224
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ItemManager");

	// Token: 0x040000E1 RID: 225
	[NoAutoStaticsCleanup]
	private static readonly List<Item> items = new List<Item>();

	// Token: 0x040000E2 RID: 226
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<int, Item> itemsById = new Dictionary<int, Item>();
}
