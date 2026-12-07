using System;
using DG.Tweening;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class Toast
{
	private static readonly ToastTone[] Tones = (ToastTone[])Enum.GetValues(typeof(ToastTone));

	public UIToasts UIToasts;

	public VisualElement VisualElement;

	public string Name;

	public string Content;

	public ToastTone Tone;

	public float HideDelay;

	public ToastAction? Action;

	private Tween hideTween;

	private VisualElement toastRoot;

	private VisualElement toastPanel;

	private Label contentLabel;

	private VisualElement actionButtonContainer;

	private UniversalButton actionButton;

	private Tween tween;

	private bool hasEntered;

	public Toast(UIToasts uiToasts, VisualElement visualElement, string name, string content, ToastTone tone, float hideDelay, ToastAction? action)
	{
		UIToasts = uiToasts;
		VisualElement = visualElement;
		Name = name;
		Content = content;
		Tone = tone;
		HideDelay = hideDelay;
		Action = action;
		Initialize();
	}

	public void Initialize()
	{
		toastRoot = VisualElement.Q("Toast");
		toastPanel = toastRoot.Q("ToastPanel");
		contentLabel = toastPanel.Q<Label>("ContentLabel");
		actionButtonContainer = toastPanel.Q("ActionUniversalButtonContainer");
		actionButton = actionButtonContainer.Q<UniversalButton>();
		toastPanel.RegisterCallback<GeometryChangedEvent>(OnPanelFirstLaidOut);
		actionButton.clicked += OnClickAction;
		VisualElement.style.height = 0f;
		toastRoot.style.position = Position.Absolute;
		toastRoot.style.bottom = 0f;
		toastPanel.style.opacity = 0f;
		PaintContent();
		ScheduleHide();
	}

	public void Exit()
	{
		StopHideDelay();
		if (!hasEntered)
		{
			Dispose();
			return;
		}
		tween?.Kill();
		float height = VisualElement.layout.height;
		float opacity = toastPanel.style.opacity.value;
		VisualElement.style.height = height;
		PinOutsideStack();
		tween = DOTween.Sequence().Join(TweenUtils.AnimateLinearly(0.2f, delegate(float progress)
		{
			VisualElement.style.height = height * (1f - progress);
		})).Join(TweenUtils.AnimateLinearly(0.1f, delegate(float progress)
		{
			toastPanel.style.opacity = opacity * (1f - progress);
		}))
			.OnComplete(Dispose)
			.SetClock(Clock.App);
	}

	public void Dispose()
	{
		tween?.Kill();
		StopHideDelay();
		toastPanel.UnregisterCallback<GeometryChangedEvent>(OnPanelFirstLaidOut);
		actionButton.clicked -= OnClickAction;
		toastRoot.RemoveFromHierarchy();
		VisualElement.RemoveFromHierarchy();
	}

	private void Enter()
	{
		float offscreenX = GetOffscreenX();
		hasEntered = true;
		tween = TweenUtils.AnimateLinearly(0.2f, delegate(float progress)
		{
			VisualElement.style.height = toastRoot.layout.height * progress;
			toastPanel.style.translate = new Translate(offscreenX * (1f - progress), 0f);
			toastPanel.style.opacity = progress;
		}).OnComplete(SettleInStack).SetClock(Clock.App);
	}

	private void SettleInStack()
	{
		VisualElement.style.height = StyleKeyword.Null;
		toastRoot.style.position = StyleKeyword.Null;
		toastRoot.style.bottom = StyleKeyword.Null;
	}

	private void PinOutsideStack()
	{
		VisualElement view = UIToasts.View;
		Vector2 vector = view.WorldToLocal(toastRoot.worldBound.position);
		view.Add(toastRoot);
		toastRoot.style.position = Position.Absolute;
		toastRoot.style.left = vector.x;
		toastRoot.style.top = vector.y;
		toastRoot.style.bottom = StyleKeyword.Null;
	}

	private float GetOffscreenX()
	{
		float num = toastPanel.worldBound.xMin - toastPanel.resolvedStyle.translate.x;
		return toastPanel.panel.visualTree.worldBound.xMax - num;
	}

	private void PaintContent()
	{
		contentLabel.text = Content;
		ToastTone[] tones = Tones;
		foreach (ToastTone toastTone in tones)
		{
			toastPanel.EnableInClassList(GetToneClass(toastTone), toastTone == Tone);
		}
		UIUtils.SetShown(actionButtonContainer, Action.HasValue);
		if (Action.HasValue)
		{
			actionButton.LabelText = Action.Value.Label;
		}
	}

	private static string GetToneClass(ToastTone tone)
	{
		return tone.ToString().ToLowerInvariant();
	}

	private void ScheduleHide()
	{
		StopHideDelay();
		hideTween = TimeManager.Delay(HideDelay, HideAfterDelay, Clock.App);
	}

	private void StopHideDelay()
	{
		hideTween?.Kill();
		hideTween = null;
	}

	private void HideAfterDelay()
	{
		hideTween = null;
		UIToasts.HideToast(Name);
	}

	private void OnPanelFirstLaidOut(GeometryChangedEvent geometryChangedEvent)
	{
		if (toastPanel.panel != null)
		{
			toastPanel.UnregisterCallback<GeometryChangedEvent>(OnPanelFirstLaidOut);
			Enter();
		}
	}

	private void OnClickAction()
	{
		Action?.Clicked();
	}
}
