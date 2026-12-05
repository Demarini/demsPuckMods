using System;

// Token: 0x02000501 RID: 1281
public class BladeAngleObjectiveTracker : TutorialObjectiveTracker
{
	// Token: 0x06002EA4 RID: 11940 RVA: 0x00079904 File Offset: 0x00077B04
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		PlayerInput playerInput = base.Player.PlayerInput;
		int num = playerInput.MaximumBladeAngle - playerInput.MinimumBladeAngle + 1;
		int num2 = 1 << (int)playerInput.BladeAngleInput.ServerValue - playerInput.MinimumBladeAngle;
		if ((this.visitedAngles & num2) == 0)
		{
			this.visitedAngles |= num2;
			this.visitedCount++;
		}
		if (num > 1)
		{
			base.RaiseProgress(((float)this.visitedCount - 1f) / ((float)num - 1f));
			return;
		}
		base.Complete();
	}

	// Token: 0x040011C7 RID: 4551
	private int visitedAngles;

	// Token: 0x040011C8 RID: 4552
	private int visitedCount;
}
