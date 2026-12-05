using System;

// Token: 0x020004F9 RID: 1273
public interface ITutorialHost
{
	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x06002E8C RID: 11916
	float LessonCompleteDelay { get; }

	// Token: 0x06002E8D RID: 11917
	bool SeatPlayer(Player player, PlayerRole role);

	// Token: 0x06002E8E RID: 11918
	void DespawnRespawnedPuck(Player player);

	// Token: 0x06002E8F RID: 11919
	void PlayGoalSound(PlayerTeam team);
}
