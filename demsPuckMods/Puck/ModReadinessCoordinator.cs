using Unity.Scripting.LifecycleManagement;

public static class ModReadinessCoordinator
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	public static void Initialize()
	{
		eventListener.Subscribe<SteamWorkshopItemAdded>(OnSteamWorkshopItemAdded);
		eventListener.Subscribe<SteamWorkshopItemRemoved>(OnSteamWorkshopItemRemoved);
		eventListener.Subscribe<PluginEnableRequested>(OnPluginEnableRequested);
		eventListener.Subscribe<PluginDisableRequested>(OnPluginDisableRequested);
		eventListener.Subscribe<ModEnableRequested>(OnModEnableRequested);
		eventListener.Subscribe<ModDisableRequested>(OnModDisableRequested);
		eventListener.Subscribe<ModStateChanged>(OnModStateChanged);
		eventListener.Subscribe<PluginStateChanged>(OnPluginStateChanged);
		eventListener.Subscribe<ConnectionStateChanged>(OnConnectionStateChanged);
		eventListener.Subscribe<ReconnectionModEnableRequested>(OnReconnectionModEnableRequested);
		eventListener.Subscribe<ModStatusesRestoreRequested>(OnModStatusesRestoreRequested);
		eventListener.Subscribe<ModForceEnableRequested>(OnModForceEnableRequested);
		eventListener.Subscribe<ServerStarted>(OnServerStarted);
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			ModManager.LoadModSettings();
			ModManager.LoadPlugins();
		}
		foreach (SteamWorkshopItem item in SteamWorkshopManager.Items)
		{
			ModManager.AddMod(item);
		}
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void OnSteamWorkshopItemAdded(SteamWorkshopItemAdded message)
	{
		ModManager.AddMod(message.Item);
	}

	private static void OnSteamWorkshopItemRemoved(SteamWorkshopItemRemoved message)
	{
		ModManager.RemoveMod(message.Item.Id);
	}

	private static void OnPluginEnableRequested(PluginEnableRequested message)
	{
		ModManager.EnablePlugin(message.Plugin.Id);
	}

	private static void OnPluginDisableRequested(PluginDisableRequested message)
	{
		ModManager.DisablePlugin(message.Plugin.Id);
	}

	private static void OnModEnableRequested(ModEnableRequested message)
	{
		ModManager.EnableMod(message.Mod.Id);
	}

	private static void OnModDisableRequested(ModDisableRequested message)
	{
		ModManager.DisableMod(message.Mod.Id);
	}

	private static void OnModStateChanged(ModStateChanged message)
	{
		Mod mod = message.Mod;
		BasePluginState newState = message.NewState;
		if (message.OldState.IsReady != newState.IsReady && newState.IsReady && !GlobalStateManager.ReconnectionState.IsPendingModId(mod.Id))
		{
			ModManager.ApplyReadyStatus(mod);
		}
	}

	private static void OnPluginStateChanged(PluginStateChanged message)
	{
		BasePluginState newState = message.NewState;
		if (message.OldState.IsReady != newState.IsReady && newState.IsReady)
		{
			ModManager.ApplyReadyStatus(message.Plugin);
		}
	}

	private static void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		ConnectionState newConnectionState = message.NewConnectionState;
		if (message.OldConnectionState.Phase != newConnectionState.Phase && newConnectionState.Phase == ConnectionPhase.Disconnected)
		{
			ModManager.ApplyModSettings();
		}
	}

	private static void OnReconnectionModEnableRequested(ReconnectionModEnableRequested message)
	{
		ModManager.GetModById(message.ModId)?.Enable(force: true);
	}

	private static void OnModStatusesRestoreRequested(ModStatusesRestoreRequested message)
	{
		ModManager.ApplyModSettings();
	}

	private static void OnModForceEnableRequested(ModForceEnableRequested message)
	{
		ModManager.ForceEnable(message.ModId);
	}

	private static void OnServerStarted(ServerStarted message)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			ModManager.LoadPlugins();
		}
	}
}
