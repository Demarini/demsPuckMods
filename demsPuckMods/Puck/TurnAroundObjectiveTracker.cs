using UnityEngine;

public class TurnAroundObjectiveTracker : TutorialObjectiveTracker<TurnAroundObjective>
{
	private float lastHeading;

	private bool wasSliding;

	private float slidingTurn;

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		PlayerBody playerBody = base.Player.PlayerBody;
		if (!(playerBody == null))
		{
			float y = playerBody.transform.eulerAngles.y;
			if (wasSliding && playerBody.IsSliding)
			{
				slidingTurn += Mathf.Abs(Mathf.DeltaAngle(lastHeading, y));
			}
			lastHeading = y;
			wasSliding = playerBody.IsSliding;
			RaiseProgress(slidingTurn / base.Objective.Degrees);
		}
	}
}
