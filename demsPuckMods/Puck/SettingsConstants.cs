using System;
using UnityEngine;

// Token: 0x0200043C RID: 1084
public static class SettingsConstants
{
	// Token: 0x04000F91 RID: 3985
	public const DebugMode DEFAULT_SETTINGS_DEBUG = DebugMode.Off;

	// Token: 0x04000F92 RID: 3986
	public const float DEFAULT_SETTINGS_CAMERA_ANGLE = 30f;

	// Token: 0x04000F93 RID: 3987
	public const PlayerHandedness DEFAULT_SETTINGS_HANDEDNESS = PlayerHandedness.Right;

	// Token: 0x04000F94 RID: 3988
	public const PuckSpawnLocation DEFAULT_SETTINGS_PRACTICE_PUCK_SPAWN_LOCATION = PuckSpawnLocation.OnIce;

	// Token: 0x04000F95 RID: 3989
	public const bool DEFAULT_SETTINGS_SHOW_PUCK_SILHOUETTE = true;

	// Token: 0x04000F96 RID: 3990
	public const bool DEFAULT_SETTINGS_SHOW_PUCK_OUTLINE = false;

	// Token: 0x04000F97 RID: 3991
	public const bool DEFAULT_SETTINGS_SHOW_PUCK_ELEVATION = true;

	// Token: 0x04000F98 RID: 3992
	public const bool DEFAULT_SETTINGS_SHOW_PLAYER_USERNAMES = false;

	// Token: 0x04000F99 RID: 3993
	public const float DEFAULT_SETTINGS_PLAYER_USERNAMES_FADE_THRESHOLD = 1f;

	// Token: 0x04000F9A RID: 3994
	public const int DEFAULT_SETTINGS_MAX_MATCHMAKING_RTT = 50;

	// Token: 0x04000F9B RID: 3995
	public const NetworkBuffering DEFAULT_SETTINGS_NETWORK_BUFFERING = NetworkBuffering.Responsive;

	// Token: 0x04000F9C RID: 3996
	public const int DEFAULT_SETTINGS_PRACTICE_LATENCY = 40;

	// Token: 0x04000F9D RID: 3997
	public const bool DEFAULT_SETTINGS_FILTER_CHAT_PROFANITY = true;

	// Token: 0x04000F9E RID: 3998
	public const Units DEFAULT_SETTINGS_UNITS = Units.Metric;

	// Token: 0x04000F9F RID: 3999
	public const bool DEFAULT_SETTINGS_SHOW_GAME_USER_INTERFACE = true;

	// Token: 0x04000FA0 RID: 4000
	public const bool DEFAULT_SETTINGS_HIDE_MY_IDENTITY = false;

	// Token: 0x04000FA1 RID: 4001
	public const bool DEFAULT_SETTINGS_HIDE_OTHERS_IDENTITY = false;

	// Token: 0x04000FA2 RID: 4002
	public const bool DEFAULT_SETTINGS_HIDE_SERVER_IDENTITY = false;

	// Token: 0x04000FA3 RID: 4003
	public const bool DEFAULT_SETTINGS_HIDE_MY_PATREON_LEVEL = false;

	// Token: 0x04000FA4 RID: 4004
	public const bool DEFAULT_SETTINGS_HIDE_MY_ADMIN_LEVEL = false;

	// Token: 0x04000FA5 RID: 4005
	public const bool DEFAULT_SETTINGS_SHOW_TEAM_COLOR_BAR = true;

	// Token: 0x04000FA6 RID: 4006
	public const float DEFAULT_SETTINGS_USER_INTERFACE_SCALE = 1f;

	// Token: 0x04000FA7 RID: 4007
	public const float DEFAULT_SETTINGS_CHAT_OPACITY = 1f;

	// Token: 0x04000FA8 RID: 4008
	public const float DEFAULT_SETTINGS_CHAT_SCALE = 1f;

	// Token: 0x04000FA9 RID: 4009
	public const float DEFAULT_SETTINGS_MINIMAP_OPACITY = 1f;

	// Token: 0x04000FAA RID: 4010
	public const float DEFAULT_SETTINGS_MINIMAP_BACKGROUND_OPACITY = 1f;

	// Token: 0x04000FAB RID: 4011
	public const float DEFAULT_SETTINGS_MINIMAP_HORIZONTAL_POSITION = 100f;

