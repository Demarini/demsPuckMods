using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct ItemTimings
{
	public static readonly ItemTimings Default = new ItemTimings
	{
		CatalogRefreshDelaySeconds = 3f,
		CatalogRefreshRetry = new BackoffDelays(3f, 60f)
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		Current = Default;
	}, "ItemTimings");

	[AutoStaticsCleanup]
	public static ItemTimings Current { get; set; } = Default;

	public float CatalogRefreshDelaySeconds { get; init; }

	public BackoffDelays CatalogRefreshRetry { get; init; }

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		Current = Default;
	}
}
