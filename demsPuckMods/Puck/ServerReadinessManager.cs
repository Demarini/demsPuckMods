using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200043A RID: 1082
public static class ServerReadinessManager
{
	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x06002580 RID: 9600 RVA: 0x00067590 File Offset: 0x00065790
	// (set) Token: 0x06002581 RID: 9601 RVA: 0x00067597 File Offset: 0x00065797
	[AutoStaticsCleanup]
	public static ServerReadinessPhase Phase { get; private set; } = ServerReadinessPhase.NotReady;

	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x06002582 RID: 9602 RVA: 0x0006759F File Offset: 0x0006579F
	public static bool IsOpen
	{
		get
		{
			return ServerReadinessManager.Phase == ServerReadinessPhase.Open;
		}
	}

	// Token: 0x06002583 RID: 9603 RVA: 0x000675AC File Offset: 0x000657AC
	public static void Initialize()
	{
		ServerReadinessManager.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(ServerReadinessManager.OnServerStarted));
		ServerReadinessManager.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(ServerReadinessManager.OnServerStopped));
		ServerReadinessManager.eventListener.Subscribe<ModStateChanged>(new Action<ModStateChanged>(ServerReadinessManager.OnModStateChanged));
		ServerReadinessManager.eventListener.Subscribe<ModEnableFailed>(new Action<ModEnableFailed>(ServerReadinessManager.OnModEnableFailed));
		ServerReadinessManager.eventListener.Subscribe<ServerAuthenticationPhaseChanged>(new Action<ServerAuthenticationPhaseChanged>(ServerReadinessManager.OnServerAuthenticationPhaseChanged));
		ServerReadinessManager.eventListener.Subscribe<LoadSceneEventCompleted>(new Action<LoadSceneEventCompleted>(ServerReadinessManager.OnLoadSceneEventCompleted));
	}

	// Token: 0x06002584 RID: 9604 RVA: 0x0006763D File Offset: 0x0006583D
	public static void Dispose()
	{
		ServerReadinessManager.Reset();
		ServerReadinessManager.eventListener.Dispose();
	}

	// Token: 0x06002585 RID: 9605 RVA: 0x0006764E File Offset: 0x0006584E
	private static void OnServerStarted(ServerStarted message)
	{
		ServerReadinessManager.BeginTracking(message.ServerConfig);
	}

	// Token: 0x06002586 RID: 9606 RVA: 0x0006765C File Offset: 0x0006585C
	private static void OnServerStopped(ServerStopped message)
	{
		ServerReadinessManager.Reset();
	}

	// Token: 0x06002587 RID: 9607 RVA: 0x00067663 File Offset: 0x00065863
	private static void OnModStateChanged(ModStateChanged message)
	{
		if (ServerReadinessManager.Phase != ServerReadinessPhase.Starting)
		{
			return;
		}
		ServerReadinessManager.Evaluate();
	}

	// Token: 0x06002588 RID: 9608 RVA: 0x00067663 File Offset: 0x00065863
	private static void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		if (ServerReadinessManager.Phase != ServerReadinessPhase.Starting)
		{
			return;
		}
		ServerReadinessManager.Evaluate();
	}

	// Token: 0x06002589 RID: 9609 RVA: 0x00067674 File Offset: 0x00065874
	private static void OnLoadSceneEventCompleted(LoadSceneEventCompleted message)
	{
		if (message.IsInitialScene)
		{
			ServerReadinessManager.MarkOpen();
		}
	}

	// Token: 0x0600258A RID: 9610 RVA: 0x00067684 File Offset: 0x00065884
	private static void BeginTracking(ServerConfig config)
	{
		ServerReadinessManager.serverConfig = config;
		ServerReadinessManager.requiredModIds = config.EnabledModIds;
		ServerReadinessManager.modWaitTimedOut = false;
		ServerReadinessManager.SetPhase(ServerReadinessPhase.Starting);
		ServerReadinessManager.Logger.Info(string.Format("Waiting for backend authentication and {0} server mod(s) to download and enable", ServerReadinessManager.requiredModIds.Length));
		if (ServerReadinessManager.Evaluate())
		{
			return;
		}
		ServerReadinessManager.StartProgressPoll();
		ServerReadinessManager.StartTimeout();
	}

	// Token: 0x0600258B RID: 9611 RVA: 0x000676E0 File Offset: 0x000658E0
	private static void OnModEnableFailed(ModEnableFailed message)
	{
		if (ServerReadinessManager.Phase != ServerReadinessPhase.Starting || !ServerReadinessManager.requiredModIds.Contains(message.Mod.Id))
		{
			return;
		}
		ServerReadinessManager.Logger.Error("Server mod " + message.Mod.Id + " failed to enable, running without it");
		ServerReadinessManager.failedModIds.Add(message.Mod.Id);
		ServerReadinessManager.Evaluate();
	}

	// Token: 0x0600258C RID: 9612 RVA: 0x00067750 File Offset: 0x00065950
	private static bool Evaluate()
	{
		if (ServerReadinessManager.Phase == ServerReadinessPhase.Ready)
		{
			return true;
		}
		if (!ServerReadinessManager.IsAuthenticated())
		{
			return false;
		}
		if (ServerReadinessManager.modWaitTimedOut || ServerReadinessManager.requiredModIds.All(new Func<string, bool>(ServerReadinessManager.IsModResolved)))
		{
			ServerReadinessManager.MarkReady();
			return true;
		}
		return false;
	}

	// Token: 0x0600258D RID: 9613 RVA: 0x0006778C File Offset: 0x0006598C
	private static void Reset()
	{
		ServerReadinessManager.Stop();
		ServerReadinessManager.serverConfig = null;
		ServerReadinessManager.requiredModIds = new string[0];
		ServerReadinessManager.modWaitTimedOut = false;
		ServerReadinessManager.failedModIds.Clear();
		ServerReadinessManager.SetPhase(ServerReadinessPhase.NotReady);
	}

	// Token: 0x0600258E RID: 9614 RVA: 0x000677BC File Offset: 0x000659BC
	private static bool IsAuthenticated()
	{
		return GlobalStateManager.ServerState.AuthenticationPhase == AuthenticationPhase.Authenticated;
	}

	// Token: 0x0600258F RID: 9615 RVA: 0x000677D9 File Offset: 0x000659D9
	private static bool IsModResolved(string modId)
	{
		return ServerReadinessManager.IsModReady(modId) || ServerReadinessManager.failedModIds.Contains(modId);
	}

	// Token: 0x06002590 RID: 9616 RVA: 0x000677F0 File Offset: 0x000659F0
	private static bool IsModReady(string modId)
	{
		Mod modById = ModManager.GetModById(modId);
		return modById != null && modById.IsReady && modById.IsEnabled;
	}

	// Token: 0x06002591 RID: 9617 RVA: 0x00067817 File Offset: 0x00065A17
	private static void MarkReady()
	{
		if (ServerReadinessManager.Phase == ServerReadinessPhase.Ready)
		{
			return;
		}
		ServerReadinessManager.Stop();
		ServerReadinessManager.Logger.Info("Backend authenticated and all server mods ready, loading level");
		ServerReadinessManager.SetPhase(ServerReadinessPhase.Ready);
		EventManager.Trigger<Ready>(new Ready(ServerReadinessManager.serverConfig));
	}

	// Token: 0x06002592 RID: 9618 RVA: 0x0006784C File Offset: 0x00065A4C
	private static void MarkOpen()
	{
		if (ServerReadinessManager.Phase != ServerReadinessPhase.Ready)
		{
			return;
		}
		ServerReadinessManager.SetPhase(ServerReadinessPhase.Open);
		ServerData serverData = GlobalStateManager.ServerState.ServerData;
		string arg = ((serverData != null) ? serverData.ipAddress : null) ?? "0.0.0.0";
		ServerData serverData2 = GlobalStateManager.ServerState.ServerData;
		ushort num = (serverData2 != null) ? serverData2.port : ServerReadinessManager.serverConfig.port;
		ServerReadinessManager.Logger.Info(string.Format("Puck {0} is ready to accept clients on {1}:{2}!", ApplicationManager.VersionName, arg, num));
	}

	// Token: 0x06002593 RID: 9619 RVA: 0x000678CE File Offset: 0x00065ACE
	private static void SetPhase(ServerReadinessPhase phase)
	{
		if (ServerReadinessManager.Phase == phase)
		{
			return;
		}
		ServerReadinessPhase phase2 = ServerReadinessManager.Phase;
		ServerReadinessManager.Phase = phase;
		EventManager.Trigger<ReadinessChanged>(new ReadinessChanged(phase2, phase));
	}

	// Token: 0x06002594 RID: 9620 RVA: 0x000678EF File Offset: 0x00065AEF
	private static void Stop()
	{
		Tween tween = ServerReadinessManager.progressPollTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		ServerReadinessManager.progressPollTween = null;
		Tween tween2 = ServerReadinessManager.timeoutTween;
		if (tween2 != null)
		{
			tween2.Kill(false);
		}
		ServerReadinessManager.timeoutTween = null;
	}

	// Token: 0x06002595 RID: 9621 RVA: 0x0006791F File Offset: 0x00065B1F
	private static void StartProgressPoll()
	{
		Tween tween = ServerReadinessManager.progressPollTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		ServerReadinessManager.progressPollTween = DOVirtual.DelayedCall(2f, new TweenCallback(ServerReadinessManager.LogProgress), true).SetLoops(-1);
	}

	// Token: 0x06002596 RID: 9622 RVA: 0x00067954 File Offset: 0x00065B54
	private static void StartTimeout()
	{
		Tween tween = ServerReadinessManager.timeoutTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		ServerReadinessManager.timeoutTween = DOVirtual.DelayedCall(300f, new TweenCallback(ServerReadinessManager.OnTimeout), true);
	}

	// Token: 0x06002597 RID: 9623 RVA: 0x00067984 File Offset: 0x00065B84
	private static void OnTimeout()
	{
		ServerReadinessManager.modWaitTimedOut = true;
		string[] value = (from modId in ServerReadinessManager.requiredModIds
		where !ServerReadinessManager.IsModReady(modId)
		select modId).ToArray<string>();
		if (!ServerReadinessManager.IsAuthenticated())
		{
			ServerReadinessManager.Logger.Error(string.Format("Timed out after {0} s but the server is not authenticated with the backend, staying closed until it authenticates (pending mods: [{1}])", 300f, string.Join(", ", value)));
			return;
		}
		ServerReadinessManager.Logger.Error(string.Format("Timed out after {0} s waiting for server mod(s) [{1}], accepting players anyway", 300f, string.Join(", ", value)));
		ServerReadinessManager.MarkReady();
	}

	// Token: 0x06002598 RID: 9624 RVA: 0x00067A28 File Offset: 0x00065C28
	private static void LogProgress()
	{
		if (!ServerReadinessManager.IsAuthenticated())
		{
			ServerReadinessManager.Logger.Info("Waiting for backend authentication...");
		}
		int num = ServerReadinessManager.requiredModIds.Count(new Func<string, bool>(ServerReadinessManager.IsModReady));
		ServerReadinessManager.Logger.Info(string.Format("Server mods: {0}/{1} ready", num, ServerReadinessManager.requiredModIds.Length));
		foreach (string text in ServerReadinessManager.requiredModIds)
		{
			if (!ServerReadinessManager.IsModReady(text))
			{
				ulong num2;
				ulong num3;
				if (SteamWorkshopManager.GetItemDownloadInfo(text, out num2, out num3) && num3 > 0UL)
				{
					float num4 = num2 / 1048576f;
					float num5 = num3 / 1048576f;
					float num6 = num2 / num3 * 100f;
					ServerReadinessManager.Logger.Info(string.Format("Downloading {0}: {1:0.0}% ({2:0.0}/{3:0.0} MB)", new object[]
					{
						text,
						num6,
						num4,
						num5
					}));
				}
				else
				{
					ServerReadinessManager.Logger.Info("Downloading " + text + ": waiting for download to start");
				}
			}
		}
	}

	// Token: 0x06002599 RID: 9625 RVA: 0x00067B44 File Offset: 0x00065D44
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		ServerReadinessManager.serverConfig = null;
		ServerReadinessManager.requiredModIds = new string[0];
		ServerReadinessManager.failedModIds.Clear();
		ServerReadinessManager.modWaitTimedOut = false;
		ServerReadinessManager.progressPollTween = null;
		ServerReadinessManager.timeoutTween = null;
		ServerReadinessManager.Phase = ServerReadinessPhase.NotReady;
	}

	// Token: 0x04000F85 RID: 3973
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ServerReadinessManager");

	// Token: 0x04000F86 RID: 3974
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F88 RID: 3976
	[AutoStaticsCleanup]
	private static ServerConfig serverConfig;

	// Token: 0x04000F89 RID: 3977
	[AutoStaticsCleanup]
	private static string[] requiredModIds = new string[0];

	// Token: 0x04000F8A RID: 3978
	[AutoStaticsCleanup]
	private static readonly HashSet<string> failedModIds = new HashSet<string>();

	// Token: 0x04000F8B RID: 3979
	[AutoStaticsCleanup]
	private static bool modWaitTimedOut = false;

	// Token: 0x04000F8C RID: 3980
	[AutoStaticsCleanup]
	private static Tween progressPollTween;

	// Token: 0x04000F8D RID: 3981
	[AutoStaticsCleanup]
	private static Tween timeoutTween;

	// Token: 0x04000F8E RID: 3982
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(ServerReadinessManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "ServerReadinessManager");
}
