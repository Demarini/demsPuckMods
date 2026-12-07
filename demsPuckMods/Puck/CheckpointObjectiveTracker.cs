public class CheckpointObjectiveTracker : TutorialObjectiveTracker<CheckpointObjective>
{
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (!(base.Player.PlayerBody == null) && !(base.Player.PlayerPosition == null) && base.Stage < base.Zones.Count && IsReached(base.Player.PlayerBody))
		{
			CompleteStage();
		}
	}

	private bool IsReached(PlayerBody playerBody)
	{
		if (base.Stage == base.Zones.Count - 1 && base.Objective.FinalStoppedSpeed.HasValue && playerBody.Movement.Speed >= base.Objective.FinalStoppedSpeed.Value)
		{
			return false;
		}
		return base.Zones[base.Stage].Contains(playerBody.transform.position);
	}
}
