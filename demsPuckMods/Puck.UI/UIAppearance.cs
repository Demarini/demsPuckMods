using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

public class UIAppearance : UIView
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("UIAppearance");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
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

	[Header("Settings")]
	[SerializeField]
	private List<AppearanceItem> flags = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> headgear = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> mustaches = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> beards = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> jerseys = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> stickSkins = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> stickShaftTapes = new List<AppearanceItem>();

	[SerializeField]
	private List<AppearanceItem> stickBladeTapes = new List<AppearanceItem>();

	[Header("References")]
	public VisualTreeAsset appearanceItemAsset;

	private readonly List<ISettingRow> rows = new List<ISettingRow>();

	private readonly Dictionary<AppearanceCategory, Tab> categoryTabs = new Dictionary<AppearanceCategory, Tab>();

	private readonly Dictionary<AppearanceCategory, TabView> subcategoryTabViews = new Dictionary<AppearanceCategory, TabView>();

	private AppearanceGroup[] groups;

	private TabView categoryTabView;

	private bool areItemStylesDirty;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Appearance;

	private AppearanceGroup[] CreateGroups()
	{
		return new AppearanceGroup[8]
		{
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Flags, "FlagsTab", "flag", flags),
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Headgear, "HeadgearTab", "headgear", headgear),
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Mustaches, "MustachesTab", "mustache", mustaches),
			new AppearanceGroup(AppearanceCategory.Head, AppearanceSubcategory.Beards, "BeardsTab", "beard", beards),
			new AppearanceGroup(AppearanceCategory.Body, AppearanceSubcategory.Jerseys, "JerseysTab", "jersey", jerseys),
			new AppearanceGroup(AppearanceCategory.Stick, AppearanceSubcategory.StickSkins, "SkinsTab", "stickSkin", stickSkins),
			new AppearanceGroup(AppearanceCategory.Stick, AppearanceSubcategory.StickShaftTapes, "ShaftTapesTab", "stickShaftTape", stickShaftTapes),
			new AppearanceGroup(AppearanceCategory.Stick, AppearanceSubcategory.StickBladeTapes, "BladeTapesTab", "stickBladeTape", stickBladeTapes)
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
		areItemStylesDirty = true;
		ValidateAppearanceItems();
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
		PopulateRadioButtonGroup(group);
	}

	protected override void HandleShown()
	{
		UINavigation uINavigation = GlobalStateManager.UINavigation;
		EventManager.Trigger(new AppearanceShown(uINavigation.AppearanceCategory, uINavigation.AppearanceSubcategory));
	}

	protected override void HandleHidden()
	{
		EventManager.Trigger<AppearanceHidden>();
	}

	private void ValidateAppearanceItems()
	{
		AppearanceGroup[] array = groups;
		foreach (AppearanceGroup appearanceGroup in array)
		{
			ValidateAppearanceList(appearanceGroup.Items, appearanceGroup.ItemCategory);
		}
	}

	private static void ValidateAppearanceList(List<AppearanceItem> list, string category)
	{
		foreach (Item item in ItemManager.GetItemsByCategories(new string[1] { category }))
		{
			if (!list.Any((AppearanceItem appearanceItem) => appearanceItem.Id == item.id))
			{
				Logger.Warning($"Item {item.name} ({item.id}) is missing from the appearance {category} list");
			}
		}
	}

	private void PopulateRadioButtonGroup(AppearanceGroup group)
	{
		VisualElement visualElement = group.RadioButtonGroup.Query<VisualElement>("AppearanceItemList");
		visualElement.Clear();
		group.ItemList = visualElement;
		group.RadioButtons.Clear();
		foreach (AppearanceItem item2 in group.Items)
		{
			RadioButton radioButton = appearanceItemAsset.Instantiate().Query<RadioButton>("AppearanceItemRadioButton");
			Button button = radioButton.Q("PurchaseButton").Q<Button>();
			Item item;
			if (item2.Id == -1)
			{
				item = new Item
				{
					id = -1,
					name = "NONE"
				};
			}
			else
			{
				item = ItemManager.GetItemById(item2.Id);
				if (item == null)
				{
					Logger.Error($"Could not populate appearance item with ID {item2.Id} because the item was not found in ItemManager");
					continue;
				}
				button.RegisterCallback<ClickEvent>(delegate
				{
					OnClickPurchase(item);
				});
				button.text = "BUY $" + ((float)item.price / 100f).ToString("F2", CultureInfo.InvariantCulture);
			}
			((AbstractBaseField)radioButton).label = item.name.ToUpper();
			radioButton.userData = item;
			radioButton.RegisterCallback<ClickEvent>(delegate
			{
				OnClickAppearanceItem(group, item);
			});
			visualElement.Add(radioButton);
			group.RadioButtons.Add(radioButton);
		}
	}

	private void StyleRadioButtonGroup(AppearanceGroup group)
	{
		UIUtils.SortIfNeeded(group.ItemList, CompareAppearanceItems);
		for (int i = 0; i < group.RadioButtons.Count; i++)
		{
			StyleRadioButton(group.RadioButtons[i]);
		}
	}

	private static int CompareAppearanceItems(VisualElement a, VisualElement b)
	{
		Item item = (Item)a.userData;
		Item item2 = (Item)b.userData;
		if ((item.IsOwned && !item2.IsOwned) || item.id == -1)
		{
			return -1;
		}
		if ((!item.IsOwned && item2.IsOwned) || item2.id == -1)
		{
			return 1;
		}
		return string.Compare(item.name, item2.name, StringComparison.OrdinalIgnoreCase);
	}

	private void StyleRadioButton(RadioButton radioButton)
	{
		Item item = (Item)radioButton.userData;
		bool flag = ((SettingsManager.Role == PlayerRole.Attacker) ? item.IsAttackerItem : item.IsGoalieItem);
		bool flag2 = (item.IsUnlisted && !item.IsPurchased) || !flag;
		radioButton.EnableInClassList("owned", item.IsOwned);
		UIUtils.SetShown(radioButton, !flag2);
	}

	private static void SelectRadioButton(AppearanceGroup group, int itemId)
	{
		VisualElement itemList = group.ItemList;
		for (int i = 0; i < itemList.childCount; i++)
		{
			if (((Item)itemList[i].userData).id == itemId)
			{
				group.RadioButtonGroup.SetValueWithoutNotify(i);
				break;
			}
		}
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

	private void OnClickPurchase(Item item)
	{
		EventManager.Trigger(new ItemPurchaseRequested(item));
	}

	private void OnCategoryTabChanged(Tab oldTab, Tab newTab)
	{
		RequestTabChange((AppearanceCategory)newTab.userData);
	}

	private void OnSubcategoryTabChanged(Tab oldTab, Tab newTab)
	{
		RequestTabChange(((AppearanceGroup)newTab.userData).Category);
	}

	private void OnClickAppearanceItem(AppearanceGroup group, Item item)
	{
		EventManager.Trigger(new ItemSelectRequested(item, group.Category, group.Subcategory, SettingsManager.Team, SettingsManager.Role));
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
		Subscribe<AppearancePreviewChanged>(OnAppearancePreviewChanged);
		Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	private void OnTeamChanged(TeamChanged message)
	{
		MarkDirty();
	}

	private void OnRoleChanged(RoleChanged message)
	{
		areItemStylesDirty = true;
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
		areItemStylesDirty = true;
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
		foreach (ISettingRow row in rows)
		{
			row.Paint();
		}
		PaintTabs(GlobalStateManager.UINavigation);
		if (areItemStylesDirty)
		{
			StyleRadioButtonGroups();
		}
		AppearanceGroup[] array = groups;
		foreach (AppearanceGroup obj in array)
		{
			SelectRadioButton(obj, AppearanceUtils.GetShownItemId(obj.Subcategory));
		}
	}

	private void StyleRadioButtonGroups()
	{
		areItemStylesDirty = false;
		AppearanceGroup[] array = groups;
		foreach (AppearanceGroup appearanceGroup in array)
		{
			StyleRadioButtonGroup(appearanceGroup);
		}
	}

	private void PaintTabs(UINavigation navigation)
	{
		AppearanceGroup appearanceGroup = FindGroup(navigation.AppearanceSubcategory);
		subcategoryTabViews[appearanceGroup.Category].activeTab = appearanceGroup.Tab;
		categoryTabView.activeTab = categoryTabs[appearanceGroup.Category];
	}
}
