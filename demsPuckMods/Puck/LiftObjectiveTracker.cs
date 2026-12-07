using System.Collections.Generic;

public class LiftObjectiveTracker : TutorialObjectiveTracker
{
	private readonly HashSet<Puck> pucksSeenOnIce = new HashSet<Puck>();

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks();
		for (int i = 0; i < pucks.Count; i++)
		{
			Puck puck = pucks[i];
			if (puck.IsGrounded)
			{
				pucksSeenOnIce.Add(puck);
			}
			else if (pucksSeenOnIce.Contains(puck))
			{
				Complete();
			}
		}
	}
}
