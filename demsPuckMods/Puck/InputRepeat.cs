using UnityEngine.InputSystem;

public class InputRepeat
{
	private readonly float delaySeconds;

	private readonly float intervalSeconds;

	private float? remainingSeconds;

	public InputRepeat(float delaySeconds, float intervalSeconds)
	{
		this.delaySeconds = delaySeconds;
		this.intervalSeconds = intervalSeconds;
	}

	public int Update(InputAction negative, InputAction positive, bool canRepeat)
	{
		int num = (positive.IsPressed() ? 1 : 0) - (negative.IsPressed() ? 1 : 0);
		if (!canRepeat || num == 0)
		{
			remainingSeconds = null;
			return 0;
		}
		if (negative.WasPressedThisFrame() || positive.WasPressedThisFrame())
		{
			remainingSeconds = delaySeconds;
			return num;
		}
		if (!remainingSeconds.HasValue)
		{
			return 0;
		}
		remainingSeconds -= TimeManager.AppDeltaTime;
		if (remainingSeconds.Value > 0f)
		{
			return 0;
		}
		remainingSeconds += intervalSeconds;
		return num;
	}

	public void Reset()
	{
		remainingSeconds = null;
	}
}
