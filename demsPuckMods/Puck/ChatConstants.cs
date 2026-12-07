public static class ChatConstants
{
	public const string SERVER_COLOR = "#b8b8b8";

	public const string VOTE_COLOR = "#e67e22";

	public const string GAME_COLOR = "#ffe97f";

	public const string ERROR_COLOR = "#e74c3c";

	public const int CHAT_MESSAGE_MAX_BYTES = 509;

	public static readonly string[] CHAT_BLACKLIST = new string[4] { "卐", "卍", "☭", "⛧" };

	public static readonly string[] CHAT_WHITELIST = new string[4] { "❤\ufe0f", "\ud83d\ude2d", "\ud83d\udd25", "\ud83d\udcaf" };
}
