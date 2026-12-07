using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public static class SettingsManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SettingsManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static DebugMode debug;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float cameraAngle;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PlayerHandedness handedness;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PuckSpawnLocation practicePuckSpawnLocation;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showPuckSilhouette;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showPuckOutline;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showPuckElevation;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showPlayerUsernames;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float playerUsernamesFadeThreshold;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int maxMatchmakingPing;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static NetworkBuffering networkBuffering;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int practiceLatency;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool filterChatProfanity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Units units;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showGameUserInterface;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool hideMyIdentity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool hideOthersIdentity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool hideServerIdentity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool hideMySupporterLevel;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool hideMyAdminLevel;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showTeamColorBar;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float userInterfaceScale;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float chatOpacity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float chatScale;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float minimapOpacity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float minimapBackgroundOpacity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float minimapHorizontalPosition;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float minimapVerticalPosition;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float minimapScale;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showMinimapSticks;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showMinimapPuckElevation;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool showMinimapFallenIndicator;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float globalStickSensitivity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float horizontalStickSensitivity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float verticalStickSensitivity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float lookSensitivity;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float globalVolume;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float ambientVolume;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float gameVolume;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float voiceVolume;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float uIVolume;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float musicVolume;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static FullScreenMode fullScreenMode;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int displayIndex;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int resolutionIndex;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool vSync;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int fpsLimit;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static float fov;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ApplicationQuality quality;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static ShadowQuality shadowQuality;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool motionBlur;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PlayerTeam team;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static PlayerRole role;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static bool applyForBothTeams;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int flagID;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int mustacheID;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static int beardID;

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly Dictionary<(TeamRoleItemSlot Slot, PlayerTeam Team, PlayerRole Role), int> teamRoleItemIds = new Dictionary<(TeamRoleItemSlot, PlayerTeam, PlayerRole), int>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		debug = DebugMode.Off;
		cameraAngle = 0f;
		handedness = PlayerHandedness.None;
		practicePuckSpawnLocation = PuckSpawnLocation.OnIce;
		showPuckSilhouette = false;
		showPuckOutline = false;
		showPuckElevation = false;
		showPlayerUsernames = false;
		playerUsernamesFadeThreshold = 0f;
		maxMatchmakingPing = 0;
		networkBuffering = NetworkBuffering.Predictive;
		practiceLatency = 0;
		filterChatProfanity = false;
		units = Units.Metric;
		showGameUserInterface = false;
		hideMyIdentity = false;
		hideOthersIdentity = false;
		hideServerIdentity = false;
		hideMySupporterLevel = false;
		hideMyAdminLevel = false;
		showTeamColorBar = false;
		userInterfaceScale = 0f;
		chatOpacity = 0f;
		chatScale = 0f;
		minimapOpacity = 0f;
		minimapBackgroundOpacity = 0f;
		minimapHorizontalPosition = 0f;
		minimapVerticalPosition = 0f;
		minimapScale = 0f;
		showMinimapSticks = false;
		showMinimapPuckElevation = false;
		showMinimapFallenIndicator = false;
		globalStickSensitivity = 0f;
		horizontalStickSensitivity = 0f;
		verticalStickSensitivity = 0f;
		lookSensitivity = 0f;
		globalVolume = 0f;
		ambientVolume = 0f;
		gameVolume = 0f;
		voiceVolume = 0f;
		uIVolume = 0f;
		musicVolume = 0f;
		fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		displayIndex = 0;
		resolutionIndex = 0;
		vSync = false;
		fpsLimit = 0;
		fov = 0f;
		quality = ApplicationQuality.Low;
		shadowQuality = ShadowQuality.Low;
		motionBlur = false;
		team = PlayerTeam.None;
		role = PlayerRole.None;
		applyForBothTeams = false;
		flagID = 0;
		mustacheID = 0;
		beardID = 0;
		teamRoleItemIds.Clear();
	}, "SettingsManager");

	public static DebugMode Debug => debug;

	public static float CameraAngle => cameraAngle;

	public static PlayerHandedness Handedness => handedness;

	public static PuckSpawnLocation PracticePuckSpawnLocation => practicePuckSpawnLocation;

	public static bool ShowPuckSilhouette => showPuckSilhouette;

	public static bool ShowPuckOutline => showPuckOutline;

	public static bool ShowPuckElevation => showPuckElevation;

	public static bool ShowPlayerUsernames => showPlayerUsernames;

	public static float PlayerUsernamesFadeThreshold => playerUsernamesFadeThreshold;

	public static int MaxMatchmakingPing => maxMatchmakingPing;

	public static NetworkBuffering NetworkBuffering => networkBuffering;

	public static int PracticeLatency => practiceLatency;

	public static bool FilterChatProfanity => filterChatProfanity;

	public static Units Units => units;

	public static bool ShowGameUserInterface => showGameUserInterface;

	public static bool HideMyIdentity => hideMyIdentity;

	public static bool HideOthersIdentity => hideOthersIdentity;

	public static bool HideServerIdentity => hideServerIdentity;

	public static bool HideMySupporterLevel => hideMySupporterLevel;

	public static bool HideMyAdminLevel => hideMyAdminLevel;

	public static bool ShowTeamColorBar => showTeamColorBar;

	public static float UserInterfaceScale => userInterfaceScale;

	public static float ChatOpacity => chatOpacity;

	public static float ChatScale => chatScale;

	public static float MinimapOpacity => minimapOpacity;

	public static float MinimapBackgroundOpacity => minimapBackgroundOpacity;

	public static float MinimapHorizontalPosition => minimapHorizontalPosition;

	public static float MinimapVerticalPosition => minimapVerticalPosition;

	public static float MinimapScale => minimapScale;

	public static bool ShowMinimapSticks => showMinimapSticks;

	public static bool ShowMinimapPuckElevation => showMinimapPuckElevation;

	public static bool ShowMinimapFallenIndicator => showMinimapFallenIndicator;

	public static float GlobalStickSensitivity => globalStickSensitivity;

	public static float HorizontalStickSensitivity => horizontalStickSensitivity;

	public static float VerticalStickSensitivity => verticalStickSensitivity;

	public static float LookSensitivity => lookSensitivity;

	public static float GlobalVolume => globalVolume;

	public static float AmbientVolume => ambientVolume;

	public static float GameVolume => gameVolume;

	public static float VoiceVolume => voiceVolume;

	public static float UIVolume => uIVolume;

	public static float MusicVolume => musicVolume;

	public static FullScreenMode FullScreenMode => fullScreenMode;

	public static int DisplayIndex => displayIndex;

	public static int ResolutionIndex => resolutionIndex;

	public static bool VSync => vSync;

	public static int FpsLimit => fpsLimit;

	public static float Fov => fov;

	public static ApplicationQuality Quality => quality;

	public static ShadowQuality ShadowQuality => shadowQuality;

	public static bool MotionBlur => motionBlur;

	public static PlayerTeam Team => team;

	public static PlayerRole Role => role;

	public static bool ApplyForBothTeams => applyForBothTeams;

	public static int FlagID => flagID;

	public static int MustacheID => mustacheID;

	public static int BeardID => beardID;

	public static void Initialize()
	{
		GlobalStateManager.AppearancePreview = new AppearancePreview();
		debug = SaveManager.GetEnum("debug", DebugMode.Off);
		cameraAngle = SaveManager.GetFloat("cameraAngle", 30f);
		handedness = SaveManager.GetEnum("handedness", PlayerHandedness.Right);
		practicePuckSpawnLocation = SaveManager.GetEnum("practicePuckSpawnLocation", PuckSpawnLocation.OnIce);
		showPuckSilhouette = SaveManager.GetBool("showPuckSilhouette", defaultValue: true);
		showPuckOutline = SaveManager.GetBool("showPuckOutline", defaultValue: false);
		showPuckElevation = SaveManager.GetBool("showPuckElevation", defaultValue: true);
		showPlayerUsernames = SaveManager.GetBool("showPlayerUsernames", defaultValue: false);
		playerUsernamesFadeThreshold = SaveManager.GetFloat("playerUsernamesFadeThreshold", 1f);
		maxMatchmakingPing = SaveManager.GetInt("maxMatchmakingPing", 50);
		networkBuffering = SaveManager.GetEnum("networkBuffering", NetworkBuffering.Responsive);
		practiceLatency = SaveManager.GetInt("practiceLatency", 40);
		filterChatProfanity = SaveManager.GetBool("filterChatProfanity", defaultValue: true);
		units = SaveManager.GetEnum("units", Units.Metric);
		showGameUserInterface = SaveManager.GetBool("showGameUserInterface", defaultValue: true);
		hideMyIdentity = SaveManager.GetBool("hideMyIdentity", defaultValue: false);
		hideOthersIdentity = SaveManager.GetBool("hideOthersIdentity", defaultValue: false);
		hideServerIdentity = SaveManager.GetBool("hideServerIdentity", defaultValue: false);
		hideMySupporterLevel = SaveManager.GetBool("hideMyPatreonLevel", defaultValue: false);
		hideMyAdminLevel = SaveManager.GetBool("hideMyAdminLevel", defaultValue: false);
		showTeamColorBar = SaveManager.GetBool("showTeamColorBar", defaultValue: true);
		userInterfaceScale = SaveManager.GetFloat("userInterfaceScale", 1f);
		chatOpacity = SaveManager.GetFloat("chatOpacity", 1f);
		chatScale = SaveManager.GetFloat("chatScale", 1f);
		minimapOpacity = SaveManager.GetFloat("minimapOpacity", 1f);
		minimapBackgroundOpacity = SaveManager.GetFloat("minimapBackgroundOpacity", 1f);
		minimapHorizontalPosition = SaveManager.GetFloat("minimapHorizontalPosition", 100f);
		minimapVerticalPosition = SaveManager.GetFloat("minimapVerticalPosition", 0f);
		minimapScale = SaveManager.GetFloat("minimapScale", 1f);
		showMinimapSticks = SaveManager.GetBool("showMinimapSticks", defaultValue: true);
		showMinimapPuckElevation = SaveManager.GetBool("showMinimapPuckElevation", defaultValue: true);
		showMinimapFallenIndicator = SaveManager.GetBool("showMinimapFallenIndicator", defaultValue: true);
		globalStickSensitivity = SaveManager.GetFloat("globalStickSensitivity", 0.2f);
		horizontalStickSensitivity = SaveManager.GetFloat("horizontalStickSensitivity", 1f);
		verticalStickSensitivity = SaveManager.GetFloat("verticalStickSensitivity", 1f);
		lookSensitivity = SaveManager.GetFloat("lookSensitivity", 0.2f);
		globalVolume = SaveManager.GetFloat("globalVolume", 0.5f);
		ambientVolume = SaveManager.GetFloat("ambientVolume", 1f);
		gameVolume = SaveManager.GetFloat("gameVolume", 1f);
		voiceVolume = SaveManager.GetFloat("voiceVolume", 1f);
		uIVolume = SaveManager.GetFloat("uiVolume", 1f);
		musicVolume = SaveManager.GetFloat("musicVolume", 1f);
		fullScreenMode = SaveManager.GetEnum("fullScreenMode", FullScreenMode.FullScreenWindow);
		displayIndex = SaveManager.GetInt("displayIndex", 0);
		resolutionIndex = SaveManager.GetInt("resolutionIndex", -1);
		vSync = SaveManager.GetBool("vSync", defaultValue: false);
		fpsLimit = SaveManager.GetInt("fpsLimit", 240);
		fov = SaveManager.GetFloat("fov", 100f);
		quality = SaveManager.GetEnum("quality", ApplicationQuality.High);
		shadowQuality = SaveManager.GetEnum("shadowQuality", ShadowQuality.High);
		motionBlur = SaveManager.GetBool("motionBlur", defaultValue: true);
		team = SaveManager.GetEnum("team", PlayerTeam.Blue);
		role = SaveManager.GetEnum("role", PlayerRole.Attacker);
		applyForBothTeams = SaveManager.GetBool("applyForBothTeams", defaultValue: false);
		flagID = SaveManager.GetInt("flagID", -1);
		mustacheID = SaveManager.GetInt("mustacheID", -1);
		beardID = SaveManager.GetInt("beardID", -1);
		LoadTeamRoleItemIds();
		eventListener.Subscribe<SettingsResetRequested>(OnSettingsResetRequested);
		AddSettingsEventListeners();
		AddAppearanceEventListeners();
		InputManager.Debug1Action.performed += OnDebug1ActionPerformed;
	}

	public static void Dispose()
	{
		InputManager.Debug1Action.performed -= OnDebug1ActionPerformed;
		eventListener.Dispose();
	}

	public static void ResetToDefault()
	{
		UpdateDebug(DebugMode.Off);
		UpdateCameraAngle(30f);
		UpdateHandedness(PlayerHandedness.Right);
		UpdatePracticePuckSpawnLocation(PuckSpawnLocation.OnIce);
		UpdateShowPuckSilhouette(value: true);
		UpdateShowPuckOutline(value: false);
		UpdateShowPuckElevation(value: true);
		UpdateShowPlayerUsernames(value: false);
		UpdatePlayerUsernamesFadeThreshold(1f);
		UpdateMaxMatchmakingPing(50);
		UpdateNetworkBuffering(NetworkBuffering.Responsive);
		UpdatePracticeLatency(40);
		UpdateFilterChatProfanity(value: true);
		UpdateUnits(Units.Metric);
		UpdateShowGameUserInterface(value: true);
		UpdateHideMyIdentity(value: false);
		UpdateHideOthersIdentity(value: false);
		UpdateHideServerIdentity(value: false);
		UpdateHideMySupporterLevel(value: false);
		UpdateHideMyAdminLevel(value: false);
		UpdateShowTeamColorBar(value: true);
		UpdateUserInterfaceScale(1f);
		UpdateChatOpacity(1f);
		UpdateChatScale(1f);
		UpdateMinimapOpacity(1f);
		UpdateMinimapBackgroundOpacity(1f);
		UpdateMinimapHorizontalPosition(100f);
		UpdateMinimapVerticalPosition(0f);
		UpdateMinimapScale(1f);
		UpdateShowMinimapSticks(value: true);
		UpdateShowMinimapPuckElevation(value: true);
		UpdateShowMinimapFallenIndicator(value: true);
		UpdateGlobalStickSensitivity(0.2f);
		UpdateHorizontalStickSensitivity(1f);
		UpdateVerticalStickSensitivity(1f);
		UpdateLookSensitivity(0.2f);
		UpdateGlobalVolume(0.5f);
		UpdateAmbientVolume(1f);
		UpdateGameVolume(1f);
		UpdateVoiceVolume(1f);
		UpdateUIVolume(1f);
		UpdateMusicVolume(1f);
		UpdateFullScreenMode(FullScreenMode.FullScreenWindow);
		UpdateDisplayIndex(0);
		UpdateResolutionIndex(-1);
		UpdateVSync(value: false);
		UpdateFpsLimit(240);
		UpdateFov(100f);
		UpdateQuality(ApplicationQuality.High);
		UpdateShadowQuality(ShadowQuality.High);
		UpdateMotionBlur(value: true);
		UpdateTeam(PlayerTeam.Blue);
		UpdateRole(PlayerRole.Attacker);
		UpdateApplyForBothTeams(value: false);
		UpdateFlagID(-1);
		UpdateMustacheID(-1);
		UpdateBeardID(-1);
		ResetTeamRoleItemIds();
	}

	private static void ApplySetting<TValue, TEvent>(ref TValue field, TValue value, string key, Action<string, TValue> save, Func<TValue, TValue, TEvent> createChanged)
	{
		if (!EqualityComparer<TValue>.Default.Equals(field, value))
		{
			TValue arg = field;
			field = value;
			save(key, value);
			EventManager.Trigger(createChanged(arg, value));
			EventManager.Trigger(new SettingChanged(key));
		}
	}

	public static int GetTeamRoleItemId(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role)
	{
		if (!teamRoleItemIds.TryGetValue((slot, team, role), out var value))
		{
			return -1;
		}
		return value;
	}

	private static void LoadTeamRoleItemIds()
	{
		teamRoleItemIds.Clear();
		foreach (var (teamRoleItemSlot, item, item2) in GetTeamRoleItemKeys())
		{
			teamRoleItemIds[(teamRoleItemSlot, item, item2)] = SaveManager.GetInt(GetTeamRoleItemSaveKey(teamRoleItemSlot, item, item2), GetDefaultTeamRoleItemId(teamRoleItemSlot, item, item2));
		}
	}

	private static void ResetTeamRoleItemIds()
	{
		foreach (var (slot, playerTeam, playerRole) in GetTeamRoleItemKeys())
		{
			UpdateTeamRoleItemId(slot, playerTeam, playerRole, GetDefaultTeamRoleItemId(slot, playerTeam, playerRole));
		}
	}

	private static IEnumerable<(TeamRoleItemSlot Slot, PlayerTeam Team, PlayerRole Role)> GetTeamRoleItemKeys()
	{
		foreach (TeamRoleItemSlot slot in Enum.GetValues(typeof(TeamRoleItemSlot)))
		{
			PlayerTeam[] array = new PlayerTeam[2]
			{
				PlayerTeam.Blue,
				PlayerTeam.Red
			};
			foreach (PlayerTeam team in array)
			{
				PlayerRole[] array2 = new PlayerRole[2]
				{
					PlayerRole.Attacker,
					PlayerRole.Goalie
				};
				foreach (PlayerRole item in array2)
				{
					yield return (Slot: slot, Team: team, Role: item);
				}
			}
		}
	}

	private static void UpdateTeamRoleItemId(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role, int value)
	{
		if (teamRoleItemIds.TryGetValue((slot, team, role), out var value2) && value2 != value)
		{
			teamRoleItemIds[(slot, team, role)] = value;
			string teamRoleItemSaveKey = GetTeamRoleItemSaveKey(slot, team, role);
			SaveManager.SetInt(teamRoleItemSaveKey, value);
			TriggerTeamRoleItemIdChanged(slot, team, role, value2, value);
			EventManager.Trigger(new SettingChanged(teamRoleItemSaveKey));
		}
	}

	private static void TriggerTeamRoleItemIdChanged(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role, int oldValue, int newValue)
	{
		switch (slot)
		{
		case TeamRoleItemSlot.Headgear:
			EventManager.Trigger(new HeadgearIDChanged(team, role, oldValue, newValue));
			break;
		case TeamRoleItemSlot.Jersey:
			EventManager.Trigger(new JerseyIDChanged(team, role, oldValue, newValue));
			break;
		case TeamRoleItemSlot.StickSkin:
			EventManager.Trigger(new StickSkinIDChanged(team, role, oldValue, newValue));
			break;
		case TeamRoleItemSlot.StickShaftTape:
			EventManager.Trigger(new StickShaftTapeIDChanged(team, role, oldValue, newValue));
			break;
		case TeamRoleItemSlot.StickBladeTape:
			EventManager.Trigger(new StickBladeTapeIDChanged(team, role, oldValue, newValue));
			break;
		}
	}

	private static string GetTeamRoleItemSaveKey(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role)
	{
		return string.Format("{0}{1}{2}", slot switch
		{
			TeamRoleItemSlot.Headgear => "headgearID", 
			TeamRoleItemSlot.Jersey => "jerseyID", 
			TeamRoleItemSlot.StickSkin => "stickSkinID", 
			TeamRoleItemSlot.StickShaftTape => "stickShaftTapeID", 
			_ => "stickBladeTapeID", 
		}, team, role);
	}

	private static int GetDefaultTeamRoleItemId(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role)
	{
		switch (slot)
		{
		case TeamRoleItemSlot.Headgear:
			switch (team)
			{
			case PlayerTeam.Blue:
				switch (role)
				{
				case PlayerRole.Attacker:
					return 513;
				case PlayerRole.Goalie:
					return 527;
				}
				break;
			case PlayerTeam.Red:
				switch (role)
				{
				case PlayerRole.Attacker:
					return 513;
				case PlayerRole.Goalie:
					return 527;
				}
				break;
			}
			break;
		case TeamRoleItemSlot.Jersey:
			switch (team)
			{
			case PlayerTeam.Blue:
				switch (role)
				{
				case PlayerRole.Attacker:
					return 2048;
				case PlayerRole.Goalie:
					return 2048;
				}
				break;
			case PlayerTeam.Red:
				switch (role)
				{
				case PlayerRole.Attacker:
					return 2048;
				case PlayerRole.Goalie:
					return 2048;
				}
				break;
			}
			break;
		case TeamRoleItemSlot.StickSkin:
			switch (team)
			{
			case PlayerTeam.Blue:
				switch (role)
				{
				case PlayerRole.Attacker:
					return 2621;
				case PlayerRole.Goalie:
					return 2621;
				}
				break;
			case PlayerTeam.Red:
				switch (role)
				{
				case PlayerRole.Attacker:
					return 2621;
				case PlayerRole.Goalie:
					return 2621;
				}
				break;
			}
			break;
		case TeamRoleItemSlot.StickShaftTape:
			switch (team)
			{
			case PlayerTeam.Blue:
				switch (role)
				{
				case PlayerRole.Attacker:
					return -1;
				case PlayerRole.Goalie:
					return -1;
				}
				break;
			case PlayerTeam.Red:
				switch (role)
				{
				case PlayerRole.Attacker:
					return -1;
				case PlayerRole.Goalie:
					return -1;
				}
				break;
			}
			break;
		case TeamRoleItemSlot.StickBladeTape:
			switch (team)
			{
			case PlayerTeam.Blue:
				switch (role)
				{
				case PlayerRole.Attacker:
					return -1;
				case PlayerRole.Goalie:
					return -1;
				}
				break;
			case PlayerTeam.Red:
				switch (role)
				{
				case PlayerRole.Attacker:
					return -1;
				case PlayerRole.Goalie:
					return -1;
				}
				break;
			}
			break;
		}
		return -1;
	}

	private static void UpdateDebug(DebugMode value)
	{
		ApplySetting(ref debug, value, "debug", SaveManager.SetEnum, (DebugMode oldValue, DebugMode newValue) => new DebugChanged(oldValue, newValue));
	}

	private static void UpdateCameraAngle(float value)
	{
		ApplySetting(ref cameraAngle, value, "cameraAngle", SaveManager.SetFloat, (float oldValue, float newValue) => new CameraAngleChanged(oldValue, newValue));
	}

	private static void UpdateHandedness(PlayerHandedness value)
	{
		ApplySetting(ref handedness, value, "handedness", SaveManager.SetEnum, (PlayerHandedness oldValue, PlayerHandedness newValue) => new HandednessChanged(oldValue, newValue));
	}

	private static void UpdatePracticePuckSpawnLocation(PuckSpawnLocation value)
	{
		ApplySetting(ref practicePuckSpawnLocation, value, "practicePuckSpawnLocation", SaveManager.SetEnum, (PuckSpawnLocation oldValue, PuckSpawnLocation newValue) => new PracticePuckSpawnLocationChanged(oldValue, newValue));
	}

	private static void UpdateShowPuckSilhouette(bool value)
	{
		ApplySetting(ref showPuckSilhouette, value, "showPuckSilhouette", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowPuckSilhouetteChanged(oldValue, newValue));
	}

	private static void UpdateShowPuckOutline(bool value)
	{
		ApplySetting(ref showPuckOutline, value, "showPuckOutline", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowPuckOutlineChanged(oldValue, newValue));
	}

	private static void UpdateShowPuckElevation(bool value)
	{
		ApplySetting(ref showPuckElevation, value, "showPuckElevation", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowPuckElevationChanged(oldValue, newValue));
	}

	private static void UpdateShowMinimapSticks(bool value)
	{
		ApplySetting(ref showMinimapSticks, value, "showMinimapSticks", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowMinimapSticksChanged(oldValue, newValue));
	}

	private static void UpdateShowMinimapPuckElevation(bool value)
	{
		ApplySetting(ref showMinimapPuckElevation, value, "showMinimapPuckElevation", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowMinimapPuckElevationChanged(oldValue, newValue));
	}

	private static void UpdateShowMinimapFallenIndicator(bool value)
	{
		ApplySetting(ref showMinimapFallenIndicator, value, "showMinimapFallenIndicator", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowMinimapFallenIndicatorChanged(oldValue, newValue));
	}

	private static void UpdateShowPlayerUsernames(bool value)
	{
		ApplySetting(ref showPlayerUsernames, value, "showPlayerUsernames", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowPlayerUsernamesChanged(oldValue, newValue));
	}

	private static void UpdatePlayerUsernamesFadeThreshold(float value)
	{
		ApplySetting(ref playerUsernamesFadeThreshold, value, "playerUsernamesFadeThreshold", SaveManager.SetFloat, (float oldValue, float newValue) => new PlayerUsernamesFadeThresholdChanged(oldValue, newValue));
	}

	private static void UpdateMaxMatchmakingPing(int value)
	{
		ApplySetting(ref maxMatchmakingPing, value, "maxMatchmakingPing", SaveManager.SetInt, (int oldValue, int newValue) => new MaxMatchmakingPingChanged(oldValue, newValue));
	}

	private static void UpdateNetworkBuffering(NetworkBuffering value)
	{
		ApplySetting(ref networkBuffering, value, "networkBuffering", SaveManager.SetEnum, (NetworkBuffering oldValue, NetworkBuffering newValue) => new NetworkBufferingChanged(oldValue, newValue));
	}

	private static void UpdatePracticeLatency(int value)
	{
		ApplySetting(ref practiceLatency, value, "practiceLatency", SaveManager.SetInt, (int oldValue, int newValue) => new PracticeLatencyChanged(oldValue, newValue));
	}

	private static void UpdateFilterChatProfanity(bool value)
	{
		ApplySetting(ref filterChatProfanity, value, "filterChatProfanity", SaveManager.SetBool, (bool oldValue, bool newValue) => new FilterChatProfanityChanged(oldValue, newValue));
	}

	private static void UpdateUnits(Units value)
	{
		ApplySetting(ref units, value, "units", SaveManager.SetEnum, (Units oldValue, Units newValue) => new UnitsChanged(oldValue, newValue));
	}

	private static void UpdateShowGameUserInterface(bool value)
	{
		ApplySetting(ref showGameUserInterface, value, "showGameUserInterface", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowGameUserInterfaceChanged(oldValue, newValue));
	}

	private static void UpdateHideMyIdentity(bool value)
	{
		ApplySetting(ref hideMyIdentity, value, "hideMyIdentity", SaveManager.SetBool, (bool oldValue, bool newValue) => new HideMyIdentityChanged(oldValue, newValue));
	}

	private static void UpdateHideOthersIdentity(bool value)
	{
		ApplySetting(ref hideOthersIdentity, value, "hideOthersIdentity", SaveManager.SetBool, (bool oldValue, bool newValue) => new HideOthersIdentityChanged(oldValue, newValue));
	}

	private static void UpdateHideServerIdentity(bool value)
	{
		ApplySetting(ref hideServerIdentity, value, "hideServerIdentity", SaveManager.SetBool, (bool oldValue, bool newValue) => new HideServerIdentityChanged(oldValue, newValue));
	}

	private static void UpdateHideMySupporterLevel(bool value)
	{
		ApplySetting(ref hideMySupporterLevel, value, "hideMyPatreonLevel", SaveManager.SetBool, (bool oldValue, bool newValue) => new HideMySupporterLevelChanged(oldValue, newValue));
	}

	private static void UpdateHideMyAdminLevel(bool value)
	{
		ApplySetting(ref hideMyAdminLevel, value, "hideMyAdminLevel", SaveManager.SetBool, (bool oldValue, bool newValue) => new HideMyAdminLevelChanged(oldValue, newValue));
	}

	private static void UpdateShowTeamColorBar(bool value)
	{
		ApplySetting(ref showTeamColorBar, value, "showTeamColorBar", SaveManager.SetBool, (bool oldValue, bool newValue) => new ShowTeamColorBarChanged(oldValue, newValue));
	}

	private static void UpdateUserInterfaceScale(float value)
	{
		ApplySetting(ref userInterfaceScale, value, "userInterfaceScale", SaveManager.SetFloat, (float oldValue, float newValue) => new UserInterfaceScaleChanged(oldValue, newValue));
	}

	private static void UpdateChatOpacity(float value)
	{
		ApplySetting(ref chatOpacity, value, "chatOpacity", SaveManager.SetFloat, (float oldValue, float newValue) => new ChatOpacityChanged(oldValue, newValue));
	}

	private static void UpdateChatScale(float value)
	{
		ApplySetting(ref chatScale, value, "chatScale", SaveManager.SetFloat, (float oldValue, float newValue) => new ChatScaleChanged(oldValue, newValue));
	}

	private static void UpdateMinimapOpacity(float value)
	{
		ApplySetting(ref minimapOpacity, value, "minimapOpacity", SaveManager.SetFloat, (float oldValue, float newValue) => new MinimapOpacityChanged(oldValue, newValue));
	}

	private static void UpdateMinimapBackgroundOpacity(float value)
	{
		ApplySetting(ref minimapBackgroundOpacity, value, "minimapBackgroundOpacity", SaveManager.SetFloat, (float oldValue, float newValue) => new MinimapBackgroundOpacityChanged(oldValue, newValue));
	}

	private static void UpdateMinimapHorizontalPosition(float value)
	{
		ApplySetting(ref minimapHorizontalPosition, value, "minimapHorizontalPosition", SaveManager.SetFloat, (float oldValue, float newValue) => new MinimapHorizontalPositionChanged(oldValue, newValue));
	}

	private static void UpdateMinimapVerticalPosition(float value)
	{
		ApplySetting(ref minimapVerticalPosition, value, "minimapVerticalPosition", SaveManager.SetFloat, (float oldValue, float newValue) => new MinimapVerticalPositionChanged(oldValue, newValue));
	}

	private static void UpdateMinimapScale(float value)
	{
		ApplySetting(ref minimapScale, value, "minimapScale", SaveManager.SetFloat, (float oldValue, float newValue) => new MinimapScaleChanged(oldValue, newValue));
	}

	private static void UpdateGlobalStickSensitivity(float value)
	{
		ApplySetting(ref globalStickSensitivity, value, "globalStickSensitivity", SaveManager.SetFloat, (float oldValue, float newValue) => new GlobalStickSensitivityChanged(oldValue, newValue));
	}

	private static void UpdateHorizontalStickSensitivity(float value)
	{
		ApplySetting(ref horizontalStickSensitivity, value, "horizontalStickSensitivity", SaveManager.SetFloat, (float oldValue, float newValue) => new HorizontalStickSensitivityChanged(oldValue, newValue));
	}

	private static void UpdateVerticalStickSensitivity(float value)
	{
		ApplySetting(ref verticalStickSensitivity, value, "verticalStickSensitivity", SaveManager.SetFloat, (float oldValue, float newValue) => new VerticalStickSensitivityChanged(oldValue, newValue));
	}

	private static void UpdateLookSensitivity(float value)
	{
		ApplySetting(ref lookSensitivity, value, "lookSensitivity", SaveManager.SetFloat, (float oldValue, float newValue) => new LookSensitivityChanged(oldValue, newValue));
	}

	private static void UpdateGlobalVolume(float value)
	{
		ApplySetting(ref globalVolume, value, "globalVolume", SaveManager.SetFloat, (float oldValue, float newValue) => new GlobalVolumeChanged(oldValue, newValue));
	}

	private static void UpdateAmbientVolume(float value)
	{
		ApplySetting(ref ambientVolume, value, "ambientVolume", SaveManager.SetFloat, (float oldValue, float newValue) => new AmbientVolumeChanged(oldValue, newValue));
	}

	private static void UpdateGameVolume(float value)
	{
		ApplySetting(ref gameVolume, value, "gameVolume", SaveManager.SetFloat, (float oldValue, float newValue) => new GameVolumeChanged(oldValue, newValue));
	}

	private static void UpdateVoiceVolume(float value)
	{
		ApplySetting(ref voiceVolume, value, "voiceVolume", SaveManager.SetFloat, (float oldValue, float newValue) => new VoiceVolumeChanged(oldValue, newValue));
	}

	private static void UpdateUIVolume(float value)
	{
		ApplySetting(ref uIVolume, value, "uiVolume", SaveManager.SetFloat, (float oldValue, float newValue) => new UIVolumeChanged(oldValue, newValue));
	}

	private static void UpdateMusicVolume(float value)
	{
		ApplySetting(ref musicVolume, value, "musicVolume", SaveManager.SetFloat, (float oldValue, float newValue) => new MusicVolumeChanged(oldValue, newValue));
	}

	private static void UpdateFullScreenMode(FullScreenMode value)
	{
		ApplySetting(ref fullScreenMode, value, "fullScreenMode", SaveManager.SetEnum, (FullScreenMode oldValue, FullScreenMode newValue) => new FullScreenModeChanged(oldValue, newValue));
	}

	private static void UpdateDisplayIndex(int value)
	{
		ApplySetting(ref displayIndex, value, "displayIndex", SaveManager.SetInt, (int oldValue, int newValue) => new DisplayIndexChanged(oldValue, newValue));
	}

	private static void UpdateResolutionIndex(int value)
	{
		ApplySetting(ref resolutionIndex, value, "resolutionIndex", SaveManager.SetInt, (int oldValue, int newValue) => new ResolutionIndexChanged(oldValue, newValue));
	}

	private static void UpdateVSync(bool value)
	{
		ApplySetting(ref vSync, value, "vSync", SaveManager.SetBool, (bool oldValue, bool newValue) => new VSyncChanged(oldValue, newValue));
	}

	private static void UpdateFpsLimit(int value)
	{
		ApplySetting(ref fpsLimit, value, "fpsLimit", SaveManager.SetInt, (int oldValue, int newValue) => new FpsLimitChanged(oldValue, newValue));
	}

	private static void UpdateFov(float value)
	{
		ApplySetting(ref fov, value, "fov", SaveManager.SetFloat, (float oldValue, float newValue) => new FovChanged(oldValue, newValue));
	}

	private static void UpdateQuality(ApplicationQuality value)
	{
		ApplySetting(ref quality, value, "quality", SaveManager.SetEnum, (ApplicationQuality oldValue, ApplicationQuality newValue) => new QualityChanged(oldValue, newValue));
	}

	private static void UpdateShadowQuality(ShadowQuality value)
	{
		ApplySetting(ref shadowQuality, value, "shadowQuality", SaveManager.SetEnum, (ShadowQuality oldValue, ShadowQuality newValue) => new ShadowQualityChanged(oldValue, newValue));
	}

	private static void UpdateMotionBlur(bool value)
	{
		ApplySetting(ref motionBlur, value, "motionBlur", SaveManager.SetBool, (bool oldValue, bool newValue) => new MotionBlurChanged(oldValue, newValue));
	}

	private static void UpdateTeam(PlayerTeam value)
	{
		ApplySetting(ref team, value, "team", SaveManager.SetEnum, (PlayerTeam oldValue, PlayerTeam newValue) => new TeamChanged(oldValue, newValue));
	}

	private static void UpdateRole(PlayerRole value)
	{
		ApplySetting(ref role, value, "role", SaveManager.SetEnum, (PlayerRole oldValue, PlayerRole newValue) => new RoleChanged(oldValue, newValue));
	}

	private static void UpdateApplyForBothTeams(bool value)
	{
		ApplySetting(ref applyForBothTeams, value, "applyForBothTeams", SaveManager.SetBool, (bool oldValue, bool newValue) => new ApplyForBothTeamsChanged(oldValue, newValue));
	}

	private static void UpdateFlagID(int value)
	{
		ApplySetting(ref flagID, value, "flagID", SaveManager.SetInt, (int oldValue, int newValue) => new FlagIDChanged(oldValue, newValue));
	}

	private static void UpdateMustacheID(int value)
	{
		ApplySetting(ref mustacheID, value, "mustacheID", SaveManager.SetInt, (int oldValue, int newValue) => new MustacheIDChanged(oldValue, newValue));
	}

	private static void UpdateBeardID(int value)
	{
		ApplySetting(ref beardID, value, "beardID", SaveManager.SetInt, (int oldValue, int newValue) => new BeardIDChanged(oldValue, newValue));
	}

	private static void AddSettingsEventListeners()
	{
		eventListener.Subscribe<SettingsCameraAngleChangeRequested>(OnSettingsCameraAngleChangeRequested);
		eventListener.Subscribe<SettingsHandednessChangeRequested>(OnSettingsHandednessChangeRequested);
		eventListener.Subscribe<SettingsPracticePuckSpawnLocationChangeRequested>(OnSettingsPracticePuckSpawnLocationChangeRequested);
		eventListener.Subscribe<SettingsShowPuckSilhouetteChangeRequested>(OnSettingsShowPuckSilhouetteChangeRequested);
		eventListener.Subscribe<SettingsShowTeamColorBarChangeRequested>(OnSettingsShowTeamColorBarChangeRequested);
		eventListener.Subscribe<SettingsShowPuckOutlineChangeRequested>(OnSettingsShowPuckOutlineChangeRequested);
		eventListener.Subscribe<SettingsShowPuckElevationChangeRequested>(OnSettingsShowPuckElevationChangeRequested);
		eventListener.Subscribe<SettingsShowMinimapSticksChangeRequested>(OnSettingsShowMinimapSticksChangeRequested);
		eventListener.Subscribe<SettingsShowMinimapPuckElevationChangeRequested>(OnSettingsShowMinimapPuckElevationChangeRequested);
		eventListener.Subscribe<SettingsShowMinimapFallenIndicatorChangeRequested>(OnSettingsShowMinimapFallenIndicatorChangeRequested);
		eventListener.Subscribe<SettingsShowPlayerUsernamesChangeRequested>(OnSettingsShowPlayerUsernamesChangeRequested);
		eventListener.Subscribe<SettingsPlayerUsernamesFadeThresholdChangeRequested>(OnSettingsPlayerUsernamesFadeThresholdChangeRequested);
		eventListener.Subscribe<SettingsMaxMatchmakingPingChangeRequested>(OnSettingsMaxMatchmakingPingChangeRequested);
		eventListener.Subscribe<SettingsNetworkBufferingChangeRequested>(OnSettingsNetworkBufferingChangeRequested);
		eventListener.Subscribe<SettingsPracticeLatencyChangeRequested>(OnSettingsPracticeLatencyChangeRequested);
		eventListener.Subscribe<SettingsFilterChatProfanityChangeRequested>(OnSettingsFilterChatProfanityChangeRequested);
		eventListener.Subscribe<SettingsUnitsChangeRequested>(OnSettingsUnitsChangeRequested);
		eventListener.Subscribe<SettingsShowGameUserInterfaceChangeRequested>(OnSettingsShowGameUserInterfaceChangeRequested);
		eventListener.Subscribe<SettingsHideMyIdentityChangeRequested>(OnSettingsHideMyIdentityChangeRequested);
		eventListener.Subscribe<SettingsHideOthersIdentityChangeRequested>(OnSettingsHideOthersIdentityChangeRequested);
		eventListener.Subscribe<SettingsHideServerIdentityChangeRequested>(OnSettingsHideServerIdentityChangeRequested);
		eventListener.Subscribe<SettingsHideMySupporterLevelChangeRequested>(OnSettingsHideMySupporterLevelChangeRequested);
		eventListener.Subscribe<SettingsHideMyAdminLevelChangeRequested>(OnSettingsHideMyAdminLevelChangeRequested);
		eventListener.Subscribe<SettingsUserInterfaceScaleChangeRequested>(OnSettingsUserInterfaceScaleChangeRequested);
		eventListener.Subscribe<SettingsChatOpacityChangeRequested>(OnSettingsChatOpacityChangeRequested);
		eventListener.Subscribe<SettingsChatScaleChangeRequested>(OnSettingsChatScaleChangeRequested);
		eventListener.Subscribe<SettingsMinimapOpacityChangeRequested>(OnSettingsMinimapOpacityChangeRequested);
		eventListener.Subscribe<SettingsMinimapBackgroundOpacityChangeRequested>(OnSettingsMinimapBackgroundOpacityChangeRequested);
		eventListener.Subscribe<SettingsMinimapHorizontalPositionChangeRequested>(OnSettingsMinimapHorizontalPositionChangeRequested);
		eventListener.Subscribe<SettingsMinimapVerticalPositionChangeRequested>(OnSettingsMinimapVerticalPositionChangeRequested);
		eventListener.Subscribe<SettingsMinimapScaleChangeRequested>(OnSettingsMinimapScaleChangeRequested);
		eventListener.Subscribe<SettingsGlobalStickSensitivityChangeRequested>(OnSettingsGlobalStickSensitivityChangeRequested);
		eventListener.Subscribe<SettingsHorizontalStickSensitivityChangeRequested>(OnSettingsHorizontalStickSensitivityChangeRequested);
		eventListener.Subscribe<SettingsVerticalStickSensitivityChangeRequested>(OnSettingsVerticalStickSensitivityChangeRequested);
		eventListener.Subscribe<SettingsLookSensitivityChangeRequested>(OnSettingsLookSensitivityChangeRequested);
		eventListener.Subscribe<SettingsGlobalVolumeChangeRequested>(OnSettingsGlobalVolumeChangeRequested);
		eventListener.Subscribe<SettingsAmbientVolumeChangeRequested>(OnSettingsAmbientVolumeChangeRequested);
		eventListener.Subscribe<SettingsGameVolumeChangeRequested>(OnSettingsGameVolumeChangeRequested);
		eventListener.Subscribe<SettingsVoiceVolumeChangeRequested>(OnSettingsVoiceVolumeChangeRequested);
		eventListener.Subscribe<SettingsUIVolumeChangeRequested>(OnSettingsUIVolumeChangeRequested);
		eventListener.Subscribe<SettingsMusicVolumeChangeRequested>(OnSettingsMusicVolumeChangeRequested);
		eventListener.Subscribe<SettingsFullScreenModeChangeRequested>(OnSettingsFullScreenModeChangeRequested);
		eventListener.Subscribe<SettingsDisplayChangeRequested>(OnSettingsDisplayChangeRequested);
		eventListener.Subscribe<SettingsResolutionChangeRequested>(OnSettingsResolutionChangeRequested);
		eventListener.Subscribe<SettingsVSyncChangeRequested>(OnSettingsVSyncChangeRequested);
		eventListener.Subscribe<SettingsFpsLimitChangeRequested>(OnSettingsFpsLimitChangeRequested);
		eventListener.Subscribe<SettingsFovChangeRequested>(OnSettingsFovChangeRequested);
		eventListener.Subscribe<SettingsQualityChangeRequested>(OnSettingsQualityChangeRequested);
		eventListener.Subscribe<SettingsShadowQualityChangeRequested>(OnSettingsShadowQualityChangeRequested);
		eventListener.Subscribe<SettingsMotionBlurChangeRequested>(OnSettingsMotionBlurChangeRequested);
	}

	private static void AddAppearanceEventListeners()
	{
		eventListener.Subscribe<AppearanceTeamChangeRequested>(OnAppearanceTeamChangeRequested);
		eventListener.Subscribe<AppearanceRoleChangeRequested>(OnAppearanceRoleChangeRequested);
		eventListener.Subscribe<AppearanceApplyForBothTeamsChangeRequested>(OnAppearanceApplyForBothTeamsChangeRequested);
		eventListener.Subscribe<ItemSelectRequested>(OnItemSelectRequested);
		eventListener.Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	private static DebugMode GetNextDebugMode(DebugMode debugMode)
	{
		return debugMode switch
		{
			DebugMode.Off => DebugMode.Simple, 
			DebugMode.Simple => DebugMode.Advanced, 
			_ => DebugMode.Off, 
		};
	}

	private static void OnDebug1ActionPerformed(InputAction.CallbackContext context)
	{
		UpdateDebug(GetNextDebugMode(Debug));
	}

	private static void OnSettingsCameraAngleChangeRequested(SettingsCameraAngleChangeRequested message)
	{
		UpdateCameraAngle(message.Value);
	}

	private static void OnSettingsHandednessChangeRequested(SettingsHandednessChangeRequested message)
	{
		UpdateHandedness(message.Handedness);
	}

	private static void OnSettingsPracticePuckSpawnLocationChangeRequested(SettingsPracticePuckSpawnLocationChangeRequested message)
	{
		UpdatePracticePuckSpawnLocation(message.Value);
	}

	private static void OnSettingsShowPuckSilhouetteChangeRequested(SettingsShowPuckSilhouetteChangeRequested message)
	{
		UpdateShowPuckSilhouette(message.Value);
	}

	private static void OnSettingsShowTeamColorBarChangeRequested(SettingsShowTeamColorBarChangeRequested message)
	{
		UpdateShowTeamColorBar(message.Value);
	}

	private static void OnSettingsShowPuckOutlineChangeRequested(SettingsShowPuckOutlineChangeRequested message)
	{
		UpdateShowPuckOutline(message.Value);
	}

	private static void OnSettingsShowPuckElevationChangeRequested(SettingsShowPuckElevationChangeRequested message)
	{
		UpdateShowPuckElevation(message.Value);
	}

	private static void OnSettingsShowMinimapSticksChangeRequested(SettingsShowMinimapSticksChangeRequested message)
	{
		UpdateShowMinimapSticks(message.Value);
	}

	private static void OnSettingsShowMinimapPuckElevationChangeRequested(SettingsShowMinimapPuckElevationChangeRequested message)
	{
		UpdateShowMinimapPuckElevation(message.Value);
	}

	private static void OnSettingsShowMinimapFallenIndicatorChangeRequested(SettingsShowMinimapFallenIndicatorChangeRequested message)
	{
		UpdateShowMinimapFallenIndicator(message.Value);
	}

	private static void OnSettingsShowPlayerUsernamesChangeRequested(SettingsShowPlayerUsernamesChangeRequested message)
	{
		UpdateShowPlayerUsernames(message.Value);
	}

	private static void OnSettingsPlayerUsernamesFadeThresholdChangeRequested(SettingsPlayerUsernamesFadeThresholdChangeRequested message)
	{
		UpdatePlayerUsernamesFadeThreshold(message.Value);
	}

	private static void OnSettingsMaxMatchmakingPingChangeRequested(SettingsMaxMatchmakingPingChangeRequested message)
	{
		UpdateMaxMatchmakingPing(message.Value);
	}

	private static void OnSettingsNetworkBufferingChangeRequested(SettingsNetworkBufferingChangeRequested message)
	{
		UpdateNetworkBuffering(message.NetworkBuffering);
	}

	private static void OnSettingsPracticeLatencyChangeRequested(SettingsPracticeLatencyChangeRequested message)
	{
		UpdatePracticeLatency(message.Value);
	}

	private static void OnSettingsFilterChatProfanityChangeRequested(SettingsFilterChatProfanityChangeRequested message)
	{
		UpdateFilterChatProfanity(message.Value);
	}

	private static void OnSettingsUnitsChangeRequested(SettingsUnitsChangeRequested message)
	{
		UpdateUnits(message.Units);
	}

	private static void OnSettingsShowGameUserInterfaceChangeRequested(SettingsShowGameUserInterfaceChangeRequested message)
	{
		UpdateShowGameUserInterface(message.Value);
	}

	private static void OnSettingsHideMyIdentityChangeRequested(SettingsHideMyIdentityChangeRequested message)
	{
		UpdateHideMyIdentity(message.Value);
	}

	private static void OnSettingsHideOthersIdentityChangeRequested(SettingsHideOthersIdentityChangeRequested message)
	{
		UpdateHideOthersIdentity(message.Value);
	}

	private static void OnSettingsHideServerIdentityChangeRequested(SettingsHideServerIdentityChangeRequested message)
	{
		UpdateHideServerIdentity(message.Value);
	}

	private static void OnSettingsHideMySupporterLevelChangeRequested(SettingsHideMySupporterLevelChangeRequested message)
	{
		UpdateHideMySupporterLevel(message.Value);
	}

	private static void OnSettingsHideMyAdminLevelChangeRequested(SettingsHideMyAdminLevelChangeRequested message)
	{
		UpdateHideMyAdminLevel(message.Value);
	}

	private static void OnSettingsUserInterfaceScaleChangeRequested(SettingsUserInterfaceScaleChangeRequested message)
	{
		UpdateUserInterfaceScale(message.Value);
	}

	private static void OnSettingsChatOpacityChangeRequested(SettingsChatOpacityChangeRequested message)
	{
		UpdateChatOpacity(message.Value);
	}

	private static void OnSettingsChatScaleChangeRequested(SettingsChatScaleChangeRequested message)
	{
		UpdateChatScale(message.Value);
	}

	private static void OnSettingsMinimapOpacityChangeRequested(SettingsMinimapOpacityChangeRequested message)
	{
		UpdateMinimapOpacity(message.Value);
	}

	private static void OnSettingsMinimapBackgroundOpacityChangeRequested(SettingsMinimapBackgroundOpacityChangeRequested message)
	{
		UpdateMinimapBackgroundOpacity(message.Value);
	}

	private static void OnSettingsMinimapHorizontalPositionChangeRequested(SettingsMinimapHorizontalPositionChangeRequested message)
	{
		UpdateMinimapHorizontalPosition(message.Value);
	}

	private static void OnSettingsMinimapVerticalPositionChangeRequested(SettingsMinimapVerticalPositionChangeRequested message)
	{
		UpdateMinimapVerticalPosition(message.Value);
	}

	private static void OnSettingsMinimapScaleChangeRequested(SettingsMinimapScaleChangeRequested message)
	{
		UpdateMinimapScale(message.Value);
	}

	private static void OnSettingsGlobalStickSensitivityChangeRequested(SettingsGlobalStickSensitivityChangeRequested message)
	{
		UpdateGlobalStickSensitivity(message.Value);
	}

	private static void OnSettingsHorizontalStickSensitivityChangeRequested(SettingsHorizontalStickSensitivityChangeRequested message)
	{
		UpdateHorizontalStickSensitivity(message.Value);
	}

	private static void OnSettingsVerticalStickSensitivityChangeRequested(SettingsVerticalStickSensitivityChangeRequested message)
	{
		UpdateVerticalStickSensitivity(message.Value);
	}

	private static void OnSettingsLookSensitivityChangeRequested(SettingsLookSensitivityChangeRequested message)
	{
		UpdateLookSensitivity(message.Value);
	}

	private static void OnSettingsGlobalVolumeChangeRequested(SettingsGlobalVolumeChangeRequested message)
	{
		UpdateGlobalVolume(message.Value);
	}

	private static void OnSettingsAmbientVolumeChangeRequested(SettingsAmbientVolumeChangeRequested message)
	{
		UpdateAmbientVolume(message.Value);
	}

	private static void OnSettingsGameVolumeChangeRequested(SettingsGameVolumeChangeRequested message)
	{
		UpdateGameVolume(message.Value);
	}

	private static void OnSettingsVoiceVolumeChangeRequested(SettingsVoiceVolumeChangeRequested message)
	{
		UpdateVoiceVolume(message.Value);
	}

	private static void OnSettingsUIVolumeChangeRequested(SettingsUIVolumeChangeRequested message)
	{
		UpdateUIVolume(message.Value);
	}

	private static void OnSettingsMusicVolumeChangeRequested(SettingsMusicVolumeChangeRequested message)
	{
		UpdateMusicVolume(message.Value);
	}

	private static void OnSettingsFullScreenModeChangeRequested(SettingsFullScreenModeChangeRequested message)
	{
		UpdateFullScreenMode(message.FullScreenMode);
	}

	private static void OnSettingsDisplayChangeRequested(SettingsDisplayChangeRequested message)
	{
		if (message.DisplayIndex == -1)
		{
			Logger.Warning("Could not find the requested display, skipping update");
		}
		else
		{
			UpdateDisplayIndex(message.DisplayIndex);
		}
	}

	private static void OnSettingsResolutionChangeRequested(SettingsResolutionChangeRequested message)
	{
		if (message.ResolutionIndex == -1)
		{
			Logger.Warning("Could not find the requested resolution, skipping update");
		}
		else
		{
			UpdateResolutionIndex(message.ResolutionIndex);
		}
	}

	private static void OnSettingsVSyncChangeRequested(SettingsVSyncChangeRequested message)
	{
		UpdateVSync(message.Value);
	}

	private static void OnSettingsFpsLimitChangeRequested(SettingsFpsLimitChangeRequested message)
	{
		UpdateFpsLimit(message.Value);
	}

	private static void OnSettingsFovChangeRequested(SettingsFovChangeRequested message)
	{
		UpdateFov(message.Value);
	}

	private static void OnSettingsQualityChangeRequested(SettingsQualityChangeRequested message)
	{
		UpdateQuality(message.Quality);
	}

	private static void OnSettingsShadowQualityChangeRequested(SettingsShadowQualityChangeRequested message)
	{
		UpdateShadowQuality(message.ShadowQuality);
	}

	private static void OnSettingsMotionBlurChangeRequested(SettingsMotionBlurChangeRequested message)
	{
		UpdateMotionBlur(message.Value);
	}

	private static void OnAppearanceTeamChangeRequested(AppearanceTeamChangeRequested message)
	{
		ClearAppearancePreview();
		UpdateTeam(message.Team);
	}

	private static void OnAppearanceRoleChangeRequested(AppearanceRoleChangeRequested message)
	{
		ClearAppearancePreview();
		UpdateRole(message.Role);
	}

	private static void OnAppearanceApplyForBothTeamsChangeRequested(AppearanceApplyForBothTeamsChangeRequested message)
	{
		UpdateApplyForBothTeams(message.Value);
	}

	private static void SelectTeamRoleItem(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role, int itemId)
	{
		UpdateTeamRoleItemId(slot, team, role, itemId);
		if (ApplyForBothTeams)
		{
			UpdateTeamRoleItemId(slot, (team != PlayerTeam.Blue) ? PlayerTeam.Blue : PlayerTeam.Red, role, itemId);
		}
	}

	private static void OnItemSelectRequested(ItemSelectRequested message)
	{
		Item item = message.Item;
		PlayerTeam playerTeam = message.Team;
		PlayerRole playerRole = message.Role;
		if (!item.IsOwned)
		{
			PreviewItem(message.Subcategory, item.id);
			return;
		}
		StopPreviewingItem(message.Subcategory);
		if (AppearanceUtils.TryGetTeamRoleItemSlot(message.Subcategory, out var slot))
		{
			SelectTeamRoleItem(slot, playerTeam, playerRole, item.id);
			return;
		}
		switch (message.Subcategory)
		{
		case AppearanceSubcategory.Flags:
			UpdateFlagID(item.id);
			break;
		case AppearanceSubcategory.Mustaches:
			UpdateMustacheID(item.id);
			break;
		case AppearanceSubcategory.Beards:
			UpdateBeardID(item.id);
			break;
		}
	}

	private static void PreviewItem(AppearanceSubcategory subcategory, int itemId)
	{
		GlobalStateManager.AppearancePreview = GlobalStateManager.AppearancePreview.WithItemId(subcategory, itemId);
	}

	private static void StopPreviewingItem(AppearanceSubcategory subcategory)
	{
		GlobalStateManager.AppearancePreview = GlobalStateManager.AppearancePreview.WithoutItemId(subcategory);
	}

	private static void ClearAppearancePreview()
	{
		GlobalStateManager.AppearancePreview = new AppearancePreview();
	}

	private static void OnUINavigationChanged(UINavigationChanged message)
	{
		if (message.NewUINavigation.Screen != UIScreen.Appearance)
		{
			ClearAppearancePreview();
		}
	}

	private static void OnSettingsResetRequested(SettingsResetRequested message)
	{
		ResetToDefault();
		EventManager.Trigger<SettingsResetToDefault>();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		debug = DebugMode.Off;
		cameraAngle = 0f;
		handedness = PlayerHandedness.None;
		practicePuckSpawnLocation = PuckSpawnLocation.OnIce;
		showPuckSilhouette = false;
		showPuckOutline = false;
		showPuckElevation = false;
		showPlayerUsernames = false;
		playerUsernamesFadeThreshold = 0f;
		maxMatchmakingPing = 0;
		networkBuffering = NetworkBuffering.Predictive;
		practiceLatency = 0;
		filterChatProfanity = false;
		units = Units.Metric;
		showGameUserInterface = false;
		hideMyIdentity = false;
		hideOthersIdentity = false;
		hideServerIdentity = false;
		hideMySupporterLevel = false;
		hideMyAdminLevel = false;
		showTeamColorBar = false;
		userInterfaceScale = 0f;
		chatOpacity = 0f;
		chatScale = 0f;
		minimapOpacity = 0f;
		minimapBackgroundOpacity = 0f;
		minimapHorizontalPosition = 0f;
		minimapVerticalPosition = 0f;
		minimapScale = 0f;
		showMinimapSticks = false;
		showMinimapPuckElevation = false;
		showMinimapFallenIndicator = false;
		globalStickSensitivity = 0f;
		horizontalStickSensitivity = 0f;
		verticalStickSensitivity = 0f;
		lookSensitivity = 0f;
		globalVolume = 0f;
		ambientVolume = 0f;
		gameVolume = 0f;
		voiceVolume = 0f;
		uIVolume = 0f;
		musicVolume = 0f;
		fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		displayIndex = 0;
		resolutionIndex = 0;
		vSync = false;
		fpsLimit = 0;
		fov = 0f;
		quality = ApplicationQuality.Low;
		shadowQuality = ShadowQuality.Low;
		motionBlur = false;
		team = PlayerTeam.None;
		role = PlayerRole.None;
		applyForBothTeams = false;
		flagID = 0;
		mustacheID = 0;
		beardID = 0;
		teamRoleItemIds.Clear();
	}
}
