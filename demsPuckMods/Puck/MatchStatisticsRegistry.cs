using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000267 RID: 615
public static class MatchStatisticsRegistry
{
	// Token: 0x17000333 RID: 819
	// (get) Token: 0x060013AC RID: 5036 RVA: 0x0002E90D File Offset: 0x0002CB0D
	public static IReadOnlyCollection<PlayerResult> PlayerResults
	{
		get
		{
			return MatchStatisticsRegistry.playerResults.Values;
		}
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0002E919 File Offset: 0x0002CB19
	public static PlayerResult GetPlayerResult(string steamId, PlayerTeam team)
	{
		return MatchStatisticsRegistry.playerResults.GetValueOrDefault(new ValueTuple<string, PlayerTeam>(steamId, team));
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x0002E92C File Offset: 0x0002CB2C
	public static List<PlayerResult> GetPlayerResults(string steamId)
	{
		return (from playerResult in MatchStatisticsRegistry.playerResults.Values
		where playerResult.steamId == steamId
		select playerResult).ToList<PlayerResult>();
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0002E968 File Offset: 0x0002CB68
	internal static PlayerResult GetOrAdd(string steamId, PlayerTeam team)
	{
		if (!PlayerUtils.IsPlayingTeam(team))
		{
			return null;
		}
		PlayerResult playerResult;
		if (!MatchStatisticsRegistry.playerResults.TryGetValue(new ValueTuple<string, PlayerTeam>(steamId, team), out playerResult))
		{
			playerResult = new PlayerResult
			{
				steamId = steamId,
				team = team
			};
			MatchStatisticsRegistry.playerResults.Add(new ValueTuple<string, PlayerTeam>(steamId, team), playerResult);
		}
		return playerResult;
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x0002E9BB File Offset: 0x0002CBBB
	internal static void Clear()
	{
		MatchStatisticsRegistry.playerResults.Clear();
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x0002E9BB File Offset: 0x0002CBBB
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		MatchStatisticsRegistry.playerResults.Clear();
	}

	// Token: 0x04000710 RID: 1808
	[TupleElementNames(new string[]
	{
		"SteamId",
		"Team"
	})]
	[AutoStaticsCleanup]
	private static readonly Dictionary<ValueTuple<string, PlayerTeam>, PlayerResult> playerResults = new Dictionary<ValueTuple<string, PlayerTeam>, PlayerResult>();

	// Token: 0x04000711 RID: 1809
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(MatchStatisticsRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "MatchStatisticsRegistry");
}
