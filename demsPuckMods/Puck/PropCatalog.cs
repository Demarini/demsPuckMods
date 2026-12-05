using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000384 RID: 900
public static class PropCatalog
{
	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x06001F92 RID: 8082 RVA: 0x00055976 File Offset: 0x00053B76
	public static IReadOnlyList<Prop> PlayerSpawnablePrefabs
	{
		get
		{
			return PropCatalog.playerSpawnablePrefabs;
		}
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x0005597D File Offset: 0x00053B7D
	public static void Add(Prop prefab)
	{
		PropCatalog.prefabs.Add(prefab);
		if (prefab.IsPlayerSpawnable)
		{
			PropCatalog.playerSpawnablePrefabs.Add(prefab);
		}
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x0005599D File Offset: 0x00053B9D
	public static void Remove(Prop prefab)
	{
		PropCatalog.prefabs.Remove(prefab);
		PropCatalog.playerSpawnablePrefabs.Remove(prefab);
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x000559B8 File Offset: 0x00053BB8
	public static Prop GetPrefab(PropType type)
	{
		for (int i = 0; i < PropCatalog.prefabs.Count; i++)
		{
			if (PropCatalog.prefabs[i].Type == type)
			{
				return PropCatalog.prefabs[i];
			}
		}
		return null;
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x000559FA File Offset: 0x00053BFA
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		PropCatalog.prefabs.Clear();
		PropCatalog.playerSpawnablePrefabs.Clear();
	}

	// Token: 0x04000C25 RID: 3109
	[AutoStaticsCleanup]
	private static readonly List<Prop> prefabs = new List<Prop>();

	// Token: 0x04000C26 RID: 3110
	[AutoStaticsCleanup]
	private static readonly List<Prop> playerSpawnablePrefabs = new List<Prop>();

	// Token: 0x04000C27 RID: 3111
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(PropCatalog.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "PropCatalog");
}
