using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.Multiplayer;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Token: 0x02000013 RID: 19
public static class ApplicationManager
{
	// Token: 0x17000010 RID: 16
	// (get) Token: 0x06000072 RID: 114 RVA: 0x00002D81 File Offset: 0x00000F81
	public static bool IsDedicatedGameServer
	{
		get
		{
			return MultiplayerRolesManager.ActiveMultiplayerRoleMask == MultiplayerRoleFlags.Server;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x06000073 RID: 115 RVA: 0x00002D8B File Offset: 0x00000F8B
	public static ushort Version
	{
		get
		{
			return VersionUtils.GetCompatibilityVersion(Application.version);
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000074 RID: 116 RVA: 0x00002D97 File Offset: 0x00000F97
	public static string VersionName
	{
		get
		{
			return "B" + Application.version;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000075 RID: 117 RVA: 0x00002DA8 File Offset: 0x00000FA8
	// (set) Token: 0x06000076 RID: 118 RVA: 0x00002DB0 File Offset: 0x00000FB0
	public static bool IsDisplayChangeInProgress
	{
		get
		{
			return ApplicationManager.isDisplayChangeInProgress;
		}
		private set
		{
			if (ApplicationManager.isDisplayChangeInProgress == value)
			{
				return;
			}
			bool oldIsDisplayChangeInProgress = ApplicationManager.isDisplayChangeInProgress;
			ApplicationManager.isDisplayChangeInProgress = value;
			ApplicationManager.Logger.Info(string.Format("Display change in progress: {0}", ApplicationManager.isDisplayChangeInProgress));
			EventManager.Trigger<IsDisplayChangeInProgressChanged>(new IsDisplayChangeInProgressChanged(oldIsDisplayChangeInProgress, ApplicationManager.isDisplayChangeInProgress));
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000077 RID: 119 RVA: 0x00002DFE File Offset: 0x00000FFE
	// (set) Token: 0x06000078 RID: 120 RVA: 0x00002E05 File Offset: 0x00001005
	[AutoStaticsCleanup]
	public static ApplicationDiagnostics? LatestApplicationDiagnostics { get; private set; }

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000079 RID: 121 RVA: 0x00002E0D File Offset: 0x0000100D
	private static float DiagnosticsInterval
	{
		get
		{
			if (!ApplicationManager.IsDedicatedGameServer)
			{
				return 1f;
			}
			return 0f;
		}
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00002E24 File Offset: 0x00001024
	public static void Initialize()
	{
		ApplicationManager.LatestApplicationDiagnostics = null;
		ApplicationManager.lastGcCollectionCount = GC.CollectionCount(0);
		ApplicationManager.eventListener.Subscribe<FullScreenModeChanged>(new Action<FullScreenModeChanged>(ApplicationManager.OnFullScreenModeChanged));
		ApplicationManager.eventListener.Subscribe<DisplayIndexChanged>(new Action<DisplayIndexChanged>(ApplicationManager.OnDisplayIndexChanged));
		ApplicationManager.eventListener.Subscribe<ResolutionIndexChanged>(new Action<ResolutionIndexChanged>(ApplicationManager.OnResolutionIndexChanged));
		ApplicationManager.eventListener.Subscribe<VSyncChanged>(new Action<VSyncChanged>(ApplicationManager.OnVSyncChanged));
		ApplicationManager.eventListener.Subscribe<FpsLimitChanged>(new Action<FpsLimitChanged>(ApplicationManager.OnFpsLimitChanged));
		ApplicationManager.eventListener.Subscribe<QualityChanged>(new Action<QualityChanged>(ApplicationManager.OnQualityChanged));
		ApplicationManager.eventListener.Subscribe<ShadowQualityChanged>(new Action<ShadowQualityChanged>(ApplicationManager.OnShadowQualityChanged));
		ApplicationManager.eventListener.Subscribe<UIStateChanged>(new Action<UIStateChanged>(ApplicationManager.OnUIStateChanged));
		ApplicationManager.eventListener.Subscribe<DiscordOpenRequested>(new Action<DiscordOpenRequested>(ApplicationManager.OnDiscordOpenRequested));
		ApplicationManager.eventListener.Subscribe<PatreonOpenRequested>(new Action<PatreonOpenRequested>(ApplicationManager.OnPatreonOpenRequested));
		ApplicationManager.eventListener.Subscribe<ExternalLinkOpenRequested>(new Action<ExternalLinkOpenRequested>(ApplicationManager.OnExternalLinkOpenRequested));
		ApplicationManager.eventListener.Subscribe<GameExitRequested>(new Action<GameExitRequested>(ApplicationManager.OnGameExitRequested));
		ApplicationManager.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(ApplicationManager.OnServerStarted));
		ApplicationManager.InitializeAsync();
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00002F70 File Offset: 0x00001170
	public static void Dispose()
	{
		ApplicationManager.DisposeListeners();
		MemoryCounters memoryCounters = ApplicationManager.memoryCounters;
		if (memoryCounters != null)
		{
			memoryCounters.Dispose();
		}
		ApplicationManager.memoryCounters = null;
		ApplicationManager.LatestApplicationDiagnostics = null;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00002FA8 File Offset: 0x000011A8
	private static Task InitializeAsync()
	{
		ApplicationManager.<InitializeAsync>d__32 <InitializeAsync>d__;
		<InitializeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<InitializeAsync>d__.<>1__state = -1;
		<InitializeAsync>d__.<>t__builder.Start<ApplicationManager.<InitializeAsync>d__32>(ref <InitializeAsync>d__);
		return <InitializeAsync>d__.<>t__builder.Task;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00002FE3 File Offset: 0x000011E3
	private static void DisposeListeners()
	{
		ApplicationManager.eventListener.Dispose();
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00002FEF File Offset: 0x000011EF
	private static void OnFullScreenModeChanged(FullScreenModeChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.SetResolution(SettingsManager.ResolutionIndex, message.NewValue);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x0000300C File Offset: 0x0000120C
	private static void OnDisplayIndexChanged(DisplayIndexChanged message)
	{
		ApplicationManager.<OnDisplayIndexChanged>d__35 <OnDisplayIndexChanged>d__;
		<OnDisplayIndexChanged>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<OnDisplayIndexChanged>d__.message = message;
		<OnDisplayIndexChanged>d__.<>1__state = -1;
		<OnDisplayIndexChanged>d__.<>t__builder.Start<ApplicationManager.<OnDisplayIndexChanged>d__35>(ref <OnDisplayIndexChanged>d__);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00003043 File Offset: 0x00001243
	private static int GetHighestResolutionIndex()
	{
		return SettingsUtils.GetResolutions().Count - 1;
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00003051 File Offset: 0x00001251
	private static void SelectResolution(int index)
	{
		if (SettingsManager.ResolutionIndex == index)
		{
			ApplicationManager.SetResolution(index, SettingsManager.FullScreenMode);
			return;
		}
		EventManager.Trigger<SettingsResolutionChangeRequested>(new SettingsResolutionChangeRequested(index));
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00003072 File Offset: 0x00001272
	private static void OnResolutionIndexChanged(ResolutionIndexChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.SetResolution(message.NewValue, SettingsManager.FullScreenMode);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x0000308D File Offset: 0x0000128D
	private static void OnVSyncChanged(VSyncChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.SetVSync(message.NewValue);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000030A3 File Offset: 0x000012A3
	private static void OnFpsLimitChanged(FpsLimitChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.ApplyFpsLimit(message.NewValue);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x000030B9 File Offset: 0x000012B9
	private static void OnQualityChanged(QualityChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.SetQuality(message.NewValue);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000030CF File Offset: 0x000012CF
	private static void OnShadowQualityChanged(ShadowQualityChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.SetShadowQuality(message.NewValue);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000030E8 File Offset: 0x000012E8
	private static void OnUIStateChanged(UIStateChanged message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ApplicationManager.SetMouseVisibility(message.NewUIState.IsMouseRequired);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00003111 File Offset: 0x00001311
	private static void OnDiscordOpenRequested(DiscordOpenRequested message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		Application.OpenURL("https://discord.gg/AZDBj6XsGg");
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00003125 File Offset: 0x00001325
	private static void OnPatreonOpenRequested(PatreonOpenRequested message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		Application.OpenURL("https://www.patreon.com/c/PuckGame");
	}

	// Token: 0x0600008A RID: 138 RVA: 0x0000313C File Offset: 0x0000133C
	private static void OnExternalLinkOpenRequested(ExternalLinkOpenRequested message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		string link = message.Link;
		if (!UrlUtils.IsWebUrl(link))
		{
			ApplicationManager.Logger.Warning("Refusing to open music player link " + link + ", only http and https are allowed");
			return;
		}
		Application.OpenURL(link);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00003182 File Offset: 0x00001382
	private static void OnGameExitRequested(GameExitRequested message)
	{
		Application.Quit();
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00003189 File Offset: 0x00001389
	private static void OnServerStarted(ServerStarted message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			ApplicationManager.SetTargetFrameRate(message.ServerConfig.tickRate);
		}
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000031A4 File Offset: 0x000013A4
	public static void Update(float deltaTime)
	{
		float diagnosticsInterval = ApplicationManager.DiagnosticsInterval;
		if (diagnosticsInterval <= 0f)
		{
			return;
		}
		if (ApplicationManager.memoryCounters == null)
		{
			ApplicationManager.memoryCounters = new MemoryCounters();
		}
		ApplicationManager.RecordFrame(deltaTime);
		ApplicationManager.diagnosticsTime += deltaTime;
		if (ApplicationManager.diagnosticsTime < diagnosticsInterval)
		{
			return;
		}
		ApplicationManager.TakeDiagnostics();
	}

	// Token: 0x0600008E RID: 142 RVA: 0x000031F1 File Offset: 0x000013F1
	private static void RecordFrame(float frameTime)
	{
		if (frameTime <= 0f)
		{
			return;
		}
		ApplicationManager.frameTimeHistogram.Add(frameTime);
		ApplicationManager.RecordGcCollections(frameTime);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00003210 File Offset: 0x00001410
	private static void RecordGcCollections(float frameTime)
	{
		int num = GC.CollectionCount(0);
		bool flag = num != ApplicationManager.lastGcCollectionCount;
		if (flag || ApplicationManager.isAfterGcCollection)
		{
			ApplicationManager.maxFrameTimeNearGc = Math.Max(ApplicationManager.maxFrameTimeNearGc, (double)frameTime);
		}
		ApplicationManager.gcCollectionCount += num - ApplicationManager.lastGcCollectionCount;
		ApplicationManager.lastGcCollectionCount = num;
		ApplicationManager.isAfterGcCollection = flag;
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00003267 File Offset: 0x00001467
	private static void TakeDiagnostics()
	{
		ApplicationManager.TriggerDiagnosticsEvent(ApplicationManager.GetApplicationDiagnostics());
		ApplicationManager.diagnosticsTime = 0f;
		ApplicationManager.frameTimeHistogram.Reset();
		ApplicationManager.gcCollectionCount = 0;
		ApplicationManager.maxFrameTimeNearGc = 0.0;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0000329C File Offset: 0x0000149C
	private static ApplicationDiagnostics GetApplicationDiagnostics()
	{
		NetworkManager singleton = NetworkManager.Singleton;
		return new ApplicationDiagnostics
		{
			Uptime = Time.realtimeSinceStartup,
			WindowTime = ApplicationManager.diagnosticsTime,
			FrameCount = ApplicationManager.frameTimeHistogram.Count,
			AverageFrameTime = ApplicationManager.frameTimeHistogram.Average,
			P95FrameTime = ApplicationManager.frameTimeHistogram.GetPercentile(0.95),
			MaxFrameTime = ApplicationManager.frameTimeHistogram.Max,
			GcCollectionCount = ApplicationManager.gcCollectionCount,
			MaxFrameTimeNearGc = ApplicationManager.maxFrameTimeNearGc,
			GcUsedBytes = ApplicationManager.memoryCounters.GcUsedBytes,
			GcReservedBytes = ApplicationManager.memoryCounters.GcReservedBytes,
			TotalUsedBytes = ApplicationManager.memoryCounters.TotalUsedBytes,
			SystemUsedBytes = ApplicationManager.memoryCounters.SystemUsedBytes,
			ListenerCount = EventManager.ListenerCount,
			NetworkObjectCount = ((singleton && singleton.SpawnManager != null) ? singleton.SpawnManager.SpawnedObjectsList.Count : 0),
			PlayerCount = PlayerRegistry.GetPlayers(false).Count
		};
	}

	// Token: 0x06000092 RID: 146 RVA: 0x000033C1 File Offset: 0x000015C1
	private static void TriggerDiagnosticsEvent(ApplicationDiagnostics applicationDiagnostics)
	{
		ApplicationManager.LatestApplicationDiagnostics = new ApplicationDiagnostics?(applicationDiagnostics);
		if (!EventManager.HasListeners<ApplicationDiagnosticsSampled>())
		{
			return;
		}
		EventManager.Trigger<ApplicationDiagnosticsSampled>(new ApplicationDiagnosticsSampled(applicationDiagnostics));
	}

	// Token: 0x06000093 RID: 147 RVA: 0x000033E4 File Offset: 0x000015E4
	private static Task SetDisplay(int index)
	{
		ApplicationManager.<SetDisplay>d__55 <SetDisplay>d__;
		<SetDisplay>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<SetDisplay>d__.index = index;
		<SetDisplay>d__.<>1__state = -1;
		<SetDisplay>d__.<>t__builder.Start<ApplicationManager.<SetDisplay>d__55>(ref <SetDisplay>d__);
		return <SetDisplay>d__.<>t__builder.Task;
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00003428 File Offset: 0x00001628
	private static void SetResolution(int index, FullScreenMode mode)
	{
		ApplicationManager.Logger.Info(string.Format("Setting resolution to {0} with full screen mode {1}", index, mode));
		if (ApplicationManager.IsDisplayChangeInProgress)
		{
			return;
		}
		List<Resolution> resolutions = SettingsUtils.GetResolutions();
		Resolution resolution = (index < 0 || index >= resolutions.Count) ? Screen.currentResolution : resolutions[index];
		Screen.SetResolution(resolution.width, resolution.height, mode, resolution.refreshRateRatio);
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000034A2 File Offset: 0x000016A2
	private static void SetVSync(bool isEnabled)
	{
		ApplicationManager.Logger.Info(string.Format("Setting vSync to {0}", isEnabled));
		QualitySettings.vSyncCount = ((isEnabled > false) ? 1 : 0);
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000034C7 File Offset: 0x000016C7
	private static void ApplyFpsLimit(int fpsLimit)
	{
		if (fpsLimit != 2147483647)
		{
			ApplicationManager.SetTargetFrameRate(fpsLimit);
			return;
		}
		ApplicationManager.Logger.Info("Removing the frame rate limit");
		Application.targetFrameRate = -1;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000034ED File Offset: 0x000016ED
	private static void SetTargetFrameRate(int targetFrameRate)
	{
		ApplicationManager.Logger.Info(string.Format("Setting target frame rate to {0}", targetFrameRate));
		Application.targetFrameRate = targetFrameRate;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00003510 File Offset: 0x00001710
	public static void SetQuality(ApplicationQuality quality)
	{
		ApplicationManager.Logger.Info(string.Format("Setting quality to {0}", quality));
		int vSyncCount = QualitySettings.vSyncCount;
		switch (quality)
		{
		case ApplicationQuality.Low:
			QualitySettings.SetQualityLevel(0, true);
			break;
		case ApplicationQuality.Medium:
			QualitySettings.SetQualityLevel(2, true);
			break;
		case ApplicationQuality.High:
			QualitySettings.SetQualityLevel(4, true);
			break;
		case ApplicationQuality.Ultra:
			QualitySettings.SetQualityLevel(5, true);
			break;
		default:
			QualitySettings.SetQualityLevel(4, true);
			break;
		}
		QualitySettings.vSyncCount = vSyncCount;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00003588 File Offset: 0x00001788
	private static void SetShadowQuality(global::ShadowQuality shadowQuality)
	{
		ApplicationManager.Logger.Info(string.Format("Setting shadow quality to {0}", shadowQuality));
		UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
		if (asset == null)
		{
			ApplicationManager.Logger.Error("Render pipeline asset is null");
			return;
		}
		ValueTuple<int, float> valueTuple;
		switch (shadowQuality)
		{
		case global::ShadowQuality.Low:
			valueTuple = new ValueTuple<int, float>(1024, 25f);
			break;
		case global::ShadowQuality.Medium:
			valueTuple = new ValueTuple<int, float>(2048, 40f);
			break;
		case global::ShadowQuality.High:
			valueTuple = new ValueTuple<int, float>(4096, 50f);
			break;
		case global::ShadowQuality.Ultra:
			valueTuple = new ValueTuple<int, float>(8192, 50f);
			break;
		default:
			valueTuple = new ValueTuple<int, float>(4096, 50f);
			break;
		}
		ValueTuple<int, float> valueTuple2 = valueTuple;
		int item = valueTuple2.Item1;
		float item2 = valueTuple2.Item2;
		asset.mainLightShadowmapResolution = item;
		asset.shadowDistance = item2;
		asset.shadowCascadeCount = 4;
		asset.cascade4Split = AppConstants.SHADOW_CASCADE_RANGES / item2;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00003674 File Offset: 0x00001874
	private static void SetMouseVisibility(bool isVisible)
	{
		ApplicationManager.mouseVisibilityDebouncer.Run(delegate
		{
			ApplicationManager.Logger.Info(string.Format("Setting mouse visibility to {0}", isVisible));
			if (isVisible)
			{
				Cursor.visible = true;
				Cursor.lockState = CursorLockMode.None;
				return;
			}
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
		});
	}

	// Token: 0x0600009B RID: 155 RVA: 0x000036A4 File Offset: 0x000018A4
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		ApplicationManager.isDisplayChangeInProgress = false;
		ApplicationManager.mouseVisibilityDebouncer = new Debouncer(0f);
		ApplicationManager.frameTimeHistogram = new TimeHistogram(0.0005f, 201);
		ApplicationManager.diagnosticsTime = 0f;
		ApplicationManager.lastGcCollectionCount = 0;
		ApplicationManager.isAfterGcCollection = false;
		ApplicationManager.gcCollectionCount = 0;
		ApplicationManager.maxFrameTimeNearGc = 0.0;
		ApplicationManager.LatestApplicationDiagnostics = null;
	}

	// Token: 0x04000025 RID: 37
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ApplicationManager");

	// Token: 0x04000026 RID: 38
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000027 RID: 39
	[AutoStaticsCleanup]
	private static bool isDisplayChangeInProgress = false;

	// Token: 0x04000028 RID: 40
	[AutoStaticsCleanup]
	private static Debouncer mouseVisibilityDebouncer = new Debouncer(0f);

	// Token: 0x04000029 RID: 41
	private const float ServerDiagnosticsIntervalSeconds = 0f;

	// Token: 0x0400002A RID: 42
	private const int UnlimitedTargetFrameRate = -1;

	// Token: 0x0400002B RID: 43
	private const float ClientDiagnosticsIntervalSeconds = 1f;

	// Token: 0x0400002C RID: 44
	private const int FrameTimeBucketCount = 201;

	// Token: 0x0400002D RID: 45
	[AutoStaticsCleanup]
	private static TimeHistogram frameTimeHistogram = new TimeHistogram(0.0005f, 201);

	// Token: 0x0400002E RID: 46
	[AutoStaticsCleanup]
	private static float diagnosticsTime = 0f;

	// Token: 0x0400002F RID: 47
	[AutoStaticsCleanup]
	private static int lastGcCollectionCount = 0;

	// Token: 0x04000030 RID: 48
	[AutoStaticsCleanup]
	private static bool isAfterGcCollection = false;

	// Token: 0x04000031 RID: 49
	[AutoStaticsCleanup]
	private static int gcCollectionCount = 0;

	// Token: 0x04000032 RID: 50
	[AutoStaticsCleanup]
	private static double maxFrameTimeNearGc = 0.0;

	// Token: 0x04000033 RID: 51
	[NoAutoStaticsCleanup]
	private static MemoryCounters memoryCounters;

	// Token: 0x04000035 RID: 53
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(ApplicationManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "ApplicationManager");
}
