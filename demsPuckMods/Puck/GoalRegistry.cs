using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class GoalRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Goal> goals = new List<Goal>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		goals.Clear();
	}, "GoalRegistry");

	public static void Add(Goal goal)
	{
		goals.Add(goal);
	}

	public static void Remove(Goal goal)
	{
		goals.Remove(goal);
	}

	public static Goal GetGoal(PlayerTeam defendingTeam)
	{
		for (int i = 0; i < goals.Count; i++)
		{
			if (goals[i].Team == defendingTeam)
			{
				return goals[i];
			}
		}
		return null;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		goals.Clear();
	}
}
