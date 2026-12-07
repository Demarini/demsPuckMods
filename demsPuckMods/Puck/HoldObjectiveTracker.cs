public class HoldObjectiveTracker : TutorialObjectiveTracker<HoldObjective>
{
	private float heldSeconds;

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (!(base.Player.PlayerBody == null) && base.Objective.IsHeld(base.Player))
		{
			heldSeconds += deltaTime;
			RaiseProgress(heldSeconds / base.Objective.Seconds);
		}
	}
}
