using UnityEngine;

public static class SettingsConstants
{
	public const DebugMode DEFAULT_SETTINGS_DEBUG = DebugMode.Off;

	public const float DEFAULT_SETTINGS_CAMERA_ANGLE = 30f;

	public const PlayerHandedness DEFAULT_SETTINGS_HANDEDNESS = PlayerHandedness.Right;

	public const PuckSpawnLocation DEFAULT_SETTINGS_PRACTICE_PUCK_SPAWN_LOCATION = PuckSpawnLocation.OnIce;

	public const bool DEFAULT_SETTINGS_SHOW_PUCK_SILHOUETTE = true;

	public const bool DEFAULT_SETTINGS_SHOW_PUCK_OUTLINE = false;

	public const bool DEFAULT_SETTINGS_SHOW_PUCK_ELEVATION = true;

	public const bool DEFAULT_SETTINGS_SHOW_PLAYER_USERNAMES = false;

	public const float DEFAULT_SETTINGS_PLAYER_USERNAMES_FADE_THRESHOLD = 1f;

	public const int DEFAULT_SETTINGS_MAX_MATCHMAKING_RTT = 50;

	public const NetworkBuffering DEFAULT_SETTINGS_NETWORK_BUFFERING = NetworkBuffering.Responsive;

	public const int DEFAULT_SETTINGS_PRACTICE_LATENCY = 40;

	public const bool DEFAULT_SETTINGS_FILTER_CHAT_PROFANITY = true;

	public const Units DEFAULT_SETTINGS_UNITS = Units.Metric;

	public const bool DEFAULT_SETTINGS_SHOW_GAME_USER_INTERFACE = true;

	public const bool DEFAULT_SETTINGS_HIDE_MY_IDENTITY = false;

	public const bool DEFAULT_SETTINGS_HIDE_OTHERS_IDENTITY = false;

	public const bool DEFAULT_SETTINGS_HIDE_SERVER_IDENTITY = false;

	public const bool DEFAULT_SETTINGS_HIDE_MY_SUPPORTER_LEVEL = false;

	public const bool DEFAULT_SETTINGS_HIDE_MY_ADMIN_LEVEL = false;

	public const bool DEFAULT_SETTINGS_SHOW_TEAM_COLOR_BAR = true;

	public const float DEFAULT_SETTINGS_USER_INTERFACE_SCALE = 1f;

	public const float DEFAULT_SETTINGS_CHAT_OPACITY = 1f;

	public const float DEFAULT_SETTINGS_CHAT_SCALE = 1f;

	public const float DEFAULT_SETTINGS_MINIMAP_OPACITY = 1f;

	public const float DEFAULT_SETTINGS_MINIMAP_BACKGROUND_OPACITY = 1f;

	public const float DEFAULT_SETTINGS_MINIMAP_HORIZONTAL_POSITION = 100f;

	public const float DEFAULT_SETTINGS_MINIMAP_VERTICAL_POSITION = 0f;

	public const float DEFAULT_SETTINGS_MINIMAP_SCALE = 1f;

	public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_STICKS = true;

	public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_PUCK_ELEVATION = true;

	public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_FALLEN_INDICATOR = true;

	public const float DEFAULT_SETTINGS_GLOBAL_STICK_SENSITIVITY = 0.2f;

	public const float MINIMUM_SETTINGS_GLOBAL_STICK_SENSITIVITY = 0f;

	public const float MAXIMUM_SETTINGS_GLOBAL_STICK_SENSITIVITY = 1f;

	public const float DEFAULT_SETTINGS_HORIZONTAL_STICK_SENSITIVITY = 1f;

	public const float DEFAULT_SETTINGS_VERTICAL_STICK_SENSITIVITY = 1f;

	public const float DEFAULT_SETTINGS_LOOK_SENSITIVITY = 0.2f;

	public const float DEFAULT_SETTINGS_GLOBAL_VOLUME = 0.5f;

	public const float DEFAULT_SETTINGS_AMBIENT_VOLUME = 1f;

	public const float DEFAULT_SETTINGS_GAME_VOLUME = 1f;

	public const float DEFAULT_SETTINGS_VOICE_VOLUME = 1f;

	public const float DEFAULT_SETTINGS_UI_VOLUME = 1f;

	public const float DEFAULT_SETTINGS_MUSIC_VOLUME = 0.5f;

	public const FullScreenMode DEFAULT_SETTINGS_FULL_SCREEN_MODE = FullScreenMode.FullScreenWindow;

	public const int DEFAULT_SETTINGS_DISPLAY_INDEX = 0;

	public const int DEFAULT_SETTINGS_RESOLUTION_INDEX = -1;

	public const bool DEFAULT_SETTINGS_VSYNC = false;

	public const int DEFAULT_SETTINGS_FPS_LIMIT = 240;

	public const int UNLIMITED_FPS_LIMIT = int.MaxValue;

	public const float DEFAULT_SETTINGS_FOV = 100f;

	public const ApplicationQuality DEFAULT_SETTINGS_QUALITY = ApplicationQuality.High;

	public const ShadowQuality DEFAULT_SETTINGS_SHADOW_QUALITY = ShadowQuality.High;

	public const bool DEFAULT_SETTINGS_MOTION_BLUR = true;

	public const PlayerTeam DEFAULT_TEAM = PlayerTeam.Blue;

	public const PlayerRole DEFAULT_ROLE = PlayerRole.Attacker;

	public const bool DEFAULT_APPLY_FOR_BOTH_TEAMS = false;
}
