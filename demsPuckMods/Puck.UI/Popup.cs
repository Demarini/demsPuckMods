using System;
using UI;
using UnityEngine.UIElements;

public class Popup
{
	public TemplateContainer TemplateContainer;

	public VisualElement VisualElement;

	public string Name;

	public string Title;

	public BasePopupContent Content;

	public bool ShowOkButton;

	public bool ShowCloseButton;

	public object Data;

	public bool ShowBackdrop;

	public bool ShowSpinner;

	public bool ShowDontShowAgain;

	private Window window;

	private VisualElement content;

	private VisualElement footer;

	private Button okButton;

	private Toggle dontShowAgainToggle;

	private UITransitionPlayer transitionPlayer;

	public Popup(VisualElement visualElement, string name, string title, BasePopupContent content, bool showOkButton, bool showCloseButton, object data = null, bool showBackdrop = false, bool showSpinner = false, bool showDontShowAgain = false)
	{
		VisualElement = visualElement;
		Name = name;
		Title = title;
		Content = content;
		ShowOkButton = showOkButton;
		ShowCloseButton = showCloseButton;
		Data = data;
		ShowBackdrop = showBackdrop;
		ShowSpinner = showSpinner;
		ShowDontShowAgain = showDontShowAgain;
	}

	public void Initialize()
	{
		window = VisualElement.Q<Window>("Popup");
		content = window.Q("Content");
		footer = window.Q("Footer");
		window.Title = Title;
		window.Closable = ShowCloseButton;
		window.CloseClicked += OnClickClose;
		okButton = footer.Query<Button>("OkButton");
		okButton.clicked += OnClickOk;
		if (!ShowOkButton)
		{
			okButton.style.display = DisplayStyle.None;
		}
		VisualElement visualElement = footer.Q("DontShowAgainToggleInput");
		dontShowAgainToggle = visualElement.Q<Toggle>();
		if (!ShowDontShowAgain)
		{
			visualElement.style.display = DisplayStyle.None;
		}
		Content.Initialize();
		content.Add(Content.VisualElement);
		transitionPlayer = new UITransitionPlayer(VisualElement);
		transitionPlayer.Replay(FadeTransition.Window);
	}

	public void Close(Action onClosed)
	{
		StopAnswering();
		transitionPlayer.Hide(FadeTransition.Window, onClosed);
	}

	public void Dispose()
	{
		transitionPlayer.Kill();
		StopAnswering();
		content.Remove(Content.VisualElement);
		Content.Dispose();
	}

	private void StopAnswering()
	{
		window.CloseClicked -= OnClickClose;
		okButton.clicked -= OnClickOk;
	}

	private PopupResult ToResult()
	{
		return new PopupResult
		{
			Name = Name,
			Data = Data,
			Text = Content?.ResultText,
			DontShowAgain = dontShowAgainToggle.value
		};
	}

	private void OnClickClose()
	{
		EventManager.Trigger(new PopupClickClose(ToResult()));
	}

	private void OnClickOk()
	{
		EventManager.Trigger(new PopupClickOk(ToResult()));
	}
}
