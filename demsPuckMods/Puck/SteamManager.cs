using System;
using System.Net;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Steamworks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class SteamManager
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SteamManager");

	private const float RunCallbackInterval = 1f / 30f;

	[NoAutoStaticsCleanup]
	private static Callback<SteamServersConnected_t> steamServersConnectedCallback;

	[NoAutoStaticsCleanup]
	private static Callback<SteamServerConnectFailure_t> steamServerConnectFailureCallback;

	[NoAutoStaticsCleanup]
	private static Callback<SteamServersDisconnected_t> steamServersDisconnectedCallback;

	[AutoStaticsCleanup]
	private static Tween callbackTween;

	[AutoStaticsCleanup]
	private static Tween steamInitializationRetryTween;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		callbackTween = null;
		steamInitializationRetryTween = null;
		InitializationAttempts = 0;
	}, "SteamManager");

	[NoAutoStaticsCleanup]
	public static bool IsInitialized { get; private set; }

	[NoAutoStaticsCleanup]
	public static bool IsConnected { get; private set; }

	[AutoStaticsCleanup]
	public static int InitializationAttempts { get; private set; }

	public static void Initialize()
	{
		InitializeSteam();
	}

	public static void Dispose()
	{
		if (IsConnected)
		{
			IsConnected = false;
			DisposeConnectedManagers();
		}
		SteamWorkshopManager.UnloadItems();
		DisposeSteam();
	}

	private static void InitializeConnectedManagers()
	{
		SteamIntegrationManager.Initialize();
		SteamPresenceAndLobbySync.Initialize();
		SteamWebApiTicketCache.Initialize();
		SteamWorkshopManager.Initialize();
	}

	private static void DisposeConnectedManagers()
	{
		SteamWorkshopManager.Dispose();
		SteamWebApiTicketCache.Dispose();
		SteamPresenceAndLobbySync.Dispose();
		SteamIntegrationManager.Dispose();
	}

	private static void InitializeSteam()
	{
		if (IsInitialized)
		{
			return;
		}
		Logger.Info("Initializing Steam");
		EventManager.Trigger<SteamInitializationStarted>();
		string OutSteamErrMsg;
		ESteamAPIInitResult eSteamAPIInitResult = (ApplicationManager.IsDedicatedGameServer ? GameServer.InitEx(BitConverter.ToUInt32(IPAddress.Any.GetAddressBytes(), 0), 0, 0, EServerMode.eServerModeNoAuthentication, null, out OutSteamErrMsg) : SteamAPI.InitEx(out OutSteamErrMsg));
		IsInitialized = eSteamAPIInitResult == ESteamAPIInitResult.k_ESteamAPIInitResult_OK;
		if (IsInitialized)
		{
			InitializationAttempts = 0;
			RegisterCallbacks();
			StartCallbackLoop();
			if (ApplicationManager.IsDedicatedGameServer)
			{
				Logger.Info("Initialized as game server");
				EventManager.Trigger<SteamInitialized>();
				SteamGameServer.LogOnAnonymous();
			}
			else
			{
				Logger.Info("Initialized as client");
				EventManager.Trigger<SteamInitialized>();
				OnSteamServersConnected(default(SteamServersConnected_t));
			}
			return;
		}
		InitializationAttempts++;
		string text = (ApplicationManager.IsDedicatedGameServer ? "game server" : "client");
		Logger.Warning($"Failed to initialize as {text} (attempt {InitializationAttempts}): {eSteamAPIInitResult} {OutSteamErrMsg}");
		EventManager.Trigger(new SteamInitializationFailed(InitializationAttempts));
		steamInitializationRetryTween?.Kill();
		steamInitializationRetryTween = TimeManager.Delay(SteamTimings.Current.InitializationRetryDelaySeconds, delegate
		{
			Logger.Info("Retrying Steam initialization");
			InitializeSteam();
		}, Clock.Real);
	}

	private static void DisposeSteam()
	{
		steamInitializationRetryTween?.Kill();
		if (IsInitialized)
		{
			StopCallbackLoop();
			UnregisterCallbacks();
			if (ApplicationManager.IsDedicatedGameServer)
			{
				GameServer.Shutdown();
			}
			else
			{
				SteamAPI.Shutdown();
			}
			IsInitialized = false;
		}
	}

	private static void RegisterCallbacks()
	{
		if (IsInitialized)
		{
			if (ApplicationManager.IsDedicatedGameServer)
			{
				steamServersConnectedCallback = Callback<SteamServersConnected_t>.CreateGameServer(OnSteamServersConnected);
				steamServerConnectFailureCallback = Callback<SteamServerConnectFailure_t>.CreateGameServer(OnSteamServerConnectFailure);
				steamServersDisconnectedCallback = Callback<SteamServersDisconnected_t>.CreateGameServer(OnSteamServersDisconnected);
			}
			else
			{
				steamServersConnectedCallback = Callback<SteamServersConnected_t>.Create(OnSteamServersConnected);
				steamServerConnectFailureCallback = Callback<SteamServerConnectFailure_t>.Create(OnSteamServerConnectFailure);
				steamServersDisconnectedCallback = Callback<SteamServersDisconnected_t>.Create(OnSteamServersDisconnected);
			}
		}
	}

	private static void UnregisterCallbacks()
	{
		if (IsInitialized)
		{
			steamServersConnectedCallback.Unregister();
			steamServerConnectFailureCallback.Unregister();
			steamServersDisconnectedCallback.Unregister();
		}
	}

	private static void StartCallbackLoop()
	{
		if (IsInitialized)
		{
			callbackTween?.Kill();
			callbackTween = TimeManager.Delay(1f / 30f, RunCallbacks, Clock.Real).SetLoops(-1);
		}
	}

	private static void RunCallbacks()
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			GameServer.RunCallbacks();
		}
		else
		{
			SteamAPI.RunCallbacks();
		}
	}

	private static void StopCallbackLoop()
	{
		if (IsInitialized)
		{
			callbackTween?.Kill();
			callbackTween = null;
		}
	}

	private static void OnSteamServersConnected(SteamServersConnected_t callback)
	{
		Logger.Info("Connected to Steam");
		InitializeConnectedManagers();
		IsConnected = true;
		EventManager.Trigger<SteamConnected>();
	}

	private static void OnSteamServerConnectFailure(SteamServerConnectFailure_t callback)
	{
		Logger.Error($"Failed to connect to Steam: {callback.m_eResult}");
		EventManager.Trigger<SteamConnectionFailed>();
	}

	private static void OnSteamServersDisconnected(SteamServersDisconnected_t callback)
	{
		Logger.Warning($"Disconnected from Steam: {callback.m_eResult}");
		IsConnected = false;
		DisposeConnectedManagers();
		EventManager.Trigger<SteamDisconnected>();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		callbackTween = null;
		steamInitializationRetryTween = null;
		InitializationAttempts = 0;
	}
}
