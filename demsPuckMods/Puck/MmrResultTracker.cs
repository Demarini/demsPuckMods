using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000180 RID: 384
public static class MmrResultTracker
{
	// Token: 0x06000B64 RID: 2916 RVA: 0x00017940 File Offset: 0x00015B40
	public static void Initialize()
	{
		MmrResultTracker.eventListener.Subscribe<PlayerDataMmrChanged>(new Action<PlayerDataMmrChanged>(MmrResultTracker.OnPlayerDataMmrChanged));
		MmrResultTracker.eventListener.Subscribe<MmrResultDismissRequested>(new Action<MmrResultDismissRequested>(MmrResultTracker.OnMmrResultDismissRequested));
		MmrResultTracker.eventListener.Subscribe<MmrResultRevealed>(new Action<MmrResultRevealed>(MmrResultTracker.OnMmrResultRevealed));
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x0001798F File Offset: 0x00015B8F
	public static void Dispose()
	{
		MmrResultTracker.eventListener.Dispose();
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x0001799C File Offset: 0x00015B9C
	private static void OnPlayerDataMmrChanged(PlayerDataMmrChanged message)
	{
		int num;
		if (!MmrResultTracker.isPendingMmrResultRevealed)
		{
			MmrResult? mmrResult = GlobalStateManager.PendingMmrResult;
			num = ((mmrResult != null) ? mmrResult.GetValueOrDefault().OldMmr : message.OldMmr);
		}
		else
		{
			num = message.OldMmr;
		}
		int oldMmr = num;
		MmrResult value = new MmrResult(oldMmr, message.NewMmr);
		MmrResultTracker.isPendingMmrResultRevealed = false;
		MmrResult? pendingMmrResult;
		if (value.Change != 0)
		{
			pendingMmrResult = new MmrResult?(value);
		}
		else
		{
			MmrResult? mmrResult = null;
			pendingMmrResult = mmrResult;
		}
		GlobalStateManager.PendingMmrResult = pendingMmrResult;
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x00017A18 File Offset: 0x00015C18
	private static void OnMmrResultDismissRequested(MmrResultDismissRequested message)
	{
		MmrResultTracker.isPendingMmrResultRevealed = false;
		GlobalStateManager.PendingMmrResult = null;
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x00017A3C File Offset: 0x00015C3C
	private static void OnMmrResultRevealed(MmrResultRevealed message)
	{
		MmrResultTracker.isPendingMmrResultRevealed = (GlobalStateManager.PendingMmrResult != null);
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x00017A5B File Offset: 0x00015C5B
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		MmrResultTracker.isPendingMmrResultRevealed = false;
	}

	// Token: 0x040003B2 RID: 946
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x040003B3 RID: 947
	[AutoStaticsCleanup]
	private static bool isPendingMmrResultRevealed;

	// Token: 0x040003B4 RID: 948
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(MmrResultTracker.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "MmrResultTracker");
}
