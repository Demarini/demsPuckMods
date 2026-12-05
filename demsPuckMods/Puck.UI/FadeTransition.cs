using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.UIElements;

public sealed class FadeTransition : UIViewTransition
{
	[NoAutoStaticsCleanup]
	public static readonly FadeTransition Default = new FadeTransition();

	public override void PoseHidden(VisualElement view)
	{
		view.style.opacity = 0f;
	}

	public override void PoseShown(VisualElement view)
	{
		view.style.opacity = 1f;
	}

	public override Tween TweenToShown(VisualElement view)
	{
		return TweenOpacity(view, 1f);
	}

	public override Tween TweenToHidden(VisualElement view)
	{
		return TweenOpacity(view, 0f);
	}

	private static Tween TweenOpacity(VisualElement view, float opacity)
	{
		return DOVirtual.Float(view.style.opacity.value, opacity, 0.2f, delegate(float value)
		{
			view.style.opacity = value;
		});
	}
}
