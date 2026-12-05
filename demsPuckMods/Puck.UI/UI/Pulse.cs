using UnityEngine.UIElements;

namespace UI;

public class Pulse : Manipulator
{
	private const string PulsingClass = "pulsing";

	private const string DimmedClass = "pulseDimmed";

	private const float HalfOpacity = 0.5f;

	public void SetPulsing(bool isPulsing)
	{
		base.target.EnableInClassList("pulsing", isPulsing);
		if (!isPulsing)
		{
			base.target.RemoveFromClassList("pulseDimmed");
		}
	}

	public void Beat()
	{
		base.target.AddToClassList("pulseDimmed");
	}

	protected override void RegisterCallbacksOnTarget()
	{
		base.target.RegisterCallback<TransitionEndEvent>(OnTransitionEnd);
	}

	protected override void UnregisterCallbacksFromTarget()
	{
		base.target.UnregisterCallback<TransitionEndEvent>(OnTransitionEnd);
	}

	private void OnTransitionEnd(TransitionEndEvent transitionEndEvent)
	{
		if (base.target.resolvedStyle.opacity < 0.5f)
		{
			base.target.RemoveFromClassList("pulseDimmed");
		}
	}
}
