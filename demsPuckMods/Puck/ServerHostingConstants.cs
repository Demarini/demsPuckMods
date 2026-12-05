using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000422 RID: 1058
public static class ServerHostingConstants
{
	// Token: 0x04000F3C RID: 3900
	public const float DEPLOYMENT_EMPTY_TIMEOUT_SECONDS = 60f;

	// Token: 0x04000F3D RID: 3901
	public const float DEPLOYMENT_AUTHENTICATION_TIMEOUT_SECONDS = 60f;

	// Token: 0x04000F3E RID: 3902
	public const float SERVER_AUTHENTICATION_RETRY_DELAY_BASE_SECONDS = 10f;

	// Token: 0x04000F3F RID: 3903
	public const float SERVER_AUTHENTICATION_RETRY_DELAY_MAX_SECONDS = 60f;

	// Token: 0x04000F40 RID: 3904
	public const float SERVER_MOD_READINESS_TIMEOUT_SECONDS = 300f;

	// Token: 0x04000F41 RID: 3905
	public const float SERVER_MOD_PROGRESS_LOG_INTERVAL_SECONDS = 2f;

	// Token: 0x04000F42 RID: 3906
	public const string SERVER_BIND_ADDRESS = "0.0.0.0";

	// Token: 0x04000F43 RID: 3907
	public const string HIDDEN_IDENTITY_ALIAS = "SERVER";

	// Token: 0x04000F44 RID: 3908
	public const ushort DEFAULT_SERVER_PORT = 30609;

	// Token: 0x04000F45 RID: 3909
	public const ushort MIN_SERVER_PORT = 1;

	// Token: 0x04000F46 RID: 3910
	public const ushort MAX_SERVER_PORT = 65535;

	// Token: 0x04000F47 RID: 3911
	public const string DEFAULT_SERVER_NAME = "MY PUCK SERVER";

	// Token: 0x04000F48 RID: 3912
	public const int MIN_SERVER_NAME_LENGTH = 3;

	// Token: 0x04000F49 RID: 3913
	public const int MAX_SERVER_NAME_LENGTH = 128;

	// Token: 0x04000F4A RID: 3914
	public const ushort DEFAULT_SERVER_MAX_PLAYERS = 12;

	// Token: 0x04000F4B RID: 3915
	public const string DEFAULT_SERVER_PASSWORD = null;

	// Token: 0x04000F4C RID: 3916
	public const ushort DEFAULT_SERVER_FRAME_RATE = 200;

	// Token: 0x04000F4D RID: 3917
	public const bool DEFAULT_SERVER_IS_PUBLIC = true;

	// Token: 0x04000F4E RID: 3918
	public const bool DEFAULT_SERVER_USE_VOIP = false;

	// Token: 0x04000F4F RID: 3919
	public const bool DEFAULT_SERVER_USE_WHITELIST = false;

	// Token: 0x04000F50 RID: 3920
	public const string DEFAULT_SERVER_GAME_MODE = "public";

	// Token: 0x04000F51 RID: 3921
	public const string DEFAULT_SERVER_LEVEL = "default";

	// Token: 0x04000F52 RID: 3922
	[NoAutoStaticsCleanup]
	public static readonly ModConfig[] DEFAULT_SERVER_MODS = new ModConfig[0];

	// Token: 0x04000F53 RID: 3923
	public const float DEFAULT_SERVER_APPROVAL_TIMEOUT_SECONDS = 8f;

	// Token: 0x04000F54 RID: 3924
	public const float KICK_TIMEOUT_SECONDS = 60f;
}
