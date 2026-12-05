using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public static class BackendManager
{
	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06000759 RID: 1881 RVA: 0x00010BCC File Offset: 0x0000EDCC
	public static bool IsMatchingTickerRunning
	{
		get
		{
			return BackendManager.matchingTicker.IsRunning;
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x0600075A RID: 1882 RVA: 0x00010BD8 File Offset: 0x0000EDD8
	// (set) Token: 0x0600075B RID: 1883 RVA: 0x00010BDF File Offset: 0x0000EDDF
	[AutoStaticsCleanup]
	public static int MatchingTick { get; private set; }

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x0600075C RID: 1884 RVA: 0x00010BE7 File Offset: 0x0000EDE7
	public static bool IsMatchJoinTimeoutTickerRunning
	{
		get
		{
			return BackendManager.matchJoinTimeoutTicker.IsRunning;
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x0600075D RID: 1885 RVA: 0x00010BF3 File Offset: 0x0000EDF3
	// (set) Token: 0x0600075E RID: 1886 RVA: 0x00010BFA File Offset: 0x0000EDFA
	[AutoStaticsCleanup]
	public static int MatchJoinTimeoutTick { get; private set; }

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x0600075F RID: 1887 RVA: 0x00010C02 File Offset: 0x0000EE02
	public static IReadOnlyList<string> SelectedMatchmakingPoolIds
	{
		get
		{
			return BackendManager.selectedMatchmakingPoolIds;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000760 RID: 1888 RVA: 0x00010C09 File Offset: 0x0000EE09
	public static IReadOnlyCollection<string> MatchmakingPoolIds
	{
		get
		{
			return BackendManager.matchmakingPoolTeamSizes.Keys;
		}
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x00010C18 File Offset: 0x0000EE18
	public static void Initialize()
	{
		BackendManager.preferredMatchmakingPoolIds = BackendManager.MatchmakingPoolIds.ToArray<string>();
		BackendManager.UpdateSelectedMatchmakingPoolIds();
		BackendManager.eventListener.Subscribe<WebApiAuthTicketReady>(new Action<WebApiAuthTicketReady>(BackendManager.OnWebApiAuthTicketReady));
		BackendManager.eventListener.Subscribe<PartyCreateRequested>(new Action<PartyCreateRequested>(BackendManager.OnPartyCreateRequested));
		BackendManager.eventListener.Subscribe<PartyLeaveRequested>(new Action<PartyLeaveRequested>(BackendManager.OnPartyLeaveRequested));
		BackendManager.eventListener.Subscribe<PartyDisbandRequested>(new Action<PartyDisbandRequested>(BackendManager.OnPartyDisbandRequested));
		BackendManager.eventListener.Subscribe<LobbyCreated>(new Action<LobbyCreated>(BackendManager.OnLobbyCreated));
		BackendManager.eventListener.Subscribe<LobbyEntered>(new Action<LobbyEntered>(BackendManager.OnLobbyEntered));
		BackendManager.eventListener.Subscribe<MatchmakingStartRequested>(new Action<MatchmakingStartRequested>(BackendManager.OnMatchmakingStartRequested));
		BackendManager.eventListener.Subscribe<MatchmakingStopRequested>(new Action<MatchmakingStopRequested>(BackendManager.OnMatchmakingStopRequested));
		BackendManager.eventListener.Subscribe<MatchmakingPoolSelectionRequested>(new Action<MatchmakingPoolSelectionRequested>(BackendManager.OnMatchmakingPoolSelectionRequested));
		BackendManager.eventListener.Subscribe<IdentityChangeRequested>(new Action<IdentityChangeRequested>(BackendManager.OnIdentityChangeRequested));
		BackendManager.eventListener.Subscribe<ItemPurchaseRequested>(new Action<ItemPurchaseRequested>(BackendManager.OnItemPurchaseRequested));
		BackendManager.eventListener.Subscribe<MicroTxnAuthorizationResponse>(new Action<MicroTxnAuthorizationResponse>(BackendManager.OnMicroTxnAuthorizationResponse));
		BackendManager.eventListener.Subscribe<BackendDisconnected>(new Action<BackendDisconnected>(BackendManager.OnBackendDisconnected));
		BackendManager.eventListener.Subscribe<PlayerStatisticsWatchChangeRequested>(new Action<PlayerStatisticsWatchChangeRequested>(BackendManager.OnPlayerStatisticsWatchChangeRequested));
		BackendManager.eventListener.Subscribe<ProbesRequested>(new Action<ProbesRequested>(BackendManager.OnProbesRequested));
		BackendManager.eventListener.Subscribe<PerformanceStatisticsRequested>(new Action<PerformanceStatisticsRequested>(BackendManager.OnPerformanceStatisticsRequested));
		BackendManager.eventListener.Subscribe<MatchHistoryRequested>(new Action<MatchHistoryRequested>(BackendManager.OnMatchHistoryRequested));
		BackendManager.eventListener.Subscribe<LeaderboardRequested>(new Action<LeaderboardRequested>(BackendManager.OnLeaderboardRequested));
		BackendManager.eventListener.Subscribe<MaxMatchmakingPingChanged>(new Action<MaxMatchmakingPingChanged>(BackendManager.OnMaxMatchmakingPingChanged));
		BackendManager.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(BackendManager.OnGameStateChanged));
		BackendManager.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(BackendManager.OnClientStopped));
		BackendManager.eventListener.Subscribe<PlayerDataReceived>(new Action<PlayerDataReceived>(BackendManager.OnPlayerDataReceived));
		BackendManager.eventListener.Subscribe<PlayerPartyDataReceived>(new Action<PlayerPartyDataReceived>(BackendManager.OnPlayerPartyDataReceived));
		BackendManager.eventListener.Subscribe<PlayerGroupDataReceived>(new Action<PlayerGroupDataReceived>(BackendManager.OnPlayerGroupDataReceived));
		BackendManager.eventListener.Subscribe<PlayerLineupServerDataReceived>(new Action<PlayerLineupServerDataReceived>(BackendManager.OnPlayerLineupServerDataReceived));
		BackendManager.eventListener.Subscribe<PlayerOwnedServersDataReceived>(new Action<PlayerOwnedServersDataReceived>(BackendManager.OnPlayerOwnedServersDataReceived));
		BackendManager.eventListener.Subscribe<ServerDataReceived>(new Action<ServerDataReceived>(BackendManager.OnServerDataReceived));
		BackendManager.eventListener.Subscribe<ServerAuthenticationRequested>(new Action<ServerAuthenticationRequested>(BackendManager.OnServerAuthenticationRequested));
		BackendManager.eventListener.Subscribe<ServerAuthenticateResponded>(new Action<ServerAuthenticateResponded>(BackendManager.OnServerAuthenticateResponded));
		BackendManager.eventListener.Subscribe<ServerUnauthenticationRequested>(new Action<ServerUnauthenticationRequested>(BackendManager.OnServerUnauthenticationRequested));
		BackendManager.eventListener.Subscribe<PlayerAuthenticateResponded>(new Action<PlayerAuthenticateResponded>(BackendManager.OnPlayerAuthenticateResponded));
		BackendManager.eventListener.Subscribe<PlayerStartTransactionResponded>(new Action<PlayerStartTransactionResponded>(BackendManager.OnPlayerStartTransactionResponded));
		BackendManager.eventListener.Subscribe<PlayerFinalizeTransactionResponded>(new Action<PlayerFinalizeTransactionResponded>(BackendManager.OnPlayerFinalizeTransactionResponded));
		BackendManager.eventListener.Subscribe<PlayerGetStatisticsResponded>(new Action<PlayerGetStatisticsResponded>(BackendManager.OnPlayerGetStatisticsResponded));
		BackendManager.eventListener.Subscribe<PlayerGetProbesResponded>(new Action<PlayerGetProbesResponded>(BackendManager.OnPlayerGetProbesResponded));
		BackendManager.eventListener.Subscribe<PlayerGetPerformanceStatisticsResponded>(new Action<PlayerGetPerformanceStatisticsResponded>(BackendManager.OnPlayerGetPerformanceStatisticsResponded));
		BackendManager.eventListener.Subscribe<PlayerGetMatchHistoryResponded>(new Action<PlayerGetMatchHistoryResponded>(BackendManager.OnPlayerGetMatchHistoryResponded));
		BackendManager.eventListener.Subscribe<PlayerGetLeaderboardByIdResponded>(new Action<PlayerGetLeaderboardByIdResponded>(BackendManager.OnPlayerGetLeaderboardByIdResponded));
		BackendManager.eventListener.Subscribe<PlayerSetIdentityResponded>(new Action<PlayerSetIdentityResponded>(BackendManager.OnPlayerSetIdentityResponded));
		BackendManager.eventListener.Subscribe<PlayerStartMatchmakingResponded>(new Action<PlayerStartMatchmakingResponded>(BackendManager.OnPlayerStartMatchmakingResponded));
		BackendManager.eventListener.Subscribe<PlayerSetMaxRttResponded>(new Action<PlayerSetMaxRttResponded>(BackendManager.OnPlayerSetMaxRttResponded));
		ProbeRttMeasurer.Initialize();
		ProbeRttSender.Initialize();
		UnreachableSearchCanceller.Initialize();
		MatchmakingCoordinator.Initialize();
		ServerDeploymentCoordinator.Initialize();
		MmrResultTracker.Initialize();
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x00010FDD File Offset: 0x0000F1DD
	public static void Dispose()
	{
		MmrResultTracker.Dispose();
		ServerDeploymentCoordinator.Dispose();
		MatchmakingCoordinator.Dispose();
		UnreachableSearchCanceller.Dispose();
		ProbeRttSender.Dispose();
		ProbeRttMeasurer.Dispose();
		BackendManager.eventListener.Dispose();
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x00011007 File Offset: 0x0000F207
	public static void ExpirePlayerStatistics()
	{
		BackendManager.playerStatisticsFreshness.Expire();
		BackendManager.RefreshWatchedPlayerStatistics();
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x00011018 File Offset: 0x0000F218
	public static bool DoesPartyFitMatchmakingPool(string poolId)
	{
		int teamSize;
		return BackendManager.matchmakingPoolTeamSizes.TryGetValue(poolId, out teamSize) && GlobalStateManager.PlayerState.DoesPartyFit(teamSize);
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x00011044 File Offset: 0x0000F244
	private static void SetPreferredMatchmakingPoolIds(string[] poolIds)
	{
		BackendManager.preferredMatchmakingPoolIds = poolIds;
		BackendManager.UpdateSelectedMatchmakingPoolIds();
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x00011054 File Offset: 0x0000F254
	private static void UpdateSelectedMatchmakingPoolIds()
	{
		string[] array = BackendManager.preferredMatchmakingPoolIds.Where(new Func<string, bool>(BackendManager.DoesPartyFitMatchmakingPool)).ToArray<string>();
		if (array.SequenceEqual(BackendManager.selectedMatchmakingPoolIds))
		{
			return;
		}
		IReadOnlyList<string> oldPoolIds = BackendManager.selectedMatchmakingPoolIds;
		BackendManager.selectedMatchmakingPoolIds = array;
		EventManager.Trigger<MatchmakingSelectedPoolsChanged>(new MatchmakingSelectedPoolsChanged(oldPoolIds, array));
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x000110A1 File Offset: 0x0000F2A1
	private static void SetPlayerState(PlayerState playerState)
	{
		PlayerState playerState2 = GlobalStateManager.PlayerState;
		GlobalStateManager.PlayerState = playerState;
		BackendManager.ReactToPlayerStateChange(playerState2, playerState);
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x000110B4 File Offset: 0x0000F2B4
	private static void ReactToMmr(PlayerData playerData)
	{
		if (playerData == null)
		{
			return;
		}
		int? num = BackendManager.lastKnownMmr;
		BackendManager.lastKnownMmr = new int?(playerData.mmr);
		if (num != null)
		{
			int? num2 = num;
			int mmr = playerData.mmr;
			if (!(num2.GetValueOrDefault() == mmr & num2 != null))
			{
				EventManager.Trigger<PlayerDataMmrChanged>(new PlayerDataMmrChanged(num.Value, playerData.mmr));
			}
		}
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x00011118 File Offset: 0x0000F318
	private static void ReactToPlayerStateChange(PlayerState oldPlayerState, PlayerState newPlayerState)
	{
		if (oldPlayerState.AuthenticationPhase != newPlayerState.AuthenticationPhase)
		{
			EventManager.Trigger<PlayerAuthenticationPhaseChanged>(new PlayerAuthenticationPhaseChanged(oldPlayerState.AuthenticationPhase, newPlayerState.AuthenticationPhase));
			if (newPlayerState.AuthenticationPhase == AuthenticationPhase.Authenticated)
			{
				BackendManager.SendMaxMatchmakingPing();
			}
		}
		if (oldPlayerState.PlayerData != newPlayerState.PlayerData)
		{
			BackendTransportManager.ForgetRecentAnswers<PlayerGetLeaderboardByIdRequest>();
			EventManager.Trigger<PlayerDataChanged>(new PlayerDataChanged(oldPlayerState.PlayerData, newPlayerState.PlayerData));
			BackendManager.ReactToMmr(newPlayerState.PlayerData);
			if (newPlayerState.PlayerData == null)
			{
				BackendManager.cooldownTicker.Stop();
			}
			else
			{
				bool flag = ModerationUtils.GetActivePlayerDataBan(oldPlayerState.PlayerData) != null;
				bool flag2 = ModerationUtils.GetActivePlayerDataMute(oldPlayerState.PlayerData) != null;
				bool flag3 = ModerationUtils.GetActivePlayerDataCooldown(oldPlayerState.PlayerData) != null;
				PlayerBan activePlayerDataBan = ModerationUtils.GetActivePlayerDataBan(newPlayerState.PlayerData);
				PlayerMute activePlayerDataMute = ModerationUtils.GetActivePlayerDataMute(newPlayerState.PlayerData);
				PlayerCooldown activePlayerDataCooldown = ModerationUtils.GetActivePlayerDataCooldown(newPlayerState.PlayerData);
				bool flag4 = activePlayerDataBan != null;
				bool flag5 = activePlayerDataMute != null;
				bool flag6 = activePlayerDataCooldown != null;
				if (flag4 && !flag)
				{
					EventManager.Trigger<PlayerBanned>(new PlayerBanned(activePlayerDataBan.reason, activePlayerDataBan.expiresAt));
				}
				else if (!flag4 && flag)
				{
					EventManager.Trigger<PlayerUnbanned>();
				}
				if (flag5 && !flag2)
				{
					EventManager.Trigger<PlayerMuted>(new PlayerMuted(activePlayerDataMute.reason, activePlayerDataMute.expiresAt));
				}
				else if (!flag5 && flag2)
				{
					EventManager.Trigger<PlayerUnmuted>();
				}
				if (flag6 && !flag3)
				{
					EventManager.Trigger<PlayerCooldownStarted>(new PlayerCooldownStarted(activePlayerDataCooldown.expiresAt));
				}
				if (flag6 && !BackendManager.cooldownTicker.IsRunning)
				{
					BackendManager.StartCooldownTicker();
				}
				else if (!flag6 && flag3)
				{
					BackendManager.ExpireCooldown();
				}
			}
		}
		if (oldPlayerState.PartyData != newPlayerState.PartyData)
		{
			BackendManager.UpdateSelectedMatchmakingPoolIds();
			EventManager.Trigger<PlayerPartyDataChanged>(new PlayerPartyDataChanged(oldPlayerState.PartyData, newPlayerState.PartyData));
		}
		if (oldPlayerState.GroupData != newPlayerState.GroupData)
		{
			PlayerGroupData groupData = oldPlayerState.GroupData;
			string a = (groupData != null) ? groupData.id : null;
			PlayerGroupData groupData2 = newPlayerState.GroupData;
			if (a != ((groupData2 != null) ? groupData2.id : null))
			{
				BackendManager.ExpirePlayerStatistics();
			}
			EventManager.Trigger<PlayerGroupDataChanged>(new PlayerGroupDataChanged(oldPlayerState.GroupData, newPlayerState.GroupData));
			bool flag7 = oldPlayerState.GroupData == null && newPlayerState.GroupData != null;
			bool flag8 = oldPlayerState.GroupData != null && newPlayerState.GroupData == null;
			if (flag7)
			{
				BackendManager.StartMatchingTicker(0);
			}
			else if (flag8)
			{
				BackendManager.StopMatchingTicker();
			}
		}
		if (oldPlayerState.LineupServerData != newPlayerState.LineupServerData)
		{
			EventManager.Trigger<PlayerLineupServerDataChanged>(new PlayerLineupServerDataChanged(oldPlayerState.LineupServerData, newPlayerState.LineupServerData));
			PlayerLineupServerData lineupServerData = oldPlayerState.LineupServerData;
			object obj = (lineupServerData != null) ? lineupServerData.match : null;
			PlayerLineupServerData lineupServerData2 = newPlayerState.LineupServerData;
			PlayerMatchData playerMatchData = (lineupServerData2 != null) ? lineupServerData2.match : null;
			object obj2 = obj;
			bool flag9 = (obj2 == null || obj2.JoinTimeoutRemainingSeconds == null) && playerMatchData != null && playerMatchData.JoinTimeoutRemainingSeconds != null;
			bool flag10 = obj2 != null && obj2.JoinTimeoutRemainingSeconds != null && (playerMatchData == null || playerMatchData.JoinTimeoutRemainingSeconds == null);
			if (flag9)
			{
				BackendManager.StartMatchJoinTimeoutTicker(playerMatchData.JoinTimeoutRemainingSeconds.Value);
			}
			else if (flag10)
			{
				BackendManager.StopMatchJoinTimeoutTicker();
			}
		}
		if (oldPlayerState.OwnedServers != newPlayerState.OwnedServers)
		{
			EventManager.Trigger<PlayerOwnedServersChanged>(new PlayerOwnedServersChanged(oldPlayerState.OwnedServers, newPlayerState.OwnedServers));
		}
		if (oldPlayerState.PlayerStatistics != newPlayerState.PlayerStatistics)
		{
			EventManager.Trigger<PlayerStatisticsChanged>(new PlayerStatisticsChanged(oldPlayerState.PlayerStatistics, newPlayerState.PlayerStatistics));
		}
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x000114B5 File Offset: 0x0000F6B5
	private static void SetServerState(ServerState serverState)
	{
		ServerState serverState2 = GlobalStateManager.ServerState;
		GlobalStateManager.ServerState = serverState;
		BackendManager.ReactToServerStateChange(serverState2, serverState);
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x000114C8 File Offset: 0x0000F6C8
	private static void ReactToServerStateChange(ServerState oldServerState, ServerState newServerState)
	{
		if (oldServerState.AuthenticationPhase != newServerState.AuthenticationPhase)
		{
			EventManager.Trigger<ServerAuthenticationPhaseChanged>(new ServerAuthenticationPhaseChanged(oldServerState.AuthenticationPhase, newServerState.AuthenticationPhase));
		}
		if (oldServerState.ServerData != newServerState.ServerData)
		{
			EventManager.Trigger<ServerDataChanged>(new ServerDataChanged(oldServerState.ServerData, newServerState.ServerData));
		}
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x00011525 File Offset: 0x0000F725
	private static void StartMatchingTicker(int startingTick)
	{
		EventManager.Trigger<MatchingTickerStarted>(new MatchingTickerStarted(startingTick));
		BackendManager.MatchingTick = startingTick;
		BackendManager.matchingTicker.Start(new Action(BackendManager.<StartMatchingTicker>g__Tick|42_0));
	}

	// Token: 0x0600076D RID: 1901 RVA: 0x0001154E File Offset: 0x0000F74E
	private static void StopMatchingTicker()
	{
		BackendManager.MatchingTick = 0;
		BackendManager.matchingTicker.Stop();
		EventManager.Trigger<MatchingTickerStopped>();
	}

	// Token: 0x0600076E RID: 1902 RVA: 0x00011565 File Offset: 0x0000F765
	private static void StartMatchJoinTimeoutTicker(int startingTick)
	{
		EventManager.Trigger<MatchJoinTimeoutTickerStarted>(new MatchJoinTimeoutTickerStarted(startingTick));
		BackendManager.MatchJoinTimeoutTick = startingTick;
		BackendManager.matchJoinTimeoutTicker.Start(new Action(BackendManager.<StartMatchJoinTimeoutTicker>g__Tick|44_0));
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x0001158E File Offset: 0x0000F78E
	private static void StopMatchJoinTimeoutTicker()
	{
		BackendManager.MatchJoinTimeoutTick = 0;
		BackendManager.matchJoinTimeoutTicker.Stop();
		EventManager.Trigger<MatchJoinTimeoutTickerStopped>();
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x000115A5 File Offset: 0x0000F7A5
	private static void StartCooldownTicker()
	{
		BackendManager.cooldownTicker.Start(new Action(BackendManager.<StartCooldownTicker>g__Tick|46_0));
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x000115BD File Offset: 0x0000F7BD
	private static void ExpireCooldown()
	{
		BackendManager.cooldownTicker.Stop();
		EventManager.Trigger<PlayerCooldownExpired>();
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x000115CE File Offset: 0x0000F7CE
	private static void ForgetMatchAnswers()
	{
		BackendTransportManager.ForgetRecentAnswers<PlayerGetPerformanceStatisticsRequest>();
		BackendTransportManager.ForgetRecentAnswers<PlayerGetMatchHistoryRequest>();
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x000115DA File Offset: 0x0000F7DA
	private static void RefreshWatchedPlayerStatistics()
	{
		if (BackendManager.playerStatisticsWatchers.Count == 0 || !BackendManager.playerStatisticsFreshness.IsStale)
		{
			return;
		}
		BackendManager.playerStatisticsFreshness.Renew();
		BackendTransportManager.Send(new PlayerGetStatisticsRequest());
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x00011609 File Offset: 0x0000F809
	private static void SendMaxMatchmakingPing()
	{
		BackendTransportManager.Send(new PlayerSetMaxRttRequest
		{
			maxRtt = SettingsManager.MaxMatchmakingPing
		});
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x00011620 File Offset: 0x0000F820
	private static AuthenticationPhase GetAuthenticationPhase(AuthenticateResponse response)
	{
		if (response.success)
		{
			return AuthenticationPhase.Authenticated;
		}
		if (!response.IsGameOutdated)
		{
			return AuthenticationPhase.None;
		}
		return AuthenticationPhase.Outdated;
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x00011638 File Offset: 0x0000F838
	private static void OnWebApiAuthTicketReady(WebApiAuthTicketReady message)
	{
		string ticket = message.Ticket;
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.AuthenticationPhase = AuthenticationPhase.Authenticating;
		BackendManager.SetPlayerState(playerState);
		BackendTransportManager.Send(new PlayerAuthenticateRequest
		{
			ticket = ticket,
			version = ApplicationManager.Version
		});
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x0001167D File Offset: 0x0000F87D
	private static void OnPartyCreateRequested(PartyCreateRequested message)
	{
		BackendTransportManager.Send(new PlayerCreatePartyRequest());
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x00011689 File Offset: 0x0000F889
	private static void OnPartyLeaveRequested(PartyLeaveRequested message)
	{
		BackendTransportManager.Send(new PlayerLeavePartyRequest());
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x00011695 File Offset: 0x0000F895
	private static void OnPartyDisbandRequested(PartyDisbandRequested message)
	{
		BackendTransportManager.Send(new PlayerDisbandPartyRequest());
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x000116A1 File Offset: 0x0000F8A1
	private static void OnLobbyCreated(LobbyCreated message)
	{
		BackendTransportManager.Send(new PlayerUpdatePartyRequest
		{
			steamLobbyId = message.LobbyId
		});
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x000116BC File Offset: 0x0000F8BC
	private static void OnLobbyEntered(LobbyEntered message)
	{
		string lobbyId = message.LobbyId;
		string ownerSteamId = message.OwnerSteamId;
		string steamId = SteamIntegrationManager.GetSteamId();
		BackendManager.Logger.Info(string.Concat(new string[]
		{
			"Entered lobby ",
			lobbyId,
			" owned by ",
			ownerSteamId,
			" (player's Steam ID: ",
			steamId,
			")"
		}));
		if (ownerSteamId != steamId)
		{
			BackendTransportManager.Send(new PlayerJoinPartyRequest
			{
				steamLobbyId = lobbyId
			});
		}
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x0001173A File Offset: 0x0000F93A
	private static void OnMatchmakingStartRequested(MatchmakingStartRequested message)
	{
		BackendManager.maxMatchmakingPingDebouncer.Flush();
		BackendTransportManager.Send(new PlayerStartMatchmakingRequest
		{
			poolIds = message.PoolIds
		});
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x0001175D File Offset: 0x0000F95D
	private static void OnMatchmakingStopRequested(MatchmakingStopRequested message)
	{
		BackendTransportManager.Send(new PlayerStopMatchmakingRequest());
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x0001176C File Offset: 0x0000F96C
	private static void OnMatchmakingPoolSelectionRequested(MatchmakingPoolSelectionRequested message)
	{
		string poolId = message.PoolId;
		if (!message.IsSelected)
		{
			BackendManager.SetPreferredMatchmakingPoolIds((from id in BackendManager.preferredMatchmakingPoolIds
			where id != poolId
			select id).ToArray<string>());
			return;
		}
		if (!BackendManager.DoesPartyFitMatchmakingPool(poolId))
		{
			return;
		}
		BackendManager.SetPreferredMatchmakingPoolIds(BackendManager.preferredMatchmakingPoolIds.Append(poolId).Distinct<string>().ToArray<string>());
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x000117E3 File Offset: 0x0000F9E3
	private static void OnIdentityChangeRequested(IdentityChangeRequested message)
	{
		BackendTransportManager.Send(new PlayerSetIdentityRequest
		{
			username = message.Username,
			number = message.Number
		});
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x0001180C File Offset: 0x0000FA0C
	private static void OnItemPurchaseRequested(ItemPurchaseRequested message)
	{
		EventManager.Trigger<TransactionStarting>(new TransactionStarting(message.Item.id));
		if (!SteamIntegrationManager.IsOverlayEnabled)
		{
			EventManager.Trigger<TransactionStartFailed>(new TransactionStartFailed("Steam overlay disabled"));
			return;
		}
		BackendTransportManager.Send(new PlayerStartTransactionRequest
		{
			itemId = message.Item.id
		});
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x00011862 File Offset: 0x0000FA62
	private static void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse message)
	{
		if (message.Authorized)
		{
			BackendTransportManager.Send(new PlayerFinalizeTransactionRequest());
			return;
		}
		BackendTransportManager.Send(new PlayerCancelTransactionNotification());
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x00011884 File Offset: 0x0000FA84
	private static void OnBackendDisconnected(BackendDisconnected message)
	{
		BackendManager.ExpirePlayerStatistics();
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.PlayerData = null;
		playerState.PartyData = null;
		playerState.GroupData = null;
		playerState.LineupServerData = null;
		playerState.OwnedServers = null;
		playerState.AuthenticationPhase = AuthenticationPhase.None;
		BackendManager.SetPlayerState(playerState);
		BackendManager.pendingServerAuthenticateRequest = null;
		ServerState serverState = GlobalStateManager.ServerState;
		serverState.ServerData = null;
		serverState.AuthenticationPhase = AuthenticationPhase.None;
		BackendManager.SetServerState(serverState);
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x000118F4 File Offset: 0x0000FAF4
	private static void OnPlayerAuthenticateResponded(PlayerAuthenticateResponded message)
	{
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.AuthenticationPhase = BackendManager.GetAuthenticationPhase(message.Response);
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x00011920 File Offset: 0x0000FB20
	private static void OnGameStateChanged(GameStateChanged message)
	{
		if (message.NewGameState.Phase == GamePhase.GameOver && message.OldGameState.Phase != GamePhase.GameOver)
		{
			BackendManager.ForgetMatchAnswers();
		}
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x0001194F File Offset: 0x0000FB4F
	private static void OnClientStopped(ClientStopped message)
	{
		BackendManager.ForgetMatchAnswers();
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x00011958 File Offset: 0x0000FB58
	private static void OnPlayerDataReceived(PlayerDataReceived message)
	{
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.PlayerData = message.Message.player;
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x00011984 File Offset: 0x0000FB84
	private static void OnPlayerPartyDataReceived(PlayerPartyDataReceived message)
	{
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.PartyData = message.Message.party;
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x000119B0 File Offset: 0x0000FBB0
	private static void OnPlayerGroupDataReceived(PlayerGroupDataReceived message)
	{
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.GroupData = message.Message.group;
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x000119DC File Offset: 0x0000FBDC
	private static void OnPlayerLineupServerDataReceived(PlayerLineupServerDataReceived message)
	{
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.LineupServerData = message.Message.lineupServer;
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x00011A08 File Offset: 0x0000FC08
	private static void OnPlayerOwnedServersDataReceived(PlayerOwnedServersDataReceived message)
	{
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.OwnedServers = message.Message.ownedServers;
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x00011A34 File Offset: 0x0000FC34
	private static void OnPlayerStartTransactionResponded(PlayerStartTransactionResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger<TransactionStartFailed>(new TransactionStartFailed(message.Response.errorData.message));
		}
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x00011A60 File Offset: 0x0000FC60
	private static void OnPlayerFinalizeTransactionResponded(PlayerFinalizeTransactionResponded message)
	{
		if (message.Response.IsRefused)
		{
			EventManager.Trigger<TransactionFinalizeFailed>(new TransactionFinalizeFailed(message.Response.errorData.message));
			return;
		}
		if (message.Response.IsUnanswered)
		{
			EventManager.Trigger<TransactionFinalizeUnconfirmed>(new TransactionFinalizeUnconfirmed(message.Response.errorData.message));
		}
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x00011AC0 File Offset: 0x0000FCC0
	private static void OnPlayerStatisticsWatchChangeRequested(PlayerStatisticsWatchChangeRequested message)
	{
		if (message.IsWatching)
		{
			BackendManager.playerStatisticsWatchers.Add(message.Source);
		}
		else
		{
			BackendManager.playerStatisticsWatchers.Remove(message.Source);
		}
		if (BackendManager.playerStatisticsWatchers.Count == 0)
		{
			BackendManager.playerStatisticsTicker.Stop();
		}
		else if (!BackendManager.playerStatisticsTicker.IsRunning)
		{
			BackendManager.playerStatisticsTicker.Start(new Action(BackendManager.RefreshWatchedPlayerStatistics));
		}
		BackendManager.RefreshWatchedPlayerStatistics();
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x00011B3C File Offset: 0x0000FD3C
	private static void OnPlayerGetStatisticsResponded(PlayerGetStatisticsResponded message)
	{
		if (message.Response.IsRefused)
		{
			BackendManager.Logger.Warning("Backend refused statistics: " + message.Response.errorData.message);
		}
		if (!message.Response.success)
		{
			BackendManager.playerStatisticsRetry.Run(new Action(BackendManager.ExpirePlayerStatistics));
			return;
		}
		BackendManager.playerStatisticsRetry.Reset();
		PlayerState playerState = GlobalStateManager.PlayerState;
		playerState.PlayerStatistics = message.Response.data.statistics;
		BackendManager.SetPlayerState(playerState);
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00011BCF File Offset: 0x0000FDCF
	private static void OnProbesRequested(ProbesRequested message)
	{
		BackendTransportManager.Send(new PlayerGetProbesRequest());
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x00011BDC File Offset: 0x0000FDDC
	private static void OnPlayerGetProbesResponded(PlayerGetProbesResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger<ProbesRequestFailed>(new ProbesRequestFailed(message.Response.errorData.message));
			return;
		}
		EventManager.Trigger<ProbesReceived>(new ProbesReceived(ProbeUtils.GetOnePerRegion<Probe>(message.Response.data.probes, (Probe probe) => probe)));
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x00011C52 File Offset: 0x0000FE52
	private static void OnPerformanceStatisticsRequested(PerformanceStatisticsRequested message)
	{
		BackendTransportManager.Send(new PlayerGetPerformanceStatisticsRequest(message.Filter));
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00011C68 File Offset: 0x0000FE68
	private static void OnPlayerGetPerformanceStatisticsResponded(PlayerGetPerformanceStatisticsResponded message)
	{
		MatchFilter filter = message.Request.Filter;
		if (!message.Response.success)
		{
			EventManager.Trigger<PerformanceStatisticsRequestFailed>(new PerformanceStatisticsRequestFailed(filter, message.Response.errorData.message));
			return;
		}
		PlayerGetPerformanceStatisticsSuccessResponseData data = message.Response.data;
		EventManager.Trigger<PerformanceStatisticsReceived>(new PerformanceStatisticsReceived(filter, data.matches, data.skater, data.goalie));
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x00011CD7 File Offset: 0x0000FED7
	private static void OnMatchHistoryRequested(MatchHistoryRequested message)
	{
		BackendTransportManager.Send(new PlayerGetMatchHistoryRequest(message.Filter));
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x00011CEC File Offset: 0x0000FEEC
	private static void OnPlayerGetMatchHistoryResponded(PlayerGetMatchHistoryResponded message)
	{
		MatchFilter filter = message.Request.Filter;
		if (!message.Response.success)
		{
			EventManager.Trigger<MatchHistoryRequestFailed>(new MatchHistoryRequestFailed(filter, message.Response.errorData.message));
			return;
		}
		EventManager.Trigger<MatchHistoryReceived>(new MatchHistoryReceived(filter, message.Response.data.items));
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00011D4D File Offset: 0x0000FF4D
	private static void OnLeaderboardRequested(LeaderboardRequested message)
	{
		BackendTransportManager.Send(new PlayerGetLeaderboardByIdRequest
		{
			leaderboardId = message.LeaderboardId
		});
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00011D68 File Offset: 0x0000FF68
	private static void OnPlayerGetLeaderboardByIdResponded(PlayerGetLeaderboardByIdResponded message)
	{
		string leaderboardId = message.Request.leaderboardId;
		if (!message.Response.success)
		{
			EventManager.Trigger<LeaderboardRequestFailed>(new LeaderboardRequestFailed(leaderboardId, message.Response.errorData.message));
			return;
		}
		PlayerGetLeaderboardByIdSuccessResponseData data = message.Response.data;
		EventManager.Trigger<LeaderboardReceived>(new LeaderboardReceived(leaderboardId, data, data.playerEntry));
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00011DCC File Offset: 0x0000FFCC
	private static void OnPlayerSetIdentityResponded(PlayerSetIdentityResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger<IdentitySetFailed>(new IdentitySetFailed(message.Response.errorData.message));
		}
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x00011DF7 File Offset: 0x0000FFF7
	private static void OnPlayerStartMatchmakingResponded(PlayerStartMatchmakingResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger<MatchmakingStartFailed>(new MatchmakingStartFailed(message.Response.errorData.message));
		}
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x00011E22 File Offset: 0x00010022
	private static void OnMaxMatchmakingPingChanged(MaxMatchmakingPingChanged message)
	{
		BackendManager.maxMatchmakingPingDebouncer.Run(new Action(BackendManager.SendMaxMatchmakingPing));
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00011E3C File Offset: 0x0001003C
	private static void OnPlayerSetMaxRttResponded(PlayerSetMaxRttResponded message)
	{
		if (message.Response.IsRefused)
		{
			BackendManager.Logger.Error(string.Format("Backend refused max matchmaking ping {0}: {1}", message.Request.maxRtt, message.Response.errorData.message));
		}
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00011E90 File Offset: 0x00010090
	private static void OnServerAuthenticationRequested(ServerAuthenticationRequested message)
	{
		ServerState serverState = GlobalStateManager.ServerState;
		serverState.AuthenticationPhase = AuthenticationPhase.Authenticating;
		BackendManager.SetServerState(serverState);
		BackendManager.pendingServerAuthenticateRequest = new ServerAuthenticateRequest
		{
			port = message.Port,
			isPublic = message.IsPublic,
			deploymentId = message.DeploymentId,
			trustKey = message.TrustKey,
			version = ApplicationManager.Version
		};
		BackendTransportManager.Send(BackendManager.pendingServerAuthenticateRequest);
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00011F04 File Offset: 0x00010104
	private static void OnServerAuthenticateResponded(ServerAuthenticateResponded message)
	{
		if (message.Request != BackendManager.pendingServerAuthenticateRequest)
		{
			return;
		}
		BackendManager.pendingServerAuthenticateRequest = null;
		ServerState serverState = GlobalStateManager.ServerState;
		serverState.AuthenticationPhase = BackendManager.GetAuthenticationPhase(message.Response);
		BackendManager.SetServerState(serverState);
		if (message.Response.IsRefused)
		{
			EventManager.Trigger<ServerAuthenticationRefused>(new ServerAuthenticationRefused(message.Response.errorData.message));
		}
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00011F70 File Offset: 0x00010170
	private static void OnServerUnauthenticationRequested(ServerUnauthenticationRequested message)
	{
		AuthenticationPhase authenticationPhase = GlobalStateManager.ServerState.AuthenticationPhase;
		if (authenticationPhase == AuthenticationPhase.None)
		{
			return;
		}
		BackendManager.pendingServerAuthenticateRequest = null;
		ServerState serverState = GlobalStateManager.ServerState;
		serverState.AuthenticationPhase = AuthenticationPhase.None;
		BackendManager.SetServerState(serverState);
		if (authenticationPhase != AuthenticationPhase.Outdated)
		{
			BackendTransportManager.Send(new ServerUnauthenticateRequest());
		}
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x00011FB8 File Offset: 0x000101B8
	private static void OnServerDataReceived(ServerDataReceived message)
	{
		ServerState serverState = GlobalStateManager.ServerState;
		serverState.ServerData = message.Message.server;
		BackendManager.SetServerState(serverState);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00011FE4 File Offset: 0x000101E4
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		BackendManager.preferredMatchmakingPoolIds = Array.Empty<string>();
		BackendManager.selectedMatchmakingPoolIds = Array.Empty<string>();
		BackendManager.matchingTicker = new SecondTicker();
		BackendManager.lastKnownMmr = null;
		BackendManager.pendingServerAuthenticateRequest = null;
		BackendManager.matchJoinTimeoutTicker = new SecondTicker();
		BackendManager.cooldownTicker = new SecondTicker();
		BackendManager.maxMatchmakingPingDebouncer = new Debouncer(1f);
		BackendManager.playerStatisticsFreshness = new Freshness(60f);
		BackendManager.playerStatisticsTicker = new SecondTicker();
		BackendManager.playerStatisticsRetry = new Backoff(2f, 60f);
		BackendManager.playerStatisticsWatchers.Clear();
		BackendManager.MatchingTick = 0;
		BackendManager.MatchJoinTimeoutTick = 0;
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00012163 File Offset: 0x00010363
	[CompilerGenerated]
	internal static void <StartMatchingTicker>g__Tick|42_0()
	{
		BackendManager.MatchingTick++;
		EventManager.Trigger<MatchingTickerTick>(new MatchingTickerTick(BackendManager.MatchingTick));
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x00012180 File Offset: 0x00010380
	[CompilerGenerated]
	internal static void <StartMatchJoinTimeoutTicker>g__Tick|44_0()
	{
		if (BackendManager.MatchJoinTimeoutTick <= 0)
		{
			BackendManager.StopMatchJoinTimeoutTicker();
			return;
		}
		BackendManager.MatchJoinTimeoutTick--;
		EventManager.Trigger<MatchJoinTimeoutTickerTick>(new MatchJoinTimeoutTickerTick(BackendManager.MatchJoinTimeoutTick));
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x000121AC File Offset: 0x000103AC
	[CompilerGenerated]
	internal static void <StartCooldownTicker>g__Tick|46_0()
	{
		if (ModerationUtils.GetActivePlayerDataCooldown(GlobalStateManager.PlayerState.PlayerData) == null)
		{
			BackendManager.ExpireCooldown();
			return;
		}
		EventManager.Trigger<PlayerCooldownTickerTick>();
	}

	// Token: 0x040002D3 RID: 723
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("BackendManager");

	// Token: 0x040002D4 RID: 724
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x040002D5 RID: 725
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, int> matchmakingPoolTeamSizes = new Dictionary<string, int>
	{
		{
			"3v3",
			3
		},
		{
			"5v5",
			5
		}
	};

	// Token: 0x040002D6 RID: 726
	[AutoStaticsCleanup]
	private static string[] preferredMatchmakingPoolIds = Array.Empty<string>();

	// Token: 0x040002D7 RID: 727
	[AutoStaticsCleanup]
	private static string[] selectedMatchmakingPoolIds = Array.Empty<string>();

	// Token: 0x040002D8 RID: 728
	[AutoStaticsCleanup]
	private static SecondTicker matchingTicker = new SecondTicker();

	// Token: 0x040002D9 RID: 729
	[AutoStaticsCleanup]
	private static int? lastKnownMmr;

	// Token: 0x040002DA RID: 730
	[AutoStaticsCleanup]
	private static ServerAuthenticateRequest pendingServerAuthenticateRequest;

	// Token: 0x040002DB RID: 731
	[AutoStaticsCleanup]
	private static SecondTicker matchJoinTimeoutTicker = new SecondTicker();

	// Token: 0x040002DC RID: 732
	[AutoStaticsCleanup]
	private static SecondTicker cooldownTicker = new SecondTicker();

	// Token: 0x040002DD RID: 733
	[AutoStaticsCleanup]
	private static Debouncer maxMatchmakingPingDebouncer = new Debouncer(1f);

	// Token: 0x040002DE RID: 734
	[AutoStaticsCleanup]
	private static Freshness playerStatisticsFreshness = new Freshness(60f);

	// Token: 0x040002DF RID: 735
	[AutoStaticsCleanup]
	private static SecondTicker playerStatisticsTicker = new SecondTicker();

	// Token: 0x040002E0 RID: 736
	[AutoStaticsCleanup]
	private static Backoff playerStatisticsRetry = new Backoff(2f, 60f);

	// Token: 0x040002E1 RID: 737
	[AutoStaticsCleanup]
	private static readonly HashSet<string> playerStatisticsWatchers = new HashSet<string>();

	// Token: 0x040002E4 RID: 740
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(BackendManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "BackendManager");
}
