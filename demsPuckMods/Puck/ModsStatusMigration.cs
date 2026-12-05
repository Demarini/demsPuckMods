using System;
using System.Collections.Generic;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020002F4 RID: 756
public static class ModsStatusMigration
{
	// Token: 0x060018F2 RID: 6386 RVA: 0x0003CACC File Offset: 0x0003ACCC
	public static void Run()
	{
		if (!string.IsNullOrEmpty(SaveManager.GetString("modSettings", null)))
		{
			return;
		}
		string @string = SaveManager.GetString("modsStatus", null);
		if (string.IsNullOrEmpty(@string))
		{
			return;
		}
		try
		{
			Dictionary<string, bool> dictionary = JsonSerializer.Deserialize<Dictionary<string, bool>>(@string, null);
			Dictionary<string, ModSettings> dictionary2 = new Dictionary<string, ModSettings>();
			foreach (KeyValuePair<string, bool> keyValuePair in dictionary)
			{
				dictionary2[keyValuePair.Key] = new ModSettings(keyValuePair.Value, null);
			}
			SaveManager.SetString("modSettings", JsonSerializer.Serialize<Dictionary<string, ModSettings>>(dictionary2, null));
			ModsStatusMigration.Logger.Info(string.Format("Migrated {0} mods status entries to mod settings", dictionary2.Count));
		}
		catch (Exception ex)
		{
			ModsStatusMigration.Logger.Warning("Failed to migrate mods status: " + ex.Message);
		}
	}

	// Token: 0x04000917 RID: 2327
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ModsStatusMigration");
}
