using System;

// Token: 0x0200051B RID: 1307
public class StopInCircleObjectiveTracker : TutorialObjectiveTracker<StopInCircleObjective>
{
	// Token: 0x06002F0B RID: 12043 RVA: 0x0007A750 File Offset: 0x00078950
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		PlayerBody playerBody = base.Player.PlayerBody;
		if (playerBody == null || base.Player.PlayerPosition == null)
		{
			return;
		}
		if (playerBody.IsStopping && playerBody.Movement.Speed < base.Objective.StoppedSpeed && base.Zones.Count > 0 && base.Zones[0].Contains(playerBody.transform.position))
		{
			base.Complete();
		}
	}
}
