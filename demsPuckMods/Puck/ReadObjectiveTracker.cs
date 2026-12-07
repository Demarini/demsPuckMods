public class ReadObjectiveTracker : TutorialObjectiveTracker
{
	public override void Begin(TutorialLessonContext context, Player player, TutorialObjective objective)
	{
		base.Begin(context, player, objective);
		Complete();
	}
}
