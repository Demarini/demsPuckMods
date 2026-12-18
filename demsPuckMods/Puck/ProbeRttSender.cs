using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ProbeRttSender
{
	private enum Phase
	{
		Idle,
		Unsent,
		AwaitingAnswer
	}

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ProbeRttSender");

	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[AutoStaticsCleanup]
	private static Phase phase;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		phase = Phase.Idle;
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
		PlayerGroupData oldPlayerGroupData = message.OldPlayerGroupData;
		PlayerGroupData newPlayerGroupData = message.NewPlayerGroupData;
		if (newPlayerGroupData == null)
		{
			phase = Phase.Idle;
			return;
		}
		bool flag = newPlayerGroupData.id != oldPlayerGroupData?.id;
		bool flag2 = newPlayerGroupData.HasBecomeUnreachable(oldPlayerGroupData) && phase != Phase.AwaitingAnswer;
		if (flag || flag2)
		{
			phase = Phase.Unsent;
			EventManager.Trigger<ProbeRttsMeasureRequested>();
		}
	}

	private static void OnProbeRttsMeasured(ProbeRttsMeasured message)
	{
		if (phase == Phase.Unsent)
		{
			phase = Phase.AwaitingAnswer;
			BackendTransportManager.Send(new PlayerSetProbeIdRttMapRequest
			{
				probeIdRttMap = message.ProbeIdRttMap,
				GroupId = GlobalStateManager.PlayerState.GroupData.id
			});
		}
	}

	private static void OnPlayerSetProbeIdRttMapResponded(PlayerSetProbeIdRttMapResponded message)
	{
		if (message.Response.IsRefused)
		{
			Logger.Error("Backend refused the probe RTTs: " + message.Response.errorData.message);
		}
		if (message.Request.GroupId == GlobalStateManager.PlayerState.GroupData?.id)
		{
			phase = ((!message.Response.success) ? Phase.Unsent : Phase.Idle);
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		phase = Phase.Idle;
	}
}
