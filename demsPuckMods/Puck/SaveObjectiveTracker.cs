using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class SaveObjectiveTracker : TutorialObjectiveTracker<SaveObjective>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SaveObjectiveTracker");

	private const float SaveConfirmSeconds = 1f;

	private const float StoppedSpeed = 0.5f;

	private readonly List<SaveShot> shots = new List<SaveShot>();

	private PuckShooter puckShooter;

	public override void Begin(TutorialLessonContext context, Player player, TutorialObjective objective)
	{
		base.Begin(context, player, objective);
		puckShooter = FindPuckShooter();
		if (puckShooter == null)
		{
			Logger.Error("No puck shooter was placed to take the shots on goal");
		}
		else
		{
			puckShooter.Server_ChangeSettings(SaveObjective.ShooterSettings);
		}
	}

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		for (int num = shots.Count - 1; num >= 0; num--)
		{
			SaveShot saveShot = shots[num];
			saveShot.Seconds += deltaTime;
			if (saveShot.Puck == null || !saveShot.Puck.IsSpawned)
			{
				shots.RemoveAt(num);
			}
			else if (saveShot.SavedAtSeconds.HasValue && saveShot.Seconds - saveShot.SavedAtSeconds.Value >= 1f)
			{
				CompleteStage();
				shots.RemoveAt(num);
			}
			else if (!saveShot.SavedAtSeconds.HasValue && saveShot.Puck.Rigidbody.linearVelocity.magnitude < 0.5f)
			{
				shots.RemoveAt(num);
			}
		}
	}

	public override void HandlePuckTouched(Puck puck, Player toucher)
	{
		base.HandlePuckTouched(puck, toucher);
		int num = IndexOf(puck);
		if (num >= 0 && toucher == base.Player)
		{
			SaveShot saveShot = shots[num];
			float? savedAtSeconds = saveShot.SavedAtSeconds;
			float valueOrDefault = savedAtSeconds.GetValueOrDefault();
			if (!savedAtSeconds.HasValue)
			{
				valueOrDefault = shots[num].Seconds;
				float? savedAtSeconds2 = valueOrDefault;
				saveShot.SavedAtSeconds = savedAtSeconds2;
			}
		}
	}

	public override void HandlePuckEnterGoal(Puck puck)
	{
		base.HandlePuckEnterGoal(puck);
		int num = IndexOf(puck);
		if (num >= 0)
		{
			shots.RemoveAt(num);
		}
	}

	public override void HandlePuckShooterFired(PuckShooter firingPuckShooter, Puck puck)
	{
		base.HandlePuckShooterFired(firingPuckShooter, puck);
		if (firingPuckShooter == puckShooter)
		{
			shots.Add(new SaveShot(puck));
		}
	}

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

	private int IndexOf(Puck puck)
	{
		for (int i = 0; i < shots.Count; i++)
		{
			if (shots[i].Puck == puck)
			{
				return i;
			}
		}
		return -1;
	}
}
