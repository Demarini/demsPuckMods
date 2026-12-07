using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.Multiplayer;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class ApplicationManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ApplicationManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly Action<string> DefaultUrlOpener = Application.OpenURL;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isDisplayChangeInProgress = false;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Debouncer mouseVisibilityDebouncer = new Debouncer(0f, Clock.App);

	private const float ServerDiagnosticsIntervalSeconds = 0f;

	private const int UnlimitedTargetFrameRate = -1;

	private const float ClientDiagnosticsIntervalSeconds = 1f;

	private const int FrameTimeBucketCount = 201;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static TimeHistogram frameTimeHistogram = new TimeHistogram(0.0005f, 201);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float diagnosticsTime = 0f;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int lastGcCollectionCount = 0;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isAfterGcCollection = false;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int gcCollectionCount = 0;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static double maxFrameTimeNearGc = 0.0;

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static MemoryCounters memoryCounters;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		isDisplayChangeInProgress = false;
		mouseVisibilityDebouncer = new Debouncer(0f, Clock.App);
		frameTimeHistogram = new TimeHistogram(0.0005f, 201);
		diagnosticsTime = 0f;
		lastGcCollectionCount = 0;
		isAfterGcCollection = false;
		gcCollectionCount = 0;
		maxFrameTimeNearGc = 0.0;
		UrlOpener = DefaultUrlOpener;
		LatestApplicationDiagnostics = null;
	}, "ApplicationManager");

	public static bool IsDedicatedGameServer => (int)MultiplayerRolesManager.ActiveMultiplayerRoleMask == 2;

	public static ushort Version => VersionUtils.GetCompatibilityVersion(Application.version);

	public static string VersionName => "B" + Application.version;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static Action<string> UrlOpener { get; set; } = DefaultUrlOpener;

	public static bool IsDisplayChangeInProgress
	{
		get
		{
			return isDisplayChangeInProgress;
		}
		private set
		{
			if (isDisplayChangeInProgress != value)
			{
				bool oldIsDisplayChangeInProgress = isDisplayChangeInProgress;
				isDisplayChangeInProgress = value;
				Logger.Info($"Display change in progress: {isDisplayChangeInProgress}");
				EventManager.Trigger(new IsDisplayChangeInProgressChanged(oldIsDisplayChangeInProgress, isDisplayChangeInProgress));
			}
		}
	}

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	public static ApplicationDiagnostics? LatestApplicationDiagnostics { get; private set; }

	private static float DiagnosticsInterval
	{
		get
		{
			if (!IsDedicatedGameServer)
			{
				return 1f;
			}
			return 0f;
		}
	}

	public static void Initialize()
	{
		LatestApplicationDiagnostics = null;
		lastGcCollectionCount = GC.CollectionCount(0);
		eventListener.Subscribe<FullScreenModeChanged>(OnFullScreenModeChanged);
		eventListener.Subscribe<DisplayIndexChanged>(OnDisplayIndexChanged);
		eventListener.Subscribe<ResolutionIndexChanged>(OnResolutionIndexChanged);
		eventListener.Subscribe<VSyncChanged>(OnVSyncChanged);
		eventListener.Subscribe<FpsLimitChanged>(OnFpsLimitChanged);
		eventListener.Subscribe<QualityChanged>(OnQualityChanged);
		eventListener.Subscribe<ShadowQualityChanged>(OnShadowQualityChanged);
		eventListener.Subscribe<UIStateChanged>(OnUIStateChanged);
		eventListener.Subscribe<DiscordOpenRequested>(OnDiscordOpenRequested);
		eventListener.Subscribe<PatreonOpenRequested>(OnPatreonOpenRequested);
		eventListener.Subscribe<ExternalLinkOpenRequested>(OnExternalLinkOpenRequested);
		eventListener.Subscribe<GameExitRequested>(OnGameExitRequested);
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		InitializeAsync();
	}

	public static void Dispose()
	{
		DisposeListeners();
		memoryCounters?.Dispose();
		memoryCounters = null;
		LatestApplicationDiagnostics = null;
	}

	private static async Task InitializeAsync()
	{
		if (!IsDedicatedGameServer)
		{
			await SetDisplay(SettingsManager.DisplayIndex);
			SelectResolution((SettingsManager.ResolutionIndex == -1) ? GetHighestResolutionIndex() : SettingsManager.ResolutionIndex);
			SetVSync(SettingsManager.VSync);
			ApplyFpsLimit(SettingsManager.FpsLimit);
			SetQuality(SettingsManager.Quality);
			SetShadowQuality(SettingsManager.ShadowQuality);
			SetMouseVisibility(GlobalStateManager.UIState.IsMouseRequired);
		}
	}

	private static void DisposeListeners()
	{
		eventListener.Dispose();
	}

	private static void OnFullScreenModeChanged(FullScreenModeChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			SetResolution(SettingsManager.ResolutionIndex, message.NewValue);
		}
	}

	private static async void OnDisplayIndexChanged(DisplayIndexChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			await SetDisplay(message.NewValue);
			SelectResolution(GetHighestResolutionIndex());
		}
	}

	private static int GetHighestResolutionIndex()
	{
		return SettingsUtils.GetResolutions().Count - 1;
	}

	private static void SelectResolution(int index)
	{
		if (SettingsManager.ResolutionIndex == index)
		{
			SetResolution(index, SettingsManager.FullScreenMode);
		}
		else
		{
			EventManager.Trigger(new SettingsResolutionChangeRequested(index));
		}
	}

	private static void OnResolutionIndexChanged(ResolutionIndexChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			SetResolution(message.NewValue, SettingsManager.FullScreenMode);
		}
	}

	private static void OnVSyncChanged(VSyncChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			SetVSync(message.NewValue);
		}
	}

	private static void OnFpsLimitChanged(FpsLimitChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			ApplyFpsLimit(message.NewValue);
		}
	}

	private static void OnQualityChanged(QualityChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			SetQuality(message.NewValue);
		}
	}

	private static void OnShadowQualityChanged(ShadowQualityChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			SetShadowQuality(message.NewValue);
		}
	}

	private static void OnUIStateChanged(UIStateChanged message)
	{
		if (!IsDedicatedGameServer)
		{
			SetMouseVisibility(message.NewUIState.IsMouseRequired);
		}
	}

	private static void OnDiscordOpenRequested(DiscordOpenRequested message)
	{
		if (!IsDedicatedGameServer)
		{
			UrlOpener("https://discord.gg/AZDBj6XsGg");
		}
	}

	private static void OnPatreonOpenRequested(PatreonOpenRequested message)
	{
		if (!IsDedicatedGameServer)
		{
			UrlOpener("https://www.patreon.com/c/PuckGame");
		}
	}

	private static void OnExternalLinkOpenRequested(ExternalLinkOpenRequested message)
	{
		if (!IsDedicatedGameServer)
		{
			string link = message.Link;
			if (!UrlUtils.IsWebUrl(link))
			{
				Logger.Warning("Refusing to open link " + link + ", only http and https are allowed");
			}
			else
			{
				UrlOpener(link);
			}
		}
	}

	private static void OnGameExitRequested(GameExitRequested message)
	{
		Application.Quit();
	}

	private static void OnServerStarted(ServerStarted message)
	{
		if (IsDedicatedGameServer)
		{
			SetTargetFrameRate(message.ServerConfig.tickRate);
		}
	}

	public static void Update(float deltaTime)
	{
		float diagnosticsInterval = DiagnosticsInterval;
		if (!(diagnosticsInterval <= 0f))
		{
			if (memoryCounters == null)
			{
				memoryCounters = new MemoryCounters();
			}
			RecordFrame(deltaTime);
			diagnosticsTime += deltaTime;
			if (!(diagnosticsTime < diagnosticsInterval))
			{
				TakeDiagnostics();
			}
		}
	}

	private static void RecordFrame(float frameTime)
	{
		if (!(frameTime <= 0f))
		{
			frameTimeHistogram.Add(frameTime);
			RecordGcCollections(frameTime);
		}
	}

	private static void RecordGcCollections(float frameTime)
	{
		int num = GC.CollectionCount(0);
		bool num2 = num != lastGcCollectionCount;
		if (num2 || isAfterGcCollection)
		{
			maxFrameTimeNearGc = Math.Max(maxFrameTimeNearGc, frameTime);
		}
		gcCollectionCount += num - lastGcCollectionCount;
		lastGcCollectionCount = num;
		isAfterGcCollection = num2;
	}

	private static void TakeDiagnostics()
	{
		TriggerDiagnosticsEvent(GetApplicationDiagnostics());
		diagnosticsTime = 0f;
		frameTimeHistogram.Reset();
		gcCollectionCount = 0;
		maxFrameTimeNearGc = 0.0;
	}

	private static ApplicationDiagnostics GetApplicationDiagnostics()
	{
		NetworkManager singleton = NetworkManager.Singleton;
		return new ApplicationDiagnostics
		{
			Uptime = Time.realtimeSinceStartup,
			WindowTime = diagnosticsTime,
			FrameCount = frameTimeHistogram.Count,
			AverageFrameTime = frameTimeHistogram.Average,
			P95FrameTime = frameTimeHistogram.GetPercentile(0.95),
			MaxFrameTime = frameTimeHistogram.Max,
			GcCollectionCount = gcCollectionCount,
			MaxFrameTimeNearGc = maxFrameTimeNearGc,
			GcUsedBytes = memoryCounters.GcUsedBytes,
			GcReservedBytes = memoryCounters.GcReservedBytes,
			TotalUsedBytes = memoryCounters.TotalUsedBytes,
			SystemUsedBytes = memoryCounters.SystemUsedBytes,
			ListenerCount = EventManager.ListenerCount,
			NetworkObjectCount = (((bool)singleton && singleton.SpawnManager != null) ? singleton.SpawnManager.SpawnedObjectsList.Count : 0),
			PlayerCount = PlayerRegistry.GetPlayers().Count
		};
	}

	private static void TriggerDiagnosticsEvent(ApplicationDiagnostics applicationDiagnostics)
	{
		LatestApplicationDiagnostics = applicationDiagnostics;
		if (EventManager.HasListeners<ApplicationDiagnosticsSampled>())
		{
			EventManager.Trigger(new ApplicationDiagnosticsSampled(applicationDiagnostics));
		}
	}

	private static async Task SetDisplay(int index)
	{
		Logger.Info($"Setting display to {index}");
		if (!IsDisplayChangeInProgress)
		{
			List<DisplayInfo> displayLayout = SettingsUtils.GetDisplayLayout();
			if (index >= 0 && index < displayLayout.Count)
			{
				IsDisplayChangeInProgress = true;
				await Screen.MoveMainWindowTo(displayLayout[index], Vector2Int.zero);
				IsDisplayChangeInProgress = false;
			}
		}
	}

	private static void SetResolution(int index, FullScreenMode mode)
	{
		Logger.Info($"Setting resolution to {index} with full screen mode {mode}");
		if (!IsDisplayChangeInProgress)
		{
			List<Resolution> resolutions = SettingsUtils.GetResolutions();
			Resolution resolution = ((index < 0 || index >= resolutions.Count) ? Screen.currentResolution : resolutions[index]);
			Screen.SetResolution(resolution.width, resolution.height, mode, resolution.refreshRateRatio);
		}
	}

	private static void SetVSync(bool isEnabled)
	{
		Logger.Info($"Setting vSync to {isEnabled}");
		QualitySettings.vSyncCount = (isEnabled ? 1 : 0);
	}

	private static void ApplyFpsLimit(int fpsLimit)
	{
		if (fpsLimit != int.MaxValue)
		{
			SetTargetFrameRate(fpsLimit);
			return;
		}
		Logger.Info("Removing the frame rate limit");
		Application.targetFrameRate = -1;
	}

	private static void SetTargetFrameRate(int targetFrameRate)
	{
		Logger.Info($"Setting target frame rate to {targetFrameRate}");
		Application.targetFrameRate = targetFrameRate;
	}

	public static void SetQuality(ApplicationQuality quality)
	{
		Logger.Info($"Setting quality to {quality}");
		int vSyncCount = QualitySettings.vSyncCount;
		switch (quality)
		{
		case ApplicationQuality.Low:
			QualitySettings.SetQualityLevel(0, applyExpensiveChanges: true);
			break;
		case ApplicationQuality.Medium:
			QualitySettings.SetQualityLevel(2, applyExpensiveChanges: true);
			break;
		case ApplicationQuality.High:
			QualitySettings.SetQualityLevel(4, applyExpensiveChanges: true);
			break;
		case ApplicationQuality.Ultra:
			QualitySettings.SetQualityLevel(5, applyExpensiveChanges: true);
			break;
		default:
			QualitySettings.SetQualityLevel(4, applyExpensiveChanges: true);
			break;
		}
		QualitySettings.vSyncCount = vSyncCount;
	}

	private unsafe static void SetShadowQuality(ShadowQuality shadowQuality)
	{
		Logger.Info($"Setting shadow quality to {shadowQuality}");
		UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
		if (asset == null)
		{
			Logger.Error("Render pipeline asset is null");
			return;
		}
		object obj = shadowQuality switch
		{
			ShadowQuality.Low => (1024, 25f), 
			ShadowQuality.Medium => (2048, 40f), 
			ShadowQuality.High => (4096, 50f), 
			ShadowQuality.Ultra => (8192, 50f), 
			_ => (4096, 50f), 
		};
		int item = ((ValueTuple<int, float>*)(&obj))->Item1;
		float item2 = ((ValueTuple<int, float>*)(&obj))->Item2;
		asset.mainLightShadowmapResolution = item;
		asset.shadowDistance = item2;
		asset.shadowCascadeCount = 4;
		asset.cascade4Split = AppConstants.SHADOW_CASCADE_RANGES / item2;
	}

	private static void SetMouseVisibility(bool isVisible)
	{
		mouseVisibilityDebouncer.Run(delegate
		{
			Logger.Info($"Setting mouse visibility to {isVisible}");
			if (isVisible)
			{
				Cursor.visible = true;
				Cursor.lockState = CursorLockMode.None;
			}
			else
			{
				Cursor.visible = false;
				Cursor.lockState = CursorLockMode.Locked;
			}
		});
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		isDisplayChangeInProgress = false;
		mouseVisibilityDebouncer = new Debouncer(0f, Clock.App);
		frameTimeHistogram = new TimeHistogram(0.0005f, 201);
		diagnosticsTime = 0f;
		lastGcCollectionCount = 0;
		isAfterGcCollection = false;
		gcCollectionCount = 0;
		maxFrameTimeNearGc = 0.0;
		UrlOpener = DefaultUrlOpener;
		LatestApplicationDiagnostics = null;
	}
}
