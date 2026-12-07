using Unity.Scripting.LifecycleManagement;

public static class ServerHostingConstants
{
	public const float SERVER_MOD_PROGRESS_LOG_INTERVAL_SECONDS = 2f;

	public const string SERVER_BIND_ADDRESS = "0.0.0.0";

	public const string HIDDEN_IDENTITY_ALIAS = "SERVER";

	public const ushort DEFAULT_SERVER_PORT = 30609;

	public const ushort MIN_SERVER_PORT = 1;

	public const ushort MAX_SERVER_PORT = ushort.MaxValue;

	public const string DEFAULT_SERVER_NAME = "MY PUCK SERVER";

	public const int MIN_SERVER_NAME_LENGTH = 3;

	public const int MAX_SERVER_NAME_LENGTH = 128;

	public const ushort DEFAULT_SERVER_MAX_PLAYERS = 12;

	public const string DEFAULT_SERVER_PASSWORD = null;

	public const ushort DEFAULT_SERVER_FRAME_RATE = 200;

	public const bool DEFAULT_SERVER_IS_PUBLIC = true;

	public const bool DEFAULT_SERVER_USE_VOIP = false;

	public const bool DEFAULT_SERVER_USE_WHITELIST = false;

	public const string DEFAULT_SERVER_GAME_MODE = "public";

	public const string DEFAULT_SERVER_LEVEL = "default";

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly ModConfig[] DEFAULT_SERVER_MODS = new ModConfig[0];

	public const float DEFAULT_SERVER_APPROVAL_TIMEOUT_SECONDS = 8f;
}
