public class LiftObjective : TutorialObjective
{
	public LiftObjective(string instruction)
		: base(instruction)
	{
		base.HasProgressBar = false;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new LiftObjectiveTracker();
	}
}
