using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class TimeManager
{
	public const float NormalTimeScale = 1f;

	[AutoStaticsCleanup]
	private static Sequence slowMotionSequence;

	[AutoStaticsCleanup]
	private static float? frameStep;

	[AutoStaticsCleanup]
	private static double appTime;

	[AutoStaticsCleanup]
	private static int appTimeFrame;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		slowMotionSequence = null;
		frameStep = null;
		appTime = 0.0;
		appTimeFrame = 0;
	}, "TimeManager");

	public static bool IsSlowMotionPlaying => slowMotionSequence != null;

	public static float AppDeltaTime => frameStep ?? Time.unscaledDeltaTime;

	public static double AppTime
	{
		get
		{
			AdvanceAppTime();
			return appTime;
		}
	}

	public static void Initialize()
	{
		DOTween.Init();
		DOTween.defaultUpdateType = UpdateType.Manual;
		ClearFrameStep();
		Time.timeScale = 1f;
		appTime = 0.0;
		appTimeFrame = Time.frameCount;
	}

	public static void Dispose()
	{
		StopSlowMotion();
		ClearFrameStep();
		DOTween.defaultUpdateType = UpdateType.Normal;
	}

	public static void Update()
	{
		AdvanceAppTime();
		DOTween.ManualUpdate(Time.deltaTime, AppDeltaTime);
	}

	public static Tween Delay(float seconds, TweenCallback callback, Clock clock)
	{
		return DOTween.Sequence().AppendInterval(seconds).OnStepComplete(callback)
			.SetAutoKill(autoKillOnCompletion: true)
			.SetClock(clock);
	}

	public static T SetClock<T>(this T tween, Clock clock) where T : Tween
	{
		return clock switch
		{
			Clock.Real => tween.SetUpdate(UpdateType.Normal, isIndependentUpdate: true), 
			Clock.App => tween.SetUpdate(UpdateType.Manual, isIndependentUpdate: true), 
			Clock.Game => tween.SetUpdate(UpdateType.Manual, isIndependentUpdate: false), 
			_ => throw new ArgumentOutOfRangeException("clock", clock, "Unknown clock"), 
		};
	}

	public static void StartSlowMotion(SlowMotion slowMotion)
	{
		float timeScale = Time.timeScale;
		slowMotionSequence?.Kill();
		slowMotionSequence = slowMotion.RampScale(timeScale, delegate(float value)
		{
			Time.timeScale = value;
		}).SetClock(Clock.App);
		slowMotionSequence.OnKill(delegate
		{
			slowMotionSequence = null;
		});
	}

	public static void StopSlowMotion()
	{
		slowMotionSequence?.Kill();
		Time.timeScale = 1f;
	}

	public static void SetFrameStep(float seconds)
	{
		frameStep = seconds;
		Time.captureDeltaTime = seconds;
	}

	public static void ClearFrameStep()
	{
		frameStep = null;
		Time.captureDeltaTime = 0f;
	}

	private static void AdvanceAppTime()
	{
		if (appTimeFrame != Time.frameCount)
		{
			appTimeFrame = Time.frameCount;
			appTime += AppDeltaTime;
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		slowMotionSequence = null;
		frameStep = null;
		appTime = 0.0;
		appTimeFrame = 0;
	}
}
