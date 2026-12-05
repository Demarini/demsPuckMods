using System;
using System.Collections.Generic;

// Token: 0x02000508 RID: 1288
public class LiftObjectiveTracker : TutorialObjectiveTracker
{
	// Token: 0x06002EC2 RID: 11970 RVA: 0x00079CB8 File Offset: 0x00077EB8
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks(false);
		for (int i = 0; i < pucks.Count; i++)
		{
			Puck puck = pucks[i];
			if (puck.IsGrounded)
			{
				this.pucksSeenOnIce.Add(puck);
			}
			else if (this.pucksSeenOnIce.Contains(puck))
			{
				base.Complete();
			}
		}
	}

	// Token: 0x040011D2 RID: 4562
	private readonly HashSet<Puck> pucksSeenOnIce = new HashSet<Puck>();
}
