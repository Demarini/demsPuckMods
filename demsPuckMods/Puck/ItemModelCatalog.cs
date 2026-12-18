using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ItemModelCatalog
{
	[AutoStaticsCleanup]
	private static readonly Dictionary<string, ItemModel> prefabsByItemType = new Dictionary<string, ItemModel>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		prefabsByItemType.Clear();
	}, "ItemModelCatalog");

	public static void Add(string itemType, ItemModel prefab)
	{
		prefabsByItemType[itemType] = prefab;
	}

	public static void Remove(string itemType)
	{
		prefabsByItemType.Remove(itemType);
	}

	public static ItemModel GetPrefab(Item item)
	{
		if (item == null || !prefabsByItemType.TryGetValue(item.type, out var value))
		{
			return null;
		}
		return value;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		prefabsByItemType.Clear();
	}
}
