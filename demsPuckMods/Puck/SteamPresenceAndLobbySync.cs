using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020004EB RID: 1259
public static class SteamPresenceAndLobbySync
{
	// Token: 0x06002DF4 RID: 11764 RVA: 0x000770B4 File Offset: 0x000752B4
	public static void Initialize()
	{
		SteamPresenceAndLobbySync.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(SteamPresenceAndLobbySync.OnGameStateChanged));
		SteamPresenceAndLobbySync.eventListener.Subscribe<PlayerGameStateChanged>(new Action<PlayerGameStateChanged>(SteamPresenceAndLobbySync.OnPlayerGameStateChanged));
		SteamPresenceAndLobbySync.eventListener.Subscribe<ServerChanged>(new Action<ServerChanged>(SteamPresenceAndLobbySync.OnServerChanged));
		SteamPresenceAndLobbySync.eventListener.Subscribe<PlayerAuthenticateResponded>(new Action<PlayerAuthenticateResponded>(SteamPresenceAndLobbySync.OnPlayerAuthenticateResponded));
		SteamPresenceAndLobbySync.eventListener.Subscribe<PlayerJoinPartyResponded>(new Action<PlayerJoinPartyResponded>(SteamPresenceAndLobbySync.OnPlayerJoinPartyResponded));
		SteamPresenceAndLobbySync.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(SteamPresenceAndLobbySync.OnClientStopped));
		SteamPresenceAndLobbySync.eventListener.Subscribe<PlayerDataChanged>(new Action<PlayerDataChanged>(SteamPresenceAndLobbySync.OnPlayerDataChanged));
		SteamPresenceAndLobbySync.eventListener.Subscribe<PlayerPartyDataChanged>(new Action<PlayerPartyDataChanged>(SteamPresenceAndLobbySync.OnPlayerPartyDataChanged));
		SteamPresenceAndLobbySync.eventListener.Subscribe<PlayerProfileOpenRequested>(new Action<PlayerProfileOpenRequested>(SteamPresenceAndLobbySync.OnPlayerProfileOpenRequested));
		SteamPresenceAndLobbySync.eventListener.Subscribe<WorkshopOpenRequested>(new Action<WorkshopOpenRequested>(SteamPresenceAndLobbySync.OnWorkshopOpenRequested));
		SteamPresenceAndLobbySync.eventListener.Subscribe<WorkshopItemPageOpenRequested>(new Action<WorkshopItemPageOpenRequested>(SteamPresenceAndLobbySync.OnWorkshopItemPageOpenRequested));
		SteamPresenceAndLobbySync.eventListener.Subscribe<FriendInviteRequested>(new Action<FriendInviteRequested>(SteamPresenceAndLobbySync.OnFriendInviteRequested));
		SteamPresenceAndLobbySync.eventListener.Subscribe<GameLobbyJoinRequested>(new Action<GameLobbyJoinRequested>(SteamPresenceAndLobbySync.OnGameLobbyJoinRequested));
	}

	// Token: 0x06002DF5 RID: 11765 RVA: 0x000771E0 File Offset: 0x000753E0
	public static void Dispose()
	{
		SteamPresenceAndLobbySync.eventListener.Dispose();
		foreach (Tween t in SteamPresenceAndLobbySync.friendInviteCooldowns.Values)
		{
			t.Kill(false);
		}
		SteamPresenceAndLobbySync.friendInviteCooldowns.Clear();
	}

	// Token: 0x06002DF6 RID: 11766 RVA: 0x0007724C File Offset: 0x0007544C
	public static bool IsFriendInviteCoolingDown(string steamId)
	{
		return SteamPresenceAndLobbySync.friendInviteCooldowns.ContainsKey(steamId);
	}

	// Token: 0x06002DF7 RID: 11767 RVA: 0x0007725C File Offset: 0x0007545C
	private static void StartFriendInviteCooldown(string steamId)
	{
		SteamPresenceAndLobbySync.friendInviteCooldowns[steamId] = DOVirtual.DelayedCall(3f, delegate
		{
			SteamPresenceAndLobbySync.EndFriendInviteCooldown(steamId);
		}, true);
		EventManager.Trigger<FriendInviteCooldownChanged>(new FriendInviteCooldownChanged(steamId, false, true));
	}

	// Token: 0x06002DF8 RID: 11768 RVA: 0x000772AF File Offset: 0x000754AF
	private static void EndFriendInviteCooldown(string steamId)
	{
		if (!SteamPresenceAndLobbySync.friendInviteCooldowns.Remove(steamId))
		{
			return;
		}
		EventManager.Trigger<FriendInviteCooldownChanged>(new FriendInviteCooldownChanged(steamId, true, false));
	}

	// Token: 0x06002DF9 RID: 11769 RVA: 0x000772CC File Offset: 0x000754CC
	private static void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		SteamIntegrationManager.UpdateRichPresencePhase(newGameState.Phase);
		SteamIntegrationManager.UpdateRichPresenceScore(newGameState.Phase != GamePhase.Warmup, newGameState.Period, newGameState.BlueScore, newGameState.RedScore);
	}

	// Token: 0x06002DFA RID: 11770 RVA: 0x00077318 File Offset: 0x00075518
	private static void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		Player player = message.Player;
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		if (!player.IsLocalPlayer)
		{
			return;
		}
		Server server = GlobalStateManager.Server;
		GameState gameState = GlobalStateManager.GameState;
		PlayerTeam team = player.Team;
		if (team - PlayerTeam.Blue <= 1)
		{
			SteamIntegrationManager.UpdateRichPresencePhase(gameState.Phase);
			SteamIntegrationManager.UpdateRichPresenceTeam(player.Team);
			SteamIntegrationManager.UpdateRichPresenceRole(player.Role);
			SteamIntegrationManager.UpdateRichPresenceScore(gameState.Phase != GamePhase.Warmup, gameState.Period, gameState.BlueScore, gameState.RedScore);
			SteamIntegrationManager.SetRichPresencePlaying(server, PlayerRegistry.GetPlayers(false).Count);
			return;
		}
		SteamIntegrationManager.UpdateRichPresenceScore(gameState.Phase != GamePhase.Warmup, gameState.Period, gameState.BlueScore, gameState.RedScore);
		SteamIntegrationManager.SetRichPresenceSpectating(server, PlayerRegistry.GetPlayers(false).Count);
	}

	// Token: 0x06002DFB RID: 11771 RVA: 0x000773E1 File Offset: 0x000755E1
	private static void OnServerChanged(ServerChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		SteamIntegrationManager.UpdateRichPresenceScore(false, 0, 0, 0);
		SteamIntegrationManager.SetRichPresenceSpectating(message.NewServer, 1);
	}

	// Token: 0x06002DFC RID: 11772 RVA: 0x00077401 File Offset: 0x00075601
	private static void OnClientStopped(ClientStopped message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		SteamIntegrationManager.SetRichPresenceMainMenu();
	}

	// Token: 0x06002DFD RID: 11773 RVA: 0x00077410 File Offset: 0x00075610
	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.OldPlayerData == null && message.NewPlayerData != null)
		{
			SteamIntegrationManager.GetLaunchCommandLine();
		}
	}

	// Token: 0x06002DFE RID: 11774 RVA: 0x0007742C File Offset: 0x0007562C
	private static void OnPlayerPartyDataChanged(PlayerPartyDataChanged message)
	{
		PlayerPartyData oldPlayerPartyData = message.OldPlayerPartyData;
		PlayerPartyData newPlayerPartyData = message.NewPlayerPartyData;
		bool flag = oldPlayerPartyData != null;
		bool flag2 = newPlayerPartyData != null;
		bool flag3 = flag && oldPlayerPartyData.steamLobbyId != null;
		bool flag4 = flag2 && newPlayerPartyData.steamLobbyId != null;
		bool flag5 = flag2 && newPlayerPartyData.ownerSteamId == GlobalStateManager.PlayerState.PlayerData.steamId;
		bool flag6 = ((oldPlayerPartyData != null) ? oldPlayerPartyData.steamLobbyId : null) != ((newPlayerPartyData != null) ? newPlayerPartyData.steamLobbyId : null);
		bool flag7 = flag4 && flag6;
		bool flag8 = flag3 && flag6;
		bool flag9 = flag2 && !flag4 && flag5;
		if (flag8)
		{
			SteamIntegrationManager.LeaveLobby(oldPlayerPartyData.steamLobbyId);
		}
		if (flag9)
		{
			SteamIntegrationManager.CreateLobby();
		}
		if (flag7)
		{
			SteamIntegrationManager.JoinLobby(newPlayerPartyData.steamLobbyId);
		}
	}

	// Token: 0x06002DFF RID: 11775 RVA: 0x000774F3 File Offset: 0x000756F3
	private static void OnPlayerProfileOpenRequested(PlayerProfileOpenRequested message)
	{
		SteamIntegrationManager.OpenOverlayToUser(message.SteamId);
	}

	// Token: 0x06002E00 RID: 11776 RVA: 0x00077501 File Offset: 0x00075701
	private static void OnWorkshopOpenRequested(WorkshopOpenRequested message)
	{
		SteamIntegrationManager.OpenOverlayToWebPage("https://steamcommunity.com/app/2994020/workshop/");
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x00077510 File Offset: 0x00075710
	private static void OnWorkshopItemPageOpenRequested(WorkshopItemPageOpenRequested message)
	{
		string id = message.Id;
		SteamIntegrationManager.OpenOverlayToWebPage("https://steamcommunity.com/sharedfiles/filedetails/?id=" + id);
	}

	// Token: 0x06002E02 RID: 11778 RVA: 0x00077538 File Offset: 0x00075738
	private static void OnFriendInviteRequested(FriendInviteRequested message)
	{
		PlayerPartyData partyData = GlobalStateManager.PlayerState.PartyData;
		if (partyData == null || partyData.steamLobbyId == null || SteamPresenceAndLobbySync.IsFriendInviteCoolingDown(message.SteamId))
		{
			return;
		}
		SteamIntegrationManager.InviteToLobby(partyData.steamLobbyId, message.SteamId);
		SteamPresenceAndLobbySync.StartFriendInviteCooldown(message.SteamId);
	}

	// Token: 0x06002E03 RID: 11779 RVA: 0x0007758B File Offset: 0x0007578B
	private static void OnGameLobbyJoinRequested(GameLobbyJoinRequested message)
	{
		SteamIntegrationManager.JoinLobby(message.LobbyId);
	}

	// Token: 0x06002E04 RID: 11780 RVA: 0x00077599 File Offset: 0x00075799
	private static void OnPlayerAuthenticateResponded(PlayerAuthenticateResponded message)
	{
		if (message.Response.success)
		{
			SteamIntegrationManager.SetRichPresenceMainMenu();
		}
	}

	// Token: 0x06002E05 RID: 11781 RVA: 0x000775B0 File Offset: 0x000757B0
	private static void OnPlayerJoinPartyResponded(PlayerJoinPartyResponded message)
	{
		string steamLobbyId = message.Request.steamLobbyId;
		if (!message.Response.success)
		{
			EventManager.Trigger<PartyJoinFailed>(new PartyJoinFailed(message.Response.errorData.message));
			if (steamLobbyId != null)
			{
				SteamIntegrationManager.LeaveLobby(steamLobbyId);
			}
		}
	}

	// Token: 0x0400117A RID: 4474
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x0400117B RID: 4475
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, Tween> friendInviteCooldowns = new Dictionary<string, Tween>();
}
