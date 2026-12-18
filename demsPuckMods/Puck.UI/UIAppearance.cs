using System;
using System.Collections.Generic;
using UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

public class UIAppearance : UIView
{
	private const int NoRadioButtonIndex = -1;

	private const string SupporterLockedText = "Only {0} supporters can wear this";

	private const string SupporterFreeText = "Free for {0} supporters, or buy it";

	[NoAutoStaticsCleanup]
	private static readonly Dictionary<AppearanceCategory, string> CategoryTabNames = new Dictionary<AppearanceCategory, string>
	{
		{
			AppearanceCategory.Head,
			"HeadTab"
		},
		{
			AppearanceCategory.Body,
			"BodyTab"
		},
		{
			AppearanceCategory.Stick,
			"StickTab"
		}
	};

	[NoAutoStaticsCleanup]
	private static readonly Item NoItem = new Item
	{
		id = -1,
		name = "NONE",
		roles = new string[2] { "attacker", "goalie" }
	};

	[Header("References")]
	public VisualTreeAsset appearanceItemAsset;

	private readonly List<ISettingRow> rows = new List<ISettingRow>();

	private readonly ScrollFollower selectedRowFollower = new ScrollFollower();

	private readonly Dictionary<AppearanceCategory, Tab> categoryTabs = new Dictionary<AppearanceCategory, Tab>();

	private readonly Dictionary<AppearanceCategory, TabView> subcategoryTabViews = new Dictionary<AppearanceCategory, TabView>();

	private AppearanceGroup[] groups;

	private TabView categoryTabView;

	private LoadingBody body;

	private VisualElement loadFailed;

	private VisualElement supporterLockElement;

	private SupporterLockBanner supporterLock;

	private double paintedTimestamp;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Appearance;

	protected override UITransition ShowTransition => FadeTransition.Window;

