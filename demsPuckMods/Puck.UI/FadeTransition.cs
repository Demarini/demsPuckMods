using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.UIElements;

public sealed class FadeTransition : UITransition
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly FadeTransition Default = new FadeTransition();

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
		return TweenOpacity(element, 1f);
	}

	public override Tween TweenToHidden(VisualElement element)
	{
		return TweenOpacity(element, 0f);
	}

	private static Tween TweenOpacity(VisualElement element, float opacity)
	{
		return DOVirtual.Float(element.style.opacity.value, opacity, 0.2f, delegate(float value)
		{
			element.style.opacity = value;
		});
	}
}
