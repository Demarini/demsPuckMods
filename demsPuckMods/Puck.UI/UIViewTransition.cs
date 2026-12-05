using DG.Tweening;
using UnityEngine.UIElements;

public abstract class UIViewTransition
{
	public abstract void PoseHidden(VisualElement view);

	public abstract void PoseShown(VisualElement view);

	public abstract Tween TweenToShown(VisualElement view);

	public abstract Tween TweenToHidden(VisualElement view);
}
