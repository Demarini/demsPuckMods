using System;
using UnityEngine.LowLevel;

public static class PlayerLoopUtils
{
	public static void AddSystem(Type phase, Type type, PlayerLoopSystem.UpdateFunction updateDelegate, bool runsFirstInPhase = false)
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		int num = Array.FindIndex(currentPlayerLoop.subSystemList, (PlayerLoopSystem subSystem) => subSystem.type == phase);
		if (num >= 0)
		{
			PlayerLoopSystem[] subSystemList = currentPlayerLoop.subSystemList[num].subSystemList;
			PlayerLoopSystem[] array = new PlayerLoopSystem[subSystemList.Length + 1];
			Array.Copy(subSystemList, 0, array, runsFirstInPhase ? 1 : 0, subSystemList.Length);
			array[(!runsFirstInPhase) ? subSystemList.Length : 0] = new PlayerLoopSystem
			{
				type = type,
				updateDelegate = updateDelegate
			};
			currentPlayerLoop.subSystemList[num].subSystemList = array;
			PlayerLoop.SetPlayerLoop(currentPlayerLoop);
		}
	}

	public static void RemoveSystems(Type type)
	{
		PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
		for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
		{
			currentPlayerLoop.subSystemList[i].subSystemList = Array.FindAll(currentPlayerLoop.subSystemList[i].subSystemList, (PlayerLoopSystem subSystem) => subSystem.type != type);
		}
		PlayerLoop.SetPlayerLoop(currentPlayerLoop);
	}
}
