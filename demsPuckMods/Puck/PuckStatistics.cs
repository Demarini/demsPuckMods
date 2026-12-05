using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200026E RID: 622
public class PuckStatistics
{
	// Token: 0x060013EC RID: 5100 RVA: 0x0002F3BC File Offset: 0x0002D5BC
	public PuckStatistics(MatchStatistics statistics)
	{
		this.statistics = statistics;
		this.faceoffs = new FaceoffTracker(statistics);
		this.shots = new ShotTracker(statistics);
		this.passes = new PassTracker(statistics);
		this.passes.Attempted += this.shots.HandlePassAttempted;
		this.turnovers = new TurnoverTracker(statistics);
		PhysicsManager.OnAfterSimulate += this.OnAfterSimulate;
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x0002F43E File Offset: 0x0002D63E
	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= this.OnAfterSimulate;
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x0002F451 File Offset: 0x0002D651
	public void Clear()
	{
		this.faceoffs.Clear();
		this.shots.Clear();
		this.passes.Clear();
		this.turnovers.Clear();
		this.goalCredits.Clear();
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x0002F48A File Offset: 0x0002D68A
	public void BeginFaceoff()
	{
		if (this.statistics.IsRecording)
		{
			this.faceoffs.Begin();
		}
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x0002F4A4 File Offset: 0x0002D6A4
	public void HandleTouch(Puck puck, Player player, bool isStick)
	{
		if (!this.statistics.IsRecording)
		{
			return;
		}
		PlayerSnapshot toucher = PlayerSnapshot.From(player);
		if (isStick)
		{
			this.turnovers.HandleStickTouch(puck, toucher);
			this.passes.HandleStickTouch(puck, toucher);
		}
		this.shots.HandleTouch(puck, toucher, isStick);
		this.goalCredits.HandleTouch(puck, toucher);
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x0002F500 File Offset: 0x0002D700
	public void HandleStickRelease(Puck puck, Player player, Vector3 position, Vector3 velocity)
	{
		if (puck.HasStickContact || !this.shots.IsTracking(puck))
		{
			return;
		}
		PuckRelease release = PuckReleaseClassifier.Classify(PlayerSnapshot.From(player), puck.PredictTrajectory(position, velocity));
		this.shots.HandleRelease(puck, release);
		if (puck.Controller == player && !release.IsOnTarget)
		{
			this.passes.HandleRelease(puck, release.Releaser);
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x0002F570 File Offset: 0x0002D770
	public void HandleControlGained(Puck puck, Player player)
	{
		if (!this.statistics.IsRecording)
		{
			return;
		}
		PlayerSnapshot controller = PlayerSnapshot.From(player);
		this.faceoffs.HandleControlGained(puck, controller);
		this.turnovers.HandleControlGained(puck, controller);
		this.shots.HandleControlGained(puck, controller);
		this.passes.HandleControlGained(puck, controller);
		this.goalCredits.HandleControlGained(puck, controller);
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x0002F5D3 File Offset: 0x0002D7D3
	public void HandleControlLost(Puck puck, Player player, PuckControlLossReason reason)
	{
		if (!this.statistics.IsRecording || !player)
		{
			return;
		}
		this.passes.HandleControlLost(puck, PlayerSnapshot.From(player), reason);
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x0002F5FE File Offset: 0x0002D7FE
	public List<PlayerSnapshot> GetGoalCredits(Puck puck, PlayerTeam scoringTeam)
	{
		return this.goalCredits.GetGoalCredits(puck, scoringTeam);
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0002F60D File Offset: 0x0002D80D
	public void HandleGoal(Puck puck, PlayerSnapshot? scorer)
	{
		puck.FlushContacts();
		this.shots.HandleGoal(puck, scorer);
		this.passes.HandleGoal(puck, scorer);
		this.Forget(puck);
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x0002F636 File Offset: 0x0002D836
	public void HandlePuckDespawned(Puck puck)
	{
		this.shots.Resolve(puck);
		this.Forget(puck);
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x0002F64B File Offset: 0x0002D84B
	public void EndPlay()
	{
		PuckStatistics.FlushAllContacts();
		this.shots.ResolveAll();
		this.Clear();
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x0002F664 File Offset: 0x0002D864
	private static void FlushAllContacts()
	{
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks(false);
		for (int i = 0; i < pucks.Count; i++)
		{
			pucks[i].FlushContacts();
		}
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x0002F695 File Offset: 0x0002D895
	private void OnAfterSimulate(float deltaTime)
	{
		this.shots.Update();
		this.passes.Update();
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x0002F6AD File Offset: 0x0002D8AD
	private void Forget(Puck puck)
	{
		this.faceoffs.Forget(puck);
		this.passes.Forget(puck);
		this.turnovers.Forget(puck);
		this.goalCredits.Forget(puck);
	}

	// Token: 0x04000720 RID: 1824
	private readonly MatchStatistics statistics;

	// Token: 0x04000721 RID: 1825
	private readonly FaceoffTracker faceoffs;

	// Token: 0x04000722 RID: 1826
	private readonly ShotTracker shots;

	// Token: 0x04000723 RID: 1827
	private readonly PassTracker passes;

	// Token: 0x04000724 RID: 1828
	private readonly TurnoverTracker turnovers;

	// Token: 0x04000725 RID: 1829
	private readonly GoalCreditTracker goalCredits = new GoalCreditTracker();
}
