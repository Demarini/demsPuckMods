using System;
using System.Net;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Steamworks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020004E9 RID: 1257
public static class SteamManager
{
	// Token: 0x170006F4 RID: 1780
	// (get) Token: 0x06002DDB RID: 11739 RVA: 0x00076C69 File Offset: 0x00074E69
	// (set) Token: 0x06002DDC RID: 11740 RVA: 0x00076C70 File Offset: 0x00074E70
	[NoAutoStaticsCleanup]
	public static bool IsInitialized { get; private set; }

	// Token: 0x170006F5 RID: 1781
	// (get) Token: 0x06002DDD RID: 11741 RVA: 0x00076C78 File Offset: 0x00074E78
	// (set) Token: 0x06002DDE RID: 11742 RVA: 0x00076C7F File Offset: 0x00074E7F
	[NoAutoStaticsCleanup]
	public static bool IsConnected { get; private set; }

	// Token: 0x170006F6 RID: 1782
	// (get) Token: 0x06002DDF RID: 11743 RVA: 0x00076C87 File Offset: 0x00074E87
	// (set) Token: 0x06002DE0 RID: 11744 RVA: 0x00076C8E File Offset: 0x00074E8E
	[AutoStaticsCleanup]
	public static int InitializationAttempts { get; private set; }

	// Token: 0x06002DE1 RID: 11745 RVA: 0x00076C96 File Offset: 0x00074E96
	public static void Initialize()
	{
		SteamManager.InitializeSteam();
	}

	// Token: 0x06002DE2 RID: 11746 RVA: 0x00076C9D File Offset: 0x00074E9D
	public static void Dispose()
	{
		if (SteamManager.IsConnected)
		{
			SteamManager.IsConnected = false;
			SteamManager.DisposeConnectedManagers();
		}
		SteamWorkshopManager.UnloadItems();
		SteamManager.DisposeSteam();
	}

