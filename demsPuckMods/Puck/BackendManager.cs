using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class BackendManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BackendManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<string, int> matchmakingPoolTeamSizes = new Dictionary<string, int>
	{
		{ "3v3", 3 },
		{ "5v5", 5 }
	};

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string[] preferredMatchmakingPoolIds = Array.Empty<string>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string[] selectedMatchmakingPoolIds = Array.Empty<string>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static SecondTicker matchingTicker = new SecondTicker(Clock.Real);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int? lastKnownMmr;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ServerAuthenticateRequest pendingServerAuthenticateRequest;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static SecondTicker matchJoinTimeoutTicker = new SecondTicker(Clock.Real);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static SecondTicker cooldownTicker = new SecondTicker(Clock.Real);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Debouncer maxMatchmakingPingDebouncer = new Debouncer(1f, Clock.App);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Freshness playerStatisticsFreshness = new Freshness();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static SecondTicker playerStatisticsTicker = new SecondTicker(Clock.Real);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Backoff playerStatisticsRetry = new Backoff();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly HashSet<string> playerStatisticsWatchers = new HashSet<string>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		preferredMatchmakingPoolIds = Array.Empty<string>();
		selectedMatchmakingPoolIds = Array.Empty<string>();
		matchingTicker = new SecondTicker(Clock.Real);
		lastKnownMmr = null;
		pendingServerAuthenticateRequest = null;
		matchJoinTimeoutTicker = new SecondTicker(Clock.Real);
		cooldownTicker = new SecondTicker(Clock.Real);
		maxMatchmakingPingDebouncer = new Debouncer(1f, Clock.App);
		playerStatisticsFreshness = new Freshness();
		playerStatisticsTicker = new SecondTicker(Clock.Real);
		playerStatisticsRetry = new Backoff();
		playerStatisticsWatchers.Clear();
		MatchingTick = 0;
		MatchJoinTimeoutTick = 0;
	}, "BackendManager");

	public static bool IsMatchingTickerRunning => matchingTicker.IsRunning;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static int MatchingTick { get; private set; }

	public static bool IsMatchJoinTimeoutTickerRunning => matchJoinTimeoutTicker.IsRunning;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static int MatchJoinTimeoutTick { get; private set; }

	public static IReadOnlyList<string> SelectedMatchmakingPoolIds => selectedMatchmakingPoolIds;

	public static IReadOnlyCollection<string> MatchmakingPoolIds => matchmakingPoolTeamSizes.Keys;

	public static void Initialize()
	{
		preferredMatchmakingPoolIds = MatchmakingPoolIds.ToArray();
		UpdateSelectedMatchmakingPoolIds();
		eventListener.Subscribe<WebApiAuthTicketReady>(OnWebApiAuthTicketReady);
		eventListener.Subscribe<PartyCreateRequested>(OnPartyCreateRequested);
		eventListener.Subscribe<PartyLeaveRequested>(OnPartyLeaveRequested);
		eventListener.Subscribe<PartyDisbandRequested>(OnPartyDisbandRequested);
		eventListener.Subscribe<LobbyCreated>(OnLobbyCreated);
		eventListener.Subscribe<LobbyEntered>(OnLobbyEntered);
		eventListener.Subscribe<MatchmakingStartRequested>(OnMatchmakingStartRequested);
		eventListener.Subscribe<MatchmakingStopRequested>(OnMatchmakingStopRequested);
		eventListener.Subscribe<MatchmakingPoolSelectionRequested>(OnMatchmakingPoolSelectionRequested);
		eventListener.Subscribe<IdentityChangeRequested>(OnIdentityChangeRequested);
		eventListener.Subscribe<ItemPurchaseRequested>(OnItemPurchaseRequested);
		eventListener.Subscribe<MicroTxnAuthorizationResponse>(OnMicroTxnAuthorizationResponse);
		eventListener.Subscribe<BackendDisconnected>(OnBackendDisconnected);
		eventListener.Subscribe<PlayerStatisticsWatchChangeRequested>(OnPlayerStatisticsWatchChangeRequested);
		eventListener.Subscribe<ProbesRequested>(OnProbesRequested);
		eventListener.Subscribe<PerformanceStatisticsRequested>(OnPerformanceStatisticsRequested);
		eventListener.Subscribe<MatchHistoryRequested>(OnMatchHistoryRequested);
		eventListener.Subscribe<LeaderboardRequested>(OnLeaderboardRequested);
		eventListener.Subscribe<MaxMatchmakingPingChanged>(OnMaxMatchmakingPingChanged);
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		eventListener.Subscribe<PlayerDataReceived>(OnPlayerDataReceived);
		eventListener.Subscribe<PlayerPartyDataReceived>(OnPlayerPartyDataReceived);
		eventListener.Subscribe<PlayerGroupDataReceived>(OnPlayerGroupDataReceived);
		eventListener.Subscribe<PlayerLineupServerDataReceived>(OnPlayerLineupServerDataReceived);
		eventListener.Subscribe<PlayerOwnedServersDataReceived>(OnPlayerOwnedServersDataReceived);
		eventListener.Subscribe<ServerDataReceived>(OnServerDataReceived);
		eventListener.Subscribe<ServerAuthenticationRequested>(OnServerAuthenticationRequested);
		eventListener.Subscribe<ServerAuthenticateResponded>(OnServerAuthenticateResponded);
		eventListener.Subscribe<ServerUnauthenticationRequested>(OnServerUnauthenticationRequested);
		eventListener.Subscribe<PlayerAuthenticateResponded>(OnPlayerAuthenticateResponded);
		eventListener.Subscribe<PlayerStartTransactionResponded>(OnPlayerStartTransactionResponded);
		eventListener.Subscribe<PlayerFinalizeTransactionResponded>(OnPlayerFinalizeTransactionResponded);
		eventListener.Subscribe<PlayerGetStatisticsResponded>(OnPlayerGetStatisticsResponded);
		eventListener.Subscribe<PlayerGetProbesResponded>(OnPlayerGetProbesResponded);
		eventListener.Subscribe<PlayerGetPerformanceStatisticsResponded>(OnPlayerGetPerformanceStatisticsResponded);
		eventListener.Subscribe<PlayerGetMatchHistoryResponded>(OnPlayerGetMatchHistoryResponded);
		eventListener.Subscribe<PlayerGetLeaderboardByIdResponded>(OnPlayerGetLeaderboardByIdResponded);
		eventListener.Subscribe<PlayerSetIdentityResponded>(OnPlayerSetIdentityResponded);
		eventListener.Subscribe<PlayerStartMatchmakingResponded>(OnPlayerStartMatchmakingResponded);
		eventListener.Subscribe<PlayerSetMaxRttResponded>(OnPlayerSetMaxRttResponded);
		ProbeRttMeasurer.Initialize();
		ProbeRttSender.Initialize();
		UnreachableSearchCanceller.Initialize();
		MatchmakingCoordinator.Initialize();
		ServerDeploymentCoordinator.Initialize();
		PatreonLinkCoordinator.Initialize();
		PatreonLinkHighlighter.Initialize();
		MmrResultTracker.Initialize();
	}

	public static void Dispose()
	{
		MmrResultTracker.Dispose();
		PatreonLinkHighlighter.Dispose();
		PatreonLinkCoordinator.Dispose();
		ServerDeploymentCoordinator.Dispose();
		MatchmakingCoordinator.Dispose();
		UnreachableSearchCanceller.Dispose();
		ProbeRttSender.Dispose();
		ProbeRttMeasurer.Dispose();
		eventListener.Dispose();
	}

	public static void ExpirePlayerStatistics()
	{
		playerStatisticsFreshness.Expire();
		RefreshWatchedPlayerStatistics();
	}

	public static bool DoesPartyFitMatchmakingPool(string poolId)
	{
		if (matchmakingPoolTeamSizes.TryGetValue(poolId, out var value))
		{
			return GlobalStateManager.PlayerState.DoesPartyFit(value);
		}
		return false;
	}

	private static void SetPreferredMatchmakingPoolIds(string[] poolIds)
	{
		preferredMatchmakingPoolIds = poolIds;
		UpdateSelectedMatchmakingPoolIds();
	}

	private static void UpdateSelectedMatchmakingPoolIds()
	{
		string[] array = preferredMatchmakingPoolIds.Where(DoesPartyFitMatchmakingPool).ToArray();
		if (!Enumerable.SequenceEqual(array, selectedMatchmakingPoolIds))
		{
			string[] oldPoolIds = selectedMatchmakingPoolIds;
			selectedMatchmakingPoolIds = array;
			EventManager.Trigger(new MatchmakingSelectedPoolsChanged(oldPoolIds, array));
		}
	}

	private static void SetPlayerState(PlayerState playerState)
	{
		PlayerState playerState2 = GlobalStateManager.PlayerState;
		GlobalStateManager.PlayerState = playerState;
		ReactToPlayerStateChange(playerState2, playerState);
	}

	private static void ReactToMmr(PlayerData playerData)
	{
		if (playerData != null)
		{
			int? num = lastKnownMmr;
			lastKnownMmr = playerData.mmr;
			if (num.HasValue && num != playerData.mmr)
			{
				EventManager.Trigger(new PlayerDataMmrChanged(num.Value, playerData.mmr));
			}
		}
	}

	private static void ReactToPlayerStateChange(PlayerState oldPlayerState, PlayerState newPlayerState)
	{
		if (oldPlayerState.AuthenticationPhase != newPlayerState.AuthenticationPhase)
		{
			EventManager.Trigger(new PlayerAuthenticationPhaseChanged(oldPlayerState.AuthenticationPhase, newPlayerState.AuthenticationPhase));
			if (newPlayerState.AuthenticationPhase == AuthenticationPhase.Authenticated)
			{
				SendMaxMatchmakingPing();
			}
		}
		if (oldPlayerState.PlayerData != newPlayerState.PlayerData)
		{
			BackendTransportManager.ForgetRecentAnswers<PlayerGetLeaderboardByIdRequest>();
			EventManager.Trigger(new PlayerDataChanged(oldPlayerState.PlayerData, newPlayerState.PlayerData));
			ReactToMmr(newPlayerState.PlayerData);
			if (newPlayerState.PlayerData == null)
			{
				cooldownTicker.Stop();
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
					EventManager.Trigger(new PlayerBanned(activePlayerDataBan.reason, activePlayerDataBan.expiresAt));
				}
				else if (!flag4 && flag)
				{
					EventManager.Trigger<PlayerUnbanned>();
				}
				if (flag5 && !flag2)
				{
					EventManager.Trigger(new PlayerMuted(activePlayerDataMute.reason, activePlayerDataMute.expiresAt));
				}
				else if (!flag5 && flag2)
				{
					EventManager.Trigger<PlayerUnmuted>();
				}
				if (flag6 && !flag3)
				{
					EventManager.Trigger(new PlayerCooldownStarted(activePlayerDataCooldown.expiresAt));
				}
				if (flag6 && !cooldownTicker.IsRunning)
				{
					StartCooldownTicker();
				}
				else if (!flag6 && flag3)
				{
					ExpireCooldown();
				}
			}
		}
		if (oldPlayerState.PartyData != newPlayerState.PartyData)
		{
			UpdateSelectedMatchmakingPoolIds();
			EventManager.Trigger(new PlayerPartyDataChanged(oldPlayerState.PartyData, newPlayerState.PartyData));
		}
		if (oldPlayerState.GroupData != newPlayerState.GroupData)
		{
			if (oldPlayerState.GroupData?.id != newPlayerState.GroupData?.id)
			{
				ExpirePlayerStatistics();
			}
			EventManager.Trigger(new PlayerGroupDataChanged(oldPlayerState.GroupData, newPlayerState.GroupData));
			bool num = oldPlayerState.GroupData == null && newPlayerState.GroupData != null;
			bool flag7 = oldPlayerState.GroupData != null && newPlayerState.GroupData == null;
			if (num)
			{
				StartMatchingTicker(0);
			}
			else if (flag7)
			{
				StopMatchingTicker();
			}
		}
		if (oldPlayerState.LineupServerData != newPlayerState.LineupServerData)
		{
			EventManager.Trigger(new PlayerLineupServerDataChanged(oldPlayerState.LineupServerData, newPlayerState.LineupServerData));
			PlayerMatchData obj = oldPlayerState.LineupServerData?.match;
			PlayerMatchData playerMatchData = newPlayerState.LineupServerData?.match;
			bool flag8 = (obj == null || !obj.JoinTimeoutRemainingSeconds.HasValue) && (playerMatchData?.JoinTimeoutRemainingSeconds.HasValue ?? false);
			bool flag9 = obj != null && obj.JoinTimeoutRemainingSeconds.HasValue && (playerMatchData == null || !playerMatchData.JoinTimeoutRemainingSeconds.HasValue);
			if (flag8)
			{
				StartMatchJoinTimeoutTicker(playerMatchData.JoinTimeoutRemainingSeconds.Value);
			}
			else if (flag9)
			{
				StopMatchJoinTimeoutTicker();
			}
		}
		if (oldPlayerState.OwnedServers != newPlayerState.OwnedServers)
		{
			EventManager.Trigger(new PlayerOwnedServersChanged(oldPlayerState.OwnedServers, newPlayerState.OwnedServers));
		}
		if (oldPlayerState.PlayerStatistics != newPlayerState.PlayerStatistics)
		{
			EventManager.Trigger(new PlayerStatisticsChanged(oldPlayerState.PlayerStatistics, newPlayerState.PlayerStatistics));
		}
	}

	private static void SetServerState(ServerState serverState)
	{
		ServerState serverState2 = GlobalStateManager.ServerState;
		GlobalStateManager.ServerState = serverState;
		ReactToServerStateChange(serverState2, serverState);
	}

	private static void ReactToServerStateChange(ServerState oldServerState, ServerState newServerState)
	{
		if (oldServerState.AuthenticationPhase != newServerState.AuthenticationPhase)
		{
			EventManager.Trigger(new ServerAuthenticationPhaseChanged(oldServerState.AuthenticationPhase, newServerState.AuthenticationPhase));
		}
		if (oldServerState.ServerData != newServerState.ServerData)
		{
			EventManager.Trigger(new ServerDataChanged(oldServerState.ServerData, newServerState.ServerData));
		}
	}

	private static void StartMatchingTicker(int startingTick)
	{
		EventManager.Trigger(new MatchingTickerStarted(startingTick));
		MatchingTick = startingTick;
		matchingTicker.Start(Tick);
		static void Tick()
		{
			MatchingTick++;
			EventManager.Trigger(new MatchingTickerTick(MatchingTick));
		}
	}

	private static void StopMatchingTicker()
	{
		MatchingTick = 0;
		matchingTicker.Stop();
		EventManager.Trigger<MatchingTickerStopped>();
	}

	private static void StartMatchJoinTimeoutTicker(int startingTick)
	{
		EventManager.Trigger(new MatchJoinTimeoutTickerStarted(startingTick));
		MatchJoinTimeoutTick = startingTick;
		matchJoinTimeoutTicker.Start(Tick);
		static void Tick()
		{
			if (MatchJoinTimeoutTick <= 0)
			{
				StopMatchJoinTimeoutTicker();
			}
			else
			{
				MatchJoinTimeoutTick--;
				EventManager.Trigger(new MatchJoinTimeoutTickerTick(MatchJoinTimeoutTick));
			}
		}
	}

	private static void StopMatchJoinTimeoutTicker()
	{
		MatchJoinTimeoutTick = 0;
		matchJoinTimeoutTicker.Stop();
		EventManager.Trigger<MatchJoinTimeoutTickerStopped>();
	}

	private static void StartCooldownTicker()
	{
		cooldownTicker.Start(Tick);
		static void Tick()
		{
			if (ModerationUtils.GetActivePlayerDataCooldown(GlobalStateManager.PlayerState.PlayerData) == null)
			{
				ExpireCooldown();
			}
			else
			{
				EventManager.Trigger<PlayerCooldownTickerTick>();
			}
		}
	}

	private static void ExpireCooldown()
	{
		cooldownTicker.Stop();
		EventManager.Trigger<PlayerCooldownExpired>();
	}

	private static void ForgetMatchAnswers()
	{
		BackendTransportManager.ForgetRecentAnswers<PlayerGetPerformanceStatisticsRequest>();
		BackendTransportManager.ForgetRecentAnswers<PlayerGetMatchHistoryRequest>();
	}

	private static void RefreshWatchedPlayerStatistics()
	{
		if (playerStatisticsWatchers.Count != 0 && playerStatisticsFreshness.IsStale)
		{
			playerStatisticsFreshness.Renew(BackendTimings.Current.DataMaxAgeSeconds);
			BackendTransportManager.Send(new PlayerGetStatisticsRequest());
		}
	}

	private static void SendMaxMatchmakingPing()
	{
		BackendTransportManager.Send(new PlayerSetMaxRttRequest
		{
			maxRtt = SettingsManager.MaxMatchmakingPing
		});
	}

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

	private static void OnWebApiAuthTicketReady(WebApiAuthTicketReady message)
	{
		string ticket = message.Ticket;
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			AuthenticationPhase = AuthenticationPhase.Authenticating
		});
		BackendTransportManager.Send(new PlayerAuthenticateRequest
		{
			ticket = ticket,
			version = ApplicationManager.Version
		});
	}

	private static void OnPartyCreateRequested(PartyCreateRequested message)
	{
		BackendTransportManager.Send(new PlayerCreatePartyRequest());
	}

	private static void OnPartyLeaveRequested(PartyLeaveRequested message)
	{
		BackendTransportManager.Send(new PlayerLeavePartyRequest());
	}

	private static void OnPartyDisbandRequested(PartyDisbandRequested message)
	{
		BackendTransportManager.Send(new PlayerDisbandPartyRequest());
	}

	private static void OnLobbyCreated(LobbyCreated message)
	{
		BackendTransportManager.Send(new PlayerUpdatePartyRequest
		{
			steamLobbyId = message.LobbyId
		});
	}

	private static void OnLobbyEntered(LobbyEntered message)
	{
		string lobbyId = message.LobbyId;
		string ownerSteamId = message.OwnerSteamId;
		string steamId = SteamIntegrationManager.GetSteamId();
		Logger.Info("Entered lobby " + lobbyId + " owned by " + ownerSteamId + " (player's Steam ID: " + steamId + ")");
		if (ownerSteamId != steamId)
		{
			BackendTransportManager.Send(new PlayerJoinPartyRequest
			{
				steamLobbyId = lobbyId
			});
		}
	}

	private static void OnMatchmakingStartRequested(MatchmakingStartRequested message)
	{
		maxMatchmakingPingDebouncer.Flush();
		BackendTransportManager.Send(new PlayerStartMatchmakingRequest
		{
			poolIds = message.PoolIds
		});
	}

	private static void OnMatchmakingStopRequested(MatchmakingStopRequested message)
	{
		BackendTransportManager.Send(new PlayerStopMatchmakingRequest());
	}

	private static void OnMatchmakingPoolSelectionRequested(MatchmakingPoolSelectionRequested message)
	{
		string poolId = message.PoolId;
		if (!message.IsSelected)
		{
			SetPreferredMatchmakingPoolIds(preferredMatchmakingPoolIds.Where((string id) => id != poolId).ToArray());
		}
		else if (DoesPartyFitMatchmakingPool(poolId))
		{
			SetPreferredMatchmakingPoolIds(preferredMatchmakingPoolIds.Append(poolId).Distinct().ToArray());
		}
	}

	private static void OnIdentityChangeRequested(IdentityChangeRequested message)
	{
		BackendTransportManager.Send(new PlayerSetIdentityRequest
		{
			username = message.Username,
			number = message.Number
		});
	}

	private static void OnItemPurchaseRequested(ItemPurchaseRequested message)
	{
		EventManager.Trigger(new TransactionStarting(message.Item.id));
		if (!SteamIntegrationManager.IsOverlayEnabled)
		{
			EventManager.Trigger(new TransactionStartFailed("Steam overlay disabled"));
			return;
		}
		BackendTransportManager.Send(new PlayerStartTransactionRequest
		{
			itemId = message.Item.id
		});
	}

	private static void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse message)
	{
		if (message.Authorized)
		{
			BackendTransportManager.Send(new PlayerFinalizeTransactionRequest());
		}
		else
		{
			BackendTransportManager.Send(new PlayerCancelTransactionNotification());
		}
	}

	private static void OnBackendDisconnected(BackendDisconnected message)
	{
		ExpirePlayerStatistics();
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			PlayerData = null,
			PartyData = null,
			GroupData = null,
			LineupServerData = null,
			OwnedServers = null,
			AuthenticationPhase = AuthenticationPhase.None
		});
		pendingServerAuthenticateRequest = null;
		SetServerState(GlobalStateManager.ServerState with
		{
			ServerData = null,
			AuthenticationPhase = AuthenticationPhase.None
		});
	}

	private static void OnPlayerAuthenticateResponded(PlayerAuthenticateResponded message)
	{
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			AuthenticationPhase = GetAuthenticationPhase(message.Response)
		});
	}

	private static void OnGameStateChanged(GameStateChanged message)
	{
		if (message.NewGameState.Phase == GamePhase.GameOver && message.OldGameState.Phase != GamePhase.GameOver)
		{
			ForgetMatchAnswers();
		}
	}

	private static void OnClientStopped(ClientStopped message)
	{
		ForgetMatchAnswers();
	}

	private static void OnPlayerDataReceived(PlayerDataReceived message)
	{
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			PlayerData = message.Message.player
		});
	}

	private static void OnPlayerPartyDataReceived(PlayerPartyDataReceived message)
	{
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			PartyData = message.Message.party
		});
	}

	private static void OnPlayerGroupDataReceived(PlayerGroupDataReceived message)
	{
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			GroupData = message.Message.group
		});
	}

	private static void OnPlayerLineupServerDataReceived(PlayerLineupServerDataReceived message)
	{
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			LineupServerData = message.Message.lineupServer
		});
	}

	private static void OnPlayerOwnedServersDataReceived(PlayerOwnedServersDataReceived message)
	{
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			OwnedServers = message.Message.ownedServers
		});
	}

	private static void OnPlayerStartTransactionResponded(PlayerStartTransactionResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger(new TransactionStartFailed(message.Response.errorData.message));
		}
	}

	private static void OnPlayerFinalizeTransactionResponded(PlayerFinalizeTransactionResponded message)
	{
		if (message.Response.IsRefused)
		{
			EventManager.Trigger(new TransactionFinalizeFailed(message.Response.errorData.message));
		}
		else if (message.Response.IsUnanswered)
		{
			EventManager.Trigger(new TransactionFinalizeUnconfirmed(message.Response.errorData.message));
		}
	}

	private static void OnPlayerStatisticsWatchChangeRequested(PlayerStatisticsWatchChangeRequested message)
	{
		if (message.IsWatching)
		{
			playerStatisticsWatchers.Add(message.Source);
		}
		else
		{
			playerStatisticsWatchers.Remove(message.Source);
		}
		if (playerStatisticsWatchers.Count == 0)
		{
			playerStatisticsTicker.Stop();
		}
		else if (!playerStatisticsTicker.IsRunning)
		{
			playerStatisticsTicker.Start(RefreshWatchedPlayerStatistics);
		}
		RefreshWatchedPlayerStatistics();
	}

	private static void OnPlayerGetStatisticsResponded(PlayerGetStatisticsResponded message)
	{
		if (message.Response.IsRefused)
		{
			Logger.Warning("Backend refused statistics: " + message.Response.errorData.message);
		}
		if (!message.Response.success)
		{
			playerStatisticsRetry.Run(ExpirePlayerStatistics, BackendTimings.Current.StatisticsRetry);
			return;
		}
		playerStatisticsRetry.Reset();
		SetPlayerState(GlobalStateManager.PlayerState with
		{
			PlayerStatistics = message.Response.data.statistics
		});
	}

	private static void OnProbesRequested(ProbesRequested message)
	{
		BackendTransportManager.Send(new PlayerGetProbesRequest());
	}

	private static void OnPlayerGetProbesResponded(PlayerGetProbesResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger(new ProbesRequestFailed(message.Response.errorData.message));
			return;
		}
		EventManager.Trigger(new ProbesReceived(ProbeUtils.GetOnePerRegion(message.Response.data.probes, (Probe probe) => probe)));
	}

	private static void OnPerformanceStatisticsRequested(PerformanceStatisticsRequested message)
	{
		BackendTransportManager.Send(new PlayerGetPerformanceStatisticsRequest(message.Filter));
	}

	private static void OnPlayerGetPerformanceStatisticsResponded(PlayerGetPerformanceStatisticsResponded message)
	{
		MatchFilter filter = message.Request.Filter;
		if (!message.Response.success)
		{
			EventManager.Trigger(new PerformanceStatisticsRequestFailed(filter, message.Response.errorData.message));
			return;
		}
		PlayerGetPerformanceStatisticsSuccessResponseData data = message.Response.data;
		EventManager.Trigger(new PerformanceStatisticsReceived(filter, data.matches, data.skater, data.goalie));
	}

	private static void OnMatchHistoryRequested(MatchHistoryRequested message)
	{
		BackendTransportManager.Send(new PlayerGetMatchHistoryRequest(message.Filter));
	}

	private static void OnPlayerGetMatchHistoryResponded(PlayerGetMatchHistoryResponded message)
	{
		MatchFilter filter = message.Request.Filter;
		if (!message.Response.success)
		{
			EventManager.Trigger(new MatchHistoryRequestFailed(filter, message.Response.errorData.message));
		}
		else
		{
			EventManager.Trigger(new MatchHistoryReceived(filter, message.Response.data.items));
		}
	}

	private static void OnLeaderboardRequested(LeaderboardRequested message)
	{
		BackendTransportManager.Send(new PlayerGetLeaderboardByIdRequest
		{
			leaderboardId = message.LeaderboardId
		});
	}

	private static void OnPlayerGetLeaderboardByIdResponded(PlayerGetLeaderboardByIdResponded message)
	{
		string leaderboardId = message.Request.leaderboardId;
		if (!message.Response.success)
		{
			EventManager.Trigger(new LeaderboardRequestFailed(leaderboardId, message.Response.errorData.message));
			return;
		}
		PlayerGetLeaderboardByIdSuccessResponseData data = message.Response.data;
		EventManager.Trigger(new LeaderboardReceived(leaderboardId, data, data.playerEntry));
	}

	private static void OnPlayerSetIdentityResponded(PlayerSetIdentityResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger(new IdentitySetFailed(message.Response.errorData.message));
		}
	}

	private static void OnPlayerStartMatchmakingResponded(PlayerStartMatchmakingResponded message)
	{
		if (!message.Response.success)
		{
			EventManager.Trigger(new MatchmakingStartFailed(message.Response.errorData.message));
		}
	}

	private static void OnMaxMatchmakingPingChanged(MaxMatchmakingPingChanged message)
	{
		maxMatchmakingPingDebouncer.Run(SendMaxMatchmakingPing);
	}

	private static void OnPlayerSetMaxRttResponded(PlayerSetMaxRttResponded message)
	{
		if (message.Response.IsRefused)
		{
			Logger.Error($"Backend refused max matchmaking ping {message.Request.maxRtt}: {message.Response.errorData.message}");
		}
	}

	private static void OnServerAuthenticationRequested(ServerAuthenticationRequested message)
	{
		SetServerState(GlobalStateManager.ServerState with
		{
			AuthenticationPhase = AuthenticationPhase.Authenticating
		});
		pendingServerAuthenticateRequest = new ServerAuthenticateRequest
		{
			port = message.Port,
			isPublic = message.IsPublic,
			deploymentId = message.DeploymentId,
			trustKey = message.TrustKey,
			version = ApplicationManager.Version
		};
		BackendTransportManager.Send(pendingServerAuthenticateRequest);
	}

	private static void OnServerAuthenticateResponded(ServerAuthenticateResponded message)
	{
		if (message.Request == pendingServerAuthenticateRequest)
		{
			pendingServerAuthenticateRequest = null;
			SetServerState(GlobalStateManager.ServerState with
			{
				AuthenticationPhase = GetAuthenticationPhase(message.Response)
			});
			if (message.Response.IsRefused)
			{
				EventManager.Trigger(new ServerAuthenticationRefused(message.Response.errorData.message));
			}
		}
	}

	private static void OnServerUnauthenticationRequested(ServerUnauthenticationRequested message)
	{
		AuthenticationPhase authenticationPhase = GlobalStateManager.ServerState.AuthenticationPhase;
		if (authenticationPhase != AuthenticationPhase.None)
		{
			pendingServerAuthenticateRequest = null;
			SetServerState(GlobalStateManager.ServerState with
			{
				AuthenticationPhase = AuthenticationPhase.None
			});
			if (authenticationPhase != AuthenticationPhase.Outdated)
			{
				BackendTransportManager.Send(new ServerUnauthenticateRequest());
			}
		}
	}

	private static void OnServerDataReceived(ServerDataReceived message)
	{
		SetServerState(GlobalStateManager.ServerState with
		{
			ServerData = message.Message.server
		});
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		preferredMatchmakingPoolIds = Array.Empty<string>();
		selectedMatchmakingPoolIds = Array.Empty<string>();
		matchingTicker = new SecondTicker(Clock.Real);
		lastKnownMmr = null;
		pendingServerAuthenticateRequest = null;
		matchJoinTimeoutTicker = new SecondTicker(Clock.Real);
		cooldownTicker = new SecondTicker(Clock.Real);
		maxMatchmakingPingDebouncer = new Debouncer(1f, Clock.App);
		playerStatisticsFreshness = new Freshness();
		playerStatisticsTicker = new SecondTicker(Clock.Real);
		playerStatisticsRetry = new Backoff();
		playerStatisticsWatchers.Clear();
		MatchingTick = 0;
		MatchJoinTimeoutTick = 0;
	}
}
