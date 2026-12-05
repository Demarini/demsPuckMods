using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UILeaderboard : UIView
{
	private const string LeaderboardId = "mmr";

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset mmrAsset;

	private readonly Dictionary<string, LeaderboardEntry> entriesBySteamId = new Dictionary<string, LeaderboardEntry>();

	private readonly Dictionary<string, int> positionsBySteamId = new Dictionary<string, int>();

	private readonly List<string> listedSteamIds = new List<string>();

	private readonly List<string> pinnedSteamIds = new List<string>();

	private Window leaderboardWindow;

	private LoadingBody body;

	private Table entriesTable;

	private VisualElement noEntries;

	private Label statusLabel;

	private Label beTheFirstLabel;

	private Label unrankedLabel;

	private TableRows<string> entryRows;

	private TableRows<string> playerEntryRows;

	private Comparison<string> compareByPosition;

	private LeaderboardData leaderboard;

	private LoadPhase loadPhase;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Competitive;

	public override void Awake()
	{
		base.Awake();
		Subscribe<LeaderboardReceived>(OnLeaderboardReceived);
		Subscribe<LeaderboardRequestFailed>(OnLeaderboardRequestFailed);
		Subscribe<PlayerDataMmrChanged>(OnPlayerDataMmrChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
	}

	protected override void Initialize()
	{
		leaderboardWindow = base.View.Q<Window>("Leaderboard");
		body = leaderboardWindow.Q<LoadingBody>("Body");
		entriesTable = leaderboardWindow.Q<Table>("Entries");
		noEntries = leaderboardWindow.Query<VisualElement>("NoEntries");
		statusLabel = noEntries.Query<Label>("StatusLabel");
		beTheFirstLabel = noEntries.Query<Label>("BeTheFirstLabel");
		unrankedLabel = leaderboardWindow.Query<Label>("UnrankedLabel");
		entryRows = CreateEntryRows(isPlayersOwn: false);
		playerEntryRows = CreateEntryRows(isPlayersOwn: true);
		compareByPosition = CompareByPosition;
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		RequestLeaderboard();
	}

	protected override void Render()
	{
		bool flag = leaderboard != null;
		bool flag2 = flag && listedSteamIds.Count > 0;
		bool flag3 = pinnedSteamIds.Count > 0;
		if (flag)
		{
			entryRows.Reconcile(listedSteamIds);
			entryRows.Sort(compareByPosition);
			playerEntryRows.Reconcile(pinnedSteamIds);
		}
		leaderboardWindow.Detail = (flag ? (StatisticRows.FormatCount(leaderboard.playerCount) + " PLAYERS") : string.Empty);
		body.Paint(loadPhase);
		UIUtils.SetShown(entriesTable, flag2);
		statusLabel.text = (flag ? "NO RANKED PLAYERS YET" : "COULD NOT LOAD THE LEADERBOARD");
		UIUtils.SetShown(noEntries, flag ? (!flag2) : (loadPhase == LoadPhase.Failed));
		UIUtils.SetShown(beTheFirstLabel, flag && !flag3);
		UIUtils.SetShown(unrankedLabel, flag2 && !flag3);
	}

	private void RequestLeaderboard()
	{
		loadPhase = LoadPhase.Loading;
		MarkDirty();
		EventManager.Trigger(new LeaderboardRequested("mmr"));
	}

	private TableRows<string> CreateEntryRows(bool isPlayersOwn)
	{
		TableRows<string> tableRows = new TableRows<string>(entriesTable, UpdateEntryRow, null, isPlayersOwn, !isPlayersOwn);
		tableRows.BindText("Rank", (string steamId) => StatisticRows.FormatCount(GetEntry(steamId).rank));
		tableRows.BindText("Player", (string steamId) => PlayerUtils.GetDisplayName(GetEntry(steamId)));
		tableRows.BindCell("Mmr", delegate(VisualElement cell)
		{
			Mmr.AddSmall(cell, mmrAsset);
		}, UpdateMmrCell);
		tableRows.RowContextClicked += OnEntryContextClicked;
		return tableRows;
	}

	private LeaderboardEntry GetEntry(string steamId)
	{
		return entriesBySteamId[steamId];
	}

	private int CompareByPosition(string steamId, string otherSteamId)
	{
		return positionsBySteamId[steamId].CompareTo(positionsBySteamId[otherSteamId]);
	}

	private static void UpdateEntryRow(string steamId, VisualElement row)
	{
		row.EnableInClassList("local", PlayerUtils.IsLocalPlayer(steamId));
	}

	private void UpdateMmrCell(string steamId, VisualElement cell)
	{
		cell.Q<Mmr>().Value = GetEntry(steamId).mmr;
	}

	private static List<ContextMenuItem> GetEntryContextMenuItems(string steamId)
	{
		return new List<ContextMenuItem>
		{
			new ContextMenuItem("VIEW STEAM PROFILE", delegate
			{
				OpenPlayerProfile(steamId);
			})
		};
	}

	private static void OpenPlayerProfile(string steamId)
	{
		EventManager.Trigger(new PlayerProfileOpenRequested(steamId));
	}

	private void OnEntryContextClicked(string steamId, VisualElement row, Vector2 position)
	{
		EventManager.Trigger(new ContextMenuOpenRequested(this, position, GetEntryContextMenuItems(steamId), row));
	}

	private void StoreEntries(LeaderboardEntry[] entries, LeaderboardEntry playerEntry)
	{
		entriesBySteamId.Clear();
		positionsBySteamId.Clear();
		listedSteamIds.Clear();
		pinnedSteamIds.Clear();
		for (int i = 0; i < entries.Length; i++)
		{
			entriesBySteamId[entries[i].steamId] = entries[i];
			positionsBySteamId[entries[i].steamId] = i;
			listedSteamIds.Add(entries[i].steamId);
		}
		if (playerEntry != null)
		{
			entriesBySteamId[playerEntry.steamId] = playerEntry;
			pinnedSteamIds.Add(playerEntry.steamId);
		}
	}

	private void OnLeaderboardReceived(LeaderboardReceived message)
	{
		if (!(message.LeaderboardId != "mmr"))
		{
			leaderboard = message.Leaderboard;
			loadPhase = LoadPhase.Loaded;
			StoreEntries(leaderboard.entries, message.PlayerEntry);
			MarkDirty();
		}
	}

	private void OnLeaderboardRequestFailed(LeaderboardRequestFailed message)
	{
		if (!(message.LeaderboardId != "mmr"))
		{
			leaderboard = null;
			loadPhase = LoadPhase.Failed;
			MarkDirty();
		}
	}

	private void OnPlayerDataMmrChanged(PlayerDataMmrChanged message)
	{
		if (base.IsVisible)
		{
			RequestLeaderboard();
		}
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		MarkDirty();
	}
}
