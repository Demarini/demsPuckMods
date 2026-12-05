using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000257 RID: 599
public static class GoalRegistry
{
	// Token: 0x060012FD RID: 4861 RVA: 0x0002C927 File Offset: 0x0002AB27
	public static void Add(Goal goal)
	{
		GoalRegistry.goals.Add(goal);
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x0002C934 File Offset: 0x0002AB34
	public static void Remove(Goal goal)
	{
		GoalRegistry.goals.Remove(goal);
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x0002C944 File Offset: 0x0002AB44
	public static Goal GetGoal(PlayerTeam defendingTeam)
	{
		for (int i = 0; i < GoalRegistry.goals.Count; i++)
		{
			if (GoalRegistry.goals[i].Team == defendingTeam)
			{
				return GoalRegistry.goals[i];
			}
		}
		return null;
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x0002C986 File Offset: 0x0002AB86
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		GoalRegistry.goals.Clear();
	}

	// Token: 0x040006CF RID: 1743
	[AutoStaticsCleanup]
	private static readonly List<Goal> goals = new List<Goal>();

	// Token: 0x040006D0 RID: 1744
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(GoalRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "GoalRegistry");
}
