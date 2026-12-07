using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Steamworks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class SteamIntegrationManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SteamIntegrationManager");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static List<string> joinedLobbyIds = new List<string>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<int, Texture2D> avatarTextures = new Dictionary<int, Texture2D>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Tween ticketTween;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static HAuthTicket pendingTicketHandle = HAuthTicket.Invalid;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static HAuthTicket deliveredTicketHandle = HAuthTicket.Invalid;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<GetTicketForWebApiResponse_t> GetTicketForWebApiCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<MicroTxnAuthorizationResponse_t> MicroTxnAuthorizationResponse;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<GameRichPresenceJoinRequested_t> GameRichPresenceJoinRequested;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<NewUrlLaunchParameters_t> NewUrlLaunchParameters;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<LobbyCreated_t> LobbyCreatedCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<LobbyEnter_t> LobbyEnterCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<LobbyChatUpdate_t> LobbyChatUpdateCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<GameLobbyJoinRequested_t> GameLobbyJoinRequestedCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<PersonaStateChange_t> PersonaStateChangeCallback;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		joinedLobbyIds = new List<string>();
		ticketTween = null;
		pendingTicketHandle = HAuthTicket.Invalid;
		deliveredTicketHandle = HAuthTicket.Invalid;
	}, "SteamIntegrationManager");

	public static bool IsOverlayEnabled
	{
		get
		{
			if (SteamManager.IsInitialized)
			{
				return SteamUtils.IsOverlayEnabled();
			}
			return false;
		}
	}

	public static void Initialize()
	{
		RegisterCallbacks();
	}

	public static void Dispose()
	{
		StopTicketForWebApi();
		UnregisterCallbacks();
		joinedLobbyIds.Clear();
		DestroyAvatarTextures();
	}

	private static void RegisterCallbacks()
	{
		if (SteamManager.IsInitialized)
		{
			GetTicketForWebApiCallback = Callback<GetTicketForWebApiResponse_t>.Create(OnGetTicketForWebApiResponse);
			MicroTxnAuthorizationResponse = Callback<MicroTxnAuthorizationResponse_t>.Create(OnMicroTxnAuthorizationResponse);
			GameRichPresenceJoinRequested = Callback<GameRichPresenceJoinRequested_t>.Create(OnGameRichPresenceJoinRequested);
			NewUrlLaunchParameters = Callback<NewUrlLaunchParameters_t>.Create(OnNewUrlLaunchParameters);
			LobbyCreatedCallback = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
			LobbyEnterCallback = Callback<LobbyEnter_t>.Create(OnLobbyEntered);
			LobbyChatUpdateCallback = Callback<LobbyChatUpdate_t>.Create(OnLobbyChatUpdate);
			GameLobbyJoinRequestedCallback = Callback<GameLobbyJoinRequested_t>.Create(OnGameLobbyJoinRequested);
			PersonaStateChangeCallback = Callback<PersonaStateChange_t>.Create(OnPersonaStateChange);
		}
	}

	private static void UnregisterCallbacks()
	{
		if (SteamManager.IsInitialized)
		{
			GetTicketForWebApiCallback.Unregister();
			MicroTxnAuthorizationResponse.Unregister();
			GameRichPresenceJoinRequested.Unregister();
			NewUrlLaunchParameters.Unregister();
			LobbyCreatedCallback.Unregister();
			LobbyEnterCallback.Unregister();
			LobbyChatUpdateCallback.Unregister();
			GameLobbyJoinRequestedCallback.Unregister();
			PersonaStateChangeCallback.Unregister();
		}
	}

	public static void SetRichPresenceMainMenu()
	{
		if (SteamManager.IsInitialized)
		{
			SteamFriends.ClearRichPresence();
			SteamFriends.SetRichPresence("steam_display", "#Status_MainMenu");
			SteamFriends.SetRichPresence("status", "In the changing room");
		}
	}

	public static void SetRichPresenceSpectating(Server server, int playerCount)
	{
		if (SteamManager.IsInitialized)
		{
			SteamFriends.SetRichPresence("steam_player_group", $"{server.IpAddress}:{server.Port}");
			SteamFriends.SetRichPresence("steam_player_group_size", $"{playerCount}");
			SteamFriends.SetRichPresence("steam_display", "#Status_Spectating");
			SteamFriends.SetRichPresence("status", "Spectating");
			SteamFriends.SetRichPresence("connect", $"+ipAddress {server.IpAddress} +port {server.Port}");
		}
	}

	public static void SetRichPresencePlaying(Server server, int playerCount)
	{
		if (SteamManager.IsInitialized)
		{
			SteamFriends.SetRichPresence("steam_player_group", $"{server.IpAddress}:{server.Port}");
			SteamFriends.SetRichPresence("steam_player_group_size", $"{playerCount}");
			SteamFriends.SetRichPresence("steam_display", "#Status_Playing");
			SteamFriends.SetRichPresence("status", "Playing");
			SteamFriends.SetRichPresence("connect", $"+ipAddress {server.IpAddress} +port {server.Port}");
		}
	}

	public static void UpdateRichPresenceScore(bool show, int period, int blueScore, int redScore)
	{
		if (SteamManager.IsInitialized)
		{
			string pchValue = (show ? $" | P{period} {blueScore} - {redScore}" : " ");
			SteamFriends.SetRichPresence("score", pchValue);
		}
	}

	public static void UpdateRichPresenceRole(PlayerRole role)
	{
		if (SteamManager.IsInitialized)
		{
			string pchValue = role.ToString().Replace("Attacker", "Skater");
			SteamFriends.SetRichPresence("role", pchValue);
		}
	}

	public static void UpdateRichPresenceTeam(PlayerTeam team)
	{
		if (SteamManager.IsInitialized)
		{
			string pchValue = team.ToString().Replace("Blue", "Team Blue").Replace("Red", "Team Red");
			SteamFriends.SetRichPresence("team", pchValue);
		}
	}

	public static void UpdateRichPresencePhase(GamePhase phase)
	{
		if (SteamManager.IsInitialized)
		{
			string pchValue = ((phase != GamePhase.Warmup) ? "Playing" : "Warming up");
			SteamFriends.SetRichPresence("phase", pchValue);
		}
	}

	public static void CreateLobby()
	{
		if (SteamManager.IsInitialized)
		{
			Logger.Info("Creating lobby");
			SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 128);
		}
	}

	public static void JoinLobby(string lobbyId)
	{
		if (SteamManager.IsInitialized && !IsInLobby(lobbyId))
		{
			Logger.Info("Joining lobby " + lobbyId);
			SteamMatchmaking.JoinLobby(new CSteamID(ulong.Parse(lobbyId)));
		}
	}

	public static void LeaveLobby(string lobbyId)
	{
		if (SteamManager.IsInitialized && IsInLobby(lobbyId))
		{
			Logger.Info("Leaving lobby " + lobbyId);
			SteamMatchmaking.LeaveLobby(new CSteamID(ulong.Parse(lobbyId)));
			joinedLobbyIds.Remove(lobbyId);
			EventManager.Trigger(new LobbyLeft(lobbyId));
		}
	}

	private static void LeaveAllLobbies()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		Logger.Info("Leaving all lobbies");
		foreach (string item in joinedLobbyIds.ToList())
		{
			LeaveLobby(item);
		}
	}

	private static bool IsInLobby(string lobbyId)
	{
		return joinedLobbyIds.Contains(lobbyId);
	}

	public static string GetSteamId()
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		return SteamUser.GetSteamID().ToString();
	}

	public static void GetTicketForWebApi()
	{
		if (SteamManager.IsInitialized)
		{
			RequestTicketForWebApi();
		}
	}

	public static void StopTicketForWebApi()
	{
		ticketTween?.Kill();
		ticketTween = null;
		CancelTicket(ref pendingTicketHandle);
	}

	private static void RequestTicketForWebApi()
	{
		ticketTween?.Kill();
		ticketTween = null;
		if (!SteamUser.BLoggedOn())
		{
			Logger.Warning("Steam client is not logged on to Steam servers, cannot fetch web API auth ticket");
			EventManager.Trigger<SteamAuthenticationStalled>();
			ScheduleTicketRetry();
			return;
		}
		CancelTicket(ref pendingTicketHandle);
		CancelTicket(ref deliveredTicketHandle);
		Logger.Info("Requesting web API auth ticket");
		EventManager.Trigger<SteamAuthenticationStarted>();
		pendingTicketHandle = SteamUser.GetAuthTicketForWebApi("*");
		float timeoutSeconds = SteamTimings.Current.WebApiTicketTimeoutSeconds;
		ticketTween = TimeManager.Delay(timeoutSeconds, delegate
		{
			Logger.Warning($"Web API auth ticket request did not respond within {timeoutSeconds} s, retrying");
			EventManager.Trigger<SteamAuthenticationStalled>();
			RequestTicketForWebApi();
		}, Clock.Real);
	}

	private static void ScheduleTicketRetry()
	{
		ticketTween?.Kill();
		ticketTween = TimeManager.Delay(SteamTimings.Current.WebApiTicketRetryDelaySeconds, RequestTicketForWebApi, Clock.Real);
	}

	private static void CancelTicket(ref HAuthTicket ticketHandle)
	{
		if (!(ticketHandle == HAuthTicket.Invalid))
		{
			SteamUser.CancelAuthTicket(ticketHandle);
			ticketHandle = HAuthTicket.Invalid;
		}
	}

	public static void GetLaunchCommandLine()
	{
		if (SteamManager.IsInitialized)
		{
			SteamApps.GetLaunchCommandLine(out var pszCommandLine, 256);
			string[] array = pszCommandLine.Split(" ");
			if (array.Length != 0)
			{
				Logger.Info($"GotLaunchCommandLine: {pszCommandLine} ({array.Length})");
				EventManager.Trigger(new GotLaunchCommandLine(array));
			}
		}
	}

	public static Texture2D GetAvatar(string steamId, AvatarSize size)
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		CSteamID steamIDFriend = new CSteamID(ulong.Parse(steamId));
		int num = size switch
		{
			AvatarSize.Small => SteamFriends.GetSmallFriendAvatar(steamIDFriend), 
			AvatarSize.Medium => SteamFriends.GetMediumFriendAvatar(steamIDFriend), 
			AvatarSize.Large => SteamFriends.GetLargeFriendAvatar(steamIDFriend), 
			_ => SteamFriends.GetMediumFriendAvatar(steamIDFriend), 
		};
		if (num <= 0)
		{
			return null;
		}
		if (avatarTextures.TryGetValue(num, out var value))
		{
			return value;
		}
		Texture2D texture2D = CreateAvatarTexture(num);
		if (texture2D != null)
		{
			avatarTextures.Add(num, texture2D);
		}
		return texture2D;
	}

	private static Texture2D CreateAvatarTexture(int avatarHandle)
	{
		SteamUtils.GetImageSize(avatarHandle, out var pnWidth, out var pnHeight);
		byte[] array = new byte[pnWidth * pnHeight * 4];
		bool imageRGBA = SteamUtils.GetImageRGBA(avatarHandle, array, array.Length);
		byte[] array2 = new byte[array.Length];
		int num = (int)(pnWidth * 4);
		for (int i = 0; i < pnHeight; i++)
		{
			Buffer.BlockCopy(array, i * num, array2, ((int)(pnHeight - 1) - i) * num, num);
		}
		if (imageRGBA)
		{
			Texture2D texture2D = new Texture2D((int)pnWidth, (int)pnHeight, TextureFormat.RGBA32, mipChain: false);
			texture2D.LoadRawTextureData(array2);
			texture2D.Apply();
			return texture2D;
		}
		return null;
	}

	private static void DestroyAvatarTextures()
	{
		foreach (Texture2D value in avatarTextures.Values)
		{
			UnityEngine.Object.Destroy(value);
		}
		avatarTextures.Clear();
	}

	public static string GetUsername(string steamId)
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		CSteamID cSteamID = new CSteamID(ulong.Parse(steamId));
		if (cSteamID == SteamUser.GetSteamID())
		{
			return SteamFriends.GetPersonaName();
		}
		return SteamFriends.GetFriendPersonaName(cSteamID);
	}

	public static string[] GetFriendSteamIds(bool includeOffline = false)
	{
		if (!SteamManager.IsInitialized)
		{
			return new string[0];
		}
		int friendCount = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);
		List<string> list = new List<string>();
		for (int i = 0; i < friendCount; i++)
		{
			string text = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagImmediate).ToString();
			if (IsFriendOnline(text) || includeOffline)
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	private static string GetLobbyOwnerSteamId(string lobbyId)
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		return SteamMatchmaking.GetLobbyOwner(new CSteamID(ulong.Parse(lobbyId))).ToString();
	}

	private static string[] GetLobbyMemberSteamIds(string lobbyId)
	{
		if (!SteamManager.IsInitialized)
		{
			return new string[0];
		}
		CSteamID steamIDLobby = new CSteamID(ulong.Parse(lobbyId));
		int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(steamIDLobby);
		List<string> list = new List<string>();
		for (int i = 0; i < numLobbyMembers; i++)
		{
			string item = SteamMatchmaking.GetLobbyMemberByIndex(steamIDLobby, i).ToString();
			list.Add(item);
		}
		return list.ToArray();
	}

	public static bool IsFriend(string steamId)
	{
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		return SteamFriends.GetFriendRelationship(new CSteamID(ulong.Parse(steamId))) == EFriendRelationship.k_EFriendRelationshipFriend;
	}

	public static bool IsFriendOnline(string steamId)
	{
		if (!SteamManager.IsInitialized)
		{
			return false;
		}
		return SteamFriends.GetFriendPersonaState(new CSteamID(ulong.Parse(steamId))) != EPersonaState.k_EPersonaStateOffline;
	}

	public static void InviteToLobby(string lobbyId, string invitedSteamId)
	{
		if (SteamManager.IsInitialized)
		{
			CSteamID steamIDLobby = new CSteamID(ulong.Parse(lobbyId));
			CSteamID steamIDInvitee = new CSteamID(ulong.Parse(invitedSteamId));
			SteamMatchmaking.InviteUserToLobby(steamIDLobby, steamIDInvitee);
		}
	}

	public static void OpenOverlayToUser(string steamId)
	{
		if (SteamManager.IsInitialized)
		{
			SteamFriends.ActivateGameOverlayToUser("steamID", new CSteamID(ulong.Parse(steamId)));
		}
	}

	public static void OpenOverlayToWebPage(string url)
	{
		if (SteamManager.IsInitialized)
		{
			SteamFriends.ActivateGameOverlayToWebPage(url);
		}
	}

	private static void OnGetTicketForWebApiResponse(GetTicketForWebApiResponse_t response)
	{
		ticketTween?.Kill();
		ticketTween = null;
		deliveredTicketHandle = pendingTicketHandle;
		pendingTicketHandle = HAuthTicket.Invalid;
		if (response.m_eResult != EResult.k_EResultOK)
		{
			Logger.Warning($"Web API auth ticket request failed ({response.m_eResult}), retrying");
			EventManager.Trigger<SteamAuthenticationStalled>();
			ScheduleTicketRetry();
		}
		else
		{
			byte[] rgubTicket = response.m_rgubTicket;
			EventManager.Trigger(new GetTicketForWebApiResponse(BitConverter.ToString(rgubTicket, 0, rgubTicket.Length).Replace("-", string.Empty)));
		}
	}

	private static void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t response)
	{
		EventManager.Trigger(new MicroTxnAuthorizationResponse(response.m_ulOrderID, Convert.ToBoolean(response.m_bAuthorized)));
	}

	private static void OnGameRichPresenceJoinRequested(GameRichPresenceJoinRequested_t response)
	{
		EventManager.Trigger(new GameRichPresenceJoinRequested(response.m_rgchConnect.Split(" ")));
	}

	private static void OnNewUrlLaunchParameters(NewUrlLaunchParameters_t response)
	{
		GetLaunchCommandLine();
	}

	private static void OnLobbyCreated(LobbyCreated_t result)
	{
		if (result.m_eResult == EResult.k_EResultOK)
		{
			string text = result.m_ulSteamIDLobby.ToString();
			Logger.Info("Lobby " + text + " created");
			if (!joinedLobbyIds.Contains(text))
			{
				joinedLobbyIds.Add(text);
			}
			EventManager.Trigger(new LobbyCreated(text));
		}
	}

	private static void OnLobbyEntered(LobbyEnter_t result)
	{
		string text = result.m_ulSteamIDLobby.ToString();
		Logger.Info("Lobby " + text + " entered");
		if (!joinedLobbyIds.Contains(text))
		{
			joinedLobbyIds.Add(text);
		}
		EventManager.Trigger(new LobbyEntered(text, GetLobbyOwnerSteamId(text), GetLobbyMemberSteamIds(text)));
	}

	private static void OnLobbyChatUpdate(LobbyChatUpdate_t result)
	{
		string text = result.m_ulSteamIDLobby.ToString();
		Logger.Info("Lobby " + text + " updated");
		EventManager.Trigger(new LobbyChatUpdate(text, GetLobbyOwnerSteamId(text), GetLobbyMemberSteamIds(text)));
	}

	private static void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t result)
	{
		CSteamID steamIDLobby = result.m_steamIDLobby;
		string text = steamIDLobby.ToString();
		Logger.Info("Lobby " + text + " join requested");
		EventManager.Trigger(new GameLobbyJoinRequested(text));
	}

	private static void OnPersonaStateChange(PersonaStateChange_t result)
	{
		string steamId = result.m_ulSteamID.ToString();
		if ((result.m_nChangeFlags & (EPersonaChange.k_EPersonaChangeName | EPersonaChange.k_EPersonaChangeStatus | EPersonaChange.k_EPersonaChangeAvatar | EPersonaChange.k_EPersonaChangeRelationshipChanged | EPersonaChange.k_EPersonaChangeNickname)) != 0)
		{
			EventManager.Trigger(new PersonaStateChange(steamId));
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		joinedLobbyIds = new List<string>();
		ticketTween = null;
		pendingTicketHandle = HAuthTicket.Invalid;
		deliveredTicketHandle = HAuthTicket.Invalid;
	}
}
