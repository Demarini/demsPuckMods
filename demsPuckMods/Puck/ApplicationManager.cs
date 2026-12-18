using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Multiplayer;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class ApplicationManager
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ApplicationManager");

	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[NoAutoStaticsCleanup]
	public static readonly Action<string> DefaultUrlOpener = Application.OpenURL;

	[AutoStaticsCleanup]
	private static bool isDisplayChangeInProgress = false;

	[AutoStaticsCleanup]
	private static Debouncer mouseVisibilityDebouncer = new Debouncer(0f, Clock.App);

	private const string ServerDiagnosticsIntervalEnvironmentVariable = "PUCK_APPLICATION_DIAGNOSTICS_INTERVAL";

	private const string ServerDiagnosticsIntervalArgument = "--applicationDiagnosticsInterval";

	private const int DedicatedServerJobWorkerCount = 0;

	private const float ClientDiagnosticsIntervalSeconds = 1f;

	[AutoStaticsCleanup]
	private static float serverDiagnosticsIntervalSeconds = 0f;

	[NoAutoStaticsCleanup]
	private static ApplicationDiagnosticsRecorder diagnosticsRecorder;

	[NoAutoStaticsCleanup]
	private static int? replacedJobWorkerCount;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		isDisplayChangeInProgress = false;
		mouseVisibilityDebouncer = new Debouncer(0f, Clock.App);
		serverDiagnosticsIntervalSeconds = 0f;
		UrlOpener = DefaultUrlOpener;
		LatestApplicationDiagnostics = null;
	}, "ApplicationManager");

	public static bool IsDedicatedGameServer => MultiplayerRolesManager.ActiveMultiplayerRoleMask == MultiplayerRoleFlags.Server;

	public static ushort Version => VersionUtils.GetCompatibilityVersion(Application.version);

	public static string VersionName => "B" + Application.version;

	[AutoStaticsCleanup]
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

	[AutoStaticsCleanup]
	public static ApplicationDiagnostics? LatestApplicationDiagnostics { get; private set; }

	private static float DiagnosticsInterval
	{
		get
		{
			if (!IsDedicatedGameServer)
			{
				return 1f;
			}
			return serverDiagnosticsIntervalSeconds;
		}
	}

	public static void Initialize()
	{
		LatestApplicationDiagnostics = null;
		serverDiagnosticsIntervalSeconds = DiagnosticsUtils.ReadInterval("PUCK_APPLICATION_DIAGNOSTICS_INTERVAL", "--applicationDiagnosticsInterval");
		if (DiagnosticsInterval > 0f)
		{
			diagnosticsRecorder = new ApplicationDiagnosticsRecorder();
		}
		if (IsDedicatedGameServer)
		{
			RunJobsOnMainThread();
		}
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
		eventListener.Subscribe<PhysicsManagerInitialized>(OnPhysicsManagerInitialized);
		eventListener.Subscribe<PhysicsManagerTickRateChanged>(OnPhysicsManagerTickRateChanged);
		InitializeAsync();
	}

	public static void Dispose()
	{
		DisposeListeners();
		diagnosticsRecorder?.Dispose();
		diagnosticsRecorder = null;
		FramePacer.Stop();
		RestoreJobWorkers();
		LatestApplicationDiagnostics = null;
	}

	private static void RunJobsOnMainThread()
	{
		Logger.Info($"Running jobs on the main thread ({JobsUtility.JobWorkerCount} job workers before)");
		replacedJobWorkerCount = JobsUtility.JobWorkerCount;
		JobsUtility.JobWorkerCount = 0;
	}

	private static void RestoreJobWorkers()
	{
		int? num = replacedJobWorkerCount;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			JobsUtility.JobWorkerCount = valueOrDefault;
			replacedJobWorkerCount = null;
		}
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

	private static void OnPhysicsManagerInitialized(PhysicsManagerInitialized message)
	{
		if (IsDedicatedGameServer)
		{
			RunOnePhysicsTickPerFrame(message.TickRate);
		}
	}

	private static void OnPhysicsManagerTickRateChanged(PhysicsManagerTickRateChanged message)
	{
		if (IsDedicatedGameServer)
		{
			RunOnePhysicsTickPerFrame(message.NewTickRate);
		}
	}

	public static void Update(float deltaTime)
	{
		if (diagnosticsRecorder != null)
		{
			diagnosticsRecorder.RecordFrame(deltaTime, Time.fixedDeltaTime);
			if (diagnosticsRecorder.TryTakeWindow(DiagnosticsInterval, out var diagnostics))
			{
				TriggerDiagnosticsEvent(diagnostics);
			}
		}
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
		if (fpsLimit == int.MaxValue)
		{
			Logger.Info("Removing the frame rate limit");
			Application.targetFrameRate = -1;
		}
		else
		{
			Logger.Info($"Setting target frame rate to {fpsLimit}");
			Application.targetFrameRate = fpsLimit;
		}
	}

	private static void RunOnePhysicsTickPerFrame(int tickRate)
	{
		Logger.Info($"Pacing frames to {tickRate} per second with one physics tick each");
		FramePacer.Start(tickRate);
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
		serverDiagnosticsIntervalSeconds = 0f;
		UrlOpener = DefaultUrlOpener;
		LatestApplicationDiagnostics = null;
	}
}
