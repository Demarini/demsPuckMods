public static class GameplayConstants
{
	public const string GAME_MODE_PUBLIC = "public";

	public const string GAME_MODE_COMPETITIVE = "competitive";

	public const string GAME_MODE_PRACTICE = "practice";

	public const string GAME_MODE_TUTORIAL = "tutorial";

	public const int PRACTICE_WARMUP_DURATION_SECONDS = 3600;

	public const string VOTE_START = "start";

	public const string VOTE_WARMUP = "warmup";

	public const string VOTE_KICK = "kick";

	public const string VOTE_FORFEIT = "forfeit";

	public const float SLOW_MOTION_AUDIO_LOWPASS_MIN_HZ = 900f;

	public const float SLOW_MOTION_AUDIO_LOWPASS_MAX_HZ = 22000f;

	public static readonly SlowMotion GOAL_SLOW_MOTION = new SlowMotion
	{
		Scale = 0.35f,
		RampInSeconds = 0.08f,
		HoldSeconds = 0.28f,
		RampOutSeconds = 0.42f,
		AudioPitchFloor = 1f
	};

	public const float REPLAY_TOUCH_SLOW_MOTION_LEAD_SECONDS = 0.6f;

	public static readonly SlowMotion REPLAY_TOUCH_SLOW_MOTION = new SlowMotion
	{
		Scale = 0.3f,
		RampInSeconds = 0.5f,
		HoldSeconds = 0.45f,
		RampOutSeconds = 0.5f,
		AudioPitchFloor = 0.95f,
		CameraFovPunch = 12f
	};

	public const float REPLAY_GOAL_SLOW_MOTION_LEAD_SECONDS = 0.4f;

	public static readonly SlowMotion REPLAY_GOAL_SLOW_MOTION = new SlowMotion
	{
		Scale = 0.3f,
		RampInSeconds = 0.4f,
		HoldSeconds = 0.4f,
		RampOutSeconds = 0.5f,
		AudioPitchFloor = 0.95f,
		CameraFovPunch = 12f
	};

	public const float REPLAY_OWN_GOAL_TOUCH_THRESHOLD_SECONDS = 3f;

	public const float REPLAY_CELLY_CAM_DELAY_SECONDS = 0.75f;
}
