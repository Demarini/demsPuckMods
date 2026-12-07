using System.Collections.Generic;
using UnityEngine;

public abstract class TutorialObjectiveTracker
{
	private readonly List<MarkerArea> zones = new List<MarkerArea>();

	public float Progress { get; private set; }

	public byte Stage { get; protected set; }

	public bool IsComplete => Progress >= 1f;

	protected TutorialLessonContext Context { get; private set; }

	protected Player Player { get; private set; }

	protected TutorialObjective Objective { get; private set; }

	protected IReadOnlyList<MarkerArea> Zones
	{
		get
		{
			if (zones.Count == 0 && Player.PlayerPosition != null)
			{
				Objective.GetZones(Player.PlayerPosition, default(TutorialProgress), zones);
			}
			return zones;
		}
	}

	public virtual void Begin(TutorialLessonContext context, Player player, TutorialObjective objective)
	{
		Context = context;
		Player = player;
		Objective = objective;
	}

	public virtual void Tick(float deltaTime)
	{
	}

	public virtual void HandleUIScreenReceived(UIScreen screen)
	{
	}

	public virtual void HandlePuckTouched(Puck puck, Player toucher)
	{
	}

	public virtual void HandlePuckEnterGoal(Puck puck)
	{
	}

	public virtual void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
	}

	public virtual void HandlePuckRespawned()
	{
	}

	protected void RaiseProgress(float progress)
	{
		Progress = Mathf.Max(Progress, Mathf.Clamp01(progress));
	}

	protected void CompleteStage()
	{
		Stage++;
		RaiseProgress((float)(int)Stage / (float)Objective.GoalCount);
	}

	protected void Complete()
	{
		Progress = 1f;
	}
}
public abstract class TutorialObjectiveTracker<TObjective> : TutorialObjectiveTracker where TObjective : TutorialObjective
{
	protected new TObjective Objective => (TObjective)base.Objective;
}
