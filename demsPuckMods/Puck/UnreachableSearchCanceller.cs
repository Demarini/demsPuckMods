using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class UnreachableSearchCanceller
{
	private const string SoloCancelledMessage = "Search cancelled: no server is within your max matchmaking ping";

	private const string PartyCancelledMessage = "Search cancelled: no server is within every party member's max matchmaking ping";

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string measuredGroupId;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		measuredGroupId = null;
	}, "UnreachableSearchCanceller");

	public static void Initialize()
	{
		eventListener.Subscribe<PlayerGroupDataChanged>(OnPlayerGroupDataChanged);
		eventListener.Subscribe<PlayerSetProbeIdRttMapResponded>(OnPlayerSetProbeIdRttMapResponded);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void CancelIfUnreachable(PlayerGroupData groupData)
	{
		if (!(groupData.id != measuredGroupId) && groupData.IsUnreachable)
		{
			measuredGroupId = null;
			EventManager.Trigger(new ChatErrorMessageAddRequested((groupData.memberSteamIds.Length > 1) ? "Search cancelled: no server is within every party member's max matchmaking ping" : "Search cancelled: no server is within your max matchmaking ping"));
			if (groupData.ownerSteamId == GlobalStateManager.PlayerState.PlayerData?.steamId)
			{
				EventManager.Trigger<MatchmakingStopRequested>();
			}
		}
	}

	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		PlayerGroupData newPlayerGroupData = message.NewPlayerGroupData;
		if (newPlayerGroupData == null)
		{
			measuredGroupId = null;
		}
		else
		{
			CancelIfUnreachable(newPlayerGroupData);
		}
	}

	private static void OnPlayerSetProbeIdRttMapResponded(PlayerSetProbeIdRttMapResponded message)
	{
		PlayerGroupData groupData = GlobalStateManager.PlayerState.GroupData;
		if (message.Response.success && groupData != null && !(groupData.id != message.Request.GroupId))
		{
			measuredGroupId = groupData.id;
			CancelIfUnreachable(groupData);
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		measuredGroupId = null;
	}
}
