using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000314 RID: 788
public static class PlayerAliasRegistry
{
	// Token: 0x06001A65 RID: 6757 RVA: 0x00045130 File Offset: 0x00043330
	public static int GetAliasNumber(string steamId)
	{
		if (PlayerUtils.IsLocalPlayer(steamId))
		{
			return 1;
		}
		int num;
		if (PlayerAliasRegistry.steamIdAliasNumberMap.TryGetValue(steamId, out num))
		{
			return num;
		}
		num = 1 + PlayerAliasRegistry.steamIdAliasNumberMap.Count + 1;
		PlayerAliasRegistry.steamIdAliasNumberMap[steamId] = num;
		return num;
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x00045174 File Offset: 0x00043374
	public static void Clear()
	{
		PlayerAliasRegistry.steamIdAliasNumberMap.Clear();
	}

	// Token: 0x06001A67 RID: 6759 RVA: 0x00045174 File Offset: 0x00043374
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		PlayerAliasRegistry.steamIdAliasNumberMap.Clear();
	}

	// Token: 0x04000A27 RID: 2599
	[AutoStaticsCleanup]
	private static readonly Dictionary<string, int> steamIdAliasNumberMap = new Dictionary<string, int>();

	// Token: 0x04000A28 RID: 2600
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(PlayerAliasRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "PlayerAliasRegistry");
}
