public class TurnAroundObjective : TutorialObjective
{
	public float Degrees { get; }

	public TurnAroundObjective(string instruction, float degrees)
		: base(instruction)
	{
		Degrees = degrees;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new TurnAroundObjectiveTracker();
	}
}
