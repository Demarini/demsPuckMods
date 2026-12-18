using System;
using UI;
using UnityEngine.UIElements;

public class Overlay
{
	public VisualElement VisualElement;

	public Action Hidden;

	private readonly UITransition showTransition;

	private readonly UITransition hideTransition;

	private readonly UITransitionPlayer transitionPlayer;

	public bool IsShown { get; private set; }

	public Overlay(VisualElement visualElement, string identifier, UITransition showTransition, UITransition hideTransition, bool requiresSpinner = false)
	{
		VisualElement = visualElement;
		this.showTransition = showTransition;
		this.hideTransition = hideTransition;
		VisualElement.AddToClassList(identifier);
		UIUtils.SetShown(VisualElement.Q<Spinner>(), requiresSpinner);
		transitionPlayer = new UITransitionPlayer(VisualElement);
		transitionPlayer.HideAtOnce();
	}

	public void Show()
	{
		IsShown = true;
		transitionPlayer.Show(showTransition, hideTransition);
	}

	public void Hide()
	{
		IsShown = false;
		transitionPlayer.Hide(hideTransition, delegate
		{
			Hidden?.Invoke();
		});
	}

	public void Dispose()
	{
		transitionPlayer.Kill();
	}
}
