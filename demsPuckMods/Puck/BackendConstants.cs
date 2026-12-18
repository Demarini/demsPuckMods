public static class BackendConstants
{
	public const string DEFAULT_BACKEND_URL = "ws://localhost:8080";

	public const string BACKEND_URL_ENVIRONMENT_VARIABLE = "PUCK_BACKEND_URL";

	public const string BACKEND_URL_ARGUMENT = "--backendUrl";

	public const int MATCH_JOIN_WARNING_SECONDS = 10;

	public const string MATCHMAKING_POOL_3V3 = "3v3";

	public const string MATCHMAKING_POOL_5V5 = "5v5";

	public const string QUEUE_STATUS_NO_RTT_MAP = "NoRttMap";

	public const string QUEUE_STATUS_NO_COMMON_PROBE = "NoCommonProbe";

	public const string QUEUE_STATUS_PENDING = "Pending";

	public const string QUEUE_STATUS_NO_PLAYERS = "NoPlayers";

	public const string QUEUE_STATUS_NO_BALANCE = "NoBalance";

	public const string QUEUE_STATUS_NO_SERVER = "NoServer";

	public const string ERROR_GAME_OUTDATED = "Game outdated";

	public const string ERROR_OFFER_NOT_FOUND = "Offer not found";

	public const string ERROR_OFFER_NOT_FOR_SALE = "Offer not for sale";

	public const string ERROR_OFFER_NOT_CLAIMABLE = "Offer not claimable";

	public const string ERROR_OFFER_SUPPORTER_LEVEL_TOO_LOW = "Supporter level too low";

	public const string ERROR_OFFER_LIMIT_REACHED = "Offer limit reached";

	public const string PLAYER_ITEM_SOURCE_PURCHASE = "purchase";

	public const string PLAYER_ITEM_SOURCE_CLAIM = "claim";

	public const string PLAYER_ITEM_SOURCE_GRANT = "grant";

	public const string ITEM_ROLE_ATTACKER = "attacker";

	public const string ITEM_ROLE_GOALIE = "goalie";

	public const string ITEM_TYPE_FLAG = "flag";

	public const string ITEM_TYPE_HEADGEAR = "headgear";

	public const string ITEM_TYPE_MUSTACHE = "mustache";

	public const string ITEM_TYPE_BEARD = "beard";

	public const string ITEM_TYPE_JERSEY = "jersey";

	public const string ITEM_TYPE_STICK_SKIN = "stickSkin";

	public const string ITEM_TYPE_TAPE = "tape";

	public const string PLAN_KIND_MATCHMAKING = "matchmaking";

	public const string MATCH_TYPE_OFFICIAL = "official";

	public const string MATCH_TYPE_COMMUNITY = "community";

	public const string MATCH_STATUS_ENDED = "ended";

	public const string MATCH_STATUS_CANCELLED = "cancelled";

	public const string LEADERBOARD_MMR = "mmr";

	public const string MATCH_TEAM_HOME = "home";

	public const string MATCH_TEAM_AWAY = "away";

	public const int PLAYER_MIN_USERNAME_LENGTH = 3;

	public const int PLAYER_MAX_USERNAME_LENGTH = 16;

	public const int PLAYER_MIN_NUMBER = 0;

	public const int PLAYER_MAX_NUMBER = 99;

	public const string LOG_REDACTED_VALUE = "[redacted]";

	public static readonly string[] LOG_REDACTED_KEYS = new string[3] { "ticket", "password", "trustKey" };
}
