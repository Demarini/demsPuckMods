public class ScoreObjectiveTracker : TutorialObjectiveTracker
{
	public override void HandlePuckEnterGoal(Puck puck)
	{
		base.HandlePuckEnterGoal(puck);
		Complete();
	}
}
