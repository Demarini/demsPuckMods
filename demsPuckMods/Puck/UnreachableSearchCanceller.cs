using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020001AA RID: 426
public static class UnreachableSearchCanceller
{
	// Token: 0x06000C4B RID: 3147 RVA: 0x0001AAEA File Offset: 0x00018CEA
	public static void Initialize()
	{
		UnreachableSearchCanceller.eventListener.Subscribe<PlayerGroupDataChanged>(new Action<PlayerGroupDataChanged>(UnreachableSearchCanceller.OnPlayerGroupDataChanged));
		UnreachableSearchCanceller.eventListener.Subscribe<PlayerSetProbeIdRttMapResponded>(new Action<PlayerSetProbeIdRttMapResponded>(UnreachableSearchCanceller.OnPlayerSetProbeIdRttMapResponded));
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x0001AB18 File Offset: 0x00018D18
	public static void Dispose()
	{
		UnreachableSearchCanceller.eventListener.Dispose();
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x0001AB24 File Offset: 0x00018D24
	private static void CancelIfUnreachable(PlayerGroupData groupData)
	{
		if (groupData.id != UnreachableSearchCanceller.measuredGroupId || !groupData.IsUnreachable)
		{
			return;
		}
		UnreachableSearchCanceller.measuredGroupId = null;
		EventManager.Trigger<ChatErrorMessageAddRequested>(new ChatErrorMessageAddRequested((groupData.memberSteamIds.Length > 1) ? "Search cancelled: no server is within every party member's max matchmaking ping" : "Search cancelled: no server is within your max matchmaking ping"));
		string ownerSteamId = groupData.ownerSteamId;
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		if (ownerSteamId == ((playerData != null) ? playerData.steamId : null))
		{
			EventManager.Trigger<MatchmakingStopRequested>();
		}
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x0001ABA0 File Offset: 0x00018DA0
	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		PlayerGroupData newPlayerGroupData = message.NewPlayerGroupData;
		if (newPlayerGroupData == null)
		{
			UnreachableSearchCanceller.measuredGroupId = null;
			return;
		}
		UnreachableSearchCanceller.CancelIfUnreachable(newPlayerGroupData);
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x0001ABC8 File Offset: 0x00018DC8
	private static void OnPlayerSetProbeIdRttMapResponded(PlayerSetProbeIdRttMapResponded message)
	{
		PlayerGroupData groupData = GlobalStateManager.PlayerState.GroupData;
		if (!message.Response.success || groupData == null || groupData.id != message.Request.GroupId)
		{
			return;
		}
		UnreachableSearchCanceller.measuredGroupId = groupData.id;
		UnreachableSearchCanceller.CancelIfUnreachable(groupData);
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x0001AC1F File Offset: 0x00018E1F
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		UnreachableSearchCanceller.measuredGroupId = null;
	}

	// Token: 0x0400044E RID: 1102
	private const string SoloCancelledMessage = "Search cancelled: no server is within your max matchmaking ping";

	// Token: 0x0400044F RID: 1103
	private const string PartyCancelledMessage = "Search cancelled: no server is within every party member's max matchmaking ping";

	// Token: 0x04000450 RID: 1104
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000451 RID: 1105
	[AutoStaticsCleanup]
	private static string measuredGroupId;

	// Token: 0x04000452 RID: 1106
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(UnreachableSearchCanceller.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "UnreachableSearchCanceller");
}
