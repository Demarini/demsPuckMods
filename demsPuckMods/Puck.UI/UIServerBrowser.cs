using System;
using System.Collections.Generic;
using UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.UIElements;

public class UIServerBrowser : UIView
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("UIServerBrowser");

	private const int SortDebounceMs = 200;

	private const int DefaultMaxPing = 100;

	private Window serverBrowser;

	private Window filters;

	private Table serverTable;

	private Button refreshButton;

	private Button hostGameButton;

	private Button directConnectButton;

	private TextField searchTextField;

	private CurvedSlider maxPingSlider;

	private Toggle showFullToggle;

	private Toggle showEmptyToggle;

	private Toggle showPasswordProtectedToggle;

	private Toggle showModdedToggle;

	private Toggle showUnreachableToggle;

	private TableRows<EndPoint> serverRows;

	private Dictionary<EndPoint, ServerPreviewData> endPointPreviewDataMap = new Dictionary<EndPoint, ServerPreviewData>();

	private IVisualElementScheduledItem pendingSortFlush;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.ServerBrowser;

	protected override UITransition ShowTransition => FadeTransition.Window;

	public override bool DimsScene => true;

	protected override void Initialize()
	{
		serverBrowser = base.View.Q<Window>("ServerBrowser");
		serverTable = serverBrowser.Q<Table>("Servers");
		filters = base.View.Q<Window>("Filters");
		serverBrowser.CloseClicked += OnClickClose;
		refreshButton = filters.Query<Button>("RefreshButton");
		refreshButton.clicked += OnClickRefresh;
		hostGameButton = base.View.Query<Button>("HostGameButton");
		hostGameButton.clicked += OnClickHostGame;
		directConnectButton = base.View.Query<Button>("DirectConnectButton");
		directConnectButton.clicked += OnClickDirectConnect;
		searchTextField = filters.Q("SearchTextField").Q<TextField>();
		searchTextField.value = string.Empty;
		searchTextField.RegisterCallback<ChangeEvent<string>>(OnChangeSearchTextField);
		maxPingSlider = filters.Query<CurvedSlider>("MaxPingSlider");
		maxPingSlider.SetMappedValueWithoutNotify(100);
		CurvedSlider curvedSlider = maxPingSlider;
		curvedSlider.MappedValueChanged = (Action<int>)Delegate.Combine(curvedSlider.MappedValueChanged, new Action<int>(OnChangeMaxPing));
		showFullToggle = filters.Q("ShowFullToggle").Q<Toggle>();
		showFullToggle.value = true;
		showFullToggle.RegisterCallback<ChangeEvent<bool>>(OnChangeShowFullToggle);
		showEmptyToggle = filters.Q("ShowEmptyToggle").Q<Toggle>();
		showEmptyToggle.value = true;
		showEmptyToggle.RegisterCallback<ChangeEvent<bool>>(OnChangeShowEmptyToggle);
		showPasswordProtectedToggle = filters.Q("ShowPasswordProtectedToggle").Q<Toggle>();
		showPasswordProtectedToggle.value = true;
		showPasswordProtectedToggle.RegisterCallback<ChangeEvent<bool>>(OnChangeShowPasswordProtectedToggle);
		showModdedToggle = filters.Q("ShowModdedToggle").Q<Toggle>();
		showModdedToggle.value = true;
		showModdedToggle.RegisterCallback<ChangeEvent<bool>>(OnChangeShowModdedToggle);
		showUnreachableToggle = filters.Q("ShowUnreachableToggle").Q<Toggle>();
		showUnreachableToggle.value = false;
		showUnreachableToggle.RegisterCallback<ChangeEvent<bool>>(OnChangeShowUnreachableToggle);
		pendingSortFlush?.Pause();
		pendingSortFlush = null;
		endPointPreviewDataMap.Clear();
		serverRows = new TableRows<EndPoint>(serverTable, UpdateServerRow, DisposeServerRow);
		serverRows.BindCell("Name", BuildNameCell, UpdateNameCell);
		serverRows.BindText("Players", GetPlayersText);
		serverRows.BindText("Ping", GetPingText);
		serverRows.BindSort("Name", CompareServerNames);
		serverRows.BindSort("Players", ComparePlayers);
		serverRows.BindSort("Ping", ComparePing);
		serverRows.SetTieBreaker(CompareServerNames);
		serverRows.SetFilter(IsServerShown);
		serverRows.BindClick(OnClickServer);
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		EventManager.Trigger(new ServerBrowserRefreshRequested(IsForced: false));
	}

	protected override void Render()
	{
		searchTextField.isPasswordField = SettingsManager.HideServerIdentity;
		UpdateResultCount();
	}

	private void OnServerBrowserEndPointsReceived(ServerBrowserEndPointsReceived message)
	{
		refreshButton.SetEnabled(value: false);
		serverRows.Reconcile(message.EndPoints);
		FilterServers();
		SortServers();
	}

	private void OnServerPreviewReceived(ServerPreviewReceived message)
	{
		EndPoint endPoint = message.EndPoint;
		SetServerPreviewData(endPoint, message.PreviewData);
		serverRows.Update(endPoint);
		ScheduleSortFlush();
	}

	private void OnServerBrowserPingsCompleted(ServerBrowserPingsCompleted message)
	{
		FlushSort();
		refreshButton.SetEnabled(value: true);
	}

	private void OnHideServerIdentityChanged(HideServerIdentityChanged message)
	{
		serverRows.UpdateAll();
		SortServers();
		MarkDirty();
	}

	private void ScheduleSortFlush()
	{
		if (pendingSortFlush == null)
		{
			pendingSortFlush = serverTable.schedule.Execute(FlushSort).StartingIn(200L);
		}
	}

	private void FlushSort()
	{
		pendingSortFlush?.Pause();
		pendingSortFlush = null;
		FilterServers();
		SortServers();
	}

	private void SetServerPreviewData(EndPoint endPoint, ServerPreviewData previewData)
	{
		if (serverRows.Contains(endPoint))
		{
			endPointPreviewDataMap[endPoint] = previewData;
		}
	}

	private string GetServerDisplayName(EndPoint endPoint)
	{
		if (!SettingsManager.HideServerIdentity)
		{
			return GetServerName(endPoint);
		}
		return "SERVER";
	}

	private string GetServerName(EndPoint endPoint)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPoint);
		if (valueOrDefault == null)
		{
			return endPoint.ToString();
		}
		return valueOrDefault.name;
	}

	private static void BuildNameCell(VisualElement cell)
	{
		cell.Add(new Label
		{
			name = "NameLabel"
		});
		ChildClassifier childClassifier = new ChildClassifier
		{
			name = "Config"
		};
		childClassifier.Add(new VisualElement
		{
			name = "PasswordProtectedIcon"
		});
		childClassifier.Add(new VisualElement
		{
			name = "ModdedIcon"
		});
		cell.Add(childClassifier);
	}

	private void UpdateNameCell(EndPoint endPoint, VisualElement cell)
	{
		cell.Q<Label>("NameLabel").text = GetServerDisplayName(endPoint);
	}

	private string GetPlayersText(EndPoint endPoint)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPoint);
		if (valueOrDefault == null)
		{
			return "?";
		}
		return $"{valueOrDefault.players}/{valueOrDefault.maxPlayers}";
	}

	private string GetPingText(EndPoint endPoint)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPoint);
		if (valueOrDefault == null)
		{
			return "?";
		}
		return UIUtils.FormatPing(valueOrDefault.ping);
	}

	private void UpdateServerRow(EndPoint endPoint, VisualElement row)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPoint);
		row.EnableInClassList("passwordProtected", valueOrDefault?.isPasswordProtected ?? false);
		row.EnableInClassList("modded", valueOrDefault != null && valueOrDefault.clientRequiredModIds.Length != 0);
		row.EnableInClassList("unreachable", valueOrDefault == null);
	}

	private void DisposeServerRow(EndPoint endPoint)
	{
		endPointPreviewDataMap.Remove(endPoint);
	}

	private void SortServers()
	{
		serverRows.Sort();
	}

	private int ComparePlayers(EndPoint endPointA, EndPoint endPointB)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPointA);
		ServerPreviewData valueOrDefault2 = endPointPreviewDataMap.GetValueOrDefault(endPointB);
		int num = valueOrDefault?.players ?? 0;
		int value = valueOrDefault2?.players ?? 0;
		return num.CompareTo(value);
	}

	private int ComparePing(EndPoint endPointA, EndPoint endPointB)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPointA);
		ServerPreviewData valueOrDefault2 = endPointPreviewDataMap.GetValueOrDefault(endPointB);
		int num = valueOrDefault?.ping ?? int.MaxValue;
		int value = valueOrDefault2?.ping ?? int.MaxValue;
		return num.CompareTo(value);
	}

	private int CompareServerNames(EndPoint endPointA, EndPoint endPointB)
	{
		return GetServerName(endPointA).CompareTo(GetServerName(endPointB));
	}

	private void FilterServers()
	{
		serverRows.Filter();
		MarkDirty();
	}

	private bool IsServerShown(EndPoint endPoint)
	{
		ServerPreviewData valueOrDefault = endPointPreviewDataMap.GetValueOrDefault(endPoint);
		string value = (string.IsNullOrEmpty(searchTextField.value) ? null : searchTextField.value.ToLower());
		bool flag = string.IsNullOrEmpty(value) || GetServerName(endPoint).ToLower().Contains(value);
		if (valueOrDefault == null)
		{
			if (flag)
			{
				return showUnreachableToggle.value;
			}
			return false;
		}
		if (flag && valueOrDefault.ping <= maxPingSlider.MappedValue && (valueOrDefault.players > 0 || showEmptyToggle.value) && (valueOrDefault.players < valueOrDefault.maxPlayers || showFullToggle.value) && (!valueOrDefault.isPasswordProtected || showPasswordProtectedToggle.value))
		{
			if (valueOrDefault.clientRequiredModIds.Length != 0)
			{
				return showModdedToggle.value;
			}
			return true;
		}
		return false;
	}

	private void UpdateResultCount()
	{
		int num = serverRows.CountVisible();
		int count = serverRows.Count;
		filters.Detail = string.Format("SHOWING {0} / {1} {2}", num, count, (count == 1) ? "SERVER" : "SERVERS");
	}

	private void OnClickClose()
	{
		EventManager.Trigger<ServerBrowserClickClose>();
	}

	private void OnClickRefresh()
	{
		EventManager.Trigger(new ServerBrowserRefreshRequested(IsForced: true));
	}

	private void OnClickHostGame()
	{
		EventManager.Trigger<ServerBrowserClickNewServer>();
	}

	private void OnClickDirectConnect()
	{
		EventManager.Trigger<ServerBrowserClickDirectConnect>();
	}

	private void OnClickServer(EndPoint endPoint)
	{
		EventManager.Trigger(new ServerJoinRequested(endPoint.ipAddress, endPoint.port));
	}

	private void OnChangeSearchTextField(ChangeEvent<string> e)
	{
		FilterServers();
	}

	private void OnChangeMaxPing(int maxPing)
	{
		FilterServers();
	}

	private void OnChangeShowFullToggle(ChangeEvent<bool> e)
	{
		FilterServers();
	}

	private void OnChangeShowEmptyToggle(ChangeEvent<bool> e)
	{
		FilterServers();
	}

	private void OnChangeShowPasswordProtectedToggle(ChangeEvent<bool> e)
	{
		FilterServers();
	}

	private void OnChangeShowModdedToggle(ChangeEvent<bool> e)
	{
		FilterServers();
	}

	private void OnChangeShowUnreachableToggle(ChangeEvent<bool> e)
	{
		FilterServers();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<ServerBrowserEndPointsReceived>(OnServerBrowserEndPointsReceived);
		Subscribe<ServerPreviewReceived>(OnServerPreviewReceived);
		Subscribe<ServerBrowserPingsCompleted>(OnServerBrowserPingsCompleted);
		Subscribe<HideServerIdentityChanged>(OnHideServerIdentityChanged);
	}
}
