using System;
using UnityEngine;

// Token: 0x02000250 RID: 592
public static class GameplayUtils
{
	// Token: 0x060012C7 RID: 4807 RVA: 0x0002BF9C File Offset: 0x0002A19C
	public static string GetHumanizedGamePhase(GamePhase phase, int period, bool isOvertime, int regulationPeriods = 3)
	{
		string result;
		switch (phase)
		{
		case GamePhase.None:
			result = "";
			break;
		case GamePhase.Warmup:
			result = "WARMUP";
			break;
		case GamePhase.PreGame:
			result = "PRE-GAME";
			break;
		case GamePhase.FaceOff:
			result = "FACE-OFF";
			break;
		case GamePhase.Play:
			result = (isOvertime ? GameplayUtils.GetHumanizedOvertime(period, regulationPeriods) : string.Format("PERIOD {0}", period));
			break;
		case GamePhase.BlueScore:
			result = "SCORE!";
			break;
		case GamePhase.RedScore:
			result = "SCORE!";
			break;
		case GamePhase.Replay:
			result = "REPLAY";
			break;
		case GamePhase.Intermission:
			result = "INTERMISSION";
			break;
		case GamePhase.GameOver:
			result = "GAME OVER";
			break;
		case GamePhase.PostGame:
			result = "POST-GAME";
			break;
		default:
			result = phase.ToString();
			break;
		}
		return result;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x0002C05C File Offset: 0x0002A25C
	private static string GetHumanizedOvertime(int period, int regulationPeriods)
	{
		int num = period - Mathf.Max(regulationPeriods, 1);
		if (num < 2)
		{
			return "OVERTIME";
		}
		return string.Format("OVERTIME {0}", num);
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x0002C08D File Offset: 0x0002A28D
	public static bool IsGameInProgress(GamePhase phase)
	{
		return phase == GamePhase.FaceOff || phase == GamePhase.Play || phase == GamePhase.BlueScore || phase == GamePhase.RedScore || phase == GamePhase.Replay || phase == GamePhase.Intermission;
	}
}
