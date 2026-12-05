using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000019 RID: 25
public static class GlobalStateManager
{
	// Token: 0x17000018 RID: 24
	// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003F86 File Offset: 0x00002186
	// (set) Token: 0x060000C1 RID: 193 RVA: 0x00003F8D File Offset: 0x0000218D
	public static UIState UIState
	{
		get
		{
			return GlobalStateManager.uiState;
		}
		set
		{
			if (GlobalStateManager.uiState.Equals(value))
			{
				return;
			}
			UIState oldUIState = GlobalStateManager.uiState;
			GlobalStateManager.uiState = value;
			EventManager.Trigger<UIStateChanged>(new UIStateChanged(oldUIState, GlobalStateManager.uiState));
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060000C2 RID: 194 RVA: 0x00003FB7 File Offset: 0x000021B7
	// (set) Token: 0x060000C3 RID: 195 RVA: 0x00003FBE File Offset: 0x000021BE
	public static UINavigation UINavigation
	{
		get
		{
			return GlobalStateManager.uiNavigation;
		}
		set
		{
			if (GlobalStateManager.uiNavigation.Equals(value))
			{
				return;
			}
			UINavigation oldUINavigation = GlobalStateManager.uiNavigation;
			GlobalStateManager.uiNavigation = value;
			EventManager.Trigger<UINavigationChanged>(new UINavigationChanged(oldUINavigation, GlobalStateManager.uiNavigation));
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003FE8 File Offset: 0x000021E8
	// (set) Token: 0x060000C5 RID: 197 RVA: 0x00003FEF File Offset: 0x000021EF
	public static AppearancePreview AppearancePreview
	{
		get
		{
			return GlobalStateManager.appearancePreview;
		}
		internal set
		{
			if (GlobalStateManager.appearancePreview.Equals(value))
			{
				return;
			}
			AppearancePreview oldAppearancePreview = GlobalStateManager.appearancePreview;
			GlobalStateManager.appearancePreview = value;
			EventManager.Trigger<AppearancePreviewChanged>(new AppearancePreviewChanged(oldAppearancePreview, GlobalStateManager.appearancePreview));
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004019 File Offset: 0x00002219
	// (set) Token: 0x060000C7 RID: 199 RVA: 0x00004020 File Offset: 0x00002220
	public static bool IsMouseOverUI
	{
		get
		{
			return GlobalStateManager.isMouseOverUI;
		}
		set
		{
			if (GlobalStateManager.isMouseOverUI == value)
			{
				return;
			}
			bool oldIsMouseOverUI = GlobalStateManager.isMouseOverUI;
			GlobalStateManager.isMouseOverUI = value;
			EventManager.Trigger<IsMouseOverUIChanged>(new IsMouseOverUIChanged(oldIsMouseOverUI, GlobalStateManager.isMouseOverUI));
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004045 File Offset: 0x00002245
	// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000404C File Offset: 0x0000224C
	public static UIPhase UIPhase
	{
		get
		{
			return GlobalStateManager.uiPhase;
		}
		internal set
		{
			if (GlobalStateManager.uiPhase == value)
			{
				return;
			}
			UIPhase oldUIPhase = GlobalStateManager.uiPhase;
			GlobalStateManager.uiPhase = value;
			EventManager.Trigger<UIPhaseChanged>(new UIPhaseChanged(oldUIPhase, GlobalStateManager.uiPhase));
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x060000CA RID: 202 RVA: 0x00004071 File Offset: 0x00002271
	// (set) Token: 0x060000CB RID: 203 RVA: 0x00004078 File Offset: 0x00002278
	public static ConnectionState ConnectionState
	{
		get
		{
			return GlobalStateManager.connectionState;
		}
		internal set
		{
			if (GlobalStateManager.connectionState.Equals(value))
			{
				return;
			}
			ConnectionState oldConnectionState = GlobalStateManager.connectionState;
			GlobalStateManager.connectionState = value;
			EventManager.Trigger<ConnectionStateChanged>(new ConnectionStateChanged(oldConnectionState, GlobalStateManager.connectionState));
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x060000CC RID: 204 RVA: 0x000040A2 File Offset: 0x000022A2
	// (set) Token: 0x060000CD RID: 205 RVA: 0x000040A9 File Offset: 0x000022A9
	public static ReconnectionState ReconnectionState
	{
		get
		{
			return GlobalStateManager.reconnectionState;
		}
		internal set
		{
			if (GlobalStateManager.reconnectionState.Equals(value))
			{
				return;
			}
			ReconnectionState oldReconnectionState = GlobalStateManager.reconnectionState;
			GlobalStateManager.reconnectionState = value;
			EventManager.Trigger<ReconnectionStateChanged>(new ReconnectionStateChanged(oldReconnectionState, GlobalStateManager.reconnectionState));
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x060000CE RID: 206 RVA: 0x000040D3 File Offset: 0x000022D3
	// (set) Token: 0x060000CF RID: 207 RVA: 0x000040DA File Offset: 0x000022DA
	public static KeyBindRebindState KeyBindRebindState
	{
		get
		{
			return GlobalStateManager.keyBindRebindState;
		}
		internal set
		{
			if (GlobalStateManager.keyBindRebindState.Equals(value))
			{
				return;
			}
			KeyBindRebindState oldKeyBindRebindState = GlobalStateManager.keyBindRebindState;
			GlobalStateManager.keyBindRebindState = value;
			EventManager.Trigger<KeyBindRebindStateChanged>(new KeyBindRebindStateChanged(oldKeyBindRebindState, GlobalStateManager.keyBindRebindState));
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004104 File Offset: 0x00002304
	// (set) Token: 0x060000D1 RID: 209 RVA: 0x0000410B File Offset: 0x0000230B
	public static MousePollingRateWarningPhase MousePollingRateWarningPhase
	{
		get
		{
			return GlobalStateManager.mousePollingRateWarningPhase;
		}
		internal set
		{
			if (GlobalStateManager.mousePollingRateWarningPhase == value)
			{
				return;
			}
			MousePollingRateWarningPhase oldMousePollingRateWarningPhase = GlobalStateManager.mousePollingRateWarningPhase;
			GlobalStateManager.mousePollingRateWarningPhase = value;
			EventManager.Trigger<MousePollingRateWarningPhaseChanged>(new MousePollingRateWarningPhaseChanged(oldMousePollingRateWarningPhase, GlobalStateManager.mousePollingRateWarningPhase));
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x060000D2 RID: 210 RVA: 0x00004130 File Offset: 0x00002330
	// (set) Token: 0x060000D3 RID: 211 RVA: 0x00004137 File Offset: 0x00002337
	public static PlayerState PlayerState
	{
		get
		{
			return GlobalStateManager.playerState;
		}
		internal set
		{
			if (GlobalStateManager.playerState.Equals(value))
			{
				return;
			}
			PlayerState oldPlayerState = GlobalStateManager.playerState;
			GlobalStateManager.playerState = value;
			EventManager.Trigger<PlayerStateChanged>(new PlayerStateChanged(oldPlayerState, GlobalStateManager.playerState));
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004161 File Offset: 0x00002361
	// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004168 File Offset: 0x00002368
	public static ServerState ServerState
	{
		get
		{
			return GlobalStateManager.serverState;
		}
		internal set
		{
			if (GlobalStateManager.serverState.Equals(value))
			{
				return;
			}
			ServerState oldServerState = GlobalStateManager.serverState;
			GlobalStateManager.serverState = value;
			EventManager.Trigger<ServerStateChanged>(new ServerStateChanged(oldServerState, GlobalStateManager.serverState));
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004192 File Offset: 0x00002392
	// (set) Token: 0x060000D7 RID: 215 RVA: 0x00004199 File Offset: 0x00002399
	public static Server Server
	{
		get
		{
			return GlobalStateManager.server;
		}
		internal set
		{
			if (GlobalStateManager.server.Equals(value))
			{
				return;
			}
			Server oldServer = GlobalStateManager.server;
			GlobalStateManager.server = value;
			EventManager.Trigger<ServerChanged>(new ServerChanged(oldServer, GlobalStateManager.server));
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x060000D8 RID: 216 RVA: 0x000041C3 File Offset: 0x000023C3
	// (set) Token: 0x060000D9 RID: 217 RVA: 0x000041CA File Offset: 0x000023CA
	public static GameState GameState
	{
		get
		{
			return GlobalStateManager.gameState;
		}
		internal set
		{
			if (GlobalStateManager.gameState.Equals(value))
			{
				return;
			}
			GameState oldGameState = GlobalStateManager.gameState;
			GlobalStateManager.gameState = value;
			EventManager.Trigger<GameStateChanged>(new GameStateChanged(oldGameState, GlobalStateManager.gameState));
		}
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060000DA RID: 218 RVA: 0x000041F4 File Offset: 0x000023F4
	// (set) Token: 0x060000DB RID: 219 RVA: 0x000041FB File Offset: 0x000023FB
	public static TutorialProgress TutorialProgress
	{
		get
		{
			return GlobalStateManager.tutorialProgress;
		}
		internal set
		{
			if (GlobalStateManager.tutorialProgress.Equals(value))
			{
				return;
			}
			TutorialProgress oldProgress = GlobalStateManager.tutorialProgress;
			GlobalStateManager.tutorialProgress = value;
			EventManager.Trigger<TutorialProgressChanged>(new TutorialProgressChanged(oldProgress, GlobalStateManager.tutorialProgress));
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060000DC RID: 220 RVA: 0x00004225 File Offset: 0x00002425
	// (set) Token: 0x060000DD RID: 221 RVA: 0x0000422C File Offset: 0x0000242C
	public static GameModeClientConfig GameModeClientConfig
	{
		get
		{
			return GlobalStateManager.gameModeClientConfig;
		}
		internal set
		{
			if (GlobalStateManager.gameModeClientConfig.Equals(value))
			{
				return;
			}
			GameModeClientConfig oldClientConfig = GlobalStateManager.gameModeClientConfig;
			GlobalStateManager.gameModeClientConfig = value;
			EventManager.Trigger<GameModeClientConfigChanged>(new GameModeClientConfigChanged(oldClientConfig, GlobalStateManager.gameModeClientConfig));
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060000DE RID: 222 RVA: 0x00004256 File Offset: 0x00002456
	// (set) Token: 0x060000DF RID: 223 RVA: 0x0000425D File Offset: 0x0000245D
	public static MusicPlaybackState MusicPlaybackState
	{
		get
		{
			return GlobalStateManager.musicPlaybackState;
		}
		internal set
		{
			if (GlobalStateManager.musicPlaybackState.Equals(value))
			{
				return;
			}
			MusicPlaybackState oldMusicPlaybackState = GlobalStateManager.musicPlaybackState;
			GlobalStateManager.musicPlaybackState = value;
			EventManager.Trigger<MusicPlaybackStateChanged>(new MusicPlaybackStateChanged(oldMusicPlaybackState, GlobalStateManager.musicPlaybackState));
		}
	}

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060000E0 RID: 224 RVA: 0x00004287 File Offset: 0x00002487
	// (set) Token: 0x060000E1 RID: 225 RVA: 0x0000428E File Offset: 0x0000248E
	public static BackendConnectionPhase BackendConnectionPhase
	{
		get
		{
			return GlobalStateManager.backendConnectionPhase;
		}
		internal set
		{
			if (GlobalStateManager.backendConnectionPhase == value)
			{
				return;
			}
			BackendConnectionPhase oldBackendConnectionPhase = GlobalStateManager.backendConnectionPhase;
			GlobalStateManager.backendConnectionPhase = value;
			EventManager.Trigger<BackendConnectionPhaseChanged>(new BackendConnectionPhaseChanged(oldBackendConnectionPhase, GlobalStateManager.backendConnectionPhase));
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x060000E2 RID: 226 RVA: 0x000042B3 File Offset: 0x000024B3
	// (set) Token: 0x060000E3 RID: 227 RVA: 0x000042BA File Offset: 0x000024BA
	public static ServerDeploymentPhase ServerDeploymentPhase
	{
		get
		{
			return GlobalStateManager.serverDeploymentPhase;
		}
		internal set
		{
			if (GlobalStateManager.serverDeploymentPhase == value)
			{
				return;
			}
			ServerDeploymentPhase oldServerDeploymentPhase = GlobalStateManager.serverDeploymentPhase;
			GlobalStateManager.serverDeploymentPhase = value;
			EventManager.Trigger<ServerDeploymentPhaseChanged>(new ServerDeploymentPhaseChanged(oldServerDeploymentPhase, GlobalStateManager.serverDeploymentPhase));
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x060000E4 RID: 228 RVA: 0x000042DF File Offset: 0x000024DF
	// (set) Token: 0x060000E5 RID: 229 RVA: 0x000042E6 File Offset: 0x000024E6
	public static ProbeRttMeasurement ProbeRttMeasurement
	{
		get
		{
			return GlobalStateManager.probeRttMeasurement;
		}
		internal set
		{
			if (GlobalStateManager.probeRttMeasurement.Equals(value))
			{
				return;
			}
			ProbeRttMeasurement oldProbeRttMeasurement = GlobalStateManager.probeRttMeasurement;
			GlobalStateManager.probeRttMeasurement = value;
			EventManager.Trigger<ProbeRttMeasurementChanged>(new ProbeRttMeasurementChanged(oldProbeRttMeasurement, GlobalStateManager.probeRttMeasurement));
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x060000E6 RID: 230 RVA: 0x00004310 File Offset: 0x00002510
	// (set) Token: 0x060000E7 RID: 231 RVA: 0x00004317 File Offset: 0x00002517
	public static MatchmakingState MatchmakingState
	{
		get
		{
			return GlobalStateManager.matchmakingState;
		}
		internal set
		{
			if (GlobalStateManager.matchmakingState == value)
			{
				return;
			}
			MatchmakingState oldMatchmakingState = GlobalStateManager.matchmakingState;
			GlobalStateManager.matchmakingState = value;
			EventManager.Trigger<MatchmakingStateChanged>(new MatchmakingStateChanged(oldMatchmakingState, GlobalStateManager.matchmakingState));
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x060000E8 RID: 232 RVA: 0x00004341 File Offset: 0x00002541
	// (set) Token: 0x060000E9 RID: 233 RVA: 0x00004348 File Offset: 0x00002548
	public static MmrResult? PendingMmrResult
	{
		get
		{
			return GlobalStateManager.pendingMmrResult;
		}
		internal set
		{
			if (GlobalStateManager.pendingMmrResult == value)
			{
				return;
			}
			MmrResult? oldPendingMmrResult = GlobalStateManager.pendingMmrResult;
			GlobalStateManager.pendingMmrResult = value;
			EventManager.Trigger<PendingMmrResultChanged>(new PendingMmrResultChanged(oldPendingMmrResult, GlobalStateManager.pendingMmrResult));
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x060000EA RID: 234 RVA: 0x000043AC File Offset: 0x000025AC
	// (set) Token: 0x060000EB RID: 235 RVA: 0x000043B3 File Offset: 0x000025B3
	public static InteractionTarget InteractionTarget
	{
		get
		{
			return GlobalStateManager.interactionTarget;
		}
		internal set
		{
			if (GlobalStateManager.interactionTarget.Equals(value))
			{
				return;
			}
			InteractionTarget oldInteractionTarget = GlobalStateManager.interactionTarget;
			GlobalStateManager.interactionTarget = value;
			EventManager.Trigger<InteractionTargetChanged>(new InteractionTargetChanged(oldInteractionTarget, GlobalStateManager.interactionTarget));
		}
	}

	// Token: 0x060000EC RID: 236 RVA: 0x000043DD File Offset: 0x000025DD
	internal static void ResetServer()
	{
		GlobalStateManager.server = default(Server);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000043EA File Offset: 0x000025EA
	internal static void ResetGameState()
	{
		GlobalStateManager.gameState = default(GameState);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000043F7 File Offset: 0x000025F7
	internal static void ResetGameModeClientConfig()
	{
		GlobalStateManager.gameModeClientConfig = default(GameModeClientConfig);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00004404 File Offset: 0x00002604
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		GlobalStateManager.uiState = default(UIState);
		GlobalStateManager.uiNavigation = new UINavigation();
		GlobalStateManager.appearancePreview = new AppearancePreview();
		GlobalStateManager.isMouseOverUI = false;
		GlobalStateManager.uiPhase = UIPhase.None;
		GlobalStateManager.connectionState = new ConnectionState();
		GlobalStateManager.reconnectionState = new ReconnectionState();
		GlobalStateManager.keyBindRebindState = default(KeyBindRebindState);
		GlobalStateManager.mousePollingRateWarningPhase = MousePollingRateWarningPhase.None;
		GlobalStateManager.playerState = default(PlayerState);
		GlobalStateManager.serverState = default(ServerState);
		GlobalStateManager.server = default(Server);
		GlobalStateManager.gameState = default(GameState);
		GlobalStateManager.tutorialProgress = default(TutorialProgress);
		GlobalStateManager.gameModeClientConfig = default(GameModeClientConfig);
		GlobalStateManager.musicPlaybackState = default(MusicPlaybackState);
		GlobalStateManager.backendConnectionPhase = BackendConnectionPhase.Disconnected;
		GlobalStateManager.serverDeploymentPhase = ServerDeploymentPhase.None;
		GlobalStateManager.probeRttMeasurement = new ProbeRttMeasurement();
		GlobalStateManager.matchmakingState = new MatchmakingState(MatchmakingPhase.Idle, MatchmakingStartBlock.LoggedOut, null, 0, false);
		GlobalStateManager.pendingMmrResult = null;
		GlobalStateManager.interactionTarget = default(InteractionTarget);
	}

	// Token: 0x04000046 RID: 70
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("GlobalStateManager");

	// Token: 0x04000047 RID: 71
	[AutoStaticsCleanup]
	private static UIState uiState = default(UIState);

	// Token: 0x04000048 RID: 72
	[AutoStaticsCleanup]
	private static UINavigation uiNavigation = new UINavigation();

	// Token: 0x04000049 RID: 73
	[AutoStaticsCleanup]
	private static AppearancePreview appearancePreview = new AppearancePreview();

	// Token: 0x0400004A RID: 74
	[AutoStaticsCleanup]
	private static bool isMouseOverUI;

	// Token: 0x0400004B RID: 75
	[AutoStaticsCleanup]
	private static UIPhase uiPhase;

	// Token: 0x0400004C RID: 76
	[AutoStaticsCleanup]
	private static ConnectionState connectionState = new ConnectionState();

	// Token: 0x0400004D RID: 77
	[AutoStaticsCleanup]
	private static ReconnectionState reconnectionState = new ReconnectionState();

	// Token: 0x0400004E RID: 78
	[AutoStaticsCleanup]
	private static KeyBindRebindState keyBindRebindState = default(KeyBindRebindState);

	// Token: 0x0400004F RID: 79
	[AutoStaticsCleanup]
	private static MousePollingRateWarningPhase mousePollingRateWarningPhase;

	// Token: 0x04000050 RID: 80
	[AutoStaticsCleanup]
	private static PlayerState playerState;

	// Token: 0x04000051 RID: 81
	[AutoStaticsCleanup]
	private static ServerState serverState;

	// Token: 0x04000052 RID: 82
	[AutoStaticsCleanup]
	private static Server server;

	// Token: 0x04000053 RID: 83
	[AutoStaticsCleanup]
	private static GameState gameState;

	// Token: 0x04000054 RID: 84
	[AutoStaticsCleanup]
	private static TutorialProgress tutorialProgress;

	// Token: 0x04000055 RID: 85
	[AutoStaticsCleanup]
	private static GameModeClientConfig gameModeClientConfig;

	// Token: 0x04000056 RID: 86
	[AutoStaticsCleanup]
	private static MusicPlaybackState musicPlaybackState;

	// Token: 0x04000057 RID: 87
	[AutoStaticsCleanup]
	private static BackendConnectionPhase backendConnectionPhase;

	// Token: 0x04000058 RID: 88
	[AutoStaticsCleanup]
	private static ServerDeploymentPhase serverDeploymentPhase;

	// Token: 0x04000059 RID: 89
	[AutoStaticsCleanup]
	private static ProbeRttMeasurement probeRttMeasurement = new ProbeRttMeasurement();

	// Token: 0x0400005A RID: 90
	[AutoStaticsCleanup]
	private static MatchmakingState matchmakingState = new MatchmakingState(MatchmakingPhase.Idle, MatchmakingStartBlock.LoggedOut, null, 0, false);

	// Token: 0x0400005B RID: 91
	[AutoStaticsCleanup]
	private static MmrResult? pendingMmrResult;

	// Token: 0x0400005C RID: 92
	[AutoStaticsCleanup]
	private static InteractionTarget interactionTarget;

	// Token: 0x0400005D RID: 93
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(GlobalStateManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "GlobalStateManager");
}
