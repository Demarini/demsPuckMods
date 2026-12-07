using UnityEngine;
using UnityEngine.UIElements;

public class UIPauseMenu : UIView
{
	private VisualElement pauseMenu;

	private Button returnToGameButton;

	private Button selectTeamButton;

	private Button selectPositionButton;

	private Button forfeitButton;

	private Button serverBrowserButton;

	private Button disconnectButton;

	private Button settingsButton;

	private Button exitGameButton;

	private VisualElement voiceStatus;

	private Label voiceStatusLabel;

	private Label tickRateLabel;

	private VisualElement lineupButtons;

	private const float ForfeitVotedResetDelaySeconds = 5f;

	private readonly Debouncer forfeitVotedReset = new Debouncer(5f, Clock.App);

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.PauseMenu;

	private bool IsForfeitVoted => forfeitVotedReset.IsPending;

	protected override void Initialize()
	{
		pauseMenu = base.View.Query<VisualElement>("PauseMenu");
		returnToGameButton = pauseMenu.Query<Button>("ReturnToGameButton");
		returnToGameButton.clicked += OnClickReturnToGame;
		selectTeamButton = pauseMenu.Query<Button>("SelectTeamButton");
		selectTeamButton.clicked += OnClickSelectTeam;
		selectPositionButton = pauseMenu.Query<Button>("SelectPositionButton");
		selectPositionButton.clicked += OnClickSelectPosition;
		selectPositionButton.SetEnabled(value: false);
		forfeitButton = pauseMenu.Query<Button>("ForfeitButton");
		forfeitButton.clicked += OnClickForfeit;
		forfeitButton.SetEnabled(value: false);
		serverBrowserButton = pauseMenu.Query<Button>("ServerBrowserButton");
		serverBrowserButton.clicked += OnClickServerBrowser;
		settingsButton = pauseMenu.Query<Button>("SettingsButton");
		settingsButton.clicked += OnClickSettings;
		base.Highlights.Add(UIHighlight.PauseMenuSettingsButton, settingsButton);
		base.Highlights.Add(UIHighlight.PauseMenuReturnToGameButton, returnToGameButton);
		disconnectButton = pauseMenu.Query<Button>("DisconnectButton");
		disconnectButton.clicked += OnClickDisconnect;
		exitGameButton = pauseMenu.Query<Button>("ExitGameButton");
		exitGameButton.clicked += OnClickExitGame;
		voiceStatus = base.View.Query<VisualElement>("VoiceStatus");
		voiceStatusLabel = base.View.Query<Label>("VoiceStatusLabel");
		tickRateLabel = base.View.Query<Label>("TickRateLabel");
		lineupButtons = pauseMenu.Query<VisualElement>("LineupButtons");
	}

	private void SetVoiceEnabled(bool value)
	{
		voiceStatus.EnableInClassList("enabled", value);
		voiceStatus.EnableInClassList("disabled", !value);
		voiceStatusLabel.text = (value ? "Voice Enabled" : "Voice Disabled");
	}

	private void SetTickRate(int tickRate)
	{
		tickRateLabel.text = string.Format("Tick Rate: {0}{1}Hz", tickRate, "\u00a0");
	}

	private void OnClickReturnToGame()
	{
		EventManager.Trigger<PauseMenuClickReturnToGame>();
	}

	private void OnClickSelectTeam()
	{
		EventManager.Trigger<TeamSelectRequested>();
	}

	private void OnClickSelectPosition()
	{
		EventManager.Trigger<PositionSelectRequested>();
	}

	private void SetSelectTeamEnabled(bool value)
	{
		selectTeamButton.SetEnabled(value);
	}

	private void SetSelectPositionEnabled(bool value)
	{
		selectPositionButton.SetEnabled(value);
	}

	private void SetForfeitEnabled(bool value)
	{
		forfeitButton.SetEnabled(value);
	}

	private void SetForfeitVoted(bool value)
	{
		forfeitButton.text = (value ? "VOTED TO FORFEIT" : "VOTE TO FORFEIT");
	}

	private void OnClickForfeit()
	{
		EventManager.Trigger<ForfeitRequested>();
		MarkForfeitVoted();
	}

	private void OnClickServerBrowser()
	{
		EventManager.Trigger<PauseMenuClickServerBrowser>();
	}

	private void OnClickSettings()
	{
		EventManager.Trigger<PauseMenuClickSettings>();
	}

	private void OnClickDisconnect()
	{
		EventManager.Trigger<DisconnectRequested>();
	}

	private void OnClickExitGame()
	{
		EventManager.Trigger<PauseMenuClickExitGame>();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerSpawned>(OnPlayerSpawned);
		Subscribe<PlayerDespawned>(OnPlayerDespawned);
		Subscribe<GameStateChanged>(OnGameStateChanged);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		Subscribe<ServerChanged>(OnServerChanged);
		Subscribe<GameModeClientConfigChanged>(OnGameModeClientConfigChanged);
	}

	public override void OnDestroy()
	{
		forfeitVotedReset.Cancel();
		base.OnDestroy();
	}

	protected override void Render()
	{
		SetForfeitVoted(IsForfeitVoted);
		RefreshButtons();
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnGameStateChanged(GameStateChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		if (message.Player.IsLocalPlayer)
		{
			MarkDirty();
		}
	}

	private void OnServerChanged(ServerChanged message)
	{
		MarkDirty();
	}

	private void OnGameModeClientConfigChanged(GameModeClientConfigChanged message)
	{
		MarkDirty();
	}

	private void MarkForfeitVoted()
	{
		forfeitVotedReset.Run(base.MarkDirty);
		MarkDirty();
	}

	private void RefreshButtons()
	{
		bool flag = PlayerUtils.IsPlayingTeam(UIView.LocalTeam);
		Server server = GlobalStateManager.Server;
		SetSelectPositionEnabled(flag);
		SetForfeitEnabled(GameplayUtils.IsGameInProgress(GlobalStateManager.GameState.Phase) && flag && !IsForfeitVoted);
		SetSelectTeamEnabled(!server.IsCompetitive);
		SetVoiceEnabled(server.UseVoip);
		SetTickRate(Mathf.RoundToInt(1f / Time.fixedDeltaTime));
		UIUtils.SetShown(lineupButtons, GlobalStateManager.GameModeClientConfig.AllowTeamAndPositionChanges);
		UIUtils.SetShown(serverBrowserButton, !server.IsTutorial);
	}
}
