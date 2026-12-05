using UnityEngine.UIElements;

public class UIPlayerMenu : UIView
{
	private VisualElement playerMenu;

	private Button identityButton;

	private Button appearanceButton;

	private Button statisticsButton;

	private Button matchHistoryButton;

	private Button backButton;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.PlayerMenu;

	protected override void Initialize()
	{
		playerMenu = base.View.Query<VisualElement>("PlayerMenu");
		identityButton = playerMenu.Query<Button>("IdentityButton");
		identityButton.clicked += OnClickIdentity;
		appearanceButton = playerMenu.Query<Button>("AppearanceButton");
		appearanceButton.clicked += OnClickAppearance;
		statisticsButton = playerMenu.Query<Button>("StatisticsButton");
		statisticsButton.clicked += OnClickStatistics;
		matchHistoryButton = playerMenu.Query<Button>("MatchHistoryButton");
		matchHistoryButton.clicked += OnClickMatchHistory;
		backButton = playerMenu.Query<Button>("BackButton");
		backButton.clicked += OnClickBack;
	}

	protected override void HandleShown()
	{
		EventManager.Trigger<PlayerMenuShown>();
	}

	protected override void HandleHidden()
	{
		EventManager.Trigger<PlayerMenuHide>();
	}

	private void OnClickIdentity()
	{
		EventManager.Trigger<PlayerMenuClickIdentity>();
	}

	private void OnClickAppearance()
	{
		EventManager.Trigger<PlayerMenuClickAppearance>();
	}

	private void OnClickStatistics()
	{
		EventManager.Trigger<PlayerMenuClickStatistics>();
	}

	private void OnClickMatchHistory()
	{
		EventManager.Trigger<PlayerMenuClickMatchHistory>();
	}

	private void OnClickBack()
	{
		EventManager.Trigger<PlayerMenuClickBack>();
	}
}
