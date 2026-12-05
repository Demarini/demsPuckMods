using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Steamworks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020004E7 RID: 1255
public static class SteamIntegrationManager
{
	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x00075EE8 File Offset: 0x000740E8
	public static bool IsOverlayEnabled
	{
		get
		{
			return SteamManager.IsInitialized && SteamUtils.IsOverlayEnabled();
		}
	}

	// Token: 0x06002DAA RID: 11690 RVA: 0x00075EF8 File Offset: 0x000740F8
	public static void Initialize()
	{
		SteamIntegrationManager.RegisterCallbacks();
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x00075EFF File Offset: 0x000740FF
	public static void Dispose()
	{
		SteamIntegrationManager.StopTicketForWebApi();
		SteamIntegrationManager.UnregisterCallbacks();
		SteamIntegrationManager.joinedLobbyIds.Clear();
		SteamIntegrationManager.DestroyAvatarTextures();
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x00075F1C File Offset: 0x0007411C
	private static void RegisterCallbacks()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamIntegrationManager.GetTicketForWebApiCallback = Callback<GetTicketForWebApiResponse_t>.Create(new Callback<GetTicketForWebApiResponse_t>.DispatchDelegate(SteamIntegrationManager.OnGetTicketForWebApiResponse));
		SteamIntegrationManager.MicroTxnAuthorizationResponse = Callback<MicroTxnAuthorizationResponse_t>.Create(new Callback<MicroTxnAuthorizationResponse_t>.DispatchDelegate(SteamIntegrationManager.OnMicroTxnAuthorizationResponse));
		SteamIntegrationManager.GameRichPresenceJoinRequested = Callback<GameRichPresenceJoinRequested_t>.Create(new Callback<GameRichPresenceJoinRequested_t>.DispatchDelegate(SteamIntegrationManager.OnGameRichPresenceJoinRequested));
		SteamIntegrationManager.NewUrlLaunchParameters = Callback<NewUrlLaunchParameters_t>.Create(new Callback<NewUrlLaunchParameters_t>.DispatchDelegate(SteamIntegrationManager.OnNewUrlLaunchParameters));
		SteamIntegrationManager.LobbyCreatedCallback = Callback<LobbyCreated_t>.Create(new Callback<LobbyCreated_t>.DispatchDelegate(SteamIntegrationManager.OnLobbyCreated));
		SteamIntegrationManager.LobbyEnterCallback = Callback<LobbyEnter_t>.Create(new Callback<LobbyEnter_t>.DispatchDelegate(SteamIntegrationManager.OnLobbyEntered));
		SteamIntegrationManager.LobbyChatUpdateCallback = Callback<LobbyChatUpdate_t>.Create(new Callback<LobbyChatUpdate_t>.DispatchDelegate(SteamIntegrationManager.OnLobbyChatUpdate));
		SteamIntegrationManager.GameLobbyJoinRequestedCallback = Callback<GameLobbyJoinRequested_t>.Create(new Callback<GameLobbyJoinRequested_t>.DispatchDelegate(SteamIntegrationManager.OnGameLobbyJoinRequested));
		SteamIntegrationManager.PersonaStateChangeCallback = Callback<PersonaStateChange_t>.Create(new Callback<PersonaStateChange_t>.DispatchDelegate(SteamIntegrationManager.OnPersonaStateChange));
	}

	// Token: 0x06002DAD RID: 11693 RVA: 0x00075FF8 File Offset: 0x000741F8
	private static void UnregisterCallbacks()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamIntegrationManager.GetTicketForWebApiCallback.Unregister();
		SteamIntegrationManager.MicroTxnAuthorizationResponse.Unregister();
		SteamIntegrationManager.GameRichPresenceJoinRequested.Unregister();
		SteamIntegrationManager.NewUrlLaunchParameters.Unregister();
		SteamIntegrationManager.LobbyCreatedCallback.Unregister();
		SteamIntegrationManager.LobbyEnterCallback.Unregister();
		SteamIntegrationManager.LobbyChatUpdateCallback.Unregister();
		SteamIntegrationManager.GameLobbyJoinRequestedCallback.Unregister();
		SteamIntegrationManager.PersonaStateChangeCallback.Unregister();
	}