	private static AppearanceGroup[] CreateGroups()
	{
		return new AppearanceGroup[8]
		{
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Flags, "FlagsTab", isOptional: true),
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Headgear, "HeadgearTab", isOptional: false),
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Mustaches, "MustachesTab", isOptional: true),
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Beards, "BeardsTab", isOptional: true),
			new AppearanceGroup(AppearanceCategory.Body, AppearanceSubcategory.Jerseys, "JerseysTab", isOptional: false),
			new AppearanceGroup(AppearanceCategory.Stick, AppearanceSubcategory.StickSkins, "SkinsTab", isOptional: false),
			new AppearanceGroup(AppearanceCategory.Stick, AppearanceSubcategory.StickShaftTapes, "ShaftTapesTab", isOptional: true),
			new AppearanceGroup(AppearanceCategory.Stick, AppearanceSubcategory.StickBladeTapes, "BladeTapesTab", isOptional: true)
		};
	}

	private void CreateRows()
	{
		rows.Add(SettingRow.Dropdown("TeamInput", PlayerUtils.GetTeamNames, PlayerUtils.GetNameFromTeam, PlayerUtils.GetTeamFromName, () => SettingsManager.Team, delegate(PlayerTeam team)
		{
			EventManager.Trigger(new AppearanceTeamChangeRequested(team));
		}));
		rows.Add(SettingRow.Dropdown("RoleInput", PlayerUtils.GetRoleNames, PlayerUtils.GetNameFromRole, PlayerUtils.GetRoleFromName, () => SettingsManager.Role, delegate(PlayerRole role)
		{
			EventManager.Trigger(new AppearanceRoleChangeRequested(role));
		}));
		rows.Add(new SettingRow<Toggle, bool>("ApplyForBothTeamsInput", () => SettingsManager.ApplyForBothTeams, delegate(bool value)
		{
			EventManager.Trigger(new AppearanceApplyForBothTeamsChangeRequested(value));
		}));
	}

	protected override void Initialize()
	{
		Window window = base.View.Q<Window>("Appearance");
		window.CloseClicked += OnClickClose;
		foreach (ISettingRow row in rows)
		{
			row.Bind(window);
		}
		AppearanceGroup[] array = groups;
		foreach (AppearanceGroup appearanceGroup in array)
		{
			BindGroup(appearanceGroup, window.Q<Tab>(appearanceGroup.TabName));
		}
		categoryTabView = window.Q<TabView>();
		foreach (KeyValuePair<AppearanceCategory, string> categoryTabName in CategoryTabNames)
		{
			BindCategoryTab(categoryTabName.Key, categoryTabView.Q<Tab>(categoryTabName.Value));
		}
		categoryTabView.activeTabChanged += OnCategoryTabChanged;
		body = window.Q<LoadingBody>("Body");
		loadFailed = body.Q("LoadFailed");
		supporterLockElement = window.Q("SupporterLock");
		supporterLock = new SupporterLockBanner(supporterLockElement, $"Only {PlayerUtils.GetSupporterLevelName(1)} supporters can wear this", 1);
	}

	private void BindCategoryTab(AppearanceCategory category, Tab tab)
	{
		tab.userData = category;
		categoryTabs[category] = tab;
		TabView tabView = tab.Q<TabView>();
		tabView.activeTabChanged += OnSubcategoryTabChanged;
		subcategoryTabViews[category] = tabView;
	}

	private void BindGroup(AppearanceGroup group, Tab tab)
	{
		tab.userData = group;
		group.Tab = tab;
		group.RadioButtonGroup = tab.Q<RadioButtonGroup>("AppearanceItemRadioButtonGroup");
		group.ItemList = group.RadioButtonGroup.Q<VisualElement>("AppearanceItemList");
		group.ItemList.Clear();
		group.Rows = new KeyedElementList<int, AppearanceItemRow>(group.ItemList, (int itemId) => CreateRow(group, itemId), (AppearanceItemRow row) => row.Root, PaintRow);
	}

	private AppearanceItemRow CreateRow(AppearanceGroup group, int itemId)
	{
		return new AppearanceItemRow(appearanceItemAsset, itemId, delegate
		{
			OnClickAppearanceItem(group, itemId);
		}, delegate
		{
			OnClickPurchase(itemId);
		});
	}

	protected override void HandleShown()
	{
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		EventManager.Trigger(new AppearanceShown(uINavigation.AppearanceCategory, uINavigation.AppearanceSubcategory));
		EventManager.Trigger(new ItemShopWatchChangeRequested("UIAppearance", IsWatching: true));
	}

	protected override void HandleHidden()
	{
		selectedRowFollower.Stop();
		EventManager.Trigger<AppearanceHidden>();
		EventManager.Trigger(new ItemShopWatchChangeRequested("UIAppearance", IsWatching: false));
	}

	private static Item GetRowItem(int itemId)
	{
		if (itemId != -1)
		{
			return ItemManager.GetItemById(itemId);
		}
		return NoItem;
	}

	private static bool IsForCurrentRole(Item item)
	{
		return ItemUtils.IsForRole(item, SettingsManager.Role);
	}

	private void ReconcileGroup(AppearanceGroup group, PlayerData playerData)
	{
		group.ItemIds.Clear();
		if (group.IsOptional)
		{
			group.ItemIds.Add(-1);
		}
		foreach (Item item in ItemManager.GetItemsBySubcategory(group.Subcategory))
		{
			if (ItemManager.IsShownInLockerRoom(item, playerData))
			{
				group.ItemIds.Add(item.id);
			}
		}
		group.Rows.Reconcile(group.ItemIds);
		group.Rows.Sort(CompareItemIds);
	}

	private void PaintRow(int itemId, AppearanceItemRow row)
	{
		Item rowItem = GetRowItem(itemId);
		if (rowItem != null)
		{
			row.Paint(rowItem, IsForCurrentRole(rowItem), paintedTimestamp);
		}
	}

	private static int CompareItemIds(int a, int b)
	{
		if (a == b)
		{
			return 0;
		}
		if (a == -1)
		{
			return -1;
		}
		if (b == -1)
		{
			return 1;
		}
		Item rowItem = GetRowItem(a);
		Item rowItem2 = GetRowItem(b);
		bool isOwned = rowItem.IsOwned;
		if (isOwned != rowItem2.IsOwned)
		{
			if (!isOwned)
			{
				return 1;
			}
			return -1;
		}
		int num = string.Compare(rowItem.name, rowItem2.name, StringComparison.OrdinalIgnoreCase);
		if (num == 0)
		{
			return a.CompareTo(b);
		}
		return num;
	}

	private static void SelectRadioButton(AppearanceGroup group, int itemId)
	{
		VisualElement itemList = group.ItemList;
		for (int i = 0; i < itemList.childCount; i++)
		{
			if ((int)itemList[i].userData == itemId)
			{
				group.RadioButtonGroup.SetValueWithoutNotify(i);
				return;
			}
		}
		group.RadioButtonGroup.SetValueWithoutNotify(-1);
	}

	private AppearanceGroup FindGroup(AppearanceSubcategory subcategory)
	{
		AppearanceGroup[] array = groups;
		foreach (AppearanceGroup appearanceGroup in array)
		{
			if (appearanceGroup.Subcategory == subcategory)
			{
				return appearanceGroup;
			}
		}
		return null;
	}

	private AppearanceSubcategory GetActiveSubcategory(AppearanceCategory category)
	{
		return ((AppearanceGroup)subcategoryTabViews[category].activeTab.userData).Subcategory;
	}

	private void RequestTabChange(AppearanceCategory category)
	{
		AppearanceSubcategory activeSubcategory = GetActiveSubcategory(category);
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		if (uINavigation.AppearanceCategory != category || uINavigation.AppearanceSubcategory != activeSubcategory)
		{
			EventManager.Trigger(new AppearanceTabChangeRequested(category, activeSubcategory));
		}
	}

	private void OnClickClose()
	{
		EventManager.Trigger<AppearanceClickClose>();
	}

	private void OnClickPurchase(int itemId)
	{
		Item itemById = ItemManager.GetItemById(itemId);
		ShopOffer shopOffer = ((itemById != null) ? ItemManager.GetBuyOffer(itemById) : null);
		if (shopOffer != null)
		{
			EventManager.Trigger(new ItemPurchaseRequested(shopOffer));
		}
	}

	private void OnCategoryTabChanged(Tab oldTab, Tab newTab)
	{
		selectedRowFollower.Stop();
		RequestTabChange((AppearanceCategory)newTab.userData);
	}

	private void OnSubcategoryTabChanged(Tab oldTab, Tab newTab)
	{
		selectedRowFollower.Stop();
		RequestTabChange(((AppearanceGroup)newTab.userData).Category);
	}

	private void OnClickAppearanceItem(AppearanceGroup group, int itemId)
	{
		Item rowItem = GetRowItem(itemId);
		if (rowItem != null)
		{
			EventManager.Trigger(new ItemSelectRequested(rowItem, group.Category, group.Subcategory, SettingsManager.Team, SettingsManager.Role));
		}
	}

	public override void Awake()
	{
		base.Awake();
		groups = CreateGroups();
		CreateRows();
		Subscribe<TeamChanged>(OnTeamChanged);
		Subscribe<RoleChanged>(OnRoleChanged);
		Subscribe<ApplyForBothTeamsChanged>(OnApplyForBothTeamsChanged);
		Subscribe<FlagIDChanged>(OnFlagIDChanged);
		Subscribe<HeadgearIDChanged>(OnHeadgearIDChanged);
		Subscribe<MustacheIDChanged>(OnMustacheIDChanged);
		Subscribe<BeardIDChanged>(OnBeardIDChanged);
		Subscribe<JerseyIDChanged>(OnJerseyIDChanged);
		Subscribe<StickSkinIDChanged>(OnStickSkinIDChanged);
		Subscribe<StickShaftTapeIDChanged>(OnStickShaftTapeIDChanged);
		Subscribe<StickBladeTapeIDChanged>(OnStickBladeTapeIDChanged);
		Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		Subscribe<ItemCatalogChanged>(OnItemCatalogChanged);
		Subscribe<ItemCatalogPhaseChanged>(OnItemCatalogPhaseChanged);
		Subscribe<ItemShopTicked>(OnItemShopTicked);
		Subscribe<AppearancePreviewChanged>(OnAppearancePreviewChanged);
		Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	private void OnTeamChanged(TeamChanged message)
	{
		MarkDirty();
	}

	private void OnRoleChanged(RoleChanged message)
	{
		MarkDirty();
	}

	private void OnApplyForBothTeamsChanged(ApplyForBothTeamsChanged message)
	{
		MarkDirty();
	}

	private void OnFlagIDChanged(FlagIDChanged message)
	{
		MarkDirty();
	}

	private void OnHeadgearIDChanged(HeadgearIDChanged message)
	{
		MarkDirty();
	}

	private void OnMustacheIDChanged(MustacheIDChanged message)
	{
		MarkDirty();
	}

	private void OnBeardIDChanged(BeardIDChanged message)
	{
		MarkDirty();
	}

	private void OnJerseyIDChanged(JerseyIDChanged message)
	{
		MarkDirty();
	}

	private void OnStickSkinIDChanged(StickSkinIDChanged message)
	{
		MarkDirty();
	}

	private void OnStickShaftTapeIDChanged(StickShaftTapeIDChanged message)
	{
		MarkDirty();
	}

	private void OnStickBladeTapeIDChanged(StickBladeTapeIDChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		MarkDirty();
	}

	private void OnItemCatalogChanged(ItemCatalogChanged message)
	{
		MarkDirty();
	}

	private void OnItemCatalogPhaseChanged(ItemCatalogPhaseChanged message)
	{
		MarkDirty();
	}

	private void OnItemShopTicked(ItemShopTicked message)
	{
		MarkDirty();
	}

	private void OnAppearancePreviewChanged(AppearancePreviewChanged message)
	{
		MarkDirty();
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		paintedTimestamp = SteamIntegrationManager.ServerTimestamp;
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		foreach (ISettingRow row in rows)
		{
			row.Paint();
		}
		bool flag = ItemManager.CatalogPhase == ItemCatalogPhase.Failed;
		body.Paint(GetLoadPhase());
		UIUtils.SetShown(categoryTabView, !flag);
		UIUtils.SetShown(loadFailed, flag);
		PaintTabs(uINavigation);
		AppearanceGroup[] array = groups;
		foreach (AppearanceGroup appearanceGroup in array)
		{
			ReconcileGroup(appearanceGroup, playerData);
			SelectRadioButton(appearanceGroup, AppearanceUtils.GetShownItemId(appearanceGroup.Subcategory));
		}
		PaintSupporterLock(uINavigation, playerData, flag);
	}

	private static LoadPhase GetLoadPhase()
	{
		switch (ItemManager.CatalogPhase)
		{
		case ItemCatalogPhase.Failed:
			return LoadPhase.Failed;
		case ItemCatalogPhase.Idle:
			if (ItemManager.HasCatalog)
			{
				return LoadPhase.Loaded;
			}
			break;
		}
		return LoadPhase.Loading;
	}

	private void PaintTabs(UINavigation navigation)
	{
		AppearanceGroup appearanceGroup = FindGroup(navigation.AppearanceSubcategory);
		subcategoryTabViews[appearanceGroup.Category].activeTab = appearanceGroup.Tab;
		categoryTabView.activeTab = categoryTabs[appearanceGroup.Category];
	}

	private void PaintSupporterLock(UINavigation navigation, PlayerData playerData, bool hasFailed)
	{
		int shownItemId = AppearanceUtils.GetShownItemId(navigation.AppearanceSubcategory);
		Item itemById = ItemManager.GetItemById(shownItemId);
		int? accessSupporterLevel = ItemManager.GetAccessSupporterLevel(shownItemId);
		bool flag = !hasFailed && itemById != null && accessSupporterLevel.HasValue && !itemById.IsOwned;
		bool flag2 = supporterLockElement.resolvedStyle.display == DisplayStyle.Flex;
		UIUtils.SetShown(supporterLockElement, flag);
		if (flag)
		{
			bool flag3 = ItemManager.IsItemForSale(itemById, playerData);
			string format = (flag3 ? "Free for {0} supporters, or buy it" : "Only {0} supporters can wear this");
			supporterLock.LockedText = string.Format(format, PlayerUtils.GetSupporterLevelName(accessSupporterLevel.Value));
			supporterLock.RequiredSupporterLevel = accessSupporterLevel.Value;
			supporterLock.IsOffer = flag3;
			supporterLock.Paint();
			if (!flag2)
			{
				FollowShownRow(navigation.AppearanceSubcategory, shownItemId);
			}
		}
	}

	private void FollowShownRow(AppearanceSubcategory subcategory, int shownItemId)
	{
		AppearanceGroup appearanceGroup = FindGroup(subcategory);
		if (appearanceGroup.Rows.TryGet(shownItemId, out var row))
		{
			selectedRowFollower.Follow(appearanceGroup.Tab.Q<ScrollView>(), row.Root);
		}
	}
}
