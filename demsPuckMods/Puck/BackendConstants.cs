using System;

// Token: 0x02000070 RID: 112
public static class BackendConstants
{
	// Token: 0x040001D5 RID: 469
	public const string DEFAULT_BACKEND_URL = "ws://localhost:8080";

	// Token: 0x040001D6 RID: 470
	public const int WEB_SOCKET_CONNECTION_TIMEOUT_MS = 5000;

	// Token: 0x040001D7 RID: 471
	public const int WEB_SOCKET_RECONNECT_DELAY_BASE_MS = 500;

	// Token: 0x040001D8 RID: 472
	public const int WEB_SOCKET_RECONNECT_DELAY_MAX_MS = 30000;

	// Token: 0x040001D9 RID: 473
	public const float REQUEST_TIMEOUT_SECONDS = 10f;

	// Token: 0x040001DA RID: 474
	public const float DATA_MAX_AGE_SECONDS = 60f;

	// Token: 0x040001DB RID: 475
	public const float MATCH_PLAYER_JOIN_TIMEOUT_SECONDS = 60f;

	// Token: 0x040001DC RID: 476
	public const int MATCH_AUTO_JOIN_DELAY_SECONDS = 10;

	// Token: 0x040001DD RID: 477
	public const int MATCH_JOIN_WARNING_SECONDS = 10;

	// Token: 0x040001DE RID: 478
	public const float DEPLOYED_SERVER_JOIN_OFFER_SECONDS = 10f;

	// Token: 0x040001DF RID: 479
	public const string MATCHMAKING_POOL_3V3 = "3v3";

	// Token: 0x040001E0 RID: 480
	public const string MATCHMAKING_POOL_5V5 = "5v5";

	// Token: 0x040001E1 RID: 481
	public const string QUEUE_STATUS_NO_RTT_MAP = "NoRttMap";

	// Token: 0x040001E2 RID: 482
	public const string QUEUE_STATUS_NO_COMMON_PROBE = "NoCommonProbe";

	// Token: 0x040001E3 RID: 483
	public const string QUEUE_STATUS_PENDING = "Pending";

	// Token: 0x040001E4 RID: 484
	public const string QUEUE_STATUS_NO_PLAYERS = "NoPlayers";

	// Token: 0x040001E5 RID: 485
	public const string QUEUE_STATUS_NO_BALANCE = "NoBalance";

	// Token: 0x040001E6 RID: 486
	public const string QUEUE_STATUS_NO_SERVER = "NoServer";

	// Token: 0x040001E7 RID: 487
	public const string ERROR_GAME_OUTDATED = "Game outdated";

	// Token: 0x040001E8 RID: 488
	public const string PLAN_KIND_MATCHMAKING = "matchmaking";

	// Token: 0x040001E9 RID: 489
	public const string MATCH_TYPE_OFFICIAL = "official";

	// Token: 0x040001EA RID: 490
	public const string MATCH_TYPE_COMMUNITY = "community";

	// Token: 0x040001EB RID: 491
	public const string MATCH_STATUS_ENDED = "ended";

	// Token: 0x040001EC RID: 492
	public const string MATCH_STATUS_CANCELLED = "cancelled";

	// Token: 0x040001ED RID: 493
	public const string LEADERBOARD_MMR = "mmr";

	// Token: 0x040001EE RID: 494
	public const string MATCH_TEAM_HOME = "home";

	// Token: 0x040001EF RID: 495
	public const string MATCH_TEAM_AWAY = "away";

	// Token: 0x040001F0 RID: 496
	public const int PLAYER_MIN_USERNAME_LENGTH = 3;

	// Token: 0x040001F1 RID: 497
	public const int PLAYER_MAX_USERNAME_LENGTH = 16;

	// Token: 0x040001F2 RID: 498
	public const int PLAYER_MIN_NUMBER = 0;

	// Token: 0x040001F3 RID: 499
	public const int PLAYER_MAX_NUMBER = 99;
}
