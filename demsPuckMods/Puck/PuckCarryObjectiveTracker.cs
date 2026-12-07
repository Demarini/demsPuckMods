using System.Collections.Generic;

public class PuckCarryObjectiveTracker : TutorialObjectiveTracker
{
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (base.Player.PlayerBody == null || base.Player.PlayerPosition == null)
		{
			return;
		}
		for (int i = 0; i < base.Zones.Count; i++)
		{
			if (base.Zones[i].Contains(base.Player.PlayerBody.transform.position) && HasPuck(base.Zones[i]))
			{
				Complete();
			}
		}
	}

	private static bool HasPuck(MarkerArea zone)
	{
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks();
		for (int i = 0; i < pucks.Count; i++)
		{
			if (zone.Contains(pucks[i].transform.position))
			{
				return true;
			}
		}
		return false;
	}
}
