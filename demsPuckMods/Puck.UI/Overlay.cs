using System;
using DG.Tweening;
using UI;
using UnityEngine.UIElements;

public class Overlay
{
	public VisualElement VisualElement;

	public string Identifier;

	public bool RequiresSpinner;

	public bool FadeIn;

	public bool FadeOut;

	public float FadeTime;

	public bool AutoHide;

	public float HideTimeout;

	public Action Showing;

	public Action Shown;

	public Action Hiding;

	public Action Hidden;

	private Tween fadeInTween;

	private Tween fadeOutTween;

	private Tween autoHideTween;

	private Spinner spinner;

	public bool IsShown { get; private set; }

	public Overlay(VisualElement visualElement, string identifier, bool requiresSpinner = false)
	{
		VisualElement = visualElement;
		Identifier = identifier;
		VisualElement.AddToClassList(identifier);
		VisualElement.style.display = DisplayStyle.None;
		VisualElement.style.opacity = 0f;
		spinner = VisualElement.Query<Spinner>();
		UIUtils.SetShown(spinner, requiresSpinner);
	}

	public void Show()
	{
		IsShown = true;
		fadeOutTween?.Kill();
		if (fadeInTween != null)
		{
			fadeInTween.Kill();
		}
		if (autoHideTween != null)
		{
			autoHideTween.Kill();
		}
		Showing?.Invoke();
		if (FadeIn)
		{
			fadeInTween = DOVirtual.Float(VisualElement.style.opacity.value, 1f, FadeTime, delegate(float value)
			{
				VisualElement.style.opacity = value;
			}).OnStart(delegate
			{
				VisualElement.style.display = DisplayStyle.Flex;
				Shown?.Invoke();
			}).SetClock(Clock.App);
			if (AutoHide)
			{
				autoHideTween = TimeManager.Delay(FadeTime + HideTimeout, delegate
				{
					Hide();
				}, Clock.App);
			}
			return;
		}
		VisualElement.style.display = DisplayStyle.Flex;
		VisualElement.style.opacity = 1f;
		Shown?.Invoke();
		if (AutoHide)
		{
			autoHideTween = TimeManager.Delay(HideTimeout, delegate
			{
				Hide();
			}, Clock.App);
		}
	}

	public void Hide()
	{
		IsShown = false;
		fadeInTween?.Kill();
		if (fadeOutTween != null)
		{
			fadeOutTween.Kill();
		}
		if (autoHideTween != null)
		{
			autoHideTween.Kill();
		}
		Hiding?.Invoke();
		if (FadeOut)
		{
			fadeOutTween = DOVirtual.Float(VisualElement.style.opacity.value, 0f, FadeTime, delegate(float value)
			{
				VisualElement.style.opacity = value;
			}).OnComplete(delegate
			{
				VisualElement.style.display = DisplayStyle.None;
				Hidden?.Invoke();
			}).SetClock(Clock.App);
		}
		else
		{
			VisualElement.style.display = DisplayStyle.None;
			VisualElement.style.opacity = 0f;
			Hidden?.Invoke();
		}
	}

	public void Dispose()
	{
		fadeInTween?.Kill();
		fadeOutTween?.Kill();
		autoHideTween?.Kill();
	}
}
