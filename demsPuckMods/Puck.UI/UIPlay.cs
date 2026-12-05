using System;
using UI;
using UnityEngine.UIElements;

public class UIPlay : UIView
{
	private VisualElement play;

	private PlayTile competitiveTile;

	private PlayTile serverBrowserTile;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Play;

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerStatisticsChanged>(OnPlayerStatisticsChanged);
		Subscribe<TutorialCompletedChanged>(OnTutorialCompletedChanged);
	}

	protected override void Initialize()
	{
		play = base.View.Query<VisualElement>("Play");
		UIUtils.BindCloseButton(base.View, OnClickClose);
		competitiveTile = play.Q("CompetitivePlayTile").Q<PlayTile>();
		competitiveTile.Q<Button>().clicked += OnClickCompetitive;
		play.Q("TrainingPlayTile").Q<Button>().clicked += OnClickTraining;
		serverBrowserTile = play.Q("ServerBrowserPlayTile").Q<PlayTile>();
		serverBrowserTile.Q<Button>().clicked += OnClickServerBrowser;
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		EventManager.Trigger(new PlayerStatisticsWatchChangeRequested("UIPlay", IsWatching: true));
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		EventManager.Trigger(new PlayerStatisticsWatchChangeRequested("UIPlay", IsWatching: false));
	}

	protected override void Render()
	{
		PlayerStatistics playerStatistics = GlobalStateManager.PlayerState.PlayerStatistics;
		competitiveTile.Locked = !TutorialManager.IsCompetitiveUnlocked;
		competitiveTile.SetStats(GetCompetitiveStats(playerStatistics));
		serverBrowserTile.SetStats(GetServerBrowserStats(playerStatistics));
	}

	private static PlayTileStat[] GetCompetitiveStats(PlayerStatistics statistics)
	{
		if (statistics == null)
		{
			return Array.Empty<PlayTileStat>();
		}
		return new PlayTileStat[2]
		{
			new PlayTileStat(statistics.matchmakingManager.groupPlayerCount.ToString(), "IN QUEUE"),
			new PlayTileStat(statistics.serverManager.lineupPlayerCount.ToString(), "PLAYING")
		};
	}

	private static PlayTileStat[] GetServerBrowserStats(PlayerStatistics statistics)
	{
		if (statistics == null)
		{
			return Array.Empty<PlayTileStat>();
		}
		return new PlayTileStat[2]
		{
			new PlayTileStat(statistics.serverManager.listedServerCount.ToString(), "SERVERS"),
			new PlayTileStat(statistics.serverManager.listedServerPresentPlayerCount.ToString(), "PLAYING")
		};
	}

	private void OnClickClose()
	{
		EventManager.Trigger<PlayClickClose>();
	}

	private void OnClickCompetitive()
	{
		EventManager.Trigger<PlayClickCompetitive>();
	}

	private void OnClickTraining()
	{
		EventManager.Trigger<PlayClickTraining>();
	}

	private void OnClickServerBrowser()
	{
		EventManager.Trigger<PlayClickServerBrowser>();
	}

	private void OnPlayerStatisticsChanged(PlayerStatisticsChanged message)
	{
		MarkDirty();
	}

	private void OnTutorialCompletedChanged(TutorialCompletedChanged message)
	{
		MarkDirty();
	}
}
