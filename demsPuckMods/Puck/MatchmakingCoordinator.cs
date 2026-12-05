using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200017B RID: 379
public static class MatchmakingCoordinator
{
	// Token: 0x06000B29 RID: 2857 RVA: 0x00016F80 File Offset: 0x00015180
	public static void Initialize()
	{
		MatchmakingCoordinator.eventListener.Subscribe<PlayerDataChanged>(new Action<PlayerDataChanged>(MatchmakingCoordinator.OnPlayerDataChanged));
		MatchmakingCoordinator.eventListener.Subscribe<PlayerPartyDataChanged>(new Action<PlayerPartyDataChanged>(MatchmakingCoordinator.OnPlayerPartyDataChanged));
		MatchmakingCoordinator.eventListener.Subscribe<PlayerGroupDataChanged>(new Action<PlayerGroupDataChanged>(MatchmakingCoordinator.OnPlayerGroupDataChanged));
		MatchmakingCoordinator.eventListener.Subscribe<PlayerLineupServerDataChanged>(new Action<PlayerLineupServerDataChanged>(MatchmakingCoordinator.OnPlayerLineupServerDataChanged));
		MatchmakingCoordinator.eventListener.Subscribe<MatchmakingSelectedPoolsChanged>(new Action<MatchmakingSelectedPoolsChanged>(MatchmakingCoordinator.OnMatchmakingSelectedPoolsChanged));
		MatchmakingCoordinator.eventListener.Subscribe<ConnectionStateChanged>(new Action<ConnectionStateChanged>(MatchmakingCoordinator.OnConnectionStateChanged));
		MatchmakingCoordinator.eventListener.Subscribe<MatchingTickerTick>(new Action<MatchingTickerTick>(MatchmakingCoordinator.OnMatchingTickerTick));
		MatchmakingCoordinator.eventListener.Subscribe<MatchJoinTimeoutTickerStarted>(new Action<MatchJoinTimeoutTickerStarted>(MatchmakingCoordinator.OnMatchJoinTimeoutTickerStarted));
		MatchmakingCoordinator.eventListener.Subscribe<MatchJoinTimeoutTickerTick>(new Action<MatchJoinTimeoutTickerTick>(MatchmakingCoordinator.OnMatchJoinTimeoutTickerTick));
		MatchmakingCoordinator.eventListener.Subscribe<MatchJoinTimeoutTickerStopped>(new Action<MatchJoinTimeoutTickerStopped>(MatchmakingCoordinator.OnMatchJoinTimeoutTickerStopped));
		MatchmakingCoordinator.eventListener.Subscribe<PlayerCooldownTickerTick>(new Action<PlayerCooldownTickerTick>(MatchmakingCoordinator.OnPlayerCooldownTickerTick));
		MatchmakingCoordinator.eventListener.Subscribe<PlayerCooldownExpired>(new Action<PlayerCooldownExpired>(MatchmakingCoordinator.OnPlayerCooldownExpired));
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x0001709A File Offset: 0x0001529A
	public static void Dispose()
	{
		MatchmakingCoordinator.autoJoinTicker.Stop();
		MatchmakingCoordinator.eventListener.Dispose();
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x000170B0 File Offset: 0x000152B0
	private static void UpdateState()
	{
		GlobalStateManager.MatchmakingState = MatchmakingCoordinator.GetState(GlobalStateManager.PlayerState);
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x000170C4 File Offset: 0x000152C4
	private static MatchmakingState GetState(PlayerState playerState)
	{
		if (playerState.LineupServerData != null)
		{
			return MatchmakingCoordinator.GetLineupServerState(playerState.LineupServerData);
		}
		if (playerState.GroupData != null)
		{
			return new MatchmakingState(MatchmakingPhase.Searching, MatchmakingStartBlock.None, playerState.GroupData.MostHopefulQueueStatus, BackendManager.MatchingTick, false);
		}
		int seconds;
		return new MatchmakingState(MatchmakingPhase.Idle, MatchmakingCoordinator.GetStartBlock(playerState, out seconds), null, seconds, false);
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x0001711C File Offset: 0x0001531C
	private static MatchmakingState GetLineupServerState(PlayerLineupServerData lineupServer)
	{
		if (ConnectionUtils.IsConnectedToLineupServer())
		{
			return new MatchmakingState(MatchmakingPhase.InMatch, MatchmakingStartBlock.None, null, 0, false);
		}
		MatchmakingState matchJoinState = MatchmakingCoordinator.GetMatchJoinState(lineupServer);
		matchJoinState.IsReconnect = (MatchmakingCoordinator.lastConnectedLineupServerId != null && lineupServer.id == MatchmakingCoordinator.lastConnectedLineupServerId);
		return matchJoinState;
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x00017164 File Offset: 0x00015364
	private static MatchmakingState GetMatchJoinState(PlayerLineupServerData lineupServer)
	{
		if (lineupServer.match == null)
		{
			return new MatchmakingState(lineupServer.hasClosedMatch ? MatchmakingPhase.Finalizing : MatchmakingPhase.PreparingServer, MatchmakingStartBlock.None, null, 0, false);
		}
		if (MatchmakingCoordinator.autoJoinTicker.IsRunning)
		{
			return new MatchmakingState(MatchmakingPhase.AutoJoining, MatchmakingStartBlock.None, null, MatchmakingCoordinator.autoJoinTick, false);
		}
		int? joinTimeoutRemainingSeconds = lineupServer.match.JoinTimeoutRemainingSeconds;
		if (joinTimeoutRemainingSeconds == null)
		{
			return new MatchmakingState(MatchmakingPhase.InProgress, MatchmakingStartBlock.None, null, 0, false);
		}
		return new MatchmakingState(MatchmakingPhase.AwaitingJoin, MatchmakingStartBlock.None, null, BackendManager.IsMatchJoinTimeoutTickerRunning ? BackendManager.MatchJoinTimeoutTick : joinTimeoutRemainingSeconds.Value, false);
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x000171E8 File Offset: 0x000153E8
	private static MatchmakingStartBlock GetStartBlock(PlayerState playerState, out int cooldownSeconds)
	{
		PlayerCooldown activePlayerDataCooldown = ModerationUtils.GetActivePlayerDataCooldown(playerState.PlayerData);
		cooldownSeconds = ((activePlayerDataCooldown == null) ? 0 : ((int)Math.Ceiling(TimeUtils.GetTimeUntil(activePlayerDataCooldown.expiresAt).TotalSeconds)));
		if (activePlayerDataCooldown != null)
		{
			return MatchmakingStartBlock.Cooldown;
		}
		if (playerState.PlayerData == null)
		{
			return MatchmakingStartBlock.LoggedOut;
		}
		if (playerState.PartyData != null && !playerState.IsPartyOwner)
		{
			return MatchmakingStartBlock.NotPartyLeader;
		}
		if (BackendManager.SelectedMatchmakingPoolIds.Count != 0)
		{
			return MatchmakingStartBlock.None;
		}
		return MatchmakingStartBlock.NoPoolSelected;
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x00017258 File Offset: 0x00015458
	private static void RememberConnectedServer(ConnectionState connectionState)
	{
		PlayerLineupServerData lineupServerData = GlobalStateManager.PlayerState.LineupServerData;
		if (connectionState.Phase != ConnectionPhase.Connected || lineupServerData == null)
		{
			return;
		}
		Connection connection = connectionState.Connection;
		MatchmakingCoordinator.lastConnectedLineupServerId = (ConnectionUtils.IsLineupServer((connection != null) ? connection.EndPoint : null) ? lineupServerData.id : null);
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x000172A9 File Offset: 0x000154A9
	private static void StartAutoJoin(int joinSecondsLeft)
	{
		MatchmakingCoordinator.autoJoinTick = Math.Min(10, joinSecondsLeft);
		MatchmakingCoordinator.autoJoinTicker.Start(new Action(MatchmakingCoordinator.CountDownAutoJoin));
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x000172D0 File Offset: 0x000154D0
	private static void CountDownAutoJoin()
	{
		bool flag = ConnectionUtils.IsConnectedToLineupServer();
		MatchmakingCoordinator.autoJoinTick--;
		bool flag2 = flag || MatchmakingCoordinator.autoJoinTick <= 0;
		if (flag2)
		{
			MatchmakingCoordinator.autoJoinTicker.Stop();
		}
		MatchmakingCoordinator.UpdateState();
		if (flag2 && !flag)
		{
			EventManager.Trigger<MatchJoinRequested>();
		}
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnPlayerPartyDataChanged(PlayerPartyDataChanged message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x00017324 File Offset: 0x00015524
	private static void OnPlayerLineupServerDataChanged(PlayerLineupServerDataChanged message)
	{
		PlayerLineupServerData oldPlayerLineupServerData = message.OldPlayerLineupServerData;
		bool flag = ((oldPlayerLineupServerData != null) ? oldPlayerLineupServerData.match : null) != null;
		PlayerLineupServerData newPlayerLineupServerData = message.NewPlayerLineupServerData;
		PlayerMatchData playerMatchData = (newPlayerLineupServerData != null) ? newPlayerLineupServerData.match : null;
		int? num = (playerMatchData != null) ? playerMatchData.JoinTimeoutRemainingSeconds : null;
		if (!flag && num != null && playerMatchData.id != MatchmakingCoordinator.countedDownMatchId && !ConnectionUtils.IsConnectedToLineupServer())
		{
			MatchmakingCoordinator.countedDownMatchId = playerMatchData.id;
			MatchmakingCoordinator.StartAutoJoin(num.Value);
		}
		else if (playerMatchData == null)
		{
			MatchmakingCoordinator.autoJoinTicker.Stop();
		}
		MatchmakingCoordinator.RememberConnectedServer(GlobalStateManager.ConnectionState);
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnMatchmakingSelectedPoolsChanged(MatchmakingSelectedPoolsChanged message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x000173C9 File Offset: 0x000155C9
	private static void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		MatchmakingCoordinator.RememberConnectedServer(message.NewConnectionState);
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnMatchingTickerTick(MatchingTickerTick message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnMatchJoinTimeoutTickerStarted(MatchJoinTimeoutTickerStarted message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnMatchJoinTimeoutTickerTick(MatchJoinTimeoutTickerTick message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnMatchJoinTimeoutTickerStopped(MatchJoinTimeoutTickerStopped message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnPlayerCooldownTickerTick(PlayerCooldownTickerTick message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x0001731C File Offset: 0x0001551C
	private static void OnPlayerCooldownExpired(PlayerCooldownExpired message)
	{
		MatchmakingCoordinator.UpdateState();
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x000173DC File Offset: 0x000155DC
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		MatchmakingCoordinator.autoJoinTicker = new SecondTicker();
		MatchmakingCoordinator.autoJoinTick = 0;
		MatchmakingCoordinator.countedDownMatchId = null;
		MatchmakingCoordinator.lastConnectedLineupServerId = null;
	}

	// Token: 0x04000396 RID: 918
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000397 RID: 919
	[AutoStaticsCleanup]
	private static SecondTicker autoJoinTicker = new SecondTicker();

	// Token: 0x04000398 RID: 920
	[AutoStaticsCleanup]
	private static int autoJoinTick;

	// Token: 0x04000399 RID: 921
	[AutoStaticsCleanup]
	private static string countedDownMatchId;

	// Token: 0x0400039A RID: 922
	[AutoStaticsCleanup]
	private static string lastConnectedLineupServerId;

	// Token: 0x0400039B RID: 923
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(MatchmakingCoordinator.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "MatchmakingCoordinator");
}
