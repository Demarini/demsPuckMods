using UnityEngine;

public static class GameplayUtils
{
	public static string GetHumanizedGamePhase(GamePhase phase, int period, bool isOvertime, int regulationPeriods = 3)
	{
		return phase switch
		{
			GamePhase.None => "", 
			GamePhase.Warmup => "WARMUP", 
			GamePhase.PreGame => "PRE-GAME", 
			GamePhase.FaceOff => "FACE-OFF", 
			GamePhase.Play => isOvertime ? GetHumanizedOvertime(period, regulationPeriods) : $"PERIOD {period}", 
			GamePhase.BlueScore => "SCORE!", 
			GamePhase.RedScore => "SCORE!", 
			GamePhase.Replay => "REPLAY", 
			GamePhase.Intermission => "INTERMISSION", 
			GamePhase.GameOver => "GAME OVER", 
			GamePhase.PostGame => "POST-GAME", 
			_ => phase.ToString(), 
		};
	}

	private static string GetHumanizedOvertime(int period, int regulationPeriods)
	{
		int num = period - Mathf.Max(regulationPeriods, 1);
		if (num < 2)
		{
			return "OVERTIME";
		}
		return $"OVERTIME {num}";
	}

	public static bool IsGameInProgress(GamePhase phase)
	{
		if (phase != GamePhase.FaceOff && phase != GamePhase.Play && phase != GamePhase.BlueScore && phase != GamePhase.RedScore && phase != GamePhase.Replay)
		{
			return phase == GamePhase.Intermission;
		}
		return true;
	}
}
