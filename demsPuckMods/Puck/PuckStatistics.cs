using System.Collections.Generic;
using UnityEngine;

public class PuckStatistics
{
	private readonly MatchStatistics statistics;

	private readonly FaceoffTracker faceoffs;

	private readonly ShotTracker shots;

	private readonly PassTracker passes;

	private readonly TurnoverTracker turnovers;

	private readonly GoalCreditTracker goalCredits = new GoalCreditTracker();

	public PuckStatistics(MatchStatistics statistics)
	{
		this.statistics = statistics;
		faceoffs = new FaceoffTracker(statistics);
		shots = new ShotTracker(statistics);
		passes = new PassTracker(statistics);
		passes.Attempted += shots.HandlePassAttempted;
		turnovers = new TurnoverTracker(statistics);
		PhysicsManager.OnAfterSimulate += OnAfterSimulate;
	}

	public void Dispose()
	{
		PhysicsManager.OnAfterSimulate -= OnAfterSimulate;
	}

	public void Clear()
	{
		faceoffs.Clear();
		shots.Clear();
		passes.Clear();
		turnovers.Clear();
		goalCredits.Clear();
	}

	public void BeginFaceoff()
	{
		if (statistics.IsRecording)
		{
			faceoffs.Begin();
		}
	}

	public void HandleTouch(Puck puck, Player player, bool isStick)
	{
		if (statistics.IsRecording)
		{
			PlayerSnapshot toucher = PlayerSnapshot.From(player);
			if (isStick)
			{
				turnovers.HandleStickTouch(puck, toucher);
				passes.HandleStickTouch(puck, toucher);
			}
			shots.HandleTouch(puck, toucher, isStick);
			goalCredits.HandleTouch(puck, toucher);
		}
	}

	public void HandleStickRelease(Puck puck, Player player, Vector3 position, Vector3 velocity)
	{
		if (!puck.HasStickContact && shots.IsTracking(puck))
		{
			PuckRelease release = PuckReleaseClassifier.Classify(PlayerSnapshot.From(player), puck.PredictTrajectory(position, velocity));
			shots.HandleRelease(puck, release);
			if (puck.Controller == player && !release.IsOnTarget)
			{
				passes.HandleRelease(puck, release.Releaser);
			}
		}
	}

	public void HandleControlGained(Puck puck, Player player)
	{
		if (statistics.IsRecording)
		{
			PlayerSnapshot controller = PlayerSnapshot.From(player);
			faceoffs.HandleControlGained(puck, controller);
			turnovers.HandleControlGained(puck, controller);
			shots.HandleControlGained(puck, controller);
			passes.HandleControlGained(puck, controller);
			goalCredits.HandleControlGained(puck, controller);
		}
	}

	public void HandleControlLost(Puck puck, Player player, PuckControlLossReason reason)
	{
		if (statistics.IsRecording && (bool)player)
		{
			passes.HandleControlLost(puck, PlayerSnapshot.From(player), reason);
		}
	}

	public List<PlayerSnapshot> GetGoalCredits(Puck puck, PlayerTeam scoringTeam)
	{
		return goalCredits.GetGoalCredits(puck, scoringTeam);
	}

	public void HandleGoal(Puck puck, PlayerSnapshot? scorer)
	{
		puck.FlushContacts();
		shots.HandleGoal(puck, scorer);
		passes.HandleGoal(puck, scorer);
		Forget(puck);
	}

	public void HandlePuckDespawned(Puck puck)
	{
		shots.Resolve(puck);
		Forget(puck);
	}

	public void EndPlay()
	{
		FlushAllContacts();
		shots.ResolveAll();
		Clear();
	}

	private static void FlushAllContacts()
	{
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks();
		for (int i = 0; i < pucks.Count; i++)
		{
			pucks[i].FlushContacts();
		}
	}

	private void OnAfterSimulate(float deltaTime)
	{
		shots.Update();
		passes.Update();
	}

	private void Forget(Puck puck)
	{
		faceoffs.Forget(puck);
		passes.Forget(puck);
		turnovers.Forget(puck);
		goalCredits.Forget(puck);
	}
}
