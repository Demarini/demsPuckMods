using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.UIElements;

public sealed class FadeTransition : UITransition
{
	[NoAutoStaticsCleanup]
	public static readonly FadeTransition Default = new FadeTransition(0.2f, 0.2f);

	[NoAutoStaticsCleanup]
	public static readonly FadeTransition Window = new FadeTransition(0.15f, 0.075f);

	private readonly float showSeconds;

	private readonly float hideSeconds;

	private FadeTransition(float showSeconds, float hideSeconds)
	{
		this.showSeconds = showSeconds;
		this.hideSeconds = hideSeconds;
	}

	public override void PoseHidden(VisualElement element)
	{
		element.style.opacity = 0f;
	}

	public override void PoseShown(VisualElement element)
	{
		element.style.opacity = 1f;
	}

	public override Tween TweenToShown(VisualElement element)
	{
		return TweenOpacity(element, 1f, showSeconds);
	}

	public override Tween TweenToHidden(VisualElement element)
	{
		return TweenOpacity(element, 0f, hideSeconds);
	}

	private static Tween TweenOpacity(VisualElement element, float opacity, float seconds)
	{
		return DOVirtual.Float(element.style.opacity.value, opacity, seconds, delegate(float value)
		{
			element.style.opacity = value;
		});
	}
}
