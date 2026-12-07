using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class PuckRegistry
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PuckRegistry");

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Puck> pucks = new List<Puck>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Puck> nonReplayPucks = new List<Puck>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Puck> replayPucks = new List<Puck>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<PuckPosition> puckPositions = new List<PuckPosition>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		pucks.Clear();
		nonReplayPucks.Clear();
		replayPucks.Clear();
		puckPositions.Clear();
	}, "PuckRegistry");

	public static void Add(Puck puck)
	{
		pucks.Add(puck);
		if (puck.IsReplay)
		{
			replayPucks.Add(puck);
		}
		else
		{
			nonReplayPucks.Add(puck);
		}
	}

	public static void Remove(Puck puck)
	{
		pucks.Remove(puck);
		nonReplayPucks.Remove(puck);
		replayPucks.Remove(puck);
	}

	public static void AddPosition(PuckPosition puckPosition)
	{
		Logger.Info($"Added puck position for phase {puckPosition.Phase}");
		puckPositions.Add(puckPosition);
	}

	public static void RemovePosition(PuckPosition puckPosition)
	{
		puckPositions.Remove(puckPosition);
	}

	public static IReadOnlyList<PuckPosition> GetPuckPositions()
	{
		return puckPositions;
	}

	public static PuckPosition GetPuckPosition(GamePhase phase)
	{
		for (int i = 0; i < puckPositions.Count; i++)
		{
			if (puckPositions[i].Phase == phase)
			{
				return puckPositions[i];
			}
		}
		return null;
	}

	public static IReadOnlyList<Puck> GetPucks(bool includeReplay = false)
	{
		if (!includeReplay)
		{
			return nonReplayPucks;
		}
		return pucks;
	}

	public static IReadOnlyList<Puck> GetReplayPucks()
	{
		return replayPucks;
	}

	public static Puck GetPuck(bool includeReplay = false)
	{
		IReadOnlyList<Puck> readOnlyList = GetPucks(includeReplay);
		if (readOnlyList.Count <= 0)
		{
			return null;
		}
		return readOnlyList[0];
	}

	public static Puck GetPlayerPuck(ulong clientId)
	{
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(clientId);
		if (!playerByClientId || !playerByClientId.Stick)
		{
			return null;
		}
		return playerByClientId.Stick.LastTouchedPuck;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		pucks.Clear();
		nonReplayPucks.Clear();
		replayPucks.Clear();
		puckPositions.Clear();
	}
}
