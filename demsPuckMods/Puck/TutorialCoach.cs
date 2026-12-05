using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200051E RID: 1310
public class TutorialCoach
{
	// Token: 0x06002F12 RID: 12050 RVA: 0x0007A8AC File Offset: 0x00078AAC
	public TutorialCoach(ITutorialHost host)
	{
		this.host = host;
		PhysicsManager.OnAfterSimulate += this.OnAfterSimulate;
	}

	// Token: 0x06002F13 RID: 12051 RVA: 0x0007A8D8 File Offset: 0x00078AD8
	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= this.OnAfterSimulate;
		foreach (TutorialRun tutorialRun in this.runs)
		{
			if (tutorialRun.Player != null)
			{
				tutorialRun.Stop();
			}
			else
			{
				tutorialRun.End();
			}
		}
		this.runs.Clear();
	}

	// Token: 0x06002F14 RID: 12052 RVA: 0x0007A95C File Offset: 0x00078B5C
	public void StartRun(Player player)
	{
		if (this.GetRun(player) != null)
		{
			return;
		}
		TutorialRun tutorialRun = new TutorialRun(player, this.host);
		this.runs.Add(tutorialRun);
		tutorialRun.Start();
		TutorialCoach.Logger.Info("Started tutorial for " + PlayerUtils.GetTaggedUsername(player));
	}

	// Token: 0x06002F15 RID: 12053 RVA: 0x0007A9AC File Offset: 0x00078BAC
	public void StopRun(Player player)
	{
		TutorialRun run = this.GetRun(player);
		if (run == null)
		{
			return;
		}
		run.End();
		this.runs.Remove(run);
	}

	// Token: 0x06002F16 RID: 12054 RVA: 0x0007A9D8 File Offset: 0x00078BD8
	public void HandleUIScreenReceived(Player player, UIScreen screen)
	{
		TutorialRun run = this.GetRun(player);
		if (run == null)
		{
			return;
		}
		run.HandleUIScreenReceived(screen);
	}

	// Token: 0x06002F17 RID: 12055 RVA: 0x0007A9EC File Offset: 0x00078BEC
	public void HandlePuckTouched(Puck puck, Player toucher)
	{
		for (int i = 0; i < this.runs.Count; i++)
		{
			this.runs[i].HandlePuckTouched(puck, toucher);
		}
	}

	// Token: 0x06002F18 RID: 12056 RVA: 0x0007AA24 File Offset: 0x00078C24
	public void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		for (int i = 0; i < this.runs.Count; i++)
		{
			this.runs[i].HandlePuckEnterGoal(team, puck);
		}
	}

	// Token: 0x06002F19 RID: 12057 RVA: 0x0007AA5C File Offset: 0x00078C5C
	public void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
		for (int i = 0; i < this.runs.Count; i++)
		{
			this.runs[i].HandlePuckShooterFired(puckShooter, puck);
		}
	}

	// Token: 0x06002F1A RID: 12058 RVA: 0x0007AA92 File Offset: 0x00078C92
	public void HandleContinueReceived(Player player, int lessonIndex, int objectiveIndex)
	{
		TutorialRun run = this.GetRun(player);
		if (run == null)
		{
			return;
		}
		run.HandleContinueReceived(lessonIndex, objectiveIndex);
	}

	// Token: 0x06002F1B RID: 12059 RVA: 0x0007AAA8 File Offset: 0x00078CA8
	public bool CanRespawnPuck(Player player)
	{
		TutorialRun run = this.GetRun(player);
		return run != null && run.CanRespawnPuck();
	}

	// Token: 0x06002F1C RID: 12060 RVA: 0x0007AAC8 File Offset: 0x00078CC8
	public void HandlePuckRespawned(Player player)
	{
		TutorialRun run = this.GetRun(player);
		if (run == null)
		{
			return;
		}
		run.HandlePuckRespawned();
	}

	// Token: 0x06002F1D RID: 12061 RVA: 0x0007AADB File Offset: 0x00078CDB
	public void SkipLesson(Player player)
	{
		TutorialRun run = this.GetRun(player);
		if (run == null)
		{
			return;
		}
		run.SkipLesson();
	}

	// Token: 0x06002F1E RID: 12062 RVA: 0x0007AAF0 File Offset: 0x00078CF0
	private TutorialRun GetRun(Player player)
	{
		for (int i = 0; i < this.runs.Count; i++)
		{
			if (this.runs[i].Player == player)
			{
				return this.runs[i];
			}
		}
		return null;
	}

	// Token: 0x06002F1F RID: 12063 RVA: 0x0007AB3C File Offset: 0x00078D3C
	private void OnAfterSimulate(float deltaTime)
	{
		for (int i = 0; i < this.runs.Count; i++)
		{
			if (this.runs[i].Player != null)
			{
				this.runs[i].Tick(deltaTime);
			}
		}
	}

	// Token: 0x040011EF RID: 4591
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TutorialCoach");

	// Token: 0x040011F0 RID: 4592
	private readonly ITutorialHost host;

	// Token: 0x040011F1 RID: 4593
	private readonly List<TutorialRun> runs = new List<TutorialRun>();
}
