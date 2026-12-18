using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public struct MusicPlayerTimings
{
	public static readonly MusicPlayerTimings Default = new MusicPlayerTimings
	{
		ShowSeconds = 10f
	};

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		Current = Default;
	}, "MusicPlayerTimings");

	[AutoStaticsCleanup]
	public static MusicPlayerTimings Current { get; set; } = Default;

	public float ShowSeconds { get; init; }

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		Current = Default;
	}
}
