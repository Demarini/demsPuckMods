using System;

public class HoldObjective : TutorialObjective
{
	public Func<Player, bool> IsHeld { get; }

	public float Seconds { get; }

	public HoldObjective(string instruction, Func<Player, bool> isHeld, float seconds)
		: base(instruction)
	{
		IsHeld = isHeld;
		Seconds = seconds;
	}

	public override TutorialObjectiveTracker CreateTracker()
	{
		return new HoldObjectiveTracker();
	}
}
