using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class PlayerAliasRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly Dictionary<string, int> steamIdAliasNumberMap = new Dictionary<string, int>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		steamIdAliasNumberMap.Clear();
	}, "PlayerAliasRegistry");

	public static int GetAliasNumber(string steamId)
	{
		if (PlayerUtils.IsLocalPlayer(steamId))
		{
			return 1;
		}
		if (steamIdAliasNumberMap.TryGetValue(steamId, out var value))
		{
			return value;
		}
		value = 1 + steamIdAliasNumberMap.Count + 1;
		steamIdAliasNumberMap[steamId] = value;
		return value;
	}

	public static void Clear()
	{
		steamIdAliasNumberMap.Clear();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		steamIdAliasNumberMap.Clear();
	}
}
