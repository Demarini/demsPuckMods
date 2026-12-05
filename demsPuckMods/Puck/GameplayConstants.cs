using System;

// Token: 0x02000238 RID: 568
public static class GameplayConstants
{
	// Token: 0x0400064D RID: 1613
	public const float MATCH_PLAYER_ABANDONMENT_TIMEOUT_SECONDS = 120f;

	// Token: 0x0400064E RID: 1614
	public const string GAME_MODE_PUBLIC = "public";

	// Token: 0x0400064F RID: 1615
	public const string GAME_MODE_COMPETITIVE = "competitive";

	// Token: 0x04000650 RID: 1616
	public const string GAME_MODE_PRACTICE = "practice";

	// Token: 0x04000651 RID: 1617
	public const string GAME_MODE_TUTORIAL = "tutorial";

	// Token: 0x04000652 RID: 1618
	public const int PRACTICE_WARMUP_DURATION_SECONDS = 3600;

	// Token: 0x04000653 RID: 1619
	public const string VOTE_START = "start";

	// Token: 0x04000654 RID: 1620
	public const string VOTE_WARMUP = "warmup";

	// Token: 0x04000655 RID: 1621
	public const string VOTE_KICK = "kick";

	// Token: 0x04000656 RID: 1622
	public const string VOTE_FORFEIT = "forfeit";

	// Token: 0x04000657 RID: 1623
	public const float VOTE_TIMEOUT_SECONDS = 30f;

	// Token: 0x04000658 RID: 1624
	public const float GOAL_SLOW_MOTION_SCALE = 0.35f;

	// Token: 0x04000659 RID: 1625
	public const float GOAL_SLOW_MOTION_RAMP_IN_SECONDS = 0.08f;

	// Token: 0x0400065A RID: 1626
	public const float GOAL_SLOW_MOTION_HOLD_SECONDS = 0.28f;

	// Token: 0x0400065B RID: 1627
	public const float GOAL_SLOW_MOTION_RAMP_OUT_SECONDS = 0.42f;

	// Token: 0x0400065C RID: 1628
	public const float SLOW_MOTION_AUDIO_LOWPASS_MIN_HZ = 900f;

	// Token: 0x0400065D RID: 1629
	public const float SLOW_MOTION_AUDIO_LOWPASS_MAX_HZ = 22000f;

	// Token: 0x0400065E RID: 1630
	public const float SLOW_MOTION_AUDIO_PITCH_FLOOR = 0.95f;

	// Token: 0x0400065F RID: 1631
	public const float GOAL_SLOW_MOTION_CAMERA_FOV_PUNCH = 0f;

	// Token: 0x04000660 RID: 1632
	public const float REPLAY_TOUCH_SLOW_MOTION_CAMERA_FOV_PUNCH = 12f;

	// Token: 0x04000661 RID: 1633
	public const float REPLAY_GOAL_SLOW_MOTION_CAMERA_FOV_PUNCH = 12f;

	// Token: 0x04000662 RID: 1634
	public const float REPLAY_TOUCH_SLOW_MOTION_SCALE = 0.3f;

	// Token: 0x04000663 RID: 1635
	public const float REPLAY_TOUCH_SLOW_MOTION_LEAD_SECONDS = 0.6f;

	// Token: 0x04000664 RID: 1636
	public const float REPLAY_TOUCH_SLOW_MOTION_RAMP_IN_SECONDS = 0.5f;

	// Token: 0x04000665 RID: 1637
	public const float REPLAY_TOUCH_SLOW_MOTION_HOLD_SECONDS = 0.45f;

	// Token: 0x04000666 RID: 1638
	public const float REPLAY_TOUCH_SLOW_MOTION_RAMP_OUT_SECONDS = 0.5f;

	// Token: 0x04000667 RID: 1639
	public const float REPLAY_GOAL_SLOW_MOTION_SCALE = 0.3f;

	// Token: 0x04000668 RID: 1640
	public const float REPLAY_GOAL_SLOW_MOTION_LEAD_SECONDS = 0.4f;

	// Token: 0x04000669 RID: 1641
	public const float REPLAY_GOAL_SLOW_MOTION_RAMP_IN_SECONDS = 0.4f;

	// Token: 0x0400066A RID: 1642
	public const float REPLAY_GOAL_SLOW_MOTION_HOLD_SECONDS = 0.4f;

	// Token: 0x0400066B RID: 1643
	public const float REPLAY_GOAL_SLOW_MOTION_RAMP_OUT_SECONDS = 0.5f;

	// Token: 0x0400066C RID: 1644
	public const float REPLAY_OWN_GOAL_TOUCH_THRESHOLD_SECONDS = 3f;

	// Token: 0x0400066D RID: 1645
	public const float REPLAY_CELLY_CAM_DELAY_SECONDS = 0.75f;
}
