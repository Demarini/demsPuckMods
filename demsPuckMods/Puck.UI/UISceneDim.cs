using UnityEngine.UIElements;

public class UISceneDim
{
	private readonly UITransitionPlayer transitionPlayer;

	private bool isShown;

	public UISceneDim(VisualElement element)
	{
		transitionPlayer = new UITransitionPlayer(element);
		transitionPlayer.HideAtOnce();
	}

	public void Paint(bool shouldBeShown)
	{
		if (isShown != shouldBeShown)
		{
			isShown = shouldBeShown;
			if (isShown)
			{
				transitionPlayer.Show(FadeTransition.Window);
			}
			else
			{
				transitionPlayer.Hide(FadeTransition.Window);
			}
		}
	}

	public void Kill()
	{
		transitionPlayer.Kill();
	}
}
