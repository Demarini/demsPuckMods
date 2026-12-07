public class RespawnPuckObjective : TutorialObjective
{
	public RespawnPuckObjective(string instruction)
		: base(instruction)
	{
		base.HasProgressBar = false;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new RespawnPuckObjectiveTracker();
	}
}
