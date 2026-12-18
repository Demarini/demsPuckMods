using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class SlideFadeTransition : UITransition
{
	private readonly Func<Vector2> getHiddenOffset;

	public SlideFadeTransition(Func<Vector2> getHiddenOffset)
	{
		this.getHiddenOffset = getHiddenOffset;
	}

	public override void PoseHidden(VisualElement element)
	{
		Vector2 vector = getHiddenOffset();
		element.style.opacity = 0f;
		element.style.translate = new Translate(vector.x, vector.y);
	}

	public override void PoseShown(VisualElement element)
	{
		element.style.opacity = 1f;
		element.style.translate = new Translate(0f, 0f);
	}

	public override Tween TweenToShown(VisualElement element)
	{
		float opacity = element.style.opacity.value;
		Translate value = element.style.translate.value;
		Vector2 currentOffset = new Vector2(value.x.value, value.y.value);
		bool isHidden = opacity <= 0f;
		return TweenUtils.AnimateLinearly(0.2f, delegate(float progress)
		{
			Vector2 vector = (isHidden ? getHiddenOffset() : currentOffset) * (1f - progress);
			element.style.opacity = Mathf.Lerp(opacity, 1f, progress);
			element.style.translate = new Translate(vector.x, vector.y);
		});
	}

	public override Tween TweenToHidden(VisualElement element)
	{
		float opacity = element.style.opacity.value;
		return TweenUtils.AnimateLinearly(0.1f, delegate(float progress)
		{
			element.style.opacity = opacity * (1f - progress);
		});
	}
}
