using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class MatchStatisticsRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly Dictionary<(string SteamId, PlayerTeam Team), PlayerResult> playerResults = new Dictionary<(string, PlayerTeam), PlayerResult>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		playerResults.Clear();
	}, "MatchStatisticsRegistry");

	public static IReadOnlyCollection<PlayerResult> PlayerResults => playerResults.Values;

	public static PlayerResult GetPlayerResult(string steamId, PlayerTeam team)
	{
		return playerResults.GetValueOrDefault((steamId, team));
	}

	public static List<PlayerResult> GetPlayerResults(string steamId)
	{
		return playerResults.Values.Where((PlayerResult playerResult) => playerResult.steamId == steamId).ToList();
	}

	internal static PlayerResult GetOrAdd(string steamId, PlayerTeam team)
	{
		if (!PlayerUtils.IsPlayingTeam(team))
		{
			return null;
		}
		if (!playerResults.TryGetValue((steamId, team), out var value))
		{
			value = new PlayerResult
			{
				steamId = steamId,
				team = team
			};
			playerResults.Add((steamId, team), value);
		}
		return value;
	}

	internal static void Clear()
	{
		playerResults.Clear();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		playerResults.Clear();
	}
}
