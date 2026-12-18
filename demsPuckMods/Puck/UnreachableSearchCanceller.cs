using System.Runtime.CompilerServices;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class UnreachableSearchCanceller
{
	private const string SoloCancelledMessage = "Search cancelled: no server is within your max matchmaking ping";

	private const string PartyCancelledMessage = "Search cancelled: no server is within every party member's max matchmaking ping";

	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[AutoStaticsCleanup]
	private static Tween timeoutTween;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		timeoutTween = null;
	}, "UnreachableSearchCanceller");

	public static void Initialize()
	{
		eventListener.Subscribe<PlayerGroupDataChanged>(OnPlayerGroupDataChanged);
	}

	public static void Dispose()
	{
		StopTimeout();
		eventListener.Dispose();
	}

	private static void StartTimeout()
	{
		StopTimeout();
		timeoutTween = TimeManager.Delay(BackendTimings.Current.UnreachableSearchTimeoutSeconds, CancelSearch, Clock.Real);
	}

	private static void StopTimeout()
	{
		timeoutTween?.Kill();
		timeoutTween = null;
	}

	private static void CancelSearch()
	{
		StopTimeout();
		PlayerGroupData groupData = GlobalStateManager.PlayerState.GroupData;
		EventManager.Trigger(new ChatErrorMessageAddRequested((groupData.memberSteamIds.Length > 1) ? "Search cancelled: no server is within every party member's max matchmaking ping" : "Search cancelled: no server is within your max matchmaking ping"));
		if (groupData.ownerSteamId == GlobalStateManager.PlayerState.PlayerData?.steamId)
		{
			EventManager.Trigger<MatchmakingStopRequested>();
		}
	}

	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		PlayerGroupData newPlayerGroupData = message.NewPlayerGroupData;
		if (newPlayerGroupData == null || !newPlayerGroupData.IsUnreachable)
		{
			StopTimeout();
		}
		else if (newPlayerGroupData.HasBecomeUnreachable(message.OldPlayerGroupData))
		{
			StartTimeout();
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		timeoutTween = null;
	}
}
