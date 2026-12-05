using System;

// Token: 0x02000506 RID: 1286
public class HoldObjectiveTracker : TutorialObjectiveTracker<HoldObjective>
{
	// Token: 0x06002EBE RID: 11966 RVA: 0x00079C30 File Offset: 0x00077E30
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (base.Player.PlayerBody == null || !base.Objective.IsHeld(base.Player))
		{
			return;
		}
		this.heldSeconds += deltaTime;
		base.RaiseProgress(this.heldSeconds / base.Objective.Seconds);
	}

	// Token: 0x040011D1 RID: 4561
	private float heldSeconds;
}
