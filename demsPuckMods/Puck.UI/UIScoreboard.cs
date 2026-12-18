using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIScoreboard : UIView
{
	[Header("References")]
	[SerializeField]
	private VisualTreeAsset mmrAsset;

	private Window scoreboard;

	private TableColumn mmrColumn;

	private TableRows<Player> playerRows;

	private readonly Comparison<Player> comparePlayers = ComparePlayers;

	public override bool AllowsGameInputWhileCapturing => true;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing)
			{
				return GlobalStateManager.UINavigation.IsScoreboardOpen;
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		scoreboard = base.View.Q<Window>("Scoreboard");
		Table table = scoreboard.Q<Table>("Players");
		mmrColumn = table.Q<TableColumn>("Mmr");
		playerRows = ScoreboardRows.Bind<Player>(table, mmrAsset, GetEntry);
		playerRows.RowContextClicked += OnPlayerContextClicked;
	}

	private static ScoreboardEntry GetEntry(Player player)
	{
		bool flag = IsPingSimulated(player);
		return new ScoreboardEntry(player.Team, PlayerUtils.GetDisplayName(player), player.IsBot ? ((int?)null) : new int?(player.Mmr), null, player.Goals, player.Assists, player.ShotsOnGoal, player.Saves, player.GoalsAgainst, GetPositionText(player), flag ? ((long)SettingsManager.PracticeLatency) : ((long)player.Ping), PlayerUtils.GetDisplaySupporterLevel(player), PlayerUtils.GetDisplayAdminLevel(player), MuteListManager.IsMuted(player.SteamId), flag);
	}

	private static bool IsPingSimulated(Player player)
	{
		if (player.IsLocalPlayer)
		{
			return PracticeLatencyUtils.IsSimulating();
		}
		return false;
	}

	private static string GetPositionText(Player player)
	{
		if (!player.PlayerPosition)
		{
			return string.Empty;
		}
		return player.PlayerPosition.Name.ToString();
	}

	private void StyleServer(Server server, int playerCount)
	{
		scoreboard.Title = (SettingsManager.HideServerIdentity ? "SERVER" : server.Name.Value);
		scoreboard.Detail = $"{playerCount}/{server.MaxPlayers}";
		mmrColumn.Shown = server.IsCompetitive;
	}

	private static int ComparePlayers(Player playerA, Player playerB)
	{
		int teamOrder = GetTeamOrder(playerA.Team);
		int teamOrder2 = GetTeamOrder(playerB.Team);
		int num = playerA.Goals + playerA.Assists;
		int num2 = playerB.Goals + playerB.Assists;
		if (teamOrder != teamOrder2)
		{
			return teamOrder.CompareTo(teamOrder2);
		}
		if (num != num2)
		{
			return num2.CompareTo(num);
		}
		return CompareDisplayIdentities(playerA, playerB);
	}

	private static int CompareDisplayIdentities(Player playerA, Player playerB)
	{
		string steamId = playerA.SteamId;
		string steamId2 = playerB.SteamId;
		int num = PlayerUtils.GetDisplayJerseyName(steamId, playerA.Username).CompareTo(PlayerUtils.GetDisplayJerseyName(steamId2, playerB.Username));
		if (num != 0)
		{
			return num;
		}
		return PlayerUtils.GetDisplayNumber(steamId, playerA.Number).CompareTo(PlayerUtils.GetDisplayNumber(steamId2, playerB.Number));
	}

	private static int GetTeamOrder(PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => 0, 
			PlayerTeam.Red => 1, 
			_ => 2, 
		};
	}

	private static List<ContextMenuItem> GetPlayerContextMenuItems(Player player)
	{
		List<ContextMenuItem> list = new List<ContextMenuItem> { PlayerContextMenuUtils.CreateProfileItem(player.SteamId) };
		if (CanMute(player))
		{
			list.Add(PlayerContextMenuUtils.CreateMuteItem(player.SteamId));
		}
		if (CanVoteKick(player))
		{
			list.Add(new ContextMenuItem("VOTE KICK", delegate
			{
				RequestVoteKick(player);
			}));
		}
		if (CanModerate(player))
		{
			list.Add(new ContextMenuItem("KICK", delegate
			{
				RequestKick(player);
			}));
			list.Add(new ContextMenuItem("BAN", delegate
			{
				RequestBan(player);
			}));
		}
		return list;
	}

	private static bool CanMute(Player player)
	{
		if (!player.IsLocalPlayer)
		{
			return !player.IsBot;
		}
		return false;
	}

	private static bool CanVoteKick(Player player)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		if (!localPlayer)
		{
			return false;
		}
		VoteState kickVote;
		return VoteKickUtils.GetRequestOutcome(localPlayer, player, out kickVote) == VoteKickRequestOutcome.StartVote;
	}

	private static bool CanModerate(Player player)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		if ((bool)localPlayer && PlayerUtils.HasPermission(localPlayer, PlayerPermission.Moderator))
		{
			return PlayerModerationUtils.GetRequestOutcome(localPlayer, player) == ModerationRequestOutcome.Allowed;
		}
		return false;
	}

	private static void RequestVoteKick(Player player)
	{
		if ((bool)player)
		{
			EventManager.Trigger(new VoteKickRequested(player));
		}
	}

	private static void RequestKick(Player player)
	{
		if ((bool)player)
		{
			EventManager.Trigger(new KickRequested(player));
		}
	}

	private static void RequestBan(Player player)
	{
		if ((bool)player)
		{
			EventManager.Trigger(new BanRequested(player));
		}
	}

	private void OnPlayerContextClicked(Player player, VisualElement row, Vector2 position)
	{
		EventManager.Trigger(new ContextMenuOpenRequested(this, position, GetPlayerContextMenuItems(player), row));
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PlayerSpawned>(OnPlayerSpawned);
		Subscribe<PlayerDespawned>(OnPlayerDespawned);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		Subscribe<PlayerUsernameChanged>(OnPlayerUsernameChanged);
		Subscribe<PlayerGoalsChanged>(OnPlayerGoalsChanged);
		Subscribe<PlayerAssistsChanged>(OnPlayerAssistsChanged);
		Subscribe<PlayerShotsOnGoalChanged>(OnPlayerShotsOnGoalChanged);
		Subscribe<PlayerSavesChanged>(OnPlayerSavesChanged);
		Subscribe<PlayerGoalsAgainstChanged>(OnPlayerGoalsAgainstChanged);
		Subscribe<PlayerPingChanged>(OnPlayerPingChanged);
		Subscribe<PracticeLatencyChanged>(OnPracticeLatencyChanged);
		Subscribe<GameModeClientConfigChanged>(OnGameModeClientConfigChanged);
		Subscribe<PlayerPositionChanged>(OnPlayerPositionChanged);
		Subscribe<PlayerSupporterLevelChanged>(OnPlayerSupporterLevelChanged);
		Subscribe<PlayerAdminLevelChanged>(OnPlayerAdminLevelChanged);
		Subscribe<PlayerIsSupporterLevelHiddenChanged>(OnPlayerIsSupporterLevelHiddenChanged);
		Subscribe<PlayerIsAdminLevelHiddenChanged>(OnPlayerIsAdminLevelHiddenChanged);
		Subscribe<PlayerMmrChanged>(OnPlayerMmrChanged);
		Subscribe<PlayerSteamIdChanged>(OnPlayerSteamIdChanged);
		Subscribe<MuteListChanged>(OnMuteListChanged);
		Subscribe<ServerChanged>(OnServerChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
		Subscribe<HideServerIdentityChanged>(OnHideServerIdentityChanged);
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		MarkDirty();
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		MarkDirty();
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerUsernameChanged(PlayerUsernameChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerGoalsChanged(PlayerGoalsChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerAssistsChanged(PlayerAssistsChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerShotsOnGoalChanged(PlayerShotsOnGoalChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerSavesChanged(PlayerSavesChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerGoalsAgainstChanged(PlayerGoalsAgainstChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerPingChanged(PlayerPingChanged message)
	{
		MarkDirty();
	}

	private void OnPracticeLatencyChanged(PracticeLatencyChanged message)
	{
		MarkDirty();
	}

	private void OnGameModeClientConfigChanged(GameModeClientConfigChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerPositionChanged(PlayerPositionChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerSupporterLevelChanged(PlayerSupporterLevelChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerAdminLevelChanged(PlayerAdminLevelChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerIsSupporterLevelHiddenChanged(PlayerIsSupporterLevelHiddenChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerIsAdminLevelHiddenChanged(PlayerIsAdminLevelHiddenChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerMmrChanged(PlayerMmrChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerSteamIdChanged(PlayerSteamIdChanged message)
	{
		MarkDirty();
	}

	private void OnMuteListChanged(MuteListChanged message)
	{
		MarkDirty();
	}

	private void OnServerChanged(ServerChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideServerIdentityChanged(HideServerIdentityChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		playerRows.Reconcile(players);
		playerRows.Sort(comparePlayers);
		StyleServer(GlobalStateManager.Server, players.Count);
	}
}
