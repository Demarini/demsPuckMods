using UnityEngine.UIElements;

public class UIGameState : UIView
{
	private const int FallbackRegulationPeriods = 3;

	private VisualElement gameState;

	private Label blueScoreLabel;

	private Label redScoreLabel;

	private Label timeLabel;

	private Label phaseLabel;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing && SettingsManager.ShowGameUserInterface)
			{
				return !GlobalStateManager.Server.IsTutorial;
			}
			return false;
		}
	}

	private int RegulationPeriods
	{
		get
		{
			if (GlobalStateManager.GameModeClientConfig.MaxPeriods <= 0)
			{
				return 3;
			}
			return GlobalStateManager.GameModeClientConfig.MaxPeriods;
		}
	}

	protected override void Initialize()
	{
		gameState = base.View.Query<VisualElement>("GameState");
		blueScoreLabel = gameState.Query<Label>("BlueScoreLabel");
		redScoreLabel = gameState.Query<Label>("RedScoreLabel");
		timeLabel = gameState.Query<Label>("TimeLabel");
		phaseLabel = gameState.Query<Label>("PhaseLabel");
	}

	private void SetScore(PlayerTeam team, int score)
	{
		switch (team)
		{
		case PlayerTeam.Blue:
			blueScoreLabel.text = $"{score}";
			break;
		case PlayerTeam.Red:
			redScoreLabel.text = $"{score}";
			break;
		}
	}

	private void SetTick(int tick)
	{
		timeLabel.text = TimeUtils.FormatClock(tick);
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<GameStateChanged>(OnGameStateChanged);
		Subscribe<GameModeClientConfigChanged>(OnGameModeClientConfigChanged);
	}

	private void SetPhase(GameState gameState)
	{
		phaseLabel.text = GameplayUtils.GetHumanizedGamePhase(gameState.Phase, gameState.Period, gameState.IsOvertime, RegulationPeriods);
	}

	private void OnGameStateChanged(GameStateChanged message)
	{
		MarkDirty();
	}

	private void OnGameModeClientConfigChanged(GameModeClientConfigChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		GameState phase = GlobalStateManager.GameState;
		SetPhase(phase);
		SetTick(phase.Tick);
		SetScore(PlayerTeam.Blue, phase.BlueScore);
		SetScore(PlayerTeam.Red, phase.RedScore);
	}
}
