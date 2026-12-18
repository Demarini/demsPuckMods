using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UIElements;

public sealed class UITransitionPlayer
{
	private readonly VisualElement element;

	private readonly List<VisualElement> elementsUnpickedWhileHiding = new List<VisualElement>();

	private Tween tween;

	public UITransitionPlayer(VisualElement element)
	{
		this.element = element;
	}

	public void Show(UITransition transition)
	{
		Show(transition, transition);
	}

	public void Show(UITransition showTransition, UITransition hideTransition)
	{
		bool flag = element.style.display.value == DisplayStyle.None;
		tween?.Kill();
		RestorePicking();
		element.style.display = DisplayStyle.Flex;
		if (hideTransition != null && hideTransition != showTransition)
		{
			hideTransition.PoseShown(element);
		}
		if (showTransition != null)
		{
			if (flag)
			{
				showTransition.PoseHidden(element);
			}
			tween = showTransition.TweenToShown(element).SetClock(Clock.App);
		}
	}

	public void ShowAtOnce(UITransition transition)
	{
		Show(null, transition);
	}

	public void Replay(UITransition transition)
	{
		HideAtOnce();
		Show(transition);
	}

	public void Hide(UITransition hideTransition, Action onHidden = null)
	{
		tween?.Kill();
		if (hideTransition == null)
		{
			element.style.display = DisplayStyle.None;
			onHidden?.Invoke();
			return;
		}
		StopPicking();
		tween = hideTransition.TweenToHidden(element).OnComplete(delegate
		{
			HideAtOnce();
			onHidden?.Invoke();
		}).SetClock(Clock.App);
	}

	public void HideAtOnce()
	{
		tween?.Kill();
		RestorePicking();
		element.style.display = DisplayStyle.None;
	}

	public void Kill()
	{
		tween?.Kill();
	}

	private void StopPicking()
	{
		(from child in element.Query<VisualElement>()
			where child.pickingMode == PickingMode.Position
			select child).ForEach(delegate(VisualElement child)
		{
			child.pickingMode = PickingMode.Ignore;
			elementsUnpickedWhileHiding.Add(child);
		});
	}

	private void RestorePicking()
	{
		foreach (VisualElement item in elementsUnpickedWhileHiding)
		{
			item.pickingMode = PickingMode.Position;
		}
		elementsUnpickedWhileHiding.Clear();
	}
}
