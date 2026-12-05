using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Humanizer;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020004EF RID: 1263
public static class SteamWebApiTicketCache
{
	// Token: 0x06002E1F RID: 11807 RVA: 0x000778CC File Offset: 0x00075ACC
	public static void Initialize()
	{
		SteamWebApiTicketCache.cachedTicket = SteamWebApiTicketCache.Load();
		SteamWebApiTicketCache.eventListener.Subscribe<BackendConnected>(new Action<BackendConnected>(SteamWebApiTicketCache.OnBackendConnected));
		SteamWebApiTicketCache.eventListener.Subscribe<BackendDisconnected>(new Action<BackendDisconnected>(SteamWebApiTicketCache.OnBackendDisconnected));
		SteamWebApiTicketCache.eventListener.Subscribe<GetTicketForWebApiResponse>(new Action<GetTicketForWebApiResponse>(SteamWebApiTicketCache.OnGetTicketForWebApiResponse));
		SteamWebApiTicketCache.eventListener.Subscribe<PlayerAuthenticateResponded>(new Action<PlayerAuthenticateResponded>(SteamWebApiTicketCache.OnPlayerAuthenticateResponded));
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x0007793B File Offset: 0x00075B3B
	public static void Dispose()
	{
		SteamWebApiTicketCache.eventListener.Dispose();
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x00077948 File Offset: 0x00075B48
	private static void OnBackendConnected(BackendConnected message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		if (SteamWebApiTicketCache.IsUsable(SteamWebApiTicketCache.cachedTicket, SteamIntegrationManager.GetSteamId()))
		{
			SteamWebApiTicketCache.Logger.Info("Using cached web API auth ticket (age " + SteamWebApiTicketCache.DescribeAge(SteamWebApiTicketCache.cachedTicket.Value) + ")");
			EventManager.Trigger<WebApiAuthTicketReady>(new WebApiAuthTicketReady(SteamWebApiTicketCache.cachedTicket.Value.Ticket));
			return;
		}
		SteamWebApiTicketCache.Discard();
		SteamIntegrationManager.GetTicketForWebApi();
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x000779BD File Offset: 0x00075BBD
	private static void OnBackendDisconnected(BackendDisconnected message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		SteamWebApiTicketCache.ticketReplacement.Reset();
		SteamIntegrationManager.StopTicketForWebApi();
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x000779D6 File Offset: 0x00075BD6
	private static void OnGetTicketForWebApiResponse(GetTicketForWebApiResponse message)
	{
		EventManager.Trigger<WebApiAuthTicketReady>(new WebApiAuthTicketReady(message.Ticket));
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x000779EC File Offset: 0x00075BEC
	private static void OnPlayerAuthenticateResponded(PlayerAuthenticateResponded message)
	{
		if (message.Response.success)
		{
			SteamWebApiTicketCache.StoreAcceptedTicket(message.Request.ticket);
			return;
		}
		if (message.Response.IsGameOutdated)
		{
			SteamWebApiTicketCache.Logger.Warning("Login refused because " + ApplicationManager.VersionName + " is outdated, not retrying");
			return;
		}
		if (message.Response.IsRefused)
		{
			string ticket = message.Request.ticket;
			BaseErrorResponseData errorData = message.Response.errorData;
			SteamWebApiTicketCache.ReplaceRejectedTicket(ticket, (errorData != null) ? errorData.message : null);
		}
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x00077A80 File Offset: 0x00075C80
	private static void StoreAcceptedTicket(string ticket)
	{
		SteamWebApiTicketCache.ticketReplacement.Reset();
		if (((SteamWebApiTicketCache.cachedTicket != null) ? SteamWebApiTicketCache.cachedTicket.GetValueOrDefault().Ticket : null) != ticket)
		{
			SteamWebApiTicketCache.Save(new CachedWebApiTicket(SteamIntegrationManager.GetSteamId(), ticket, TimeUtils.GetTimestamp()));
		}
		SteamWebApiTicketCache.Logger.Info("Web API auth ticket accepted (age " + SteamWebApiTicketCache.DescribeAge(SteamWebApiTicketCache.cachedTicket.Value) + ")");
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x00077AFC File Offset: 0x00075CFC
	private static void ReplaceRejectedTicket(string ticket, string reason)
	{
		if (((SteamWebApiTicketCache.cachedTicket != null) ? SteamWebApiTicketCache.cachedTicket.GetValueOrDefault().Ticket : null) == ticket)
		{
			SteamWebApiTicketCache.Logger.Warning("Cached web API auth ticket rejected after " + SteamWebApiTicketCache.DescribeAge(SteamWebApiTicketCache.cachedTicket.Value) + ": " + reason);
			SteamWebApiTicketCache.Discard();
			SteamIntegrationManager.GetTicketForWebApi();
			return;
		}
		float nextDelaySeconds = SteamWebApiTicketCache.ticketReplacement.NextDelaySeconds;
		SteamWebApiTicketCache.Logger.Warning(string.Format("Fresh web API auth ticket rejected ({0}), requesting another in {1} s", reason, nextDelaySeconds));
		EventManager.Trigger<WebApiAuthTicketReplacementScheduled>(new WebApiAuthTicketReplacementScheduled(reason, nextDelaySeconds));
		SteamWebApiTicketCache.ticketReplacement.Run(new Action(SteamIntegrationManager.GetTicketForWebApi));
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x00077BAB File Offset: 0x00075DAB
	private static string DescribeAge(CachedWebApiTicket ticket)
	{
		return ticket.Age.Humanize(2, CultureInfo.InvariantCulture, TimeUnit.Week, TimeUnit.Millisecond, ", ", false);
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x00077BC8 File Offset: 0x00075DC8
	private static bool IsUsable(CachedWebApiTicket? ticket, string steamId)
	{
		if (ticket == null || ticket.Value.SteamId != steamId)
		{
			return false;
		}
		TimeSpan age = ticket.Value.Age;
		return age >= TimeSpan.Zero && age.TotalHours < 168.0;
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x00077C28 File Offset: 0x00075E28
	private static void Save(CachedWebApiTicket ticket)
	{
		SteamWebApiTicketCache.cachedTicket = new CachedWebApiTicket?(ticket);
		SaveManager.SetString("steamWebApiTicket", JsonSerializer.Serialize<CachedWebApiTicket>(ticket, null));
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x00077C46 File Offset: 0x00075E46
	private static void Discard()
	{
		if (SteamWebApiTicketCache.cachedTicket == null)
		{
			return;
		}
		SteamWebApiTicketCache.cachedTicket = null;
		SaveManager.SetString("steamWebApiTicket", string.Empty);
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x00077C70 File Offset: 0x00075E70
	private static CachedWebApiTicket? Load()
	{
		string @string = SaveManager.GetString("steamWebApiTicket", string.Empty);
		CachedWebApiTicket? result;
		if (string.IsNullOrEmpty(@string))
		{
			result = null;
			return result;
		}
		try
		{
			result = new CachedWebApiTicket?(JsonSerializer.Deserialize<CachedWebApiTicket>(@string, null));
		}
		catch (JsonException ex)
		{
			SteamWebApiTicketCache.Logger.Warning("Ignoring unreadable cached web API auth ticket: " + ex.Message);
			result = null;
		}
		return result;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x00077CE8 File Offset: 0x00075EE8
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		SteamWebApiTicketCache.cachedTicket = null;
		SteamWebApiTicketCache.ticketReplacement = new Backoff(2f, 30f);
	}

	// Token: 0x04001180 RID: 4480
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SteamWebApiTicketCache");

	// Token: 0x04001181 RID: 4481
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04001182 RID: 4482
	private const string SaveKey = "steamWebApiTicket";

	// Token: 0x04001183 RID: 4483
	[AutoStaticsCleanup]
	private static CachedWebApiTicket? cachedTicket;

	// Token: 0x04001184 RID: 4484
	[AutoStaticsCleanup]
	private static Backoff ticketReplacement = new Backoff(2f, 30f);

	// Token: 0x04001185 RID: 4485
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(SteamWebApiTicketCache.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "SteamWebApiTicketCache");
}
