using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Humanizer;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class SteamWebApiTicketCache
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SteamWebApiTicketCache");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	private const string SaveKey = "steamWebApiTicket";

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static CachedWebApiTicket? cachedTicket;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Backoff ticketReplacement = new Backoff();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		cachedTicket = null;
		ticketReplacement = new Backoff();
	}, "SteamWebApiTicketCache");

	public static void Initialize()
	{
		cachedTicket = Load();
		eventListener.Subscribe<BackendConnected>(OnBackendConnected);
		eventListener.Subscribe<BackendDisconnected>(OnBackendDisconnected);
		eventListener.Subscribe<GetTicketForWebApiResponse>(OnGetTicketForWebApiResponse);
		eventListener.Subscribe<PlayerAuthenticateResponded>(OnPlayerAuthenticateResponded);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void OnBackendConnected(BackendConnected message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			if (IsUsable(cachedTicket, SteamIntegrationManager.GetSteamId()))
			{
				Logger.Info("Using cached web API auth ticket (age " + DescribeAge(cachedTicket.Value) + ")");
				EventManager.Trigger(new WebApiAuthTicketReady(cachedTicket.Value.Ticket));
			}
			else
			{
				Discard();
				SteamIntegrationManager.GetTicketForWebApi();
			}
		}
	}

	private static void OnBackendDisconnected(BackendDisconnected message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			ticketReplacement.Reset();
			SteamIntegrationManager.StopTicketForWebApi();
		}
	}

	private static void OnGetTicketForWebApiResponse(GetTicketForWebApiResponse message)
	{
		EventManager.Trigger(new WebApiAuthTicketReady(message.Ticket));
	}

	private static void OnPlayerAuthenticateResponded(PlayerAuthenticateResponded message)
	{
		if (message.Response.success)
		{
			StoreAcceptedTicket(message.Request.ticket);
		}
		else if (message.Response.IsGameOutdated)
		{
			Logger.Warning("Login refused because " + ApplicationManager.VersionName + " is outdated, not retrying");
		}
		else if (message.Response.IsRefused)
		{
			ReplaceRejectedTicket(message.Request.ticket, message.Response.errorData?.message);
		}
	}

	private static void StoreAcceptedTicket(string ticket)
	{
		ticketReplacement.Reset();
		if (cachedTicket?.Ticket != ticket)
		{
			Save(new CachedWebApiTicket(SteamIntegrationManager.GetSteamId(), ticket, TimeUtils.GetTimestamp()));
		}
		Logger.Info("Web API auth ticket accepted (age " + DescribeAge(cachedTicket.Value) + ")");
	}

	private static void ReplaceRejectedTicket(string ticket, string reason)
	{
		if (cachedTicket?.Ticket == ticket)
		{
			Logger.Warning("Cached web API auth ticket rejected after " + DescribeAge(cachedTicket.Value) + ": " + reason);
			Discard();
			SteamIntegrationManager.GetTicketForWebApi();
		}
		else
		{
			float nextDelaySeconds = ticketReplacement.GetNextDelaySeconds(SteamTimings.Current.WebApiTicketReplacement);
			Logger.Warning($"Fresh web API auth ticket rejected ({reason}), requesting another in {nextDelaySeconds} s");
			EventManager.Trigger(new WebApiAuthTicketReplacementScheduled(reason, nextDelaySeconds));
			ticketReplacement.Run(SteamIntegrationManager.GetTicketForWebApi, SteamTimings.Current.WebApiTicketReplacement);
		}
	}

	private static string DescribeAge(CachedWebApiTicket ticket)
	{
		return ticket.Age.Humanize(2, CultureInfo.InvariantCulture);
	}

	private static bool IsUsable(CachedWebApiTicket? ticket, string steamId)
	{
		if (!ticket.HasValue || ticket.Value.SteamId != steamId)
		{
			return false;
		}
		TimeSpan age = ticket.Value.Age;
		if (age >= TimeSpan.Zero)
		{
			return age.TotalHours < 168.0;
		}
		return false;
	}

	private static void Save(CachedWebApiTicket ticket)
	{
		cachedTicket = ticket;
		SaveManager.SetString("steamWebApiTicket", JsonSerializer.Serialize(ticket));
	}

	private static void Discard()
	{
		if (cachedTicket.HasValue)
		{
			cachedTicket = null;
			SaveManager.SetString("steamWebApiTicket", string.Empty);
		}
	}

	private static CachedWebApiTicket? Load()
	{
		string text = SaveManager.GetString("steamWebApiTicket", string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<CachedWebApiTicket>(text);
		}
		catch (JsonException ex)
		{
			Logger.Warning("Ignoring unreadable cached web API auth ticket: " + ex.Message);
			return null;
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		cachedTicket = null;
		ticketReplacement = new Backoff();
	}
}
