using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200019A RID: 410
public static class ProbeRttSender
{
	// Token: 0x06000BED RID: 3053 RVA: 0x00019198 File Offset: 0x00017398
	public static void Initialize()
	{
		ProbeRttSender.eventListener.Subscribe<PlayerGroupDataChanged>(new Action<PlayerGroupDataChanged>(ProbeRttSender.OnPlayerGroupDataChanged));
		ProbeRttSender.eventListener.Subscribe<ProbeRttsMeasured>(new Action<ProbeRttsMeasured>(ProbeRttSender.OnProbeRttsMeasured));
		ProbeRttSender.eventListener.Subscribe<PlayerSetProbeIdRttMapResponded>(new Action<PlayerSetProbeIdRttMapResponded>(ProbeRttSender.OnPlayerSetProbeIdRttMapResponded));
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x000191E7 File Offset: 0x000173E7
	public static void Dispose()
	{
		ProbeRttSender.eventListener.Dispose();
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x000191F4 File Offset: 0x000173F4
	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		PlayerGroupData newPlayerGroupData = message.NewPlayerGroupData;
		if (newPlayerGroupData == null)
		{
			ProbeRttSender.unsentGroupId = null;
			return;
		}
		string id = newPlayerGroupData.id;
		PlayerGroupData oldPlayerGroupData = message.OldPlayerGroupData;
		if (id == ((oldPlayerGroupData != null) ? oldPlayerGroupData.id : null))
		{
			return;
		}
		ProbeRttSender.unsentGroupId = newPlayerGroupData.id;
		EventManager.Trigger<ProbeRttsMeasureRequested>();
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x00019244 File Offset: 0x00017444
	private static void OnProbeRttsMeasured(ProbeRttsMeasured message)
	{
		if (ProbeRttSender.unsentGroupId == null)
		{
			return;
		}
		BackendTransportManager.Send(new PlayerSetProbeIdRttMapRequest
		{
			probeIdRttMap = message.ProbeIdRttMap,
			GroupId = ProbeRttSender.unsentGroupId
		});
	}

	// Token: 0x06000BF1 RID: 3057 RVA: 0x00019270 File Offset: 0x00017470
	private static void OnPlayerSetProbeIdRttMapResponded(PlayerSetProbeIdRttMapResponded message)
	{
		if (message.Response.IsRefused)
		{
			ProbeRttSender.Logger.Error("Backend refused the probe RTTs: " + message.Response.errorData.message);
		}
		if (message.Response.success && message.Request.GroupId == ProbeRttSender.unsentGroupId)
		{
			ProbeRttSender.unsentGroupId = null;
		}
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x000192DC File Offset: 0x000174DC
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		ProbeRttSender.unsentGroupId = null;
	}

	// Token: 0x04000405 RID: 1029
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ProbeRttSender");

	// Token: 0x04000406 RID: 1030
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000407 RID: 1031
	[AutoStaticsCleanup]
	private static string unsentGroupId;

	// Token: 0x04000408 RID: 1032
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(ProbeRttSender.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "ProbeRttSender");
}
