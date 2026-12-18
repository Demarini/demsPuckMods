using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIMods : UIView
{
	[Header("References")]
	[SerializeField]
	private VisualTreeAsset modAsset;

	[SerializeField]
	private StyleBackground defaultPreviewTexture;

	private Window mods;

	private ScrollView modsScrollView;

	private VisualElement modsList;

	private VisualElement noMods;

	private Button findModsButton;

	private Button refreshButton;

	private KeyedElementList<Plugin> pluginRows;

	private KeyedElementList<Mod> modRows;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Mods;

	protected override UITransition ShowTransition => FadeTransition.Window;

	public override bool DimsScene => true;

	protected override void Initialize()
	{
		mods = base.View.Q<Window>("Mods");
		modsScrollView = mods.Query<ScrollView>("ScrollView");
		modsList = modsScrollView.Query<VisualElement>("ModsList");
		noMods = mods.Query<VisualElement>("NoMods");
		mods.CloseClicked += OnClickClose;
		findModsButton = mods.Query<Button>("FindModsButton");
		findModsButton.clicked += OnClickFindMods;
		refreshButton = mods.Query<Button>("RefreshButton");
		refreshButton.clicked += OnClickRefresh;
		pluginRows = new KeyedElementList<Plugin>(modsList, CreatePluginRow, UpdatePluginRow);
		modRows = new KeyedElementList<Mod>(modsList, CreateModRow, UpdateModRow);
	}

	protected override void Render()
	{
		pluginRows.Reconcile(ModManager.Plugins);
		modRows.Reconcile(ModManager.Mods);
		UpdateNoMods();
	}

	private VisualElement CreatePluginRow(Plugin plugin)
	{
		TemplateContainer templateContainer = modAsset.Instantiate();
		templateContainer.Q<UI.Mod>().ToggleChanged += delegate(bool isEnabled)
		{
			OnPluginToggleChanged(plugin, isEnabled);
		};
		return templateContainer;
	}

	private void UpdatePluginRow(Plugin plugin, VisualElement row)
	{
		UI.Mod mod = row.Q<UI.Mod>();
		mod.Description = string.Empty;
		mod.PreviewTexture = defaultPreviewTexture;
		mod.HasFiles = true;
		mod.IsCompatible = plugin.IsCompatible;
		mod.CanToggle = plugin.HasAssembly;
		mod.IsEnabled = plugin.IsEnabled || plugin.HasEnableFailed;
		mod.EnableError = plugin.EnableError;
		ModPreview modPreview = row.Q<ModPreview>();
		modPreview.IsLinkEnabled = false;
		modPreview.LinkText = plugin.Id;
		modPreview.IsStatisticsVisible = false;
	}

	private VisualElement CreateModRow(Mod mod)
	{
		TemplateContainer templateContainer = modAsset.Instantiate();
		UI.Mod mod2 = templateContainer.Q<UI.Mod>();
		mod2.ToggleChanged += delegate(bool isEnabled)
		{
			OnModToggleChanged(mod, isEnabled);
		};
		mod2.LinkClicked += delegate
		{
			OnModPreviewLinkClicked(mod);
		};
		return templateContainer;
	}

	private void UpdateModRow(Mod mod, VisualElement row)
	{
		UI.Mod mod2 = row.Q<UI.Mod>();
		mod2.Description = mod.SteamWorkshopItem?.Details?.Description ?? string.Empty;
		Texture2D texture2D = mod.SteamWorkshopItem?.Details?.PreviewTexture;
		mod2.PreviewTexture = (((object)texture2D != null) ? ((StyleBackground)texture2D) : defaultPreviewTexture);
		mod2.HasFiles = mod.HasLocalFiles;
		mod2.IsCompatible = mod.IsCompatible;
		mod2.CanToggle = mod.HasAssembly;
		mod2.IsEnabled = mod.IsEnabled || mod.HasEnableFailed;
		mod2.EnableError = mod.EnableError;
		ModPreview modPreview = row.Q<ModPreview>();
		modPreview.LinkText = mod.SteamWorkshopItem?.Details?.Title ?? mod.Id;
		modPreview.IsStatisticsVisible = mod.SteamWorkshopItem?.Details != null;
		modPreview.Subscriptions = (mod.SteamWorkshopItem?.Details?.Subscriptions).GetValueOrDefault();
		modPreview.Upvotes = (mod.SteamWorkshopItem?.Details?.Upvotes).GetValueOrDefault();
		modPreview.Downvotes = (mod.SteamWorkshopItem?.Details?.Downvotes).GetValueOrDefault();
	}

	private void UpdateNoMods()
	{
		bool flag = modRows.Count > 0 || pluginRows.Count > 0;
		UIUtils.SetShown(modsScrollView, flag);
		UIUtils.SetShown(noMods, !flag);
	}

	private void OnClickClose()
	{
		EventManager.Trigger<ModsClickClose>();
	}

	private void OnClickFindMods()
	{
		EventManager.Trigger<WorkshopOpenRequested>();
	}

	private void OnClickRefresh()
	{
		EventManager.Trigger<ModsRefreshRequested>();
	}

	private void OnModToggleChanged(Mod mod, bool value)
	{
		if (value)
		{
			EventManager.Trigger(new ModEnableRequested(mod));
		}
		else
		{
			EventManager.Trigger(new ModDisableRequested(mod));
		}
	}

	private void OnModPreviewLinkClicked(Mod mod)
	{
		EventManager.Trigger(new WorkshopItemPageOpenRequested(mod.Id));
	}

	private void OnPluginToggleChanged(Plugin plugin, bool value)
	{
		if (value)
		{
			EventManager.Trigger(new PluginEnableRequested(plugin));
		}
		else
		{
			EventManager.Trigger(new PluginDisableRequested(plugin));
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<PluginAdded>(OnPluginAdded);
		Subscribe<PluginStateChanged>(OnPluginStateChanged);
		Subscribe<PluginEnableBlocked>(OnPluginEnableBlocked);
		Subscribe<PluginEnableFailed>(OnPluginEnableFailed);
		Subscribe<PluginDisableFailed>(OnPluginDisableFailed);
		Subscribe<PluginRemoved>(OnPluginRemoved);
		Subscribe<ModAdded>(OnModAdded);
		Subscribe<ModStateChanged>(OnModStateChanged);
		Subscribe<ModSteamWorkshopItemStateChanged>(OnModSteamWorkshopItemStateChanged);
		Subscribe<ModSteamWorkshopItemDetailsStateChanged>(OnModSteamWorkshopItemDetailsStateChanged);
		Subscribe<ModEnableBlocked>(OnModEnableBlocked);
		Subscribe<ModEnableFailed>(OnModEnableFailed);
		Subscribe<ModDisableFailed>(OnModDisableFailed);
		Subscribe<ModRemoved>(OnModRemoved);
	}

	private void OnPluginAdded(PluginAdded message)
	{
		MarkDirty();
	}

	private void OnPluginStateChanged(PluginStateChanged message)
	{
		MarkDirty();
	}

	private void OnPluginEnableBlocked(PluginEnableBlocked message)
	{
		MarkDirty();
	}

	private void OnPluginEnableFailed(PluginEnableFailed message)
	{
		MarkDirty();
	}

	private void OnPluginDisableFailed(PluginDisableFailed message)
	{
		MarkDirty();
	}

	private void OnPluginRemoved(PluginRemoved message)
	{
		MarkDirty();
	}

	private void OnModAdded(ModAdded message)
	{
		MarkDirty();
	}

	private void OnModStateChanged(ModStateChanged message)
	{
		MarkDirty();
	}

	private void OnModSteamWorkshopItemStateChanged(ModSteamWorkshopItemStateChanged message)
	{
		MarkDirty();
	}

	private void OnModSteamWorkshopItemDetailsStateChanged(ModSteamWorkshopItemDetailsStateChanged message)
	{
		MarkDirty();
	}

	private void OnModEnableBlocked(ModEnableBlocked message)
	{
		MarkDirty();
	}

	private void OnModEnableFailed(ModEnableFailed message)
	{
		MarkDirty();
	}

	private void OnModDisableFailed(ModDisableFailed message)
	{
		MarkDirty();
	}

	private void OnModRemoved(ModRemoved message)
	{
		MarkDirty();
	}
}
