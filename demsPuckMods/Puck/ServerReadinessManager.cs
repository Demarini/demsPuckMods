using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ServerReadinessManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ServerReadinessManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ServerConfig serverConfig;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static string[] requiredModIds = new string[0];

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly HashSet<string> failedModIds = new HashSet<string>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool modWaitTimedOut = false;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Tween progressPollTween;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Tween timeoutTween;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		serverConfig = null;
		requiredModIds = new string[0];
		failedModIds.Clear();
		modWaitTimedOut = false;
		progressPollTween = null;
		timeoutTween = null;
		Phase = ServerReadinessPhase.NotReady;
	}, "ServerReadinessManager");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static ServerReadinessPhase Phase { get; private set; } = ServerReadinessPhase.NotReady;

	public static bool IsOpen => Phase == ServerReadinessPhase.Open;

	public static void Initialize()
	{
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		eventListener.Subscribe<ModStateChanged>(OnModStateChanged);
		eventListener.Subscribe<ModEnableFailed>(OnModEnableFailed);
		eventListener.Subscribe<ServerAuthenticationPhaseChanged>(OnServerAuthenticationPhaseChanged);
		eventListener.Subscribe<LoadSceneEventCompleted>(OnLoadSceneEventCompleted);
	}

	public static void Dispose()
	{
		Reset();
		eventListener.Dispose();
	}

	private static void OnServerStarted(ServerStarted message)
	{
		BeginTracking(message.ServerConfig);
	}

	private static void OnServerStopped(ServerStopped message)
	{
		Reset();
	}

	private static void OnModStateChanged(ModStateChanged message)
	{
		if (Phase == ServerReadinessPhase.Starting)
		{
			Evaluate();
		}
	}

	private static void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		if (Phase == ServerReadinessPhase.Starting)
		{
			Evaluate();
		}
	}

	private static void OnLoadSceneEventCompleted(LoadSceneEventCompleted message)
	{
		if (message.IsInitialScene)
		{
			MarkOpen();
		}
	}

	private static void BeginTracking(ServerConfig config)
	{
		serverConfig = config;
		requiredModIds = config.EnabledModIds;
		modWaitTimedOut = false;
		SetPhase(ServerReadinessPhase.Starting);
		Logger.Info($"Waiting for backend authentication and {requiredModIds.Length} server mod(s) to download and enable");
		if (!Evaluate())
		{
			StartProgressPoll();
			StartTimeout();
		}
	}

	private static void OnModEnableFailed(ModEnableFailed message)
	{
		if (Phase == ServerReadinessPhase.Starting && Enumerable.Contains(requiredModIds, message.Mod.Id))
		{
			Logger.Error("Server mod " + message.Mod.Id + " failed to enable, running without it");
			failedModIds.Add(message.Mod.Id);
			Evaluate();
		}
	}

	private static bool Evaluate()
	{
		if (Phase == ServerReadinessPhase.Ready)
		{
			return true;
		}
		if (!IsAuthenticated())
		{
			return false;
		}
		if (modWaitTimedOut || requiredModIds.All(IsModResolved))
		{
			MarkReady();
			return true;
		}
		return false;
	}

	private static void Reset()
	{
		Stop();
		serverConfig = null;
		requiredModIds = new string[0];
		modWaitTimedOut = false;
		failedModIds.Clear();
		SetPhase(ServerReadinessPhase.NotReady);
	}

	private static bool IsAuthenticated()
	{
		return GlobalStateManager.ServerState.AuthenticationPhase == AuthenticationPhase.Authenticated;
	}

	private static bool IsModResolved(string modId)
	{
		if (!IsModReady(modId))
		{
			return failedModIds.Contains(modId);
		}
		return true;
	}

	private static bool IsModReady(string modId)
	{
		Mod modById = ModManager.GetModById(modId);
		if (modById != null && modById.IsReady)
		{
			return modById.IsEnabled;
		}
		return false;
	}

	private static void MarkReady()
	{
		if (Phase != ServerReadinessPhase.Ready)
		{
			Stop();
			Logger.Info("Backend authenticated and all server mods ready, loading level");
			SetPhase(ServerReadinessPhase.Ready);
			EventManager.Trigger(new Ready(serverConfig));
		}
	}

	private static void MarkOpen()
	{
		if (Phase == ServerReadinessPhase.Ready)
		{
			SetPhase(ServerReadinessPhase.Open);
			string arg = GlobalStateManager.ServerState.ServerData?.ipAddress ?? "0.0.0.0";
			ushort num = GlobalStateManager.ServerState.ServerData?.port ?? serverConfig.port;
			Logger.Info($"Puck {ApplicationManager.VersionName} is ready to accept clients on {arg}:{num}!");
		}
	}

	private static void SetPhase(ServerReadinessPhase phase)
	{
		if (Phase != phase)
		{
			ServerReadinessPhase phase2 = Phase;
			Phase = phase;
			EventManager.Trigger(new ReadinessChanged(phase2, phase));
		}
	}

	private static void Stop()
	{
		progressPollTween?.Kill();
		progressPollTween = null;
		timeoutTween?.Kill();
		timeoutTween = null;
	}

	private static void StartProgressPoll()
	{
		progressPollTween?.Kill();
		progressPollTween = TimeManager.Delay(2f, LogProgress, Clock.Real).SetLoops(-1);
	}

	private static void StartTimeout()
	{
		timeoutTween?.Kill();
		timeoutTween = TimeManager.Delay(ServerHostingTimings.Current.ModReadinessTimeoutSeconds, OnTimeout, Clock.Real);
	}

	private static void OnTimeout()
	{
		modWaitTimedOut = true;
		string[] value = requiredModIds.Where((string modId) => !IsModReady(modId)).ToArray();
		if (!IsAuthenticated())
		{
			Logger.Error(string.Format("Timed out after {0} s but the server is not authenticated with the backend, staying closed until it authenticates (pending mods: [{1}])", ServerHostingTimings.Current.ModReadinessTimeoutSeconds, string.Join(", ", value)));
			return;
		}
		Logger.Error(string.Format("Timed out after {0} s waiting for server mod(s) [{1}], accepting players anyway", ServerHostingTimings.Current.ModReadinessTimeoutSeconds, string.Join(", ", value)));
		MarkReady();
	}

	private static void LogProgress()
	{
		if (!IsAuthenticated())
		{
			Logger.Info("Waiting for backend authentication...");
		}
		int num = requiredModIds.Count(IsModReady);
		Logger.Info($"Server mods: {num}/{requiredModIds.Length} ready");
		string[] array = requiredModIds;
		foreach (string text in array)
		{
			if (!IsModReady(text))
			{
				if (SteamWorkshopManager.GetItemDownloadInfo(text, out var bytesDownloaded, out var bytesTotal) && bytesTotal != 0)
				{
					float num2 = (float)bytesDownloaded / 1048576f;
					float num3 = (float)bytesTotal / 1048576f;
					float num4 = (float)bytesDownloaded / (float)bytesTotal * 100f;
					Logger.Info($"Downloading {text}: {num4:0.0}% ({num2:0.0}/{num3:0.0} MB)");
				}
				else
				{
					Logger.Info("Downloading " + text + ": waiting for download to start");
				}
			}
		}
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		serverConfig = null;
		requiredModIds = new string[0];
		failedModIds.Clear();
		modWaitTimedOut = false;
		progressPollTween = null;
		timeoutTween = null;
		Phase = ServerReadinessPhase.NotReady;
	}
}
