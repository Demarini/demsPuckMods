public class BladeAngleObjectiveTracker : TutorialObjectiveTracker
{
	private int visitedAngles;

	private int visitedCount;

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		PlayerInput playerInput = base.Player.PlayerInput;
		int num = playerInput.MaximumBladeAngle - playerInput.MinimumBladeAngle + 1;
		int num2 = 1 << playerInput.BladeAngleInput.ServerValue - playerInput.MinimumBladeAngle;
		if ((visitedAngles & num2) == 0)
		{
			visitedAngles |= num2;
			visitedCount++;
		}
		if (num > 1)
		{
			RaiseProgress(((float)visitedCount - 1f) / ((float)num - 1f));
		}
		else
		{
			Complete();
		}
	}
}
