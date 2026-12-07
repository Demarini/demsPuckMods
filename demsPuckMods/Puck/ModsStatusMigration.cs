using System;
using System.Collections.Generic;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;

public static class ModsStatusMigration
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ModsStatusMigration");

	public static void Run()
	{
		if (!string.IsNullOrEmpty(SaveManager.GetString("modSettings", null)))
		{
			return;
		}
		string text = SaveManager.GetString("modsStatus", null);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			Dictionary<string, bool>? dictionary = JsonSerializer.Deserialize<Dictionary<string, bool>>(text);
			Dictionary<string, ModSettings> dictionary2 = new Dictionary<string, ModSettings>();
			foreach (KeyValuePair<string, bool> item in dictionary)
			{
				dictionary2[item.Key] = new ModSettings(item.Value, null);
			}
			SaveManager.SetString("modSettings", JsonSerializer.Serialize(dictionary2));
			Logger.Info($"Migrated {dictionary2.Count} mods status entries to mod settings");
		}
		catch (Exception ex)
		{
			Logger.Warning("Failed to migrate mods status: " + ex.Message);
		}
	}
}
