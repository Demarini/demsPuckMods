using System;
using UnityEngine;

// Token: 0x0200051D RID: 1309
public class TurnAroundObjectiveTracker : TutorialObjectiveTracker<TurnAroundObjective>
{
	// Token: 0x06002F10 RID: 12048 RVA: 0x0007A810 File Offset: 0x00078A10
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		PlayerBody playerBody = base.Player.PlayerBody;
		if (playerBody == null)
		{
			return;
		}
		float y = playerBody.transform.eulerAngles.y;
		if (this.wasSliding && playerBody.IsSliding)
		{
			this.slidingTurn += Mathf.Abs(Mathf.DeltaAngle(this.lastHeading, y));
		}
		this.lastHeading = y;
		this.wasSliding = playerBody.IsSliding;
		base.RaiseProgress(this.slidingTurn / base.Objective.Degrees);
	}

	// Token: 0x040011EC RID: 4588
	private float lastHeading;

	// Token: 0x040011ED RID: 4589
	private bool wasSliding;

	// Token: 0x040011EE RID: 4590
	private float slidingTurn;
}
