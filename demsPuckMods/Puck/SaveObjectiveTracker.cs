using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000511 RID: 1297
public class SaveObjectiveTracker : TutorialObjectiveTracker<SaveObjective>
{
	// Token: 0x06002EDF RID: 11999 RVA: 0x0007A13C File Offset: 0x0007833C
	public override void Begin(TutorialLessonContext context, Player player, TutorialObjective objective)
	{
		base.Begin(context, player, objective);
		this.puckShooter = this.FindPuckShooter();
		if (this.puckShooter == null)
		{
			SaveObjectiveTracker.Logger.Error("No puck shooter was placed to take the shots on goal");
			return;
		}
		this.puckShooter.Server_ChangeSettings(SaveObjective.ShooterSettings);
	}

	// Token: 0x06002EE0 RID: 12000 RVA: 0x0007A18C File Offset: 0x0007838C
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		for (int i = this.shots.Count - 1; i >= 0; i--)
		{
			SaveShot saveShot = this.shots[i];
			saveShot.Seconds += deltaTime;
			if (saveShot.Puck == null || !saveShot.Puck.IsSpawned)
			{
				this.shots.RemoveAt(i);
			}
			else if (saveShot.SavedAtSeconds != null && saveShot.Seconds - saveShot.SavedAtSeconds.Value >= 1f)
			{
				base.CompleteStage();
				this.shots.RemoveAt(i);
			}
			else if (saveShot.SavedAtSeconds == null && saveShot.Puck.Rigidbody.linearVelocity.magnitude < 0.5f)
			{
				this.shots.RemoveAt(i);
			}
		}
	}

	// Token: 0x06002EE1 RID: 12001 RVA: 0x0007A280 File Offset: 0x00078480
	public override void HandlePuckTouched(Puck puck, Player toucher)
	{
		base.HandlePuckTouched(puck, toucher);
		int num = this.IndexOf(puck);
		if (num >= 0 && toucher == base.Player)
		{
			SaveShot saveShot = this.shots[num];
			float? savedAtSeconds = saveShot.SavedAtSeconds;
			float value = savedAtSeconds.GetValueOrDefault();
			if (savedAtSeconds == null)
			{
				value = this.shots[num].Seconds;
				SaveShot saveShot2 = saveShot;
				float? savedAtSeconds2 = new float?(value);
				saveShot2.SavedAtSeconds = savedAtSeconds2;
			}
		}
	}

	// Token: 0x06002EE2 RID: 12002 RVA: 0x0007A2F8 File Offset: 0x000784F8
	public override void HandlePuckEnterGoal(Puck puck)
	{
		base.HandlePuckEnterGoal(puck);
		int num = this.IndexOf(puck);
		if (num >= 0)
		{
			this.shots.RemoveAt(num);
		}
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x0007A324 File Offset: 0x00078524
	public override void HandlePuckShooterFired(PuckShooter firingPuckShooter, Puck puck)
	{
		base.HandlePuckShooterFired(firingPuckShooter, puck);
		if (firingPuckShooter == this.puckShooter)
		{
			this.shots.Add(new SaveShot(puck));
		}
	}

	// Token: 0x06002EE4 RID: 12004 RVA: 0x0007A350 File Offset: 0x00078550
	private PuckShooter FindPuckShooter()
	{
		IReadOnlyList<Prop> props = base.Context.Props;
		for (int i = 0; i < props.Count; i++)
		{
			if (props[i].Type == PropType.PuckShooter)
			{
				return props[i].GetComponent<PuckShooter>();
			}
		}
		return null;
	}

	// Token: 0x06002EE5 RID: 12005 RVA: 0x0007A398 File Offset: 0x00078598
	private int IndexOf(Puck puck)
	{
		for (int i = 0; i < this.shots.Count; i++)
		{
			if (this.shots[i].Puck == puck)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x040011DA RID: 4570
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SaveObjectiveTracker");

	// Token: 0x040011DB RID: 4571
	private const float SaveConfirmSeconds = 1f;

	// Token: 0x040011DC RID: 4572
	private const float StoppedSpeed = 0.5f;

	// Token: 0x040011DD RID: 4573
	private readonly List<SaveShot> shots = new List<SaveShot>();

	// Token: 0x040011DE RID: 4574
	private PuckShooter puckShooter;
}
