using System;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;

// Token: 0x020000C2 RID: 194
public static class ItemManager
{
	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000606 RID: 1542 RVA: 0x0002057B File Offset: 0x0001E77B
	// (set) Token: 0x06000607 RID: 1543 RVA: 0x00020582 File Offset: 0x0001E782
	public static List<Item> Items { get; private set; } = new List<Item>();

	// Token: 0x06000608 RID: 1544 RVA: 0x0002058A File Offset: 0x0001E78A
	static ItemManager()
	{
		ItemManager.LoadItems();
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x000205AA File Offset: 0x0001E7AA
	public static void Initialize()
	{
		ItemManagerController.Initialize();
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x000205B1 File Offset: 0x0001E7B1
	public static void Dispose()
	{
		ItemManagerController.Dispose();
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x000205B8 File Offset: 0x0001E7B8
	public static Item GetItemById(int id)
	{
		return ItemManager.Items.Find((Item item) => item.id == id);
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x000205E8 File Offset: 0x0001E7E8
	public static List<Item> GetItemsByCategories(string[] categories)
	{
		Predicate<string> <>9__1;
		return ItemManager.Items.FindAll(delegate(Item item)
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

	// Token: 0x0600060D RID: 1549 RVA: 0x00020618 File Offset: 0x0001E818
	private static void LoadItems()
	{
		try
		{
			ItemManager.Items = JsonSerializer.Deserialize<List<Item>>(Resources.Load<TextAsset>("items").text, null);
			ItemManager.Logger.Info(string.Format("Loaded {0} items", ItemManager.Items.Count));
		}
		catch (Exception ex)
		{
			ItemManager.Logger.Error("Error loading items asset: " + ex.Message);
		}
	}

	// Token: 0x040003CF RID: 975
	private static readonly global::Logger Logger = new global::Logger("ItemManager");
}
