using System;

// Token: 0x02000503 RID: 1283
public class CheckpointObjectiveTracker : TutorialObjectiveTracker<CheckpointObjective>
{
	// Token: 0x06002EB2 RID: 11954 RVA: 0x00079AB8 File Offset: 0x00077CB8
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		if (base.Player.PlayerBody == null || base.Player.PlayerPosition == null)
		{
			return;
		}
		if ((int)base.Stage < base.Zones.Count && this.IsReached(base.Player.PlayerBody))
		{
			base.CompleteStage();
		}
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x00079B20 File Offset: 0x00077D20
	private bool IsReached(PlayerBody playerBody)
	{
		return ((int)base.Stage != base.Zones.Count - 1 || base.Objective.FinalStoppedSpeed == null || playerBody.Movement.Speed < base.Objective.FinalStoppedSpeed.Value) && base.Zones[(int)base.Stage].Contains(playerBody.transform.position);
	}
}
