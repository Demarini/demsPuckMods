using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class GlobalStateManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("GlobalStateManager");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static UIState uiState = default(UIState);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static UINavigation uiNavigation = new UINavigation();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static AppearancePreview appearancePreview = new AppearancePreview();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool isMouseOverUI;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static UIPhase uiPhase;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ConnectionState connectionState = new ConnectionState();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ReconnectionState reconnectionState = new ReconnectionState();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static KeyBindRebindState keyBindRebindState = default(KeyBindRebindState);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static MousePollingRateWarningPhase mousePollingRateWarningPhase;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PlayerState playerState;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ServerState serverState;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Server server;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static GameState gameState;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static TutorialProgress tutorialProgress;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static GameModeClientConfig gameModeClientConfig;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static MusicPlaybackState musicPlaybackState;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static BackendConnectionPhase backendConnectionPhase;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ServerDeploymentPhase serverDeploymentPhase;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PatreonLinkPhase patreonLinkPhase;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ProbeRttMeasurement probeRttMeasurement = new ProbeRttMeasurement();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static MatchmakingState matchmakingState = new MatchmakingState(MatchmakingPhase.Idle, MatchmakingStartBlock.LoggedOut);

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static MmrResult? pendingMmrResult;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static InteractionTarget interactionTarget;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		uiState = default(UIState);
		uiNavigation = new UINavigation();
		appearancePreview = new AppearancePreview();
		isMouseOverUI = false;
		uiPhase = UIPhase.None;
		connectionState = new ConnectionState();
		reconnectionState = new ReconnectionState();
		keyBindRebindState = default(KeyBindRebindState);
		mousePollingRateWarningPhase = MousePollingRateWarningPhase.None;
		playerState = default(PlayerState);
		serverState = default(ServerState);
		server = default(Server);
		gameState = default(GameState);
		tutorialProgress = default(TutorialProgress);
		gameModeClientConfig = default(GameModeClientConfig);
		musicPlaybackState = default(MusicPlaybackState);
		backendConnectionPhase = BackendConnectionPhase.Disconnected;
		serverDeploymentPhase = ServerDeploymentPhase.None;
		patreonLinkPhase = PatreonLinkPhase.None;
		probeRttMeasurement = new ProbeRttMeasurement();
		matchmakingState = new MatchmakingState(MatchmakingPhase.Idle, MatchmakingStartBlock.LoggedOut);
		pendingMmrResult = null;
		interactionTarget = default(InteractionTarget);
	}, "GlobalStateManager");

	public static UIState UIState
	{
		get
		{
			return uiState;
		}
		set
		{
			if (!uiState.Equals(value))
			{
				UIState oldUIState = uiState;
				uiState = value;
				EventManager.Trigger(new UIStateChanged(oldUIState, uiState));
			}
		}
	}

	public static UINavigation UINavigation
	{
		get
		{
			return uiNavigation;
		}
		set
		{
			if (!uiNavigation.Equals(value))
			{
				UINavigation oldUINavigation = uiNavigation;
				uiNavigation = value;
				EventManager.Trigger(new UINavigationChanged(oldUINavigation, uiNavigation));
			}
		}
	}

	public static AppearancePreview AppearancePreview
	{
		get
		{
			return appearancePreview;
		}
		internal set
		{
			if (!appearancePreview.Equals(value))
			{
				AppearancePreview oldAppearancePreview = appearancePreview;
				appearancePreview = value;
				EventManager.Trigger(new AppearancePreviewChanged(oldAppearancePreview, appearancePreview));
			}
		}
	}

	public static bool IsMouseOverUI
	{
		get
		{
			return isMouseOverUI;
		}
		set
		{
			if (isMouseOverUI != value)
			{
				bool oldIsMouseOverUI = isMouseOverUI;
				isMouseOverUI = value;
				EventManager.Trigger(new IsMouseOverUIChanged(oldIsMouseOverUI, isMouseOverUI));
			}
		}
	}

	public static UIPhase UIPhase
	{
		get
		{
			return uiPhase;
		}
		internal set
		{
			if (uiPhase != value)
			{
				UIPhase oldUIPhase = uiPhase;
				uiPhase = value;
				EventManager.Trigger(new UIPhaseChanged(oldUIPhase, uiPhase));
			}
		}
	}

	public static ConnectionState ConnectionState
	{
		get
		{
			return connectionState;
		}
		internal set
		{
			if (!connectionState.Equals(value))
			{
				ConnectionState oldConnectionState = connectionState;
				connectionState = value;
				EventManager.Trigger(new ConnectionStateChanged(oldConnectionState, connectionState));
			}
		}
	}

	public static ReconnectionState ReconnectionState
	{
		get
		{
			return reconnectionState;
		}
		internal set
		{
			if (!reconnectionState.Equals(value))
			{
				ReconnectionState oldReconnectionState = reconnectionState;
				reconnectionState = value;
				EventManager.Trigger(new ReconnectionStateChanged(oldReconnectionState, reconnectionState));
			}
		}
	}

	public static KeyBindRebindState KeyBindRebindState
	{
		get
		{
			return keyBindRebindState;
		}
		internal set
		{
			if (!keyBindRebindState.Equals(value))
			{
				KeyBindRebindState oldKeyBindRebindState = keyBindRebindState;
				keyBindRebindState = value;
				EventManager.Trigger(new KeyBindRebindStateChanged(oldKeyBindRebindState, keyBindRebindState));
			}
		}
	}

	public static MousePollingRateWarningPhase MousePollingRateWarningPhase
	{
		get
		{
			return mousePollingRateWarningPhase;
		}
		internal set
		{
			if (mousePollingRateWarningPhase != value)
			{
				MousePollingRateWarningPhase oldMousePollingRateWarningPhase = mousePollingRateWarningPhase;
				mousePollingRateWarningPhase = value;
				EventManager.Trigger(new MousePollingRateWarningPhaseChanged(oldMousePollingRateWarningPhase, mousePollingRateWarningPhase));
			}
		}
	}

	public static PlayerState PlayerState
	{
		get
		{
			return playerState;
		}
		internal set
		{
			if (!playerState.Equals(value))
			{
				PlayerState oldPlayerState = playerState;
				playerState = value;
				EventManager.Trigger(new PlayerStateChanged(oldPlayerState, playerState));
			}
		}
	}

	public static ServerState ServerState
	{
		get
		{
			return serverState;
		}
		internal set
		{
			if (!serverState.Equals(value))
			{
				ServerState oldServerState = serverState;
				serverState = value;
				EventManager.Trigger(new ServerStateChanged(oldServerState, serverState));
			}
		}
	}

	public static Server Server
	{
		get
		{
			return server;
		}
		internal set
		{
			if (!server.Equals(value))
			{
				Server oldServer = server;
				server = value;
				EventManager.Trigger(new ServerChanged(oldServer, server));
			}
		}
	}

	public static GameState GameState
	{
		get
		{
			return gameState;
		}
		internal set
		{
			if (!gameState.Equals(value))
			{
				GameState oldGameState = gameState;
				gameState = value;
				EventManager.Trigger(new GameStateChanged(oldGameState, gameState));
			}
		}
	}

	public static TutorialProgress TutorialProgress
	{
		get
		{
			return tutorialProgress;
		}
		internal set
		{
			if (!tutorialProgress.Equals(value))
			{
				TutorialProgress oldProgress = tutorialProgress;
				tutorialProgress = value;
				EventManager.Trigger(new TutorialProgressChanged(oldProgress, tutorialProgress));
			}
		}
	}

	public static GameModeClientConfig GameModeClientConfig
	{
		get
		{
			return gameModeClientConfig;
		}
		internal set
		{
			if (!gameModeClientConfig.Equals(value))
			{
				GameModeClientConfig oldClientConfig = gameModeClientConfig;
				gameModeClientConfig = value;
				EventManager.Trigger(new GameModeClientConfigChanged(oldClientConfig, gameModeClientConfig));
			}
		}
	}

	public static MusicPlaybackState MusicPlaybackState
	{
		get
		{
			return musicPlaybackState;
		}
		internal set
		{
			if (!musicPlaybackState.Equals(value))
			{
				MusicPlaybackState oldMusicPlaybackState = musicPlaybackState;
				musicPlaybackState = value;
				EventManager.Trigger(new MusicPlaybackStateChanged(oldMusicPlaybackState, musicPlaybackState));
			}
		}
	}

	public static BackendConnectionPhase BackendConnectionPhase
	{
		get
		{
			return backendConnectionPhase;
		}
		internal set
		{
			if (backendConnectionPhase != value)
			{
				BackendConnectionPhase oldBackendConnectionPhase = backendConnectionPhase;
				backendConnectionPhase = value;
				EventManager.Trigger(new BackendConnectionPhaseChanged(oldBackendConnectionPhase, backendConnectionPhase));
			}
		}
	}

	public static ServerDeploymentPhase ServerDeploymentPhase
	{
		get
		{
			return serverDeploymentPhase;
		}
		internal set
		{
			if (serverDeploymentPhase != value)
			{
				ServerDeploymentPhase oldServerDeploymentPhase = serverDeploymentPhase;
				serverDeploymentPhase = value;
				EventManager.Trigger(new ServerDeploymentPhaseChanged(oldServerDeploymentPhase, serverDeploymentPhase));
			}
		}
	}

	public static PatreonLinkPhase PatreonLinkPhase
	{
		get
		{
			return patreonLinkPhase;
		}
		internal set
		{
			if (patreonLinkPhase != value)
			{
				PatreonLinkPhase oldPatreonLinkPhase = patreonLinkPhase;
				patreonLinkPhase = value;
				EventManager.Trigger(new PatreonLinkPhaseChanged(oldPatreonLinkPhase, patreonLinkPhase));
			}
		}
	}

	public static ProbeRttMeasurement ProbeRttMeasurement
	{
		get
		{
			return probeRttMeasurement;
		}
		internal set
		{
			if (!probeRttMeasurement.Equals(value))
			{
				ProbeRttMeasurement oldProbeRttMeasurement = probeRttMeasurement;
				probeRttMeasurement = value;
				EventManager.Trigger(new ProbeRttMeasurementChanged(oldProbeRttMeasurement, probeRttMeasurement));
			}
		}
	}

	public static MatchmakingState MatchmakingState
	{
		get
		{
			return matchmakingState;
		}
		internal set
		{
			if (!(matchmakingState == value))
			{
				MatchmakingState oldMatchmakingState = matchmakingState;
				matchmakingState = value;
				EventManager.Trigger(new MatchmakingStateChanged(oldMatchmakingState, matchmakingState));
			}
		}
	}

	public static MmrResult? PendingMmrResult
	{
		get
		{
			return pendingMmrResult;
		}
		internal set
		{
			if (!(pendingMmrResult == value))
			{
				MmrResult? oldPendingMmrResult = pendingMmrResult;
				pendingMmrResult = value;
				EventManager.Trigger(new PendingMmrResultChanged(oldPendingMmrResult, pendingMmrResult));
			}
		}
	}

	public static InteractionTarget InteractionTarget
	{
		get
		{
			return interactionTarget;
		}
		internal set
		{
			if (!interactionTarget.Equals(value))
			{
				InteractionTarget oldInteractionTarget = interactionTarget;
				interactionTarget = value;
				EventManager.Trigger(new InteractionTargetChanged(oldInteractionTarget, interactionTarget));
			}
		}
	}

	internal static void ResetServer()
	{
		server = default(Server);
	}

	internal static void ResetGameState()
	{
		gameState = default(GameState);
	}

	internal static void ResetGameModeClientConfig()
	{
		gameModeClientConfig = default(GameModeClientConfig);
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		uiState = default(UIState);
		uiNavigation = new UINavigation();
		appearancePreview = new AppearancePreview();
		isMouseOverUI = false;
		uiPhase = UIPhase.None;
		connectionState = new ConnectionState();
		reconnectionState = new ReconnectionState();
		keyBindRebindState = default(KeyBindRebindState);
		mousePollingRateWarningPhase = MousePollingRateWarningPhase.None;
		playerState = default(PlayerState);
		serverState = default(ServerState);
		server = default(Server);
		gameState = default(GameState);
		tutorialProgress = default(TutorialProgress);
		gameModeClientConfig = default(GameModeClientConfig);
		musicPlaybackState = default(MusicPlaybackState);
		backendConnectionPhase = BackendConnectionPhase.Disconnected;
		serverDeploymentPhase = ServerDeploymentPhase.None;
		patreonLinkPhase = PatreonLinkPhase.None;
		probeRttMeasurement = new ProbeRttMeasurement();
		matchmakingState = new MatchmakingState(MatchmakingPhase.Idle, MatchmakingStartBlock.LoggedOut);
		pendingMmrResult = null;
		interactionTarget = default(InteractionTarget);
	}
}
