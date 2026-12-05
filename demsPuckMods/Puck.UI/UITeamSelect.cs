using UnityEngine.UIElements;

public class UITeamSelect : UIView
{
	private VisualElement teamSelect;

	private Button blueButton;

	private Button redButton;

	private Button spectatorButton;

	private Label blueCountLabel;

	private Label redCountLabel;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing)
			{
				return UIView.LocalPlayerPhase == PlayerPhase.TeamSelect;
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		teamSelect = base.View.Query<VisualElement>("TeamSelect");
		blueButton = teamSelect.Query<Button>("BlueButton");
		blueButton.clicked += OnClickTeamBlue;
		blueCountLabel = blueButton.Query<Label>("CountLabel");
		redButton = teamSelect.Query<Button>("RedButton");
		redButton.clicked += OnClickTeamRed;
		redCountLabel = redButton.Query<Label>("CountLabel");
		spectatorButton = teamSelect.Query<Button>("SpectatorButton");
		spectatorButton.clicked += OnClickTeamSpectator;
	}

	private void StyleTeamCounts(int blueCount, int redCount)
	{
		blueCountLabel.text = FormatPlayerCount(blueCount);
		redCountLabel.text = FormatPlayerCount(redCount);
	}

	private string FormatPlayerCount(int count)
	{
		if (count != 1)
		{
			return $"{count} PLAYERS";
		}
		return "1 PLAYER";
	}

	private void OnClickTeamBlue()
	{
		EventManager.Trigger(new TeamChangeRequested(PlayerTeam.Blue));
	}

	private void OnClickTeamRed()
	{
		EventManager.Trigger(new TeamChangeRequested(PlayerTeam.Red));
	}

	private void OnClickTeamSpectator()
	{
		EventManager.Trigger(new TeamChangeRequested(PlayerTeam.Spectator));
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerSpawned>(OnPlayerSpawned);
		Subscribe<PlayerDespawned>(OnPlayerDespawned);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
	}

	private void StyleTeamCounts()
	{
		StyleTeamCounts(PlayerRegistry.CountPlayersByTeam(PlayerTeam.Blue), PlayerRegistry.CountPlayersByTeam(PlayerTeam.Red));
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		if (!message.Player.IsReplay)
		{
			MarkDirty();
		}
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (!message.Player.IsReplay)
		{
			MarkDirty();
		}
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		StyleTeamCounts();
	}
}
