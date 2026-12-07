using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class TutorialRun
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TutorialRun");

	private readonly ITutorialHost host;

	private readonly TutorialLessonContext lessonContext = new TutorialLessonContext();

	private TutorialProgress progress;

	private TutorialObjectiveTracker tracker;

	private UIScreen screen;

	private double pauseEndsAt;

	public Player Player { get; }

	private TutorialLesson Lesson => TutorialLessonCatalog.GetLesson(progress.LessonIndex);

	private TutorialObjective Objective => TutorialLessonCatalog.GetObjective(progress);

	public TutorialRun(Player player, ITutorialHost host)
	{
		Player = player;
		this.host = host;
	}

	public void Start()
	{
		BeginLesson(0);
	}

	public void End()
	{
		if ((bool)Player)
		{
			Player.Server_SetCanSpawnProps(newCanSpawnProps: false);
		}
		HoldPlayerStill(isHeldStill: false);
		host.DespawnRespawnedPuck(Player);
		lessonContext.Clear();
	}

	public void Stop()
	{
		End();
		EventManager.Trigger(new PlayerTutorialProgressChangeRequested(Player, default(TutorialProgress)));
	}

	public void Tick(float deltaTime)
	{
		HoldPlayerStill(Objective?.IsPreview ?? false);
		switch (progress.Status)
		{
		case TutorialStatus.InStep:
		case TutorialStatus.AwaitingContinue:
			tracker.Tick(deltaTime);
			JudgeStep();
			break;
		case TutorialStatus.StepComplete:
			if (TimeManager.AppTime >= pauseEndsAt)
			{
				BeginObjective(progress.ObjectiveIndex + 1);
			}
			break;
		case TutorialStatus.LessonComplete:
			if (TimeManager.AppTime >= pauseEndsAt)
			{
				BeginLesson(progress.LessonIndex + 1);
			}
			break;
		}
	}

	public void HandleUIScreenReceived(UIScreen receivedScreen)
	{
		bool flag = screen == UIScreen.TutorialComplete && receivedScreen != UIScreen.TutorialComplete;
		screen = receivedScreen;
		if (progress.Status == TutorialStatus.Completed && flag)
		{
			BeginFreePractice();
		}
		if (progress.IsStepOpen)
		{
			tracker.HandleUIScreenReceived(screen);
			JudgeStep();
		}
	}

	public void HandlePuckTouched(Puck puck, Player toucher)
	{
		if (progress.IsStepOpen)
		{
			tracker.HandlePuckTouched(puck, toucher);
			JudgeStep();
		}
	}

	public void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		if (progress.IsStepOpen)
		{
			bool soundsGoalHorn = Objective.SoundsGoalHorn;
			tracker.HandlePuckEnterGoal(puck);
			JudgeStep();
			if (soundsGoalHorn)
			{
				host.PlayGoalSound(team);
			}
		}
	}

	public void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
		if (progress.IsStepOpen)
		{
			tracker.HandlePuckShooterFired(puckShooter, puck);
			JudgeStep();
		}
	}

	public void HandleContinueReceived(int lessonIndex, int objectiveIndex)
	{
		if (progress.Status == TutorialStatus.AwaitingContinue && progress.LessonIndex == lessonIndex && progress.ObjectiveIndex == objectiveIndex)
		{
			CompleteStep();
		}
	}

	public bool CanRespawnPuck()
	{
		if (progress.Status != TutorialStatus.FreePractice)
		{
			if (progress.IsInLesson)
			{
				return Lesson.HasPuck;
			}
			return false;
		}
		return true;
	}

	public void HandlePuckRespawned()
	{
		lessonContext.DespawnPucks();
		if (progress.IsStepOpen)
		{
			tracker.HandlePuckRespawned();
			JudgeStep();
		}
	}

	public void SkipLesson()
	{
		if (progress.IsInLesson)
		{
			BeginLesson(progress.LessonIndex + 1);
		}
	}

	private void BeginLesson(int index)
	{
		End();
		progress.LessonIndex = index;
		if (Lesson == null)
		{
			progress.Status = TutorialStatus.Completed;
			progress.ObjectiveIndex = 0;
			tracker = null;
			Publish();
			return;
		}
		SeatPlayer(Lesson.Role);
		if (Lesson.HasPuck)
		{
			lessonContext.SpawnPuckAtCenter();
		}
		BeginObjective(0);
	}

	private void BeginFreePractice()
	{
		End();
		PlayerPosition playerPosition = Player.PlayerPosition;
		if (playerPosition == null || playerPosition.Role != PlayerRole.Attacker)
		{
			SeatPlayer(PlayerRole.Attacker);
		}
		else if (Player.IsCharacterSpawned)
		{
			Player.Server_SpawnCharacter(playerPosition.transform.position, playerPosition.transform.rotation, PlayerRole.Attacker);
		}
		lessonContext.SpawnPuckAtCenter();
		Player.Server_SetCanSpawnProps(newCanSpawnProps: true);
		progress.Status = TutorialStatus.FreePractice;
		Publish();
	}

	private void BeginObjective(int index)
	{
		progress.Status = TutorialStatus.InStep;
		progress.ObjectiveIndex = index;
		TutorialObjective objective = Objective;
		SpawnPlayer(objective);
		SpawnProps(objective);
		ResetPuck(objective);
		tracker = objective.CreateTracker();
		tracker.Begin(lessonContext, Player, objective);
		tracker.HandleUIScreenReceived(screen);
		JudgeStep();
	}

	private void SeatPlayer(PlayerRole role)
	{
		if (!host.SeatPlayer(Player, role))
		{
			Logger.Warning($"No {role} position to seat {PlayerUtils.GetTaggedUsername(Player)} in");
		}
	}

	private void SpawnPlayer(TutorialObjective objective)
	{
		if (Player.IsCharacterSpawned && !(Player.PlayerPosition == null) && objective.TryGetSpawn(Player.PlayerPosition, out var position, out var rotation))
		{
			Player.Server_SpawnCharacter(position, rotation, Lesson.Role);
		}
	}

	private void SpawnProps(TutorialObjective objective)
	{
		if (!(Player.PlayerPosition == null))
		{
			IReadOnlyList<PropPlacement> props = objective.GetProps(Player.PlayerPosition);
			for (int i = 0; i < props.Count; i++)
			{
				lessonContext.SpawnProp(props[i]);
			}
		}
	}

	private void ResetPuck(TutorialObjective objective)
	{
		if (objective.ResetsPuck)
		{
			host.DespawnRespawnedPuck(Player);
			lessonContext.DespawnPucks();
			lessonContext.SpawnPuckAtCenter();
		}
	}

	private void HoldPlayerStill(bool isHeldStill)
	{
		if (Player.PlayerBody != null)
		{
			Player.PlayerBody.Server_SetHeldStill(isHeldStill);
		}
	}

	private void JudgeStep()
	{
		if (!tracker.IsComplete)
		{
			Publish();
		}
		else if (Objective.RequiresContinue)
		{
			progress.Status = TutorialStatus.AwaitingContinue;
			Publish();
		}
		else
		{
			CompleteStep();
		}
	}

	private void CompleteStep()
	{
		bool flag = progress.ObjectiveIndex + 1 >= Lesson.Objectives.Count;
		progress.Status = (flag ? TutorialStatus.LessonComplete : TutorialStatus.StepComplete);
		pauseEndsAt = TimeManager.AppTime + (double)(flag ? host.LessonCompleteDelay : 1f);
		Publish();
	}

	private void Publish()
	{
		float num = ((progress.Status == TutorialStatus.InStep) ? tracker.Progress : 1f);
		progress.ObjectivePercent = (byte)Mathf.RoundToInt(num * 100f);
		progress.ObjectiveStage = (byte)((tracker != null) ? tracker.Stage : 0);
		EventManager.Trigger(new PlayerTutorialProgressChangeRequested(Player, progress));
	}
}
