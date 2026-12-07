public readonly record struct InteractionTarget(bool IsPointing, bool IsInReach, Interactable Interactable, string Label, HoldInteractable HoldTarget = null, float HoldProgress = 0f, bool IsCarrying = false)
{
	public bool HasInteractable => Interactable;

	public bool HasHoldTarget => HoldTarget;

	public bool HasTarget
	{
		get
		{
			if (!HasInteractable)
			{
				return HasHoldTarget;
			}
			return true;
		}
	}
}
