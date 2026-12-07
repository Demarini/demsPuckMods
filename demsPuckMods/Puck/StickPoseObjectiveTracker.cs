using UnityEngine;

public class StickPoseObjectiveTracker : TutorialObjectiveTracker<StickPoseObjective>
{
	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		Vector2 serverValue = base.Player.PlayerInput.StickRaycastOriginAngleInput.ServerValue;
		if (base.Stage < base.Objective.AimAngles.Count && base.Objective.IsMatched(base.Stage, serverValue))
		{
			CompleteStage();
		}
	}
}
