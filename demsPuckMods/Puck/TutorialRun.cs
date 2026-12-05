using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000539 RID: 1337
public class TutorialRun
{
	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06003013 RID: 12307 RVA: 0x0007CDCA File Offset: 0x0007AFCA
	public Player Player { get; }

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06003014 RID: 12308 RVA: 0x0007CDD2 File Offset: 0x0007AFD2
	private TutorialLesson Lesson
	{
		get
		{
			return TutorialLessonCatalog.GetLesson(this.progress.LessonIndex);
		}
	}

	// Token: 0x1700075A RID: 1882
	// (get) Token: 0x06003015 RID: 12309 RVA: 0x0007CDE4 File Offset: 0x0007AFE4
	private TutorialObjective Objective
	{
		get
		{
			return TutorialLessonCatalog.GetObjective(this.progress);
		}
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x0007CDF1 File Offset: 0x0007AFF1
	public TutorialRun(Player player, ITutorialHost host)
	{
		this.Player = player;
		this.host = host;
	}

	// Token: 0x06003017 RID: 12311 RVA: 0x0007CE12 File Offset: 0x0007B012
	public void Start()
	{
		this.BeginLesson(0);
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x0007CE1B File Offset: 0x0007B01B
	public void End()
	{
		if (this.Player)
		{
			this.Player.Server_SetCanSpawnProps(false);
		}
		this.HoldPlayerStill(false);
		this.host.DespawnRespawnedPuck(this.Player);
		this.lessonContext.Clear();
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x0007CE5C File Offset: 0x0007B05C
	public void Stop()
	{
		this.End();
		EventManager.Trigger<PlayerTutorialProgressChangeRequested>(new PlayerTutorialProgressChangeRequested(this.Player, default(TutorialProgress)));
	}

	// Token: 0x0600301A RID: 12314 RVA: 0x0007CE88 File Offset: 0x0007B088
	public void Tick(float deltaTime)
	{
		TutorialObjective objective = this.Objective;
		this.HoldPlayerStill(objective != null && objective.IsPreview);
		switch (this.progress.Status)
		{
		case TutorialStatus.InStep:
		case TutorialStatus.AwaitingContinue:
			this.tracker.Tick(deltaTime);
			this.JudgeStep();
			return;
		case TutorialStatus.StepComplete:
			this.waitSeconds += deltaTime;
			if (this.waitSeconds >= 1f)
			{
				this.BeginObjective(this.progress.ObjectiveIndex + 1);
				return;
			}
			break;
		case TutorialStatus.LessonComplete:
			this.waitSeconds += deltaTime;
			if (this.waitSeconds >= this.host.LessonCompleteDelay)
			{
				this.BeginLesson(this.progress.LessonIndex + 1);
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x0600301B RID: 12315 RVA: 0x0007CF4C File Offset: 0x0007B14C
	public void HandleUIScreenReceived(UIScreen receivedScreen)
	{
		bool flag = this.screen == UIScreen.TutorialComplete && receivedScreen != UIScreen.TutorialComplete;
		this.screen = receivedScreen;
		if (this.progress.Status == TutorialStatus.Completed && flag)
		{
			this.BeginFreePractice();
		}
		if (!this.progress.IsStepOpen)
		{
			return;
		}
		this.tracker.HandleUIScreenReceived(this.screen);
		this.JudgeStep();
	}

	// Token: 0x0600301C RID: 12316 RVA: 0x0007CFB3 File Offset: 0x0007B1B3
	public void HandlePuckTouched(Puck puck, Player toucher)
	{
		if (!this.progress.IsStepOpen)
		{
			return;
		}
		this.tracker.HandlePuckTouched(puck, toucher);
		this.JudgeStep();
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x0007CFD6 File Offset: 0x0007B1D6
	public void HandlePuckEnterGoal(PlayerTeam team, Puck puck)
	{
		if (!this.progress.IsStepOpen)
		{
			return;
		}
		bool soundsGoalHorn = this.Objective.SoundsGoalHorn;
		this.tracker.HandlePuckEnterGoal(puck);
		this.JudgeStep();
		if (soundsGoalHorn)
		{
			this.host.PlayGoalSound(team);
		}
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x0007D011 File Offset: 0x0007B211
	public void HandlePuckShooterFired(PuckShooter puckShooter, Puck puck)
	{
		if (!this.progress.IsStepOpen)
		{
			return;
		}
		this.tracker.HandlePuckShooterFired(puckShooter, puck);
		this.JudgeStep();
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x0007D034 File Offset: 0x0007B234
	public void HandleContinueReceived(int lessonIndex, int objectiveIndex)
	{
		if (this.progress.Status != TutorialStatus.AwaitingContinue || this.progress.LessonIndex != lessonIndex || this.progress.ObjectiveIndex != objectiveIndex)
		{
			return;
		}
		this.CompleteStep();
	}

	// Token: 0x06003020 RID: 12320 RVA: 0x0007D067 File Offset: 0x0007B267
	public bool CanRespawnPuck()
	{
		return this.progress.Status == TutorialStatus.FreePractice || (this.progress.IsInLesson && this.Lesson.HasPuck);
	}

	// Token: 0x06003021 RID: 12321 RVA: 0x0007D093 File Offset: 0x0007B293
	public void HandlePuckRespawned()
	{
		this.lessonContext.DespawnPucks();
		if (!this.progress.IsStepOpen)
		{
			return;
		}
		this.tracker.HandlePuckRespawned();
		this.JudgeStep();
	}

	// Token: 0x06003022 RID: 12322 RVA: 0x0007D0BF File Offset: 0x0007B2BF
	public void SkipLesson()
	{
		if (this.progress.IsInLesson)
		{
			this.BeginLesson(this.progress.LessonIndex + 1);
		}
	}

	// Token: 0x06003023 RID: 12323 RVA: 0x0007D0E4 File Offset: 0x0007B2E4
	private void BeginLesson(int index)
	{
		this.End();
		this.progress.LessonIndex = index;
		if (this.Lesson == null)
		{
			this.progress.Status = TutorialStatus.Completed;
			this.progress.ObjectiveIndex = 0;
			this.tracker = null;
			this.Publish();
			return;
		}
		this.SeatPlayer(this.Lesson.Role);
		if (this.Lesson.HasPuck)
		{
			this.lessonContext.SpawnPuckAtCenter();
		}
		this.BeginObjective(0);
	}

	// Token: 0x06003024 RID: 12324 RVA: 0x0007D164 File Offset: 0x0007B364
	private void BeginFreePractice()
	{
		this.End();
		PlayerPosition playerPosition = this.Player.PlayerPosition;
		if (playerPosition == null || playerPosition.Role != PlayerRole.Attacker)
		{
			this.SeatPlayer(PlayerRole.Attacker);
		}
		else if (this.Player.IsCharacterSpawned)
		{
			this.Player.Server_SpawnCharacter(playerPosition.transform.position, playerPosition.transform.rotation, PlayerRole.Attacker);
		}
		this.lessonContext.SpawnPuckAtCenter();
		this.Player.Server_SetCanSpawnProps(true);
		this.progress.Status = TutorialStatus.FreePractice;
		this.Publish();
	}

	// Token: 0x06003025 RID: 12325 RVA: 0x0007D1F8 File Offset: 0x0007B3F8
	private void BeginObjective(int index)
	{
		this.progress.Status = TutorialStatus.InStep;
		this.progress.ObjectiveIndex = index;
		TutorialObjective objective = this.Objective;
		this.SpawnPlayer(objective);
		this.SpawnProps(objective);
		this.ResetPuck(objective);
		this.tracker = objective.CreateTracker();
		this.tracker.Begin(this.lessonContext, this.Player, objective);
		this.tracker.HandleUIScreenReceived(this.screen);
		this.JudgeStep();
	}

	// Token: 0x06003026 RID: 12326 RVA: 0x0007D274 File Offset: 0x0007B474
	private void SeatPlayer(PlayerRole role)
	{
		if (!this.host.SeatPlayer(this.Player, role))
		{
			TutorialRun.Logger.Warning(string.Format("No {0} position to seat {1} in", role, PlayerUtils.GetTaggedUsername(this.Player)));
		}
	}

	// Token: 0x06003027 RID: 12327 RVA: 0x0007D2B0 File Offset: 0x0007B4B0
	private void SpawnPlayer(TutorialObjective objective)
	{
		if (!this.Player.IsCharacterSpawned || this.Player.PlayerPosition == null)
		{
			return;
		}
		Vector3 position;
		Quaternion rotation;
		if (objective.TryGetSpawn(this.Player.PlayerPosition, out position, out rotation))
		{
			this.Player.Server_SpawnCharacter(position, rotation, this.Lesson.Role);
		}
	}

	// Token: 0x06003028 RID: 12328 RVA: 0x0007D310 File Offset: 0x0007B510
	private void SpawnProps(TutorialObjective objective)
	{
		if (this.Player.PlayerPosition == null)
		{
			return;
		}
		IReadOnlyList<PropPlacement> props = objective.GetProps(this.Player.PlayerPosition);
		for (int i = 0; i < props.Count; i++)
		{
			this.lessonContext.SpawnProp(props[i]);
		}
	}

	// Token: 0x06003029 RID: 12329 RVA: 0x0007D366 File Offset: 0x0007B566
	private void ResetPuck(TutorialObjective objective)
	{
		if (!objective.ResetsPuck)
		{
			return;
		}
		this.host.DespawnRespawnedPuck(this.Player);
		this.lessonContext.DespawnPucks();
		this.lessonContext.SpawnPuckAtCenter();
	}

	// Token: 0x0600302A RID: 12330 RVA: 0x0007D398 File Offset: 0x0007B598
	private void HoldPlayerStill(bool isHeldStill)
	{
		if (this.Player.PlayerBody != null)
		{
			this.Player.PlayerBody.Server_SetHeldStill(isHeldStill);
		}
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x0007D3BE File Offset: 0x0007B5BE
	private void JudgeStep()
	{
		if (!this.tracker.IsComplete)
		{
			this.Publish();
			return;
		}
		if (this.Objective.RequiresContinue)
		{
			this.progress.Status = TutorialStatus.AwaitingContinue;
			this.Publish();
			return;
		}
		this.CompleteStep();
	}

	// Token: 0x0600302C RID: 12332 RVA: 0x0007D3FC File Offset: 0x0007B5FC
	private void CompleteStep()
	{
		this.progress.Status = ((this.progress.ObjectiveIndex + 1 >= this.Lesson.Objectives.Count) ? TutorialStatus.LessonComplete : TutorialStatus.StepComplete);
		this.waitSeconds = 0f;
		this.Publish();
	}

	// Token: 0x0600302D RID: 12333 RVA: 0x0007D450 File Offset: 0x0007B650
	private void Publish()
	{
		float num = (this.progress.Status == TutorialStatus.InStep) ? this.tracker.Progress : 1f;
		this.progress.ObjectivePercent = (byte)Mathf.RoundToInt(num * 100f);
		this.progress.ObjectiveStage = ((this.tracker != null) ? this.tracker.Stage : 0);
		EventManager.Trigger<PlayerTutorialProgressChangeRequested>(new PlayerTutorialProgressChangeRequested(this.Player, this.progress));
	}

	// Token: 0x0400123F RID: 4671
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("TutorialRun");

	// Token: 0x04001241 RID: 4673
	private readonly ITutorialHost host;

	// Token: 0x04001242 RID: 4674
	private readonly TutorialLessonContext lessonContext = new TutorialLessonContext();

	// Token: 0x04001243 RID: 4675
	private TutorialProgress progress;

	// Token: 0x04001244 RID: 4676
	private TutorialObjectiveTracker tracker;

	// Token: 0x04001245 RID: 4677
	private UIScreen screen;

	// Token: 0x04001246 RID: 4678
	private float waitSeconds;
}
