using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020002DD RID: 733
public static class ModReadinessCoordinator
{
	// Token: 0x060017F3 RID: 6131 RVA: 0x0003B1E4 File Offset: 0x000393E4
	public static void Initialize()
	{
		ModReadinessCoordinator.eventListener.Subscribe<SteamWorkshopItemAdded>(new Action<SteamWorkshopItemAdded>(ModReadinessCoordinator.OnSteamWorkshopItemAdded));
		ModReadinessCoordinator.eventListener.Subscribe<SteamWorkshopItemRemoved>(new Action<SteamWorkshopItemRemoved>(ModReadinessCoordinator.OnSteamWorkshopItemRemoved));
		ModReadinessCoordinator.eventListener.Subscribe<PluginEnableRequested>(new Action<PluginEnableRequested>(ModReadinessCoordinator.OnPluginEnableRequested));
		ModReadinessCoordinator.eventListener.Subscribe<PluginDisableRequested>(new Action<PluginDisableRequested>(ModReadinessCoordinator.OnPluginDisableRequested));
		ModReadinessCoordinator.eventListener.Subscribe<ModEnableRequested>(new Action<ModEnableRequested>(ModReadinessCoordinator.OnModEnableRequested));
		ModReadinessCoordinator.eventListener.Subscribe<ModDisableRequested>(new Action<ModDisableRequested>(ModReadinessCoordinator.OnModDisableRequested));
		ModReadinessCoordinator.eventListener.Subscribe<ModStateChanged>(new Action<ModStateChanged>(ModReadinessCoordinator.OnModStateChanged));
		ModReadinessCoordinator.eventListener.Subscribe<PluginStateChanged>(new Action<PluginStateChanged>(ModReadinessCoordinator.OnPluginStateChanged));
		ModReadinessCoordinator.eventListener.Subscribe<ConnectionStateChanged>(new Action<ConnectionStateChanged>(ModReadinessCoordinator.OnConnectionStateChanged));
		ModReadinessCoordinator.eventListener.Subscribe<ReconnectionModEnableRequested>(new Action<ReconnectionModEnableRequested>(ModReadinessCoordinator.OnReconnectionModEnableRequested));
		ModReadinessCoordinator.eventListener.Subscribe<ModStatusesRestoreRequested>(new Action<ModStatusesRestoreRequested>(ModReadinessCoordinator.OnModStatusesRestoreRequested));
		ModReadinessCoordinator.eventListener.Subscribe<ModForceEnableRequested>(new Action<ModForceEnableRequested>(ModReadinessCoordinator.OnModForceEnableRequested));
		ModReadinessCoordinator.eventListener.Subscribe<ServerStarted>(new Action<ServerStarted>(ModReadinessCoordinator.OnServerStarted));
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

	// Token: 0x060017F4 RID: 6132 RVA: 0x0003B360 File Offset: 0x00039560
	public static void Dispose()
	{
		ModReadinessCoordinator.eventListener.Dispose();
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x0003B36C File Offset: 0x0003956C
	private static void OnSteamWorkshopItemAdded(SteamWorkshopItemAdded message)
	{
		ModManager.AddMod(message.Item);
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x0003B37B File Offset: 0x0003957B
	private static void OnSteamWorkshopItemRemoved(SteamWorkshopItemRemoved message)
	{
		ModManager.RemoveMod(message.Item.Id);
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x0003B38F File Offset: 0x0003958F
	private static void OnPluginEnableRequested(PluginEnableRequested message)
	{
		ModManager.EnablePlugin(message.Plugin.Id);
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x0003B3A2 File Offset: 0x000395A2
	private static void OnPluginDisableRequested(PluginDisableRequested message)
	{
		ModManager.DisablePlugin(message.Plugin.Id);
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x0003B3B5 File Offset: 0x000395B5
	private static void OnModEnableRequested(ModEnableRequested message)
	{
		ModManager.EnableMod(message.Mod.Id);
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x0003B3C8 File Offset: 0x000395C8
	private static void OnModDisableRequested(ModDisableRequested message)
	{
		ModManager.DisableMod(message.Mod.Id);
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x0003B3DC File Offset: 0x000395DC
	private static void OnModStateChanged(ModStateChanged message)
	{
		Mod mod = message.Mod;
		BasePluginState newState = message.NewState;
		if (message.OldState.IsReady == newState.IsReady || !newState.IsReady)
		{
			return;
		}
		if (GlobalStateManager.ReconnectionState.IsPendingModId(mod.Id))
		{
			return;
		}
		ModManager.ApplyReadyStatus(mod);
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x0003B438 File Offset: 0x00039638
	private static void OnPluginStateChanged(PluginStateChanged message)
	{
		BasePluginState newState = message.NewState;
		if (message.OldState.IsReady != newState.IsReady && newState.IsReady)
		{
			ModManager.ApplyReadyStatus(message.Plugin);
		}
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x0003B47C File Offset: 0x0003967C
	private static void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		ConnectionState newConnectionState = message.NewConnectionState;
		if (message.OldConnectionState.Phase != newConnectionState.Phase && newConnectionState.Phase == ConnectionPhase.Disconnected)
		{
			ModManager.ApplyModSettings();
		}
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x0003B4BC File Offset: 0x000396BC
	private static void OnReconnectionModEnableRequested(ReconnectionModEnableRequested message)
	{
		Mod modById = ModManager.GetModById(message.ModId);
		if (modById != null)
		{
			modById.Enable(true);
		}
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x0003B4E1 File Offset: 0x000396E1
	private static void OnModStatusesRestoreRequested(ModStatusesRestoreRequested message)
	{
		ModManager.ApplyModSettings();
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x0003B4E8 File Offset: 0x000396E8
	private static void OnModForceEnableRequested(ModForceEnableRequested message)
	{
		ModManager.ForceEnable(message.ModId);
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x0003B4F6 File Offset: 0x000396F6
	private static void OnServerStarted(ServerStarted message)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		ModManager.LoadPlugins();
	}

	// Token: 0x040008F6 RID: 2294
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();
}
