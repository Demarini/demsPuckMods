using DG.Tweening;
using UnityEngine.UIElements;

public abstract class UITransition
{
	public abstract void PoseHidden(VisualElement element);

	public abstract void PoseShown(VisualElement element);

	public abstract Tween TweenToShown(VisualElement element);

	public abstract Tween TweenToHidden(VisualElement element);
}
