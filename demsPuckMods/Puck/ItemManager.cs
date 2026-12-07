using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ItemManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ItemManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly List<Item> items = new List<Item>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<int, Item> itemsById = new Dictionary<int, Item>();

	public static IReadOnlyList<Item> Items => items;

	public static void Initialize()
	{
		LoadItems();
	}

	public static void Dispose()
	{
	}

	public static Item GetItemById(int id)
	{
		if (!itemsById.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	private static bool IsItemOwned(int itemId, PlayerData playerData)
	{
		Item itemById = GetItemById(itemId);
		if (itemById == null)
		{
			return true;
		}
		if (itemById.price == 0)
		{
			return true;
		}
		if (playerData?.items != null)
		{
			return playerData.items.Any((PlayerItem ownedItem) => ownedItem.itemId == itemId);
		}
		return false;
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
			Item itemById = GetItemById(itemId);
			if (itemById != null && isValidForSlot(itemById) && IsItemOwned(itemId, playerData))
			{
				return itemId;
			}
		}
		Logger.Warning($"Player {playerData?.steamId} equipped invalid or unowned item {itemId}, resetting to default {defaultItemId}");
		return defaultItemId;
	}

	public static List<Item> GetItemsByCategories(string[] categories)
	{
		return items.FindAll((Item item) => Array.Exists(item.categories, (string itemCategory) => Array.IndexOf(categories, itemCategory) >= 0));
	}

	private static void LoadItems()
	{
		try
		{
			List<Item> collection = JsonSerializer.Deserialize<List<Item>>(Resources.Load<TextAsset>("items").text);
			items.Clear();
			items.AddRange(collection);
			itemsById.Clear();
			foreach (Item item in items)
			{
				itemsById[item.id] = item;
			}
			Logger.Info($"Loaded {items.Count} items");
		}
		catch (Exception ex)
		{
			Logger.Error("Error loading items asset: " + ex.Message);
		}
	}
}
