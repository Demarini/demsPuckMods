using UI;
using UnityEngine.UIElements;

public class UITutorialComplete : UIView
{
	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.TutorialComplete;

	protected override UITransition ShowTransition => FadeTransition.Window;

	protected override void Initialize()
	{
		Window window = base.View.Q<Window>("TutorialComplete");
		window.CloseClicked += OnClickClose;
		window.Q<Button>("MainMenuButton").clicked += OnClickMainMenu;
	}

	private void OnClickClose()
	{
		EventManager.Trigger<TutorialCompleteClickClose>();
	}

	private void OnClickMainMenu()
	{
		EventManager.Trigger<DisconnectRequested>();
	}
}