	// Token: 0x04000FAC RID: 4012
	public const float DEFAULT_SETTINGS_MINIMAP_VERTICAL_POSITION = 0f;

	// Token: 0x04000FAD RID: 4013
	public const float DEFAULT_SETTINGS_MINIMAP_SCALE = 1f;

	// Token: 0x04000FAE RID: 4014
	public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_STICKS = true;

	// Token: 0x04000FAF RID: 4015
	public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_PUCK_ELEVATION = true;

	// Token: 0x04000FB0 RID: 4016
	public const bool DEFAULT_SETTINGS_SHOW_MINIMAP_FALLEN_INDICATOR = true;

	// Token: 0x04000FB1 RID: 4017
	public const float DEFAULT_SETTINGS_GLOBAL_STICK_SENSITIVITY = 0.2f;

	// Token: 0x04000FB2 RID: 4018
	public const float MINIMUM_SETTINGS_GLOBAL_STICK_SENSITIVITY = 0f;

	// Token: 0x04000FB3 RID: 4019
	public const float MAXIMUM_SETTINGS_GLOBAL_STICK_SENSITIVITY = 1f;

	// Token: 0x04000FB4 RID: 4020
	public const float DEFAULT_SETTINGS_HORIZONTAL_STICK_SENSITIVITY = 1f;

	// Token: 0x04000FB5 RID: 4021
	public const float DEFAULT_SETTINGS_VERTICAL_STICK_SENSITIVITY = 1f;

	// Token: 0x04000FB6 RID: 4022
	public const float DEFAULT_SETTINGS_LOOK_SENSITIVITY = 0.2f;

	// Token: 0x04000FB7 RID: 4023
	public const float DEFAULT_SETTINGS_GLOBAL_VOLUME = 0.5f;

	// Token: 0x04000FB8 RID: 4024
	public const float DEFAULT_SETTINGS_AMBIENT_VOLUME = 1f;

	// Token: 0x04000FB9 RID: 4025
	public const float DEFAULT_SETTINGS_GAME_VOLUME = 1f;

	// Token: 0x04000FBA RID: 4026
	public const float DEFAULT_SETTINGS_VOICE_VOLUME = 1f;

	// Token: 0x04000FBB RID: 4027
	public const float DEFAULT_SETTINGS_UI_VOLUME = 1f;

	// Token: 0x04000FBC RID: 4028
	public const float DEFAULT_SETTINGS_MUSIC_VOLUME = 1f;

	// Token: 0x04000FBD RID: 4029
	public const FullScreenMode DEFAULT_SETTINGS_FULL_SCREEN_MODE = FullScreenMode.FullScreenWindow;

	// Token: 0x04000FBE RID: 4030
	public const int DEFAULT_SETTINGS_DISPLAY_INDEX = 0;

	// Token: 0x04000FBF RID: 4031
	public const int DEFAULT_SETTINGS_RESOLUTION_INDEX = -1;

	// Token: 0x04000FC0 RID: 4032
	public const bool DEFAULT_SETTINGS_VSYNC = false;

	// Token: 0x04000FC1 RID: 4033
	public const int DEFAULT_SETTINGS_FPS_LIMIT = 240;

	// Token: 0x04000FC2 RID: 4034
	public const int UNLIMITED_FPS_LIMIT = 2147483647;

	// Token: 0x04000FC3 RID: 4035
	public const float DEFAULT_SETTINGS_FOV = 100f;

	// Token: 0x04000FC4 RID: 4036
	public const ApplicationQuality DEFAULT_SETTINGS_QUALITY = ApplicationQuality.High;

	// Token: 0x04000FC5 RID: 4037
	public const global::ShadowQuality DEFAULT_SETTINGS_SHADOW_QUALITY = global::ShadowQuality.High;

	// Token: 0x04000FC6 RID: 4038
	public const bool DEFAULT_SETTINGS_MOTION_BLUR = true;

	// Token: 0x04000FC7 RID: 4039
	public const PlayerTeam DEFAULT_TEAM = PlayerTeam.Blue;

	// Token: 0x04000FC8 RID: 4040
	public const PlayerRole DEFAULT_ROLE = PlayerRole.Attacker;

	// Token: 0x04000FC9 RID: 4041
	public const bool DEFAULT_APPLY_FOR_BOTH_TEAMS = false;
}
