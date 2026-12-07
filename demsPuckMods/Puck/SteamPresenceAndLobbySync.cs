using System.Collections.Generic;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;

public static class SteamPresenceAndLobbySync
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<string, Tween> friendInviteCooldowns = new Dictionary<string, Tween>();

	public static void Initialize()
	{
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
		eventListener.Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		eventListener.Subscribe<ServerChanged>(OnServerChanged);
		eventListener.Subscribe<PlayerAuthenticateResponded>(OnPlayerAuthenticateResponded);
		eventListener.Subscribe<PlayerJoinPartyResponded>(OnPlayerJoinPartyResponded);
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		eventListener.Subscribe<PlayerPartyDataChanged>(OnPlayerPartyDataChanged);
		eventListener.Subscribe<PlayerProfileOpenRequested>(OnPlayerProfileOpenRequested);
		eventListener.Subscribe<WorkshopOpenRequested>(OnWorkshopOpenRequested);
		eventListener.Subscribe<WorkshopItemPageOpenRequested>(OnWorkshopItemPageOpenRequested);
		eventListener.Subscribe<FriendInviteRequested>(OnFriendInviteRequested);
		eventListener.Subscribe<GameLobbyJoinRequested>(OnGameLobbyJoinRequested);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
		foreach (Tween value in friendInviteCooldowns.Values)
		{
			value.Kill();
		}
		friendInviteCooldowns.Clear();
	}

	public static bool IsFriendInviteCoolingDown(string steamId)
	{
		return friendInviteCooldowns.ContainsKey(steamId);
	}

	private static void StartFriendInviteCooldown(string steamId)
	{
		friendInviteCooldowns[steamId] = TimeManager.Delay(SteamTimings.Current.FriendInviteCooldownSeconds, delegate
		{
			EndFriendInviteCooldown(steamId);
		}, Clock.Real);
		EventManager.Trigger(new FriendInviteCooldownChanged(steamId, OldIsCoolingDown: false, NewIsCoolingDown: true));
	}

	private static void EndFriendInviteCooldown(string steamId)
	{
		if (friendInviteCooldowns.Remove(steamId))
		{
			EventManager.Trigger(new FriendInviteCooldownChanged(steamId, OldIsCoolingDown: true, NewIsCoolingDown: false));
		}
	}

	private static void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			SteamIntegrationManager.UpdateRichPresencePhase(newGameState.Phase);
			SteamIntegrationManager.UpdateRichPresenceScore(newGameState.Phase != GamePhase.Warmup, newGameState.Period, newGameState.BlueScore, newGameState.RedScore);
		}
	}

	private static void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		Player player = message.Player;
		if (!ApplicationManager.IsDedicatedGameServer && player.IsLocalPlayer)
		{
			Server server = GlobalStateManager.Server;
			GameState gameState = GlobalStateManager.GameState;
			PlayerTeam team = player.Team;
			if ((uint)(team - 1) <= 1u)
			{
				SteamIntegrationManager.UpdateRichPresencePhase(gameState.Phase);
				SteamIntegrationManager.UpdateRichPresenceTeam(player.Team);
				SteamIntegrationManager.UpdateRichPresenceRole(player.Role);
				SteamIntegrationManager.UpdateRichPresenceScore(gameState.Phase != GamePhase.Warmup, gameState.Period, gameState.BlueScore, gameState.RedScore);
				SteamIntegrationManager.SetRichPresencePlaying(server, PlayerRegistry.GetPlayers().Count);
			}
			else
			{
				SteamIntegrationManager.UpdateRichPresenceScore(gameState.Phase != GamePhase.Warmup, gameState.Period, gameState.BlueScore, gameState.RedScore);
				SteamIntegrationManager.SetRichPresenceSpectating(server, PlayerRegistry.GetPlayers().Count);
			}
		}
	}

	private static void OnServerChanged(ServerChanged message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			SteamIntegrationManager.UpdateRichPresenceScore(show: false, 0, 0, 0);
			SteamIntegrationManager.SetRichPresenceSpectating(message.NewServer, 1);
		}
	}

	private static void OnClientStopped(ClientStopped message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			SteamIntegrationManager.SetRichPresenceMainMenu();
		}
	}

	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.OldPlayerData == null && message.NewPlayerData != null)
		{
			SteamIntegrationManager.GetLaunchCommandLine();
		}
	}

	private static void OnPlayerPartyDataChanged(PlayerPartyDataChanged message)
	{
		PlayerPartyData oldPlayerPartyData = message.OldPlayerPartyData;
		PlayerPartyData newPlayerPartyData = message.NewPlayerPartyData;
		bool num = oldPlayerPartyData != null;
		bool flag = newPlayerPartyData != null;
		bool flag2 = num && oldPlayerPartyData.steamLobbyId != null;
		bool flag3 = flag && newPlayerPartyData.steamLobbyId != null;
		bool flag4 = flag && newPlayerPartyData.ownerSteamId == GlobalStateManager.PlayerState.PlayerData.steamId;
		bool flag5 = oldPlayerPartyData?.steamLobbyId != newPlayerPartyData?.steamLobbyId;
		bool num2 = flag3 && flag5;
		bool num3 = flag2 && flag5;
		bool flag6 = flag && !flag3 && flag4;
		if (num3)
		{
			SteamIntegrationManager.LeaveLobby(oldPlayerPartyData.steamLobbyId);
		}
		if (flag6)
		{
			SteamIntegrationManager.CreateLobby();
		}
		if (num2)
		{
			SteamIntegrationManager.JoinLobby(newPlayerPartyData.steamLobbyId);
		}
	}

	private static void OnPlayerProfileOpenRequested(PlayerProfileOpenRequested message)
	{
		SteamIntegrationManager.OpenOverlayToUser(message.SteamId);
	}

	private static void OnWorkshopOpenRequested(WorkshopOpenRequested message)
	{
		SteamIntegrationManager.OpenOverlayToWebPage("https://steamcommunity.com/app/2994020/workshop/");
	}

	private static void OnWorkshopItemPageOpenRequested(WorkshopItemPageOpenRequested message)
	{
		string id = message.Id;
		SteamIntegrationManager.OpenOverlayToWebPage("https://steamcommunity.com/sharedfiles/filedetails/?id=" + id);
	}

	private static void OnFriendInviteRequested(FriendInviteRequested message)
	{
		PlayerPartyData partyData = GlobalStateManager.PlayerState.PartyData;
		if (partyData != null && partyData.steamLobbyId != null && !IsFriendInviteCoolingDown(message.SteamId))
		{
			SteamIntegrationManager.InviteToLobby(partyData.steamLobbyId, message.SteamId);
			StartFriendInviteCooldown(message.SteamId);
		}
	}

	private static void OnGameLobbyJoinRequested(GameLobbyJoinRequested message)
	{
		SteamIntegrationManager.JoinLobby(message.LobbyId);
	}

	private static void OnPlayerAuthenticateResponded(PlayerAuthenticateResponded message)
	{
		if (message.Response.success)
		{
			SteamIntegrationManager.SetRichPresenceMainMenu();
		}
	}

	private static void OnPlayerJoinPartyResponded(PlayerJoinPartyResponded message)
	{
		string steamLobbyId = message.Request.steamLobbyId;
		if (!message.Response.success)
		{
			EventManager.Trigger(new PartyJoinFailed(message.Response.errorData.message));
			if (steamLobbyId != null)
			{
				SteamIntegrationManager.LeaveLobby(steamLobbyId);
			}
		}
	}
}
