using System;
using System.Net;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Steamworks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class SteamManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SteamManager");

	private const float RunCallbackInterval = 1f / 30f;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<SteamServersConnected_t> steamServersConnectedCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<SteamServerConnectFailure_t> steamServerConnectFailureCallback;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static Callback<SteamServersDisconnected_t> steamServersDisconnectedCallback;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Tween callbackTween;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Tween steamInitializationRetryTween;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		callbackTween = null;
		steamInitializationRetryTween = null;
		InitializationAttempts = 0;
	}, "SteamManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static bool IsInitialized { get; private set; }

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static bool IsConnected { get; private set; }

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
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
		if (ApplicationManager.IsDedicatedGameServer)
		{
			IsInitialized = GameServer.Init(BitConverter.ToUInt32(IPAddress.Any.GetAddressBytes(), 0), 0, 0, EServerMode.eServerModeNoAuthentication, null);
		}
		else
		{
			IsInitialized = SteamAPI.Init();
		}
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
		}
		else
		{
			InitializationAttempts++;
			if (ApplicationManager.IsDedicatedGameServer)
			{
				Logger.Info($"Failed to initialize as game server (attempt {InitializationAttempts})");
			}
			else
			{
				Logger.Info($"Failed to initialize as client (attempt {InitializationAttempts})");
			}
			EventManager.Trigger(new SteamInitializationFailed(InitializationAttempts));
			steamInitializationRetryTween?.Kill();
			steamInitializationRetryTween = TimeManager.Delay(SteamTimings.Current.InitializationRetryDelaySeconds, delegate
			{
				Logger.Info("Retrying Steam initialization");
				InitializeSteam();
			}, Clock.Real);
		}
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
		if (!IsInitialized)
		{
			return;
		}
		callbackTween?.Kill();
		callbackTween = TimeManager.Delay(1f / 30f, delegate
		{
			if (ApplicationManager.IsDedicatedGameServer)
			{
				GameServer.RunCallbacks();
			}
			else
			{
				SteamAPI.RunCallbacks();
			}
			StartCallbackLoop();
		}, Clock.Real);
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
