using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public static class MousePollingRateMonitor
{
	private const int HighPollingRateThreshold = 1500;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MousePollingRateMonitor");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static MousePollingRateMeter meter;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool hasHighRateRunStarted;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int highRateWindows;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int highRateReports;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static double highRateSeconds;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		meter = null;
		hasHighRateRunStarted = false;
		highRateWindows = 0;
		highRateReports = 0;
		highRateSeconds = 0.0;
	}, "MousePollingRateMonitor");

	private static MousePollingRateWarningPhase WarningPhase => GlobalStateManager.MousePollingRateWarningPhase;

	public static void Initialize()
	{
		if (SaveManager.GetBool("isMousePollingRateWarningDismissed", defaultValue: false))
		{
			Logger.Info("Not measuring the mouse polling rate, its warning was dismissed");
			SetWarningPhase(MousePollingRateWarningPhase.Dismissed);
		}
		else
		{
			MousePollingRateHarmonyPatch.Patch();
			StartMeasuring();
		}
		eventListener.Subscribe<MousePollingRateWarningCloseRequested>(OnMousePollingRateWarningCloseRequested);
		eventListener.Subscribe<MousePollingRateWarningDismissRequested>(OnMousePollingRateWarningDismissRequested);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
		MousePollingRateHarmonyPatch.Unpatch();
	}

	public static void MeasurePollingRate(InputEventBuffer eventBuffer)
	{
		if (WarningPhase == MousePollingRateWarningPhase.Measuring && meter.TryMeasureWindow(eventBuffer, out var window))
		{
			CountWindow(window);
		}
	}

	private static void StartMeasuring()
	{
		meter = new MousePollingRateMeter(1.0);
		EndHighRateRun();
		Logger.Info("Measuring the mouse polling rate");
		SetWarningPhase(MousePollingRateWarningPhase.Measuring);
	}

	private static void CountWindow(MousePollingRateWindow window)
	{
		if (window.PollingRate < 1500.0)
		{
			EndHighRateRun();
			return;
		}
		if (!hasHighRateRunStarted)
		{
			hasHighRateRunStarted = true;
			return;
		}
		highRateWindows++;
		highRateReports += window.Reports;
		highRateSeconds += window.Seconds;
		if (highRateWindows >= 1)
		{
			Warn((int)((double)highRateReports / highRateSeconds));
		}
	}

	private static void EndHighRateRun()
	{
		hasHighRateRunStarted = false;
		highRateWindows = 0;
		highRateReports = 0;
		highRateSeconds = 0.0;
	}

	private static void Warn(int averagePollingRate)
	{
		Logger.Info($"Mouse polling rate measured at {averagePollingRate} Hz on average, warning the player");
		SetWarningPhase(MousePollingRateWarningPhase.Pending);
	}

	private static void SetWarningPhase(MousePollingRateWarningPhase phase)
	{
		GlobalStateManager.MousePollingRateWarningPhase = phase;
	}

	private static void OnMousePollingRateWarningCloseRequested(MousePollingRateWarningCloseRequested message)
	{
		if (WarningPhase == MousePollingRateWarningPhase.Pending)
		{
			Logger.Info("Mouse polling rate warning closed, measuring again next launch");
			SetWarningPhase(MousePollingRateWarningPhase.Closed);
			MousePollingRateHarmonyPatch.Unpatch();
		}
	}

	private static void OnMousePollingRateWarningDismissRequested(MousePollingRateWarningDismissRequested message)
	{
		SaveManager.SetBool("isMousePollingRateWarningDismissed", value: true);
		Logger.Info("Mouse polling rate warning dismissed, it is not shown again");
		SetWarningPhase(MousePollingRateWarningPhase.Dismissed);
		MousePollingRateHarmonyPatch.Unpatch();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		meter = null;
		hasHighRateRunStarted = false;
		highRateWindows = 0;
		highRateReports = 0;
		highRateSeconds = 0.0;
	}
}
