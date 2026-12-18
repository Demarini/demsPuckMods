using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.PlayerLoop;

public static class FramePacer
{
	[AutoStaticsCleanup]
	private static long frameInterval = 0L;

	[AutoStaticsCleanup]
	private static long nextFrameTimestamp = 0L;

	[AutoStaticsCleanup]
	private static long frameSlotTimestamp = 0L;

	[NoAutoStaticsCleanup]
	private static int? replacedTargetFrameRate;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		frameInterval = 0L;
		nextFrameTimestamp = 0L;
		frameSlotTimestamp = 0L;
		LastFrameLateness = 0.0;
	}, "FramePacer");

	[AutoStaticsCleanup]
	public static double LastFrameLateness { get; private set; } = 0.0;

	private static bool IsRunning => replacedTargetFrameRate.HasValue;

	public static void Start(int framesPerSecond)
	{
		frameInterval = Stopwatch.Frequency / framesPerSecond;
		nextFrameTimestamp = Stopwatch.GetTimestamp();
		frameSlotTimestamp = 0L;
		TimeManager.SetFrameStep(1f / (float)framesPerSecond);
		if (!IsRunning)
		{
			replacedTargetFrameRate = Application.targetFrameRate;
			PlayerLoopUtils.AddSystem(typeof(TimeUpdate), typeof(FramePacer), RecordLastFrameLateness, runsFirstInPhase: true);
			PlayerLoopUtils.AddSystem(typeof(TimeUpdate), typeof(FramePacer), SteerFrameRate);
		}
		Application.targetFrameRate = framesPerSecond;
	}

	public static void Stop()
	{
		int? num = replacedTargetFrameRate;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			PlayerLoopUtils.RemoveSystems(typeof(FramePacer));
			TimeManager.ClearFrameStep();
			Application.targetFrameRate = valueOrDefault;
			replacedTargetFrameRate = null;
			LastFrameLateness = 0.0;
		}
	}

	private static void RecordLastFrameLateness()
	{
		if (frameSlotTimestamp != 0L)
		{
			LastFrameLateness = (double)(Stopwatch.GetTimestamp() - frameSlotTimestamp) / (double)Stopwatch.Frequency;
		}
	}

	private static void SteerFrameRate()
	{
		long timestamp = Stopwatch.GetTimestamp();
		long num = (long)(Time.maximumDeltaTime * (float)Stopwatch.Frequency);
		nextFrameTimestamp = Math.Max(nextFrameTimestamp, timestamp - num);
		frameSlotTimestamp = nextFrameTimestamp;
		nextFrameTimestamp += frameInterval;
		long num2 = nextFrameTimestamp - timestamp;
		Application.targetFrameRate = ((num2 > 0) ? ((int)Math.Round((double)Stopwatch.Frequency / (double)num2)) : (-1));
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		frameInterval = 0L;
		nextFrameTimestamp = 0L;
		frameSlotTimestamp = 0L;
		LastFrameLateness = 0.0;
	}
}
