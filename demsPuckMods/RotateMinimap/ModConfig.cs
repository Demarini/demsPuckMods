using System.IO;
using Newtonsoft.Json;
using PuckShared;

namespace RotateMinimap
{
    public class ConfigData
    {
        private static ConfigData _instance;

        public static ConfigData Instance
        {
            get
            {
                if (_instance == null)
                    Load();
                return _instance;
            }
        }

        private static string ConfigPath => ModConfig.ConfigPath;

        public static void Load()
        {
            if (!File.Exists(ConfigPath))
            {
                // If missing, let ModConfig handle initialization
                ModConfig.Initialize();
            }
            try
            {
                _instance = JsonConvert.DeserializeObject<ConfigData>(File.ReadAllText(ConfigPath)) ?? new ConfigData();
            }
            catch
            {
                // If JSON is corrupted, reset to defaults
                _instance = new ConfigData();
                Save();
            }
        }

        public static void Save()
        {
            if (_instance == null)
                return;
            string json = JsonConvert.SerializeObject(_instance, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
        }

        public bool CenterOnPlayer { get; set; }
    }

    public static class ModConfig
    {
        public static string ConfigPath { get; private set; }

        public static void Initialize()
        {
            // Game dir comes from Application.dataPath (PuckPaths); walking "..\..\..\.." up from the DLL
            // stopped working once the mod lived in the workshop folder / B<version> subfolder.
            string configDir = PuckPaths.ConfigDir;
            if (!Directory.Exists(configDir))
                Directory.CreateDirectory(configDir);

            ConfigPath = Path.Combine(configDir, "RotateMinimapConfig.json");

            // Default config shipped with the mod, next to the DLL
            string defaultConfig = Path.Combine(PuckPaths.ModDir, "RotateMinimapConfig.json");
            if (!File.Exists(ConfigPath))
            {
                if (File.Exists(defaultConfig))
                    File.Copy(defaultConfig, ConfigPath);
                else
                    File.WriteAllText(ConfigPath, "{ \"centerOnPlayer\": true }");
            }
        }

        public static string LoadConfig()
        {
            if (!File.Exists(ConfigPath))
                Initialize();
            return File.ReadAllText(ConfigPath);
        }

        public static void SaveConfig(string json)
        {
            File.WriteAllText(ConfigPath, json);
        }
    }
}
