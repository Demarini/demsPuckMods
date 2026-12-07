using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ProbeRttSender
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ProbeRttSender");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string unsentGroupId;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		unsentGroupId = null;
	}, "ProbeRttSender");

	public static void Initialize()
	{
		eventListener.Subscribe<PlayerGroupDataChanged>(OnPlayerGroupDataChanged);
		eventListener.Subscribe<ProbeRttsMeasured>(OnProbeRttsMeasured);
		eventListener.Subscribe<PlayerSetProbeIdRttMapResponded>(OnPlayerSetProbeIdRttMapResponded);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		PlayerGroupData newPlayerGroupData = message.NewPlayerGroupData;
		if (newPlayerGroupData == null)
		{
			unsentGroupId = null;
		}
		else if (!(newPlayerGroupData.id == message.OldPlayerGroupData?.id))
		{
			unsentGroupId = newPlayerGroupData.id;
			EventManager.Trigger<ProbeRttsMeasureRequested>();
		}
	}

	private static void OnProbeRttsMeasured(ProbeRttsMeasured message)
	{
		if (unsentGroupId != null)
		{
			BackendTransportManager.Send(new PlayerSetProbeIdRttMapRequest
			{
				probeIdRttMap = message.ProbeIdRttMap,
				GroupId = unsentGroupId
			});
		}
	}

	private static void OnPlayerSetProbeIdRttMapResponded(PlayerSetProbeIdRttMapResponded message)
	{
		if (message.Response.IsRefused)
		{
			Logger.Error("Backend refused the probe RTTs: " + message.Response.errorData.message);
		}
		if (message.Response.success && message.Request.GroupId == unsentGroupId)
		{
			unsentGroupId = null;
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		unsentGroupId = null;
	}
}
