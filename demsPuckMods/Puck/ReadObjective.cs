public class ReadObjective : TutorialObjective
{
	public override bool RequiresContinue => true;

	public ReadObjective(string instruction)
		: base(instruction)
	{
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new ReadObjectiveTracker();
	}
}