	// Token: 0x06002DE3 RID: 11747 RVA: 0x00076CBB File Offset: 0x00074EBB
	private static void InitializeConnectedManagers()
	{
		SteamIntegrationManager.Initialize();
		SteamPresenceAndLobbySync.Initialize();
		SteamWebApiTicketCache.Initialize();
		SteamWorkshopManager.Initialize();
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x00076CD1 File Offset: 0x00074ED1
	private static void DisposeConnectedManagers()
	{
		SteamWorkshopManager.Dispose();
		SteamWebApiTicketCache.Dispose();
		SteamPresenceAndLobbySync.Dispose();
		SteamIntegrationManager.Dispose();
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x00076CE8 File Offset: 0x00074EE8
	private static void InitializeSteam()
	{
		if (SteamManager.IsInitialized)
		{
			return;
		}
		SteamManager.Logger.Info("Initializing Steam");
		EventManager.Trigger<SteamInitializationStarted>();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamManager.IsInitialized = GameServer.Init(BitConverter.ToUInt32(IPAddress.Any.GetAddressBytes(), 0), 0, 0, EServerMode.eServerModeNoAuthentication, null);
		}
		else
		{
			SteamManager.IsInitialized = SteamAPI.Init();
		}
		if (!SteamManager.IsInitialized)
		{
			SteamManager.InitializationAttempts++;
			if (ApplicationManager.IsDedicatedGameServer)
			{
				SteamManager.Logger.Info(string.Format("Failed to initialize as game server (attempt {0})", SteamManager.InitializationAttempts));
			}
			else
			{
				SteamManager.Logger.Info(string.Format("Failed to initialize as client (attempt {0})", SteamManager.InitializationAttempts));
			}
			EventManager.Trigger<SteamInitializationFailed>(new SteamInitializationFailed(SteamManager.InitializationAttempts));
			Tween tween = SteamManager.steamInitializationRetryTween;
			if (tween != null)
			{
				tween.Kill(false);
			}
			SteamManager.steamInitializationRetryTween = DOVirtual.DelayedCall(5f, delegate
			{
				SteamManager.Logger.Info("Retrying Steam initialization");
				SteamManager.InitializeSteam();
			}, true);
			return;
		}
		SteamManager.InitializationAttempts = 0;
		SteamManager.RegisterCallbacks();
		SteamManager.StartCallbackLoop();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamManager.Logger.Info("Initialized as game server");
			EventManager.Trigger<SteamInitialized>();
			SteamGameServer.LogOnAnonymous();
			return;
		}
		SteamManager.Logger.Info("Initialized as client");
		EventManager.Trigger<SteamInitialized>();
		SteamManager.OnSteamServersConnected(default(SteamServersConnected_t));
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00076E3D File Offset: 0x0007503D
	private static void DisposeSteam()
	{
		Tween tween = SteamManager.steamInitializationRetryTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamManager.StopCallbackLoop();
		SteamManager.UnregisterCallbacks();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			GameServer.Shutdown();
		}
		else
		{
			SteamAPI.Shutdown();
		}
		SteamManager.IsInitialized = false;
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00076E7C File Offset: 0x0007507C
	private static void RegisterCallbacks()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		if (ApplicationManager.IsDedicatedGameServer)
		{
			SteamManager.steamServersConnectedCallback = Callback<SteamServersConnected_t>.CreateGameServer(new Callback<SteamServersConnected_t>.DispatchDelegate(SteamManager.OnSteamServersConnected));
			SteamManager.steamServerConnectFailureCallback = Callback<SteamServerConnectFailure_t>.CreateGameServer(new Callback<SteamServerConnectFailure_t>.DispatchDelegate(SteamManager.OnSteamServerConnectFailure));
			SteamManager.steamServersDisconnectedCallback = Callback<SteamServersDisconnected_t>.CreateGameServer(new Callback<SteamServersDisconnected_t>.DispatchDelegate(SteamManager.OnSteamServersDisconnected));
			return;
		}
		SteamManager.steamServersConnectedCallback = Callback<SteamServersConnected_t>.Create(new Callback<SteamServersConnected_t>.DispatchDelegate(SteamManager.OnSteamServersConnected));
		SteamManager.steamServerConnectFailureCallback = Callback<SteamServerConnectFailure_t>.Create(new Callback<SteamServerConnectFailure_t>.DispatchDelegate(SteamManager.OnSteamServerConnectFailure));
		SteamManager.steamServersDisconnectedCallback = Callback<SteamServersDisconnected_t>.Create(new Callback<SteamServersDisconnected_t>.DispatchDelegate(SteamManager.OnSteamServersDisconnected));
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x00076F1D File Offset: 0x0007511D
	private static void UnregisterCallbacks()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		SteamManager.steamServersConnectedCallback.Unregister();
		SteamManager.steamServerConnectFailureCallback.Unregister();
		SteamManager.steamServersDisconnectedCallback.Unregister();
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x00076F48 File Offset: 0x00075148
	private static void StartCallbackLoop()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		Tween tween = SteamManager.callbackTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SteamManager.callbackTween = DOVirtual.DelayedCall(0.033333335f, delegate
		{
			if (ApplicationManager.IsDedicatedGameServer)
			{
				GameServer.RunCallbacks();
			}
			else
			{
				SteamAPI.RunCallbacks();
			}
			SteamManager.StartCallbackLoop();
		}, true);
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x00076F9D File Offset: 0x0007519D
	private static void StopCallbackLoop()
	{
		if (!SteamManager.IsInitialized)
		{
			return;
		}
		Tween tween = SteamManager.callbackTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		SteamManager.callbackTween = null;
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x00076FBE File Offset: 0x000751BE
	private static void OnSteamServersConnected(SteamServersConnected_t callback)
	{
		SteamManager.Logger.Info("Connected to Steam");
		SteamManager.InitializeConnectedManagers();
		SteamManager.IsConnected = true;
		EventManager.Trigger<SteamConnected>();
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x00076FDF File Offset: 0x000751DF
	private static void OnSteamServerConnectFailure(SteamServerConnectFailure_t callback)
	{
		SteamManager.Logger.Error(string.Format("Failed to connect to Steam: {0}", callback.m_eResult));
		EventManager.Trigger<SteamConnectionFailed>();
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x00077005 File Offset: 0x00075205
	private static void OnSteamServersDisconnected(SteamServersDisconnected_t callback)
	{
		SteamManager.Logger.Warning(string.Format("Disconnected from Steam: {0}", callback.m_eResult));
		SteamManager.IsConnected = false;
		SteamManager.DisposeConnectedManagers();
		EventManager.Trigger<SteamDisconnected>();
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x00077036 File Offset: 0x00075236
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		SteamManager.callbackTween = null;
		SteamManager.steamInitializationRetryTween = null;
		SteamManager.InitializationAttempts = 0;
	}

	// Token: 0x0400116C RID: 4460
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SteamManager");

	// Token: 0x0400116E RID: 4462
	private const float RunCallbackInterval = 0.033333335f;

	// Token: 0x04001170 RID: 4464
	[NoAutoStaticsCleanup]
	private static Callback<SteamServersConnected_t> steamServersConnectedCallback;

	// Token: 0x04001171 RID: 4465
	[NoAutoStaticsCleanup]
	private static Callback<SteamServerConnectFailure_t> steamServerConnectFailureCallback;

	// Token: 0x04001172 RID: 4466
	[NoAutoStaticsCleanup]
	private static Callback<SteamServersDisconnected_t> steamServersDisconnectedCallback;

	// Token: 0x04001173 RID: 4467
	[AutoStaticsCleanup]
	private static Tween callbackTween;

	// Token: 0x04001174 RID: 4468
	[AutoStaticsCleanup]
	private static Tween steamInitializationRetryTween;

	// Token: 0x04001176 RID: 4470
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(SteamManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "SteamManager");
}
