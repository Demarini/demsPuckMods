using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003BC RID: 956
public static class PuckRegistry
{
	// Token: 0x060021AD RID: 8621 RVA: 0x0005B591 File Offset: 0x00059791
	public static void Add(Puck puck)
	{
		PuckRegistry.pucks.Add(puck);
		if (puck.IsReplay)
		{
			PuckRegistry.replayPucks.Add(puck);
			return;
		}
		PuckRegistry.nonReplayPucks.Add(puck);
	}

	// Token: 0x060021AE RID: 8622 RVA: 0x0005B5BD File Offset: 0x000597BD
	public static void Remove(Puck puck)
	{
		PuckRegistry.pucks.Remove(puck);
		PuckRegistry.nonReplayPucks.Remove(puck);
		PuckRegistry.replayPucks.Remove(puck);
	}

	// Token: 0x060021AF RID: 8623 RVA: 0x0005B5E3 File Offset: 0x000597E3
	public static void AddPosition(PuckPosition puckPosition)
	{
		PuckRegistry.Logger.Info(string.Format("Added puck position for phase {0}", puckPosition.Phase));
		PuckRegistry.puckPositions.Add(puckPosition);
	}

	// Token: 0x060021B0 RID: 8624 RVA: 0x0005B60F File Offset: 0x0005980F
	public static void RemovePosition(PuckPosition puckPosition)
	{
		PuckRegistry.puckPositions.Remove(puckPosition);
	}

	// Token: 0x060021B1 RID: 8625 RVA: 0x0005B61D File Offset: 0x0005981D
	public static IReadOnlyList<PuckPosition> GetPuckPositions()
	{
		return PuckRegistry.puckPositions;
	}

	// Token: 0x060021B2 RID: 8626 RVA: 0x0005B624 File Offset: 0x00059824
	public static PuckPosition GetPuckPosition(GamePhase phase)
	{
		for (int i = 0; i < PuckRegistry.puckPositions.Count; i++)
		{
			if (PuckRegistry.puckPositions[i].Phase == phase)
			{
				return PuckRegistry.puckPositions[i];
			}
		}
		return null;
	}

	// Token: 0x060021B3 RID: 8627 RVA: 0x0005B666 File Offset: 0x00059866
	public static IReadOnlyList<Puck> GetPucks(bool includeReplay = false)
	{
		if (!includeReplay)
		{
			return PuckRegistry.nonReplayPucks;
		}
		return PuckRegistry.pucks;
	}

	// Token: 0x060021B4 RID: 8628 RVA: 0x0005B676 File Offset: 0x00059876
	public static IReadOnlyList<Puck> GetReplayPucks()
	{
		return PuckRegistry.replayPucks;
	}

	// Token: 0x060021B5 RID: 8629 RVA: 0x0005B680 File Offset: 0x00059880
	public static Puck GetPuck(bool includeReplay = false)
	{
		IReadOnlyList<Puck> readOnlyList = PuckRegistry.GetPucks(includeReplay);
		if (readOnlyList.Count <= 0)
		{
			return null;
		}
		return readOnlyList[0];
	}

	// Token: 0x060021B6 RID: 8630 RVA: 0x0005B6A8 File Offset: 0x000598A8
	public static Puck GetPlayerPuck(ulong clientId)
	{
		Player playerByClientId = PlayerRegistry.GetPlayerByClientId(clientId);
		if (!playerByClientId || !playerByClientId.Stick)
		{
			return null;
		}
		return playerByClientId.Stick.LastTouchedPuck;
	}

	// Token: 0x060021B7 RID: 8631 RVA: 0x0005B6DE File Offset: 0x000598DE
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		PuckRegistry.pucks.Clear();
		PuckRegistry.nonReplayPucks.Clear();
		PuckRegistry.replayPucks.Clear();
		PuckRegistry.puckPositions.Clear();
	}

	// Token: 0x04000D36 RID: 3382
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PuckRegistry");

	// Token: 0x04000D37 RID: 3383
	[AutoStaticsCleanup]
	private static readonly List<Puck> pucks = new List<Puck>();

	// Token: 0x04000D38 RID: 3384
	[AutoStaticsCleanup]
	private static readonly List<Puck> nonReplayPucks = new List<Puck>();

	// Token: 0x04000D39 RID: 3385
	[AutoStaticsCleanup]
	private static readonly List<Puck> replayPucks = new List<Puck>();

	// Token: 0x04000D3A RID: 3386
	[AutoStaticsCleanup]
	private static readonly List<PuckPosition> puckPositions = new List<PuckPosition>();

	// Token: 0x04000D3B RID: 3387
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(PuckRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "PuckRegistry");
}
