using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

// Token: 0x020002A6 RID: 678
public static class MousePollingRateMonitor
{
	// Token: 0x17000380 RID: 896
	// (get) Token: 0x060015EF RID: 5615 RVA: 0x00035564 File Offset: 0x00033764
	private static MousePollingRateWarningPhase WarningPhase
	{
		get
		{
			return GlobalStateManager.MousePollingRateWarningPhase;
		}
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x0003556C File Offset: 0x0003376C
	public static void Initialize()
	{
		if (SaveManager.GetBool("isMousePollingRateWarningDismissed", false))
		{
			MousePollingRateMonitor.Logger.Info("Not measuring the mouse polling rate, its warning was dismissed");
			MousePollingRateMonitor.SetWarningPhase(MousePollingRateWarningPhase.Dismissed);
		}
		else
		{
			MousePollingRateHarmonyPatch.Patch();
			MousePollingRateMonitor.StartMeasuring();
		}
		MousePollingRateMonitor.eventListener.Subscribe<MousePollingRateWarningCloseRequested>(new Action<MousePollingRateWarningCloseRequested>(MousePollingRateMonitor.OnMousePollingRateWarningCloseRequested));
		MousePollingRateMonitor.eventListener.Subscribe<MousePollingRateWarningDismissRequested>(new Action<MousePollingRateWarningDismissRequested>(MousePollingRateMonitor.OnMousePollingRateWarningDismissRequested));
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x000355D3 File Offset: 0x000337D3
	public static void Dispose()
	{
		MousePollingRateMonitor.eventListener.Dispose();
		MousePollingRateHarmonyPatch.Unpatch();
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x000355E4 File Offset: 0x000337E4
	public static void MeasurePollingRate(InputEventBuffer eventBuffer)
	{
		if (MousePollingRateMonitor.WarningPhase != MousePollingRateWarningPhase.Measuring)
		{
			return;
		}
		MousePollingRateWindow window;
		if (MousePollingRateMonitor.meter.TryMeasureWindow(eventBuffer, out window))
		{
			MousePollingRateMonitor.CountWindow(window);
		}
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x0003560F File Offset: 0x0003380F
	private static void StartMeasuring()
	{
		MousePollingRateMonitor.meter = new MousePollingRateMeter(1.0);
		MousePollingRateMonitor.EndHighRateRun();
		MousePollingRateMonitor.Logger.Info("Measuring the mouse polling rate");
		MousePollingRateMonitor.SetWarningPhase(MousePollingRateWarningPhase.Measuring);
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x00035640 File Offset: 0x00033840
	private static void CountWindow(MousePollingRateWindow window)
	{
		if (window.PollingRate < 1500.0)
		{
			MousePollingRateMonitor.EndHighRateRun();
			return;
		}
		if (!MousePollingRateMonitor.hasHighRateRunStarted)
		{
			MousePollingRateMonitor.hasHighRateRunStarted = true;
			return;
		}
		MousePollingRateMonitor.highRateWindows++;
		MousePollingRateMonitor.highRateReports += window.Reports;
		MousePollingRateMonitor.highRateSeconds += window.Seconds;
		if (MousePollingRateMonitor.highRateWindows >= 1)
		{
			MousePollingRateMonitor.Warn((int)((double)MousePollingRateMonitor.highRateReports / MousePollingRateMonitor.highRateSeconds));
		}
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x000356BD File Offset: 0x000338BD
	private static void EndHighRateRun()
	{
		MousePollingRateMonitor.hasHighRateRunStarted = false;
		MousePollingRateMonitor.highRateWindows = 0;
		MousePollingRateMonitor.highRateReports = 0;
		MousePollingRateMonitor.highRateSeconds = 0.0;
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x000356DF File Offset: 0x000338DF
	private static void Warn(int averagePollingRate)
	{
		MousePollingRateMonitor.Logger.Info(string.Format("Mouse polling rate measured at {0} Hz on average, warning the player", averagePollingRate));
		MousePollingRateMonitor.SetWarningPhase(MousePollingRateWarningPhase.Pending);
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x00035701 File Offset: 0x00033901
	private static void SetWarningPhase(MousePollingRateWarningPhase phase)
	{
		GlobalStateManager.MousePollingRateWarningPhase = phase;
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x00035709 File Offset: 0x00033909
	private static void OnMousePollingRateWarningCloseRequested(MousePollingRateWarningCloseRequested message)
	{
		if (MousePollingRateMonitor.WarningPhase != MousePollingRateWarningPhase.Pending)
		{
			return;
		}
		MousePollingRateMonitor.Logger.Info("Mouse polling rate warning closed, measuring again next launch");
		MousePollingRateMonitor.SetWarningPhase(MousePollingRateWarningPhase.Closed);
		MousePollingRateHarmonyPatch.Unpatch();
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x0003572E File Offset: 0x0003392E
	private static void OnMousePollingRateWarningDismissRequested(MousePollingRateWarningDismissRequested message)
	{
		SaveManager.SetBool("isMousePollingRateWarningDismissed", true);
		MousePollingRateMonitor.Logger.Info("Mouse polling rate warning dismissed, it is not shown again");
		MousePollingRateMonitor.SetWarningPhase(MousePollingRateWarningPhase.Dismissed);
		MousePollingRateHarmonyPatch.Unpatch();
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x00035755 File Offset: 0x00033955
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		MousePollingRateMonitor.meter = null;
		MousePollingRateMonitor.hasHighRateRunStarted = false;
		MousePollingRateMonitor.highRateWindows = 0;
		MousePollingRateMonitor.highRateReports = 0;
		MousePollingRateMonitor.highRateSeconds = 0.0;
	}

	// Token: 0x04000817 RID: 2071
	private const int HighPollingRateThreshold = 1500;

	// Token: 0x04000818 RID: 2072
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("MousePollingRateMonitor");

	// Token: 0x04000819 RID: 2073
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x0400081A RID: 2074
	[AutoStaticsCleanup]
	private static MousePollingRateMeter meter;

	// Token: 0x0400081B RID: 2075
	[AutoStaticsCleanup]
	private static bool hasHighRateRunStarted;

	// Token: 0x0400081C RID: 2076
	[AutoStaticsCleanup]
	private static int highRateWindows;

	// Token: 0x0400081D RID: 2077
	[AutoStaticsCleanup]
	private static int highRateReports;

	// Token: 0x0400081E RID: 2078
	[AutoStaticsCleanup]
	private static double highRateSeconds;

	// Token: 0x0400081F RID: 2079
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(MousePollingRateMonitor.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "MousePollingRateMonitor");
}
