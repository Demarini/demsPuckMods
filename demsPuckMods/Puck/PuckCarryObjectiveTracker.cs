using System;
using System.Collections.Generic;

// Token: 0x0200050A RID: 1290
public class PuckCarryObjectiveTracker : TutorialObjectiveTracker
{
	// Token: 0x06002ECA RID: 11978 RVA: 0x00079E48 File Offset: 0x00078048
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (base.Player.PlayerBody == null || base.Player.PlayerPosition == null)
		{
			return;
		}
		for (int i = 0; i < base.Zones.Count; i++)
		{
			if (base.Zones[i].Contains(base.Player.PlayerBody.transform.position) && PuckCarryObjectiveTracker.HasPuck(base.Zones[i]))
			{
				base.Complete();
			}
		}
	}

	// Token: 0x06002ECB RID: 11979 RVA: 0x00079EE0 File Offset: 0x000780E0
	private static bool HasPuck(MarkerArea zone)
	{
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks(false);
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
