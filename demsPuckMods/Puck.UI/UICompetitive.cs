using System;
using System.Linq;
using UI;
using UnityEngine.UIElements;

public class UICompetitive : UIView
{
	private readonly record struct PoolTile(PlayTile Tile, Toggle Toggle, string PoolId);

	private VisualElement competitive;

	private PoolTile[] poolTiles = Array.Empty<PoolTile>();

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Competitive;

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<PlayerPartyDataChanged>(OnPlayerPartyDataChanged);
		Subscribe<PlayerGroupDataChanged>(OnPlayerGroupDataChanged);
		Subscribe<PlayerLineupServerDataChanged>(OnPlayerLineupServerDataChanged);
		Subscribe<PlayerStatisticsChanged>(OnPlayerStatisticsChanged);
		Subscribe<MatchmakingSelectedPoolsChanged>(OnMatchmakingSelectedPoolsChanged);
	}

	protected override void Initialize()
	{
		competitive = base.View.Query<VisualElement>("Competitive");
		UIUtils.BindCloseButton(base.View, OnClickClose);
		poolTiles = new PoolTile[2]
		{
			CreatePoolTile("ThreeVsThreePlayTile", "3v3"),
			CreatePoolTile("FiveVsFivePlayTile", "5v5")
		};
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		EventManager.Trigger(new PlayerStatisticsWatchChangeRequested("UICompetitive", IsWatching: true));
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		EventManager.Trigger(new PlayerStatisticsWatchChangeRequested("UICompetitive", IsWatching: false));
	}

	protected override void Render()
	{
		PoolTile[] array = poolTiles;
		for (int i = 0; i < array.Length; i++)
		{
			PaintPoolTile(array[i], GlobalStateManager.PlayerState.PlayerStatistics);
		}
	}

	private PoolTile CreatePoolTile(string tileName, string poolId)
	{
		PlayTile playTile = competitive.Q(tileName).Q<PlayTile>();
		Toggle toggle = playTile.Query<Toggle>();
		toggle.RegisterValueChangedCallback(delegate(ChangeEvent<bool> changeEvent)
		{
			OnPoolToggleChanged(poolId, changeEvent.newValue);
		});
		return new PoolTile(playTile, toggle, poolId);
	}

	private static void PaintPoolTile(PoolTile poolTile, PlayerStatistics playerStatistics)
	{
		bool flag = BackendManager.DoesPartyFitMatchmakingPool(poolTile.PoolId);
		bool flag2 = flag && GlobalStateManager.PlayerState.CanStartMatchmaking;
		bool flag3 = BackendManager.SelectedMatchmakingPoolIds.Contains(poolTile.PoolId);
		poolTile.Tile.SetEnabled(flag2);
		poolTile.Tile.EnableInClassList("selected", flag2 && flag3);
		if (!UIUtils.IsBeingEdited(poolTile.Toggle))
		{
			poolTile.Toggle.SetValueWithoutNotify(flag3);
		}
		poolTile.Tile.Description = (flag ? string.Empty : "YOUR PARTY IS TOO LARGE FOR THIS MODE");
		poolTile.Tile.SetStats(flag ? GetPoolStats(playerStatistics, poolTile.PoolId) : Array.Empty<PlayTileStat>());
	}

	private static PlayTileStat[] GetPoolStats(PlayerStatistics playerStatistics, string poolId)
	{
		PoolStatistics poolStatistics = playerStatistics?.matchmakingManager.pools.FirstOrDefault((PoolStatistics pool) => pool.id == poolId);
		if (poolStatistics == null)
		{
			return Array.Empty<PlayTileStat>();
		}
		return new PlayTileStat[2]
		{
			new PlayTileStat(poolStatistics.groupPlayerCount.ToString(), "IN QUEUE"),
			new PlayTileStat(GetEstimatedMatchingTime(poolStatistics), "EST. WAIT")
		};
	}

	private static string GetEstimatedMatchingTime(PoolStatistics poolStatistics)
	{
		if (!poolStatistics.averageGroupLifetime.HasValue)
		{
			return "-";
		}
		return TimeUtils.FormatClock((int)Math.Round(TimeSpan.FromMilliseconds(poolStatistics.averageGroupLifetime.Value).TotalSeconds));
	}

	private void OnClickClose()
	{
		EventManager.Trigger<CompetitiveClickClose>();
	}

	private void OnPoolToggleChanged(string poolId, bool isSelected)
	{
		EventManager.Trigger(new MatchmakingPoolSelectionRequested(poolId, isSelected));
		MarkDirty();
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerPartyDataChanged(PlayerPartyDataChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerGroupDataChanged(PlayerGroupDataChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerLineupServerDataChanged(PlayerLineupServerDataChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerStatisticsChanged(PlayerStatisticsChanged message)
	{
		MarkDirty();
	}

	private void OnMatchmakingSelectedPoolsChanged(MatchmakingSelectedPoolsChanged message)
	{
		EventManager.Trigger(new PlaySelectedPoolsChanged(message.NewPoolIds.ToArray()));
		MarkDirty();
	}
}
