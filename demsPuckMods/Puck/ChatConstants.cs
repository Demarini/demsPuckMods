using System;

// Token: 0x020001BF RID: 447
public static class ChatConstants
{
	// Token: 0x04000492 RID: 1170
	public const string SERVER_COLOR = "#b8b8b8";

	// Token: 0x04000493 RID: 1171
	public const string VOTE_COLOR = "#e67e22";

	// Token: 0x04000494 RID: 1172
	public const string GAME_COLOR = "#ffe97f";

	// Token: 0x04000495 RID: 1173
	public const string ERROR_COLOR = "#e74c3c";

	// Token: 0x04000496 RID: 1174
	public const int CHAT_MESSAGE_MAX_BYTES = 509;

	// Token: 0x04000497 RID: 1175
	public static readonly string[] CHAT_BLACKLIST = new string[]
	{
		"卐",
		"卍",
		"☭",
		"⛧"
	};

	// Token: 0x04000498 RID: 1176
	public static readonly string[] CHAT_WHITELIST = new string[]
	{
		"❤️",
		"\ud83d\ude2d",
		"\ud83d\udd25",
		"\ud83d\udcaf"
	};
}
