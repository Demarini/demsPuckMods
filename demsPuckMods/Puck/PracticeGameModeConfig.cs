public class PracticeGameModeConfig : PublicGameModeConfig
{
	public PracticeGameModeConfig()
	{
		base.phaseDurationMap[GamePhase.Warmup] = 3600;
	}
}
