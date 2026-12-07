public class StopInCircleObjectiveTracker : TutorialObjectiveTracker<StopInCircleObjective>
{
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		PlayerBody playerBody = base.Player.PlayerBody;
		if (!(playerBody == null) && !(base.Player.PlayerPosition == null) && playerBody.IsStopping && playerBody.Movement.Speed < base.Objective.StoppedSpeed && base.Zones.Count > 0 && base.Zones[0].Contains(playerBody.transform.position))
		{
			Complete();
		}
	}
}
