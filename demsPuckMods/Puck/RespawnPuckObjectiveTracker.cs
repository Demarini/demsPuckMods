public class RespawnPuckObjectiveTracker : TutorialObjectiveTracker
{
	public override void HandlePuckRespawned()
	{
		base.HandlePuckRespawned();
		Complete();
	}
}
