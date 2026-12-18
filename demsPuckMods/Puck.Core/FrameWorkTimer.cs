using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.PlayerLoop;

public static class FrameWorkTimer
{
	[AutoStaticsCleanup]
	private static long frameStartTimestamp = 0L;

	[AutoStaticsCleanup]
	private static bool isRunning = false;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		frameStartTimestamp = 0L;
		isRunning = false;
		LastFrameWorkTime = 0.0;
	}, "FrameWorkTimer");

	[AutoStaticsCleanup]
	public static double LastFrameWorkTime { get; private set; } = 0.0;

	public static void Start()
	{
		if (!isRunning)
		{
			PlayerLoopUtils.AddSystem(typeof(Initialization), typeof(FrameWorkTimer), OnFrameStarted, runsFirstInPhase: true);
			PlayerLoopUtils.AddSystem(typeof(PostLateUpdate), typeof(FrameWorkTimer), OnFrameEnded);
			isRunning = true;
		}
	}

	public static void Stop()
	{
		if (isRunning)
		{
			PlayerLoopUtils.RemoveSystems(typeof(FrameWorkTimer));
			isRunning = false;
			LastFrameWorkTime = 0.0;
		}
	}

	private static void OnFrameStarted()
	{
		frameStartTimestamp = Stopwatch.GetTimestamp();
	}

	private static void OnFrameEnded()
	{
		if (frameStartTimestamp != 0L)
		{
			LastFrameWorkTime = (double)(Stopwatch.GetTimestamp() - frameStartTimestamp) / (double)Stopwatch.Frequency;
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		frameStartTimestamp = 0L;
		isRunning = false;
		LastFrameWorkTime = 0.0;
	}
}
