using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class ModManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ModManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly List<Plugin> plugins = new List<Plugin>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly List<Mod> mods = new List<Mod>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static Dictionary<string, ModSettings> modSettings = new Dictionary<string, ModSettings>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		modSettings = new Dictionary<string, ModSettings>();
	}, "ModManager");

	public static IReadOnlyList<Plugin> Plugins => plugins;

	public static IReadOnlyList<Mod> Mods => mods;

	private static string pluginsDirectoryPath => Path.Combine(Path.GetFullPath("."), "Plugins");

	public static void Initialize()
	{
		ModReadinessCoordinator.Initialize();
	}

	public static void Dispose()
	{
		ModReadinessCoordinator.Dispose();
		RemoveAllModsAndPlugins();
	}

	private static void RemoveAllModsAndPlugins()
	{
		foreach (Mod item in mods.ToList())
		{
			RemoveMod(item.Id);
		}
		foreach (Plugin item2 in plugins.ToList())
		{
			RemovePlugin(item2.Id);
		}
	}

	public static void LoadModSettings()
	{
		ModsStatusMigration.Run();
		string text = SaveManager.GetString("modSettings", null);
		modSettings = new Dictionary<string, ModSettings>();
		if (string.IsNullOrEmpty(text))
		{
			SaveModSettings();
			return;
		}
		try
		{
			modSettings = JsonSerializer.Deserialize<Dictionary<string, ModSettings>>(text) ?? modSettings;
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to load mod settings, starting with every mod off: " + ex.Message);
			SaveModSettings();
		}
	}

	private static ModSettings GetModSettings(string id)
	{
		if (modSettings.TryGetValue(id, out var value))
		{
			return value;
		}
		return ModSettings.Default;
	}

	private static void SetModSettings(string id, ModSettings settings)
	{
		modSettings[id] = settings;
		SaveModSettings();
	}

	private static void SaveModSettings()
	{
		try
		{
			string value = JsonSerializer.Serialize(modSettings);
			SaveManager.SetString("modSettings", value);
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to save mod settings: " + ex.Message);
		}
	}

	public static void ApplyModSettings()
	{
		foreach (Mod mod in mods)
		{
			ApplyModSettings(mod);
		}
	}

	public static void ApplyReadyStatus(BasePlugin<BasePluginState> plugin)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			WarnIfIncompatible(plugin);
			plugin.Enable(force: true);
		}
		else
		{
			ApplyModSettings(plugin);
		}
	}

	private static void ApplyModSettings(BasePlugin<BasePluginState> plugin)
	{
		if (IsLoadAllowed(plugin))
		{
			plugin.Enable(force: true);
		}
		else
		{
			plugin.Disable();
		}
	}

	private static bool IsLoadAllowed(BasePlugin<BasePluginState> plugin)
	{
		ModSettings modSettings = GetModSettings(plugin.Id);
		if (!modSettings.IsEnabled)
		{
			return false;
		}
		if (!plugin.IsCompatible)
		{
			return modSettings.ForceEnabledVersion == ApplicationManager.Version;
		}
		return true;
	}

	public static void EnableMod(string id)
	{
		Mod modById = GetModById(id);
		if (modById != null)
		{
			Enable(modById);
		}
	}

	public static void DisableMod(string id)
	{
		Mod modById = GetModById(id);
		if (modById != null)
		{
			Disable(modById);
		}
	}

	public static void EnablePlugin(string id)
	{
		Plugin pluginById = GetPluginById(id);
		if (pluginById != null)
		{
			Enable(pluginById);
		}
	}

	public static void DisablePlugin(string id)
	{
		Plugin pluginById = GetPluginById(id);
		if (pluginById != null)
		{
			Disable(pluginById);
		}
	}

	public static void ForceEnable(string id)
	{
		BasePlugin<BasePluginState> basePlugin = GetModById(id);
		if (basePlugin == null)
		{
			basePlugin = GetPluginById(id);
		}
		if (basePlugin != null && basePlugin.Enable(force: true))
		{
			SetModSettings(basePlugin.Id, new ModSettings(IsEnabled: true, ApplicationManager.Version));
		}
	}

	private static void Enable(BasePlugin<BasePluginState> plugin)
	{
		if (plugin.Enable())
		{
			SetModSettings(plugin.Id, GetModSettings(plugin.Id)with
			{
				IsEnabled = true
			});
		}
	}

	private static void Disable(BasePlugin<BasePluginState> plugin)
	{
		if (plugin.Disable())
		{
			SetModSettings(plugin.Id, ModSettings.Default);
		}
	}

	private static void WarnIfIncompatible(BasePlugin<BasePluginState> plugin)
	{
		if (!plugin.IsCompatible)
		{
			Logger.Warning(string.Format("{0} has no {1}{2} directory, loading {3} instead", plugin.Id, "B", ApplicationManager.Version, plugin.ContentPath));
		}
	}

	public static void LoadPlugins()
	{
		Logger.Info("Loading plugins from " + pluginsDirectoryPath);
		if (!Directory.Exists(pluginsDirectoryPath))
		{
			Directory.CreateDirectory(pluginsDirectoryPath);
		}
		string[] directories = Directory.GetDirectories(pluginsDirectoryPath);
		foreach (string path in directories)
		{
			AddPlugin(Path.GetFileName(path), path);
		}
	}

	public static Plugin AddPlugin(string id, string path)
	{
		Logger.Info("Adding plugin " + id);
		if (GetPluginById(id) != null)
		{
			return null;
		}
		Plugin plugin = new Plugin(id, path);
		plugins.Add(plugin);
		EventManager.Trigger(new PluginAdded(plugin));
		plugin.Initialize();
		return plugin;
	}

	public static Plugin RemovePlugin(string id)
	{
		Logger.Info("Removing plugin " + id);
		Plugin pluginById = GetPluginById(id);
		if (pluginById == null)
		{
			return null;
		}
		plugins.Remove(pluginById);
		EventManager.Trigger(new PluginRemoved(pluginById));
		pluginById.Dispose();
		return pluginById;
	}

	public static Mod AddMod(SteamWorkshopItem item)
	{
		Logger.Info("Adding mod " + item.Id);
		if (GetModById(item.Id) != null)
		{
			return null;
		}
		Mod mod = new Mod(item);
		mods.Add(mod);
		EventManager.Trigger(new ModAdded(mod));
		mod.Initialize();
		return mod;
	}

	public static Mod RemoveMod(string id)
	{
		Logger.Info("Removing mod " + id);
		Mod modById = GetModById(id);
		if (modById == null)
		{
			return null;
		}
		mods.Remove(modById);
		EventManager.Trigger(new ModRemoved(modById));
		modById.Dispose();
		return modById;
	}

	private static Plugin GetPluginById(string id)
	{
		return plugins.Find((Plugin plugin) => plugin.Id == id);
	}

	public static Mod GetModById(string id)
	{
		return mods.Find((Mod mod) => mod.Id == id);
	}

	public static Plugin[] GetReadyPlugins()
	{
		return plugins.Where((Plugin plugin) => plugin.IsReady).ToArray();
	}

	public static Plugin[] GetEnabledPlugins()
	{
		return plugins.Where((Plugin plugin) => plugin.IsEnabled).ToArray();
	}

	public static Mod[] GetReadyMods()
	{
		return mods.Where((Mod mod) => mod.IsReady).ToArray();
	}

	public static Mod[] GetEnabledMods()
	{
		return mods.Where((Mod mod) => mod.IsEnabled).ToArray();
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		modSettings = new Dictionary<string, ModSettings>();
	}
}