	// Token: 0x06002DAE RID: 11694 RVA: 0x00076067 File Offset: 0x00074267
	public static void SetRichPresenceMainMenu()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamFriends.ClearRichPresence();
		SteamFriends.SetRichPresence("steam_display", "#Status_MainMenu");
		SteamFriends.SetRichPresence("status", "In the changing room");
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x00076098 File Offset: 0x00074298
	public static void SetRichPresenceSpectating(Server server, int playerCount)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamFriends.SetRichPresence("steam_player_group", string.Format("{0}:{1}", server.IpAddress, server.Port));
		SteamFriends.SetRichPresence("steam_player_group_size", string.Format("{0}", playerCount));
		SteamFriends.SetRichPresence("steam_display", "#Status_Spectating");
		SteamFriends.SetRichPresence("status", "Spectating");
		SteamFriends.SetRichPresence("connect", string.Format("+ipAddress {0} +port {1}", server.IpAddress, server.Port));
	}

	// Token: 0x06002DB0 RID: 11696 RVA: 0x00076140 File Offset: 0x00074340
	public static void SetRichPresencePlaying(Server server, int playerCount)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamFriends.SetRichPresence("steam_player_group", string.Format("{0}:{1}", server.IpAddress, server.Port));
		SteamFriends.SetRichPresence("steam_player_group_size", string.Format("{0}", playerCount));
		SteamFriends.SetRichPresence("steam_display", "#Status_Playing");
		SteamFriends.SetRichPresence("status", "Playing");
		SteamFriends.SetRichPresence("connect", string.Format("+ipAddress {0} +port {1}", server.IpAddress, server.Port));
	}

	// Token: 0x06002DB1 RID: 11697 RVA: 0x000761E8 File Offset: 0x000743E8
	public static void UpdateRichPresenceScore(bool show, int period, int blueScore, int redScore)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		string pchValue = show ? string.Format(" | P{0} {1} - {2}", period, blueScore, redScore) : " ";
		SteamFriends.SetRichPresence("score", pchValue);
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x00076230 File Offset: 0x00074430
	public static void UpdateRichPresenceRole(PlayerRole role)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		string pchValue = role.ToString().Replace("Attacker", "Skater");
		SteamFriends.SetRichPresence("role", pchValue);
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x00076270 File Offset: 0x00074470
	public static void UpdateRichPresenceTeam(PlayerTeam team)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		string pchValue = team.ToString().Replace("Blue", "Team Blue").Replace("Red", "Team Red");
		SteamFriends.SetRichPresence("team", pchValue);
	}

	// Token: 0x06002DB4 RID: 11700 RVA: 0x000762C0 File Offset: 0x000744C0
	public static void UpdateRichPresencePhase(GamePhase phase)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		string pchValue;
		if (phase == GamePhase.Warmup)
		{
			pchValue = "Warming up";
		}
		else
		{
			pchValue = "Playing";
		}
		SteamFriends.SetRichPresence("phase", pchValue);
	}

	// Token: 0x06002DB5 RID: 11701 RVA: 0x000762F3 File Offset: 0x000744F3
	public static void CreateLobby()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamIntegrationManager.Logger.Info("Creating lobby");
		SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 128);
	}

	// Token: 0x06002DB6 RID: 11702 RVA: 0x00076318 File Offset: 0x00074518
	public static void JoinLobby(string lobbyId)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		if (SteamIntegrationManager.IsInLobby(lobbyId))
		{
			return;
		}
		SteamIntegrationManager.Logger.Info("Joining lobby " + lobbyId);
		SteamMatchmaking.JoinLobby(new CSteamID(ulong.Parse(lobbyId)));
	}

	// Token: 0x06002DB7 RID: 11703 RVA: 0x00076354 File Offset: 0x00074554
	public static void LeaveLobby(string lobbyId)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		if (!SteamIntegrationManager.IsInLobby(lobbyId))
		{
			return;
		}
		SteamIntegrationManager.Logger.Info("Leaving lobby " + lobbyId);
		SteamMatchmaking.LeaveLobby(new CSteamID(ulong.Parse(lobbyId)));
		SteamIntegrationManager.joinedLobbyIds.Remove(lobbyId);
		EventManager.Trigger<LobbyLeft>(new LobbyLeft(lobbyId));
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x000763B0 File Offset: 0x000745B0
	private static void LeaveAllLobbies()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamIntegrationManager.Logger.Info("Leaving all lobbies");
		foreach (string lobbyId in SteamIntegrationManager.joinedLobbyIds.ToList<string>())
		{
			SteamIntegrationManager.LeaveLobby(lobbyId);
		}
	}

	// Token: 0x06002DB9 RID: 11705 RVA: 0x0007641C File Offset: 0x0007461C
	private static bool IsInLobby(string lobbyId)
	{
		return SteamIntegrationManager.joinedLobbyIds.Contains(lobbyId);
	}

	// Token: 0x06002DBA RID: 11706 RVA: 0x0007642C File Offset: 0x0007462C
	public static string GetSteamId()
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		return SteamUser.GetSteamID().ToString();
	}

	// Token: 0x06002DBB RID: 11707 RVA: 0x00076455 File Offset: 0x00074655
	public static void GetTicketForWebApi()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamIntegrationManager.RequestTicketForWebApi();
	}

	// Token: 0x06002DBC RID: 11708 RVA: 0x00076464 File Offset: 0x00074664
	public static void StopTicketForWebApi()
	{
		Tween tween = SteamIntegrationManager.ticketTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SteamIntegrationManager.ticketTween = null;
		SteamIntegrationManager.CancelTicket(ref SteamIntegrationManager.pendingTicketHandle);
	}

	// Token: 0x06002DBD RID: 11709 RVA: 0x00076488 File Offset: 0x00074688
	private static void RequestTicketForWebApi()
	{
		Tween tween = SteamIntegrationManager.ticketTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SteamIntegrationManager.ticketTween = null;
		if (!SteamUser.BLoggedOn())
		{
			SteamIntegrationManager.Logger.Warning("Steam client is not logged on to Steam servers, cannot fetch web API auth ticket");
			EventManager.Trigger<SteamAuthenticationStalled>();
			SteamIntegrationManager.ScheduleTicketRetry();
			return;
		}
		SteamIntegrationManager.CancelTicket(ref SteamIntegrationManager.pendingTicketHandle);
		SteamIntegrationManager.CancelTicket(ref SteamIntegrationManager.deliveredTicketHandle);
		SteamIntegrationManager.Logger.Info("Requesting web API auth ticket");
		EventManager.Trigger<SteamAuthenticationStarted>();
		SteamIntegrationManager.pendingTicketHandle = SteamUser.GetAuthTicketForWebApi("*");
		SteamIntegrationManager.ticketTween = DOVirtual.DelayedCall(10f, delegate
		{
			SteamIntegrationManager.Logger.Warning(string.Format("Web API auth ticket request did not respond within {0} s, retrying", 10f));
			EventManager.Trigger<SteamAuthenticationStalled>();
			SteamIntegrationManager.RequestTicketForWebApi();
		}, true);
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x00076533 File Offset: 0x00074733
	private static void ScheduleTicketRetry()
	{
		Tween tween = SteamIntegrationManager.ticketTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SteamIntegrationManager.ticketTween = DOVirtual.DelayedCall(3f, new TweenCallback(SteamIntegrationManager.RequestTicketForWebApi), true);
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x00076562 File Offset: 0x00074762
	private static void CancelTicket(ref HAuthTicket ticketHandle)
	{
		if (ticketHandle == HAuthTicket.Invalid)
		{
			return;
		}
		SteamUser.CancelAuthTicket(ticketHandle);
		ticketHandle = HAuthTicket.Invalid;
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x00076590 File Offset: 0x00074790
	public static void GetLaunchCommandLine()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		string text;
		SteamApps.GetLaunchCommandLine(out text, 256);
		string[] array = text.Split(" ", StringSplitOptions.None);
		if (array.Length != 0)
		{
			SteamIntegrationManager.Logger.Info(string.Format("GotLaunchCommandLine: {0} ({1})", text, array.Length));
			EventManager.Trigger<GotLaunchCommandLine>(new GotLaunchCommandLine(array));
		}
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x000765EC File Offset: 0x000747EC
	public static Texture2D GetAvatar(string steamId, AvatarSize size)
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		CSteamID steamIDFriend = new CSteamID(ulong.Parse(steamId));
		int num;
		switch (size)
		{
		case AvatarSize.Small:
			num = SteamFriends.GetSmallFriendAvatar(steamIDFriend);
			break;
		case AvatarSize.Medium:
			num = SteamFriends.GetMediumFriendAvatar(steamIDFriend);
			break;
		case AvatarSize.Large:
			num = SteamFriends.GetLargeFriendAvatar(steamIDFriend);
			break;
		default:
			num = SteamFriends.GetMediumFriendAvatar(steamIDFriend);
			break;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			return null;
		}
		Texture2D result;
		if (SteamIntegrationManager.avatarTextures.TryGetValue(num2, out result))
		{
			return result;
		}
		Texture2D texture2D = SteamIntegrationManager.CreateAvatarTexture(num2);
		if (texture2D != null)
		{
			SteamIntegrationManager.avatarTextures.Add(num2, texture2D);
		}
		return texture2D;
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x00076680 File Offset: 0x00074880
	private static Texture2D CreateAvatarTexture(int avatarHandle)
	{
		uint num;
		uint num2;
		SteamUtils.GetImageSize(avatarHandle, out num, out num2);
		byte[] array = new byte[num * num2 * 4U];
		bool imageRGBA = SteamUtils.GetImageRGBA(avatarHandle, array, array.Length);
		byte[] array2 = new byte[array.Length];
		int num3 = (int)(num * 4U);
		int num4 = 0;
		while ((long)num4 < (long)((ulong)num2))
		{
			Buffer.BlockCopy(array, num4 * num3, array2, (int)((num2 - 1U - (uint)num4) * (uint)num3), num3);
			num4++;
		}
		if (imageRGBA)
		{
			Texture2D texture2D = new Texture2D((int)num, (int)num2, TextureFormat.RGBA32, false);
			texture2D.LoadRawTextureData(array2);
			texture2D.Apply();
			return texture2D;
		}
		return null;
	}

	// Token: 0x06002DC3 RID: 11715 RVA: 0x00076704 File Offset: 0x00074904
	private static void DestroyAvatarTextures()
	{
		foreach (Texture2D obj in SteamIntegrationManager.avatarTextures.Values)
		{
			Object.Destroy(obj);
		}
		SteamIntegrationManager.avatarTextures.Clear();
	}

	// Token: 0x06002DC4 RID: 11716 RVA: 0x00076764 File Offset: 0x00074964
	public static string GetUsername(string steamId)
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		CSteamID csteamID = new CSteamID(ulong.Parse(steamId));
		if (csteamID == SteamUser.GetSteamID())
		{
			return SteamFriends.GetPersonaName();
		}
		return SteamFriends.GetFriendPersonaName(csteamID);
	}

	// Token: 0x06002DC5 RID: 11717 RVA: 0x000767A0 File Offset: 0x000749A0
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
			if (SteamIntegrationManager.IsFriendOnline(text) || includeOffline)
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06002DC6 RID: 11718 RVA: 0x00076808 File Offset: 0x00074A08
	private static string GetLobbyOwnerSteamId(string lobbyId)
	{
		if (!SteamManager.IsInitialized)
		{
			return null;
		}
		return SteamMatchmaking.GetLobbyOwner(new CSteamID(ulong.Parse(lobbyId))).ToString();
	}

	// Token: 0x06002DC7 RID: 11719 RVA: 0x0007683C File Offset: 0x00074A3C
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

	// Token: 0x06002DC8 RID: 11720 RVA: 0x000768A3 File Offset: 0x00074AA3
	public static bool IsFriend(string steamId)
	{
		return SteamManager.IsInitialized && SteamFriends.GetFriendRelationship(new CSteamID(ulong.Parse(steamId))) == EFriendRelationship.k_EFriendRelationshipFriend;
	}

	// Token: 0x06002DC9 RID: 11721 RVA: 0x000768C1 File Offset: 0x00074AC1
	public static bool IsFriendOnline(string steamId)
	{
		return SteamManager.IsInitialized && SteamFriends.GetFriendPersonaState(new CSteamID(ulong.Parse(steamId))) > EPersonaState.k_EPersonaStateOffline;
	}

	// Token: 0x06002DCA RID: 11722 RVA: 0x000768E0 File Offset: 0x00074AE0
	public static void InviteToLobby(string lobbyId, string invitedSteamId)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		CSteamID steamIDLobby = new CSteamID(ulong.Parse(lobbyId));
		CSteamID steamIDInvitee = new CSteamID(ulong.Parse(invitedSteamId));
		SteamMatchmaking.InviteUserToLobby(steamIDLobby, steamIDInvitee);
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x00076914 File Offset: 0x00074B14
	public static void OpenOverlayToUser(string steamId)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamFriends.ActivateGameOverlayToUser("steamID", new CSteamID(ulong.Parse(steamId)));
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x00076933 File Offset: 0x00074B33
	public static void OpenOverlayToWebPage(string url)
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamFriends.ActivateGameOverlayToWebPage(url, EActivateGameOverlayToWebPageMode.k_EActivateGameOverlayToWebPageMode_Default);
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x00076944 File Offset: 0x00074B44
	private static void OnGetTicketForWebApiResponse(GetTicketForWebApiResponse_t response)
	{
		Tween tween = SteamIntegrationManager.ticketTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SteamIntegrationManager.ticketTween = null;
		SteamIntegrationManager.deliveredTicketHandle = SteamIntegrationManager.pendingTicketHandle;
		SteamIntegrationManager.pendingTicketHandle = HAuthTicket.Invalid;
		if (response.m_eResult != EResult.k_EResultOK)
		{
			SteamIntegrationManager.Logger.Warning(string.Format("Web API auth ticket request failed ({0}), retrying", response.m_eResult));
			EventManager.Trigger<SteamAuthenticationStalled>();
			SteamIntegrationManager.ScheduleTicketRetry();
			return;
		}
		byte[] rgubTicket = response.m_rgubTicket;
		EventManager.Trigger<GetTicketForWebApiResponse>(new GetTicketForWebApiResponse(BitConverter.ToString(rgubTicket, 0, rgubTicket.Length).Replace("-", string.Empty)));
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x000769D9 File Offset: 0x00074BD9
	private static void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t response)
	{
		EventManager.Trigger<MicroTxnAuthorizationResponse>(new MicroTxnAuthorizationResponse(response.m_ulOrderID, Convert.ToBoolean(response.m_bAuthorized)));
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x000769F6 File Offset: 0x00074BF6
	private static void OnGameRichPresenceJoinRequested(GameRichPresenceJoinRequested_t response)
	{
		EventManager.Trigger<GameRichPresenceJoinRequested>(new GameRichPresenceJoinRequested(response.m_rgchConnect.Split(" ", StringSplitOptions.None)));
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x00076A14 File Offset: 0x00074C14
	private static void OnNewUrlLaunchParameters(NewUrlLaunchParameters_t response)
	{
		SteamIntegrationManager.GetLaunchCommandLine();
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x00076A1C File Offset: 0x00074C1C
	private static void OnLobbyCreated(LobbyCreated_t result)
	{
		if (result.m_eResult != EResult.k_EResultOK)
		{
			return;
		}
		string text = result.m_ulSteamIDLobby.ToString();
		SteamIntegrationManager.Logger.Info("Lobby " + text + " created");
		if (!SteamIntegrationManager.joinedLobbyIds.Contains(text))
		{
			SteamIntegrationManager.joinedLobbyIds.Add(text);
		}
		EventManager.Trigger<LobbyCreated>(new LobbyCreated(text));
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x00076A80 File Offset: 0x00074C80
	private static void OnLobbyEntered(LobbyEnter_t result)
	{
		string text = result.m_ulSteamIDLobby.ToString();
		SteamIntegrationManager.Logger.Info("Lobby " + text + " entered");
		if (!SteamIntegrationManager.joinedLobbyIds.Contains(text))
		{
			SteamIntegrationManager.joinedLobbyIds.Add(text);
		}
		EventManager.Trigger<LobbyEntered>(new LobbyEntered(text, SteamIntegrationManager.GetLobbyOwnerSteamId(text), SteamIntegrationManager.GetLobbyMemberSteamIds(text)));
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00076AE4 File Offset: 0x00074CE4
	private static void OnLobbyChatUpdate(LobbyChatUpdate_t result)
	{
		string text = result.m_ulSteamIDLobby.ToString();
		SteamIntegrationManager.Logger.Info("Lobby " + text + " updated");
		EventManager.Trigger<LobbyChatUpdate>(new LobbyChatUpdate(text, SteamIntegrationManager.GetLobbyOwnerSteamId(text), SteamIntegrationManager.GetLobbyMemberSteamIds(text)));
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x00076B30 File Offset: 0x00074D30
	private static void OnGameLobbyJoinRequested(GameLobbyJoinRequested_t result)
	{
		CSteamID steamIDLobby = result.m_steamIDLobby;
		string text = steamIDLobby.ToString();
		SteamIntegrationManager.Logger.Info("Lobby " + text + " join requested");
		EventManager.Trigger<GameLobbyJoinRequested>(new GameLobbyJoinRequested(text));
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00076B78 File Offset: 0x00074D78
	private static void OnPersonaStateChange(PersonaStateChange_t result)
	{
		string steamId = result.m_ulSteamID.ToString();
		if ((result.m_nChangeFlags & (EPersonaChange.k_EPersonaChangeName | EPersonaChange.k_EPersonaChangeStatus | EPersonaChange.k_EPersonaChangeAvatar | EPersonaChange.k_EPersonaChangeRelationshipChanged | EPersonaChange.k_EPersonaChangeNickname)) != (EPersonaChange)0)
		{
			EventManager.Trigger<PersonaStateChange>(new PersonaStateChange(steamId));
		}
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x00076BAB File Offset: 0x00074DAB
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		SteamIntegrationManager.joinedLobbyIds = new List<string>();
		SteamIntegrationManager.ticketTween = null;
		SteamIntegrationManager.pendingTicketHandle = HAuthTicket.Invalid;
		SteamIntegrationManager.deliveredTicketHandle = HAuthTicket.Invalid;
	}

	// Token: 0x0400115A RID: 4442
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SteamIntegrationManager");

	// Token: 0x0400115B RID: 4443
	[AutoStaticsCleanup]
	private static List<string> joinedLobbyIds = new List<string>();

	// Token: 0x0400115C RID: 4444
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<int, Texture2D> avatarTextures = new Dictionary<int, Texture2D>();

	// Token: 0x0400115D RID: 4445
	[AutoStaticsCleanup]
	private static Tween ticketTween;

	// Token: 0x0400115E RID: 4446
	[AutoStaticsCleanup]
	private static HAuthTicket pendingTicketHandle = HAuthTicket.Invalid;

	// Token: 0x0400115F RID: 4447
	[AutoStaticsCleanup]
	private static HAuthTicket deliveredTicketHandle = HAuthTicket.Invalid;

	// Token: 0x04001160 RID: 4448
	[NoAutoStaticsCleanup]
	private static Callback<GetTicketForWebApiResponse_t> GetTicketForWebApiCallback;

	// Token: 0x04001161 RID: 4449
	[NoAutoStaticsCleanup]
	private static Callback<MicroTxnAuthorizationResponse_t> MicroTxnAuthorizationResponse;

	// Token: 0x04001162 RID: 4450
	[NoAutoStaticsCleanup]
	private static Callback<GameRichPresenceJoinRequested_t> GameRichPresenceJoinRequested;

	// Token: 0x04001163 RID: 4451
	[NoAutoStaticsCleanup]
	private static Callback<NewUrlLaunchParameters_t> NewUrlLaunchParameters;

	// Token: 0x04001164 RID: 4452
	[NoAutoStaticsCleanup]
	private static Callback<LobbyCreated_t> LobbyCreatedCallback;

	// Token: 0x04001165 RID: 4453
	[NoAutoStaticsCleanup]
	private static Callback<LobbyEnter_t> LobbyEnterCallback;

	// Token: 0x04001166 RID: 4454
	[NoAutoStaticsCleanup]
	private static Callback<LobbyChatUpdate_t> LobbyChatUpdateCallback;

	// Token: 0x04001167 RID: 4455
	[NoAutoStaticsCleanup]
	private static Callback<GameLobbyJoinRequested_t> GameLobbyJoinRequestedCallback;

	// Token: 0x04001168 RID: 4456
	[NoAutoStaticsCleanup]
	private static Callback<PersonaStateChange_t> PersonaStateChangeCallback;

	// Token: 0x04001169 RID: 4457
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(SteamIntegrationManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "SteamIntegrationManager");
}
