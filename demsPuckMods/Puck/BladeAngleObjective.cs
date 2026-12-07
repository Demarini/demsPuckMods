public class BladeAngleObjective : TutorialObjective
{
	public BladeAngleObjective(string instruction)
		: base(instruction)
	{
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new BladeAngleObjectiveTracker();
	}
}
