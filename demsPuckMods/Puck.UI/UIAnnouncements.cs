using UnityEngine.UIElements;

public class UIAnnouncements : UIView
{
	private VisualElement announcements;

	private VisualElement score;

	private Label headerLabel;

	private Label goalLabel;

	private Label assistLabel;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing)
			{
				return SettingsManager.ShowGameUserInterface;
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		announcements = base.View.Query<VisualElement>("Announcements");
		score = announcements.Query<VisualElement>("Score");
		headerLabel = score.Query<Label>("HeaderLabel");
		goalLabel = score.Query<Label>("GoalLabel");
		assistLabel = score.Query<Label>("AssistLabel");
		HideScore();
	}

	private void ShowScore(PlayerTeam team, Player goalPlayer, Player assistPlayer, Player secondAssistPlayer)
	{
		headerLabel.text = string.Empty;
		goalLabel.text = string.Empty;
		assistLabel.text = string.Empty;
		score.style.display = DisplayStyle.Flex;
		UIUtils.SetTeamClass(score, team);
		switch (team)
		{
		case PlayerTeam.Blue:
			headerLabel.text = "BLUE SCORES!";
			break;
		case PlayerTeam.Red:
			headerLabel.text = "RED SCORES!";
			break;
		}
		if ((bool)goalPlayer)
		{
			goalLabel.text = PlayerUtils.GetDisplayName(goalPlayer);
		}
		if ((bool)assistPlayer)
		{
			assistLabel.text = PlayerUtils.GetDisplayName(assistPlayer);
		}
		if ((bool)secondAssistPlayer)
		{
			Label label = assistLabel;
			label.text = label.text + " & " + PlayerUtils.GetDisplayName(secondAssistPlayer);
		}
	}

	private void HideScore()
	{
		headerLabel.text = string.Empty;
		goalLabel.text = string.Empty;
		assistLabel.text = string.Empty;
		score.style.display = DisplayStyle.None;
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<GoalScored>(OnGoalScored);
		Subscribe<GameStateChanged>(OnGameStateChanged);
		Subscribe<ClientStopped>(OnClientStopped);
	}

	public void OnGoalScored(GoalScored message)
	{
		ShowScore(message.ByTeam, message.GoalPlayer, message.AssistPlayer, message.SecondAssistPlayer);
	}

	public void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		if (newGameState.Phase != GamePhase.BlueScore && newGameState.Phase != GamePhase.RedScore)
		{
			HideScore();
		}
	}

	private void OnClientStopped(ClientStopped message)
	{
		HideScore();
	}
}
