using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class PropCatalog
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Prop> prefabs = new List<Prop>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Prop> playerSpawnablePrefabs = new List<Prop>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		prefabs.Clear();
		playerSpawnablePrefabs.Clear();
	}, "PropCatalog");

	public static IReadOnlyList<Prop> PlayerSpawnablePrefabs => playerSpawnablePrefabs;

	public static void Add(Prop prefab)
	{
		prefabs.Add(prefab);
		if (prefab.IsPlayerSpawnable)
		{
			playerSpawnablePrefabs.Add(prefab);
		}
	}

	public static void Remove(Prop prefab)
	{
		prefabs.Remove(prefab);
		playerSpawnablePrefabs.Remove(prefab);
	}

	public static Prop GetPrefab(PropType type)
	{
		for (int i = 0; i < prefabs.Count; i++)
		{
			if (prefabs[i].Type == type)
			{
				return prefabs[i];
			}
		}
		return null;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		prefabs.Clear();
		playerSpawnablePrefabs.Clear();
	}
}
