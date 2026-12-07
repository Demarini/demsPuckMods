using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class MatchmakingCoordinator
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static SecondTicker autoJoinTicker = new SecondTicker(Clock.Real);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int autoJoinTick;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string countedDownMatchId;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string lastConnectedLineupServerId;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		autoJoinTicker = new SecondTicker(Clock.Real);
		autoJoinTick = 0;
		countedDownMatchId = null;
		lastConnectedLineupServerId = null;
	}, "MatchmakingCoordinator");

	public static void Initialize()
	{
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		eventListener.Subscribe<PlayerPartyDataChanged>(OnPlayerPartyDataChanged);
		eventListener.Subscribe<PlayerGroupDataChanged>(OnPlayerGroupDataChanged);
		eventListener.Subscribe<PlayerLineupServerDataChanged>(OnPlayerLineupServerDataChanged);
		eventListener.Subscribe<MatchmakingSelectedPoolsChanged>(OnMatchmakingSelectedPoolsChanged);
		eventListener.Subscribe<ConnectionStateChanged>(OnConnectionStateChanged);
		eventListener.Subscribe<MatchingTickerTick>(OnMatchingTickerTick);
		eventListener.Subscribe<MatchJoinTimeoutTickerStarted>(OnMatchJoinTimeoutTickerStarted);
		eventListener.Subscribe<MatchJoinTimeoutTickerTick>(OnMatchJoinTimeoutTickerTick);
		eventListener.Subscribe<MatchJoinTimeoutTickerStopped>(OnMatchJoinTimeoutTickerStopped);
		eventListener.Subscribe<PlayerCooldownTickerTick>(OnPlayerCooldownTickerTick);
		eventListener.Subscribe<PlayerCooldownExpired>(OnPlayerCooldownExpired);
		UpdateState();
	}

	public static void Dispose()
	{
		autoJoinTicker.Stop();
		eventListener.Dispose();
	}

	private static void UpdateState()
	{
		GlobalStateManager.MatchmakingState = GetState(GlobalStateManager.PlayerState);
	}

	private static MatchmakingState GetState(PlayerState playerState)
	{
		if (playerState.LineupServerData != null)
		{
			return GetLineupServerState(playerState.LineupServerData);
		}
		if (playerState.GroupData != null)
		{
			return new MatchmakingState(MatchmakingPhase.Searching, MatchmakingStartBlock.None, playerState.GroupData.MostHopefulQueueStatus, BackendManager.MatchingTick);
		}
		int cooldownSeconds;
		return new MatchmakingState(MatchmakingPhase.Idle, GetStartBlock(playerState, out cooldownSeconds), null, cooldownSeconds);
	}

	private static MatchmakingState GetLineupServerState(PlayerLineupServerData lineupServer)
	{
		if (ConnectionUtils.IsConnectedToLineupServer())
		{
			return new MatchmakingState(MatchmakingPhase.InMatch);
		}
		return GetMatchJoinState(lineupServer)with
		{
			IsReconnect = (lastConnectedLineupServerId != null && lineupServer.id == lastConnectedLineupServerId)
		};
	}

	private static MatchmakingState GetMatchJoinState(PlayerLineupServerData lineupServer)
	{
		if (lineupServer.match == null)
		{
			return new MatchmakingState(lineupServer.hasClosedMatch ? MatchmakingPhase.Finalizing : MatchmakingPhase.PreparingServer);
		}
		if (autoJoinTicker.IsRunning)
		{
			return new MatchmakingState(MatchmakingPhase.AutoJoining, MatchmakingStartBlock.None, null, autoJoinTick);
		}
		int? joinTimeoutRemainingSeconds = lineupServer.match.JoinTimeoutRemainingSeconds;
		if (!joinTimeoutRemainingSeconds.HasValue)
		{
			return new MatchmakingState(MatchmakingPhase.InProgress);
		}
		return new MatchmakingState(MatchmakingPhase.AwaitingJoin, MatchmakingStartBlock.None, null, BackendManager.IsMatchJoinTimeoutTickerRunning ? BackendManager.MatchJoinTimeoutTick : joinTimeoutRemainingSeconds.Value);
	}

	private static MatchmakingStartBlock GetStartBlock(PlayerState playerState, out int cooldownSeconds)
	{
		PlayerCooldown activePlayerDataCooldown = ModerationUtils.GetActivePlayerDataCooldown(playerState.PlayerData);
		cooldownSeconds = ((activePlayerDataCooldown != null) ? ((int)Math.Ceiling(TimeUtils.GetTimeUntil(activePlayerDataCooldown.expiresAt).TotalSeconds)) : 0);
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

	private static void RememberConnectedServer(ConnectionState connectionState)
	{
		PlayerLineupServerData lineupServerData = GlobalStateManager.PlayerState.LineupServerData;
		if (connectionState.Phase == ConnectionPhase.Connected && lineupServerData != null)
		{
			lastConnectedLineupServerId = (ConnectionUtils.IsLineupServer(connectionState.Connection?.EndPoint) ? lineupServerData.id : null);
		}
	}

	private static void StartAutoJoin(int joinSecondsLeft)
	{
		autoJoinTick = Math.Min(BackendTimings.Current.MatchAutoJoinDelaySeconds, joinSecondsLeft);
		autoJoinTicker.Start(CountDownAutoJoin);
	}

	private static void CountDownAutoJoin()
	{
		bool flag = ConnectionUtils.IsConnectedToLineupServer();
		autoJoinTick--;
		int num;
		if (!flag)
		{
			num = ((autoJoinTick <= 0) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0030;
			}
		}
		else
		{
			num = 1;
		}
		autoJoinTicker.Stop();
		goto IL_0030;
		IL_0030:
		UpdateState();
		if (num != 0 && !flag)
		{
			EventManager.Trigger<MatchJoinRequested>();
		}
	}

	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		UpdateState();
	}

	private static void OnPlayerPartyDataChanged(PlayerPartyDataChanged message)
	{
		UpdateState();
	}

	private static void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		UpdateState();
	}

	private static void OnPlayerLineupServerDataChanged(PlayerLineupServerDataChanged message)
	{
		PlayerMatchData obj = message.OldPlayerLineupServerData?.match;
		PlayerMatchData playerMatchData = message.NewPlayerLineupServerData?.match;
		int? num = playerMatchData?.JoinTimeoutRemainingSeconds;
		if (obj == null && num.HasValue && playerMatchData.id != countedDownMatchId && !ConnectionUtils.IsConnectedToLineupServer())
		{
			countedDownMatchId = playerMatchData.id;
			StartAutoJoin(num.Value);
		}
		else if (playerMatchData == null)
		{
			autoJoinTicker.Stop();
		}
		RememberConnectedServer(GlobalStateManager.ConnectionState);
		UpdateState();
	}

	private static void OnMatchmakingSelectedPoolsChanged(MatchmakingSelectedPoolsChanged message)
	{
		UpdateState();
	}

	private static void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		RememberConnectedServer(message.NewConnectionState);
		UpdateState();
	}

	private static void OnMatchingTickerTick(MatchingTickerTick message)
	{
		UpdateState();
	}

	private static void OnMatchJoinTimeoutTickerStarted(MatchJoinTimeoutTickerStarted message)
	{
		UpdateState();
	}

	private static void OnMatchJoinTimeoutTickerTick(MatchJoinTimeoutTickerTick message)
	{
		UpdateState();
	}

	private static void OnMatchJoinTimeoutTickerStopped(MatchJoinTimeoutTickerStopped message)
	{
		UpdateState();
	}

	private static void OnPlayerCooldownTickerTick(PlayerCooldownTickerTick message)
	{
		UpdateState();
	}

	private static void OnPlayerCooldownExpired(PlayerCooldownExpired message)
	{
		UpdateState();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		autoJoinTicker = new SecondTicker(Clock.Real);
		autoJoinTick = 0;
		countedDownMatchId = null;
		lastConnectedLineupServerId = null;
	}
}
