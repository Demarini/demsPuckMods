using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class TutorialCoach
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TutorialCoach");

	private readonly ITutorialHost host;

	private readonly List<TutorialRun> runs = new List<TutorialRun>();

	public TutorialCoach(ITutorialHost host)
	{
		this.host = host;
		PhysicsManager.OnAfterSimulate += OnAfterSimulate;
	}

	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= OnAfterSimulate;
		foreach (TutorialRun run in runs)
		{
			if (run.Player != null)
			{
				run.Stop();
			}
			else
			{
				run.End();
			}
		}
		runs.Clear();
	}

	public void StartRun(Player player)
	{
		if (GetRun(player) == null)
		{
			TutorialRun tutorialRun = new TutorialRun(player, host);
			runs.Add(tutorialRun);
			tutorialRun.Start();
			Logger.Info("Started tutorial for " + PlayerUtils.GetTaggedUsername(player));
		}
	}

	public void StopRun(Player player)
	{
		TutorialRun run = GetRun(player);
		if (run != null)
		{
			run.End();
			runs.Remove(run);
		}
	}

	public void HandleUIScreenReceived(Player player, UIScreen screen)
	{
		GetRun(player)?.HandleUIScreenReceived(screen);
	}

	public void HandlePuckTouched(Puck puck, Player toucher)
	{
		for (int i = 0; i < runs.Count; i++)
		{
			runs[i].HandlePuckTouched(puck, toucher);
		}
	}

	public void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		for (int i = 0; i < runs.Count; i++)
		{
			runs[i].HandlePuckEnterGoal(team, puck);
		}
	}

	public void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
		for (int i = 0; i < runs.Count; i++)
		{
			runs[i].HandlePuckShooterFired(puckShooter, puck);
		}
	}

	public void HandleContinueReceived(Player player, int lessonIndex, int objectiveIndex)
	{
		GetRun(player)?.HandleContinueReceived(lessonIndex, objectiveIndex);
	}

	public bool CanRespawnPuck(Player player)
	{
		return GetRun(player)?.CanRespawnPuck() ?? false;
	}

	public void HandlePuckRespawned(Player player)
	{
		GetRun(player)?.HandlePuckRespawned();
	}

	public void SkipLesson(Player player)
	{
		GetRun(player)?.SkipLesson();
	}

	private TutorialRun GetRun(Player player)
	{
		for (int i = 0; i < runs.Count; i++)
		{
			if (runs[i].Player == player)
			{
				return runs[i];
			}
		}
		return null;
	}

	private void OnAfterSimulate(float deltaTime)
	{
		for (int i = 0; i < runs.Count; i++)
		{
			if (runs[i].Player != null)
			{
				runs[i].Tick(deltaTime);
			}
		}
	}
}
