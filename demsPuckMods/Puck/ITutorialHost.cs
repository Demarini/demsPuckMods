public interface ITutorialHost
{
	float LessonCompleteDelay { get; }

	bool SeatPlayer(Player player, PlayerRole role);

	void DespawnRespawnedPuck(Player player);

	void PlayGoalSound(PlayerTeam team);
}
