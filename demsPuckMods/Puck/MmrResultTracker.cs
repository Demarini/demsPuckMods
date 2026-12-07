using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class MmrResultTracker
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isPendingMmrResultRevealed;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		isPendingMmrResultRevealed = false;
	}, "MmrResultTracker");

	public static void Initialize()
	{
		eventListener.Subscribe<PlayerDataMmrChanged>(OnPlayerDataMmrChanged);
		eventListener.Subscribe<MmrResultDismissRequested>(OnMmrResultDismissRequested);
		eventListener.Subscribe<MmrResultRevealed>(OnMmrResultRevealed);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void OnPlayerDataMmrChanged(PlayerDataMmrChanged message)
	{
		int oldMmr = (isPendingMmrResultRevealed ? message.OldMmr : (GlobalStateManager.PendingMmrResult?.OldMmr ?? message.OldMmr));
		MmrResult value = new MmrResult(oldMmr, message.NewMmr);
		isPendingMmrResultRevealed = false;
		GlobalStateManager.PendingMmrResult = ((value.Change == 0) ? ((MmrResult?)null) : new MmrResult?(value));
	}

	private static void OnMmrResultDismissRequested(MmrResultDismissRequested message)
	{
		isPendingMmrResultRevealed = false;
		GlobalStateManager.PendingMmrResult = null;
	}

	private static void OnMmrResultRevealed(MmrResultRevealed message)
	{
		isPendingMmrResultRevealed = GlobalStateManager.PendingMmrResult.HasValue;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		isPendingMmrResultRevealed = false;
	}
}
