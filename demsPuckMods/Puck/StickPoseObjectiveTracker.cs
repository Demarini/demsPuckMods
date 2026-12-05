using System;
using UnityEngine;

// Token: 0x02000518 RID: 1304
public class StickPoseObjectiveTracker : TutorialObjectiveTracker<StickPoseObjective>
{
	// Token: 0x06002F00 RID: 12032 RVA: 0x0007A5E4 File Offset: 0x000787E4
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		Vector2 serverValue = base.Player.PlayerInput.StickRaycastOriginAngleInput.ServerValue;
		if ((int)base.Stage < base.Objective.AimAngles.Count && base.Objective.IsMatched((int)base.Stage, serverValue))
		{
			base.CompleteStage();
		}
	}
}
