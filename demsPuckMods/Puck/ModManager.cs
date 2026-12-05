using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020002D9 RID: 729
public static class ModManager
{
	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x060017C6 RID: 6086 RVA: 0x0003AA1F File Offset: 0x00038C1F
	public static IReadOnlyList<Plugin> Plugins
	{
		get
		{
			return ModManager.plugins;
		}
	}

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x060017C7 RID: 6087 RVA: 0x0003AA26 File Offset: 0x00038C26
	public static IReadOnlyList<Mod> Mods
	{
		get
		{
			return ModManager.mods;
		}
	}

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x060017C8 RID: 6088 RVA: 0x0003AA2D File Offset: 0x00038C2D
	private static string pluginsDirectoryPath
	{
		get
		{
			return Path.Combine(Path.GetFullPath("."), "Plugins");
		}
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x0003AA43 File Offset: 0x00038C43
	public static void Initialize()
	{
		ModReadinessCoordinator.Initialize();
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x0003AA4A File Offset: 0x00038C4A
	public static void Dispose()
	{
		ModReadinessCoordinator.Dispose();
		ModManager.RemoveAllModsAndPlugins();
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x0003AA58 File Offset: 0x00038C58
	private static void RemoveAllModsAndPlugins()
	{
		foreach (Mod mod in ModManager.mods.ToList<Mod>())
		{
			ModManager.RemoveMod(mod.Id);
		}
		foreach (Plugin plugin in ModManager.plugins.ToList<Plugin>())
		{
			ModManager.RemovePlugin(plugin.Id);
		}
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x0003AAFC File Offset: 0x00038CFC
	public static void LoadModSettings()
	{
		ModsStatusMigration.Run();
		string @string = SaveManager.GetString("modSettings", null);
		ModManager.modSettings = new Dictionary<string, ModSettings>();
		if (string.IsNullOrEmpty(@string))
		{
			ModManager.SaveModSettings();
			return;
		}
		try
		{
			ModManager.modSettings = (JsonSerializer.Deserialize<Dictionary<string, ModSettings>>(@string, null) ?? ModManager.modSettings);
		}
		catch (Exception ex)
		{
			ModManager.Logger.Error("Failed to load mod settings, starting with every mod off: " + ex.Message);
			ModManager.SaveModSettings();
		}
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x0003AB7C File Offset: 0x00038D7C
	private static ModSettings GetModSettings(string id)
	{
		ModSettings result;
		if (ModManager.modSettings.TryGetValue(id, out result))
		{
			return result;
		}
		return ModSettings.Default;
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x0003AB9F File Offset: 0x00038D9F
	private static void SetModSettings(string id, ModSettings settings)
	{
		ModManager.modSettings[id] = settings;
		ModManager.SaveModSettings();
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x0003ABB4 File Offset: 0x00038DB4
	private static void SaveModSettings()
	{
		try
		{
			string value = JsonSerializer.Serialize<Dictionary<string, ModSettings>>(ModManager.modSettings, null);
			SaveManager.SetString("modSettings", value);
		}
		catch (Exception ex)
		{
			ModManager.Logger.Error("Failed to save mod settings: " + ex.Message);
		}
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x0003AC08 File Offset: 0x00038E08
	public static void ApplyModSettings()
	{
		foreach (Mod plugin in ModManager.mods)
		{
			ModManager.ApplyModSettings(plugin);
		}
	}

	// Token: 0x060017D1 RID: 6097 RVA: 0x0003AC58 File Offset: 0x00038E58
	public static void ApplyReadyStatus(BasePlugin<BasePluginState> plugin)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			ModManager.WarnIfIncompatible(plugin);
			plugin.Enable(true);
			return;
		}
		ModManager.ApplyModSettings(plugin);
	}

	// Token: 0x060017D2 RID: 6098 RVA: 0x0003AC76 File Offset: 0x00038E76
	private static void ApplyModSettings(BasePlugin<BasePluginState> plugin)
	{
		if (ModManager.IsLoadAllowed(plugin))
		{
			plugin.Enable(true);
			return;
		}
		plugin.Disable();
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x0003AC90 File Offset: 0x00038E90
	private static bool IsLoadAllowed(BasePlugin<BasePluginState> plugin)
	{
		ModSettings modSettings = ModManager.GetModSettings(plugin.Id);
		if (!modSettings.IsEnabled)
		{
			return false;
		}
		if (!plugin.IsCompatible)
		{
			ushort? forceEnabledVersion = modSettings.ForceEnabledVersion;
			int? num = (forceEnabledVersion != null) ? new int?((int)forceEnabledVersion.GetValueOrDefault()) : null;
			int version = (int)ApplicationManager.Version;
			return num.GetValueOrDefault() == version & num != null;
		}
		return true;
	}

	// Token: 0x060017D4 RID: 6100 RVA: 0x0003AD00 File Offset: 0x00038F00
	public static void EnableMod(string id)
	{
		Mod modById = ModManager.GetModById(id);
		if (modById != null)
		{
			ModManager.Enable(modById);
		}
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x0003AD20 File Offset: 0x00038F20
	public static void DisableMod(string id)
	{
		Mod modById = ModManager.GetModById(id);
		if (modById != null)
		{
			ModManager.Disable(modById);
		}
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x0003AD40 File Offset: 0x00038F40
	public static void EnablePlugin(string id)
	{
		Plugin pluginById = ModManager.GetPluginById(id);
		if (pluginById != null)
		{
			ModManager.Enable(pluginById);
		}
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x0003AD60 File Offset: 0x00038F60
	public static void DisablePlugin(string id)
	{
		Plugin pluginById = ModManager.GetPluginById(id);
		if (pluginById != null)
		{
			ModManager.Disable(pluginById);
		}
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x0003AD80 File Offset: 0x00038F80
	public static void ForceEnable(string id)
	{
		BasePlugin<BasePluginState> basePlugin = ModManager.GetModById(id);
		if (basePlugin == null)
		{
			basePlugin = ModManager.GetPluginById(id);
		}
		if (basePlugin != null && basePlugin.Enable(true))
		{
			ModManager.SetModSettings(basePlugin.Id, new ModSettings(true, new ushort?(ApplicationManager.Version)));
		}
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x0003ADC8 File Offset: 0x00038FC8
	private static void Enable(BasePlugin<BasePluginState> plugin)
	{
		if (plugin.Enable(false))
		{
			string id = plugin.Id;
			ModSettings settings = ModManager.GetModSettings(plugin.Id);
			settings.IsEnabled = true;
			ModManager.SetModSettings(id, settings);
		}
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x0003ADFE File Offset: 0x00038FFE
	private static void Disable(BasePlugin<BasePluginState> plugin)
	{
		if (plugin.Disable())
		{
			ModManager.SetModSettings(plugin.Id, ModSettings.Default);
		}
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x0003AE18 File Offset: 0x00039018
	private static void WarnIfIncompatible(BasePlugin<BasePluginState> plugin)
	{
		if (plugin.IsCompatible)
		{
			return;
		}
		ModManager.Logger.Warning(string.Format("{0} has no {1}{2} directory, loading {3} instead", new object[]
		{
			plugin.Id,
			"B",
			ApplicationManager.Version,
			plugin.ContentPath
		}));
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x0003AE70 File Offset: 0x00039070
	public static void LoadPlugins()
	{
		ModManager.Logger.Info("Loading plugins from " + ModManager.pluginsDirectoryPath);
		if (!Directory.Exists(ModManager.pluginsDirectoryPath))
		{
			Directory.CreateDirectory(ModManager.pluginsDirectoryPath);
		}
		foreach (string path in Directory.GetDirectories(ModManager.pluginsDirectoryPath))
		{
			ModManager.AddPlugin(Path.GetFileName(path), path);
		}
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x0003AED8 File Offset: 0x000390D8
	public static Plugin AddPlugin(string id, string path)
	{
		ModManager.Logger.Info("Adding plugin " + id);
		if (ModManager.GetPluginById(id) != null)
		{
			return null;
		}
		Plugin plugin = new Plugin(id, path);
		ModManager.plugins.Add(plugin);
		EventManager.Trigger<PluginAdded>(new PluginAdded(plugin));
		plugin.Initialize();
		return plugin;
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x0003AF2C File Offset: 0x0003912C
	public static Plugin RemovePlugin(string id)
	{
		ModManager.Logger.Info("Removing plugin " + id);
		Plugin pluginById = ModManager.GetPluginById(id);
		if (pluginById == null)
		{
			return null;
		}
		ModManager.plugins.Remove(pluginById);
		EventManager.Trigger<PluginRemoved>(new PluginRemoved(pluginById));
		pluginById.Dispose();
		return pluginById;
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x0003AF78 File Offset: 0x00039178
	public static Mod AddMod(SteamWorkshopItem item)
	{
		ModManager.Logger.Info("Adding mod " + item.Id);
		if (ModManager.GetModById(item.Id) != null)
		{
			return null;
		}
		Mod mod = new Mod(item);
		ModManager.mods.Add(mod);
		EventManager.Trigger<ModAdded>(new ModAdded(mod));
		mod.Initialize();
		return mod;
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x0003AFD4 File Offset: 0x000391D4
	public static Mod RemoveMod(string id)
	{
		ModManager.Logger.Info("Removing mod " + id);
		Mod modById = ModManager.GetModById(id);
		if (modById == null)
		{
			return null;
		}
		ModManager.mods.Remove(modById);
		EventManager.Trigger<ModRemoved>(new ModRemoved(modById));
		modById.Dispose();
		return modById;
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x0003B020 File Offset: 0x00039220
	private static Plugin GetPluginById(string id)
	{
		return ModManager.plugins.Find((Plugin plugin) => plugin.Id == id);
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x0003B050 File Offset: 0x00039250
	public static Mod GetModById(string id)
	{
		return ModManager.mods.Find((Mod mod) => mod.Id == id);
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x0003B080 File Offset: 0x00039280
	public static Plugin[] GetReadyPlugins()
	{
		return (from plugin in ModManager.plugins
		where plugin.IsReady
		select plugin).ToArray<Plugin>();
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x0003B0B0 File Offset: 0x000392B0
	public static Plugin[] GetEnabledPlugins()
	{
		return (from plugin in ModManager.plugins
		where plugin.IsEnabled
		select plugin).ToArray<Plugin>();
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x0003B0E0 File Offset: 0x000392E0
	public static Mod[] GetReadyMods()
	{
		return (from mod in ModManager.mods
		where mod.IsReady
		select mod).ToArray<Mod>();
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x0003B110 File Offset: 0x00039310
	public static Mod[] GetEnabledMods()
	{
		return (from mod in ModManager.mods
		where mod.IsEnabled
		select mod).ToArray<Mod>();
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x0003B140 File Offset: 0x00039340
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		ModManager.modSettings = new Dictionary<string, ModSettings>();
	}

	// Token: 0x040008EA RID: 2282
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ModManager");

	// Token: 0x040008EB RID: 2283
	[NoAutoStaticsCleanup]
	private static readonly List<Plugin> plugins = new List<Plugin>();

	// Token: 0x040008EC RID: 2284
	[NoAutoStaticsCleanup]
	private static readonly List<Mod> mods = new List<Mod>();

	// Token: 0x040008ED RID: 2285
	[AutoStaticsCleanup]
	private static Dictionary<string, ModSettings> modSettings = new Dictionary<string, ModSettings>();

	// Token: 0x040008EE RID: 2286
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(ModManager.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "ModManager");
}
