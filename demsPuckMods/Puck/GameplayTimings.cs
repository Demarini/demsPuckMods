using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct GameplayTimings
{
	public static readonly GameplayTimings Default = new GameplayTimings
	{
		VoteTimeoutSeconds = 30f,
		MatchPlayerAbandonmentTimeoutSeconds = 120f
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		Current = Default;
	}, "GameplayTimings");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static GameplayTimings Current { get; set; } = Default;

	public float VoteTimeoutSeconds { get; init; }

	public float MatchPlayerAbandonmentTimeoutSeconds { get; init; }

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		Current = Default;
	}
}
