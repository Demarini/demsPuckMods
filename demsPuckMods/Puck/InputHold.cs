using UnityEngine;
using UnityEngine.InputSystem;

public class InputHold
{
	private readonly float seconds;

	private readonly float fillDelaySeconds;

	private float? heldSeconds;

	public float HeldSeconds => heldSeconds.GetValueOrDefault();

	public float Progress => Mathf.InverseLerp(fillDelaySeconds, seconds, HeldSeconds);

	public bool IsHolding => heldSeconds.HasValue;

	public InputHold(float seconds, float fillDelaySeconds = 0f)
	{
		this.seconds = seconds;
		this.fillDelaySeconds = fillDelaySeconds;
	}

	public bool Update(InputAction action, bool canHold, bool canStart = true)
	{
		if (!canHold)
		{
			heldSeconds = null;
		}
		else if (action.WasPressedThisFrame())
		{
			heldSeconds = (canStart ? new float?(0f) : ((float?)null));
		}
		else if (heldSeconds.HasValue && action.IsPressed())
		{
			heldSeconds += TimeManager.AppDeltaTime;
		}
		else
		{
			heldSeconds = null;
		}
		if (!heldSeconds.HasValue || heldSeconds.Value < seconds)
		{
			return false;
		}
		heldSeconds = null;
		return true;
	}

	public void Reset()
	{
		heldSeconds = null;
	}
}
