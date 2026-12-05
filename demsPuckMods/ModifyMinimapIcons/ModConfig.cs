using UnityEngine;
using System.IO;
using Newtonsoft.Json;
using PuckShared;

namespace ModifyMinimapIcons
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
                // If missing, initialize (will copy from defaults)
                ModConfig.Initialize();
            }
            try
            {
                _instance = new ConfigData();
                JsonConvert.PopulateObject(File.ReadAllText(ConfigPath), _instance);
                if (_instance.puckScale == .99f)
                {
                    _instance.puckScale = 1f;
                    Save();
                }
                Debug.Log($"[Config] Loaded config successfully from: {ConfigPath}");
            }
            catch
            {
                Debug.LogWarning($"[Config] Config at {ConfigPath} is corrupted. Resetting to defaults.");
                _instance = new ConfigData();
                Save();
            }
        }

        public static void Save()
        {
            if (_instance == null)
                return;
            string json = JsonConvert.SerializeObject(_instance, Formatting.Indented);
            Debug.Log($"[Config] Saving config to: {ConfigPath}");
            File.WriteAllText(ConfigPath, json);
        }

        // --- Config Properties (matches JSON) ---
        public bool usePlayerColor { get; set; } = true;
        public string playerColor { get; set; } = "#FF00FF";
        public bool useTeamColor { get; set; } = false;
        public string teamColor { get; set; } = "#0000FF";
        public bool useOpponentColor { get; set; } = false;
        public string opponentColor { get; set; } = "#FF0000";
        // Fallback colors for spectators or invalid configs
        public string redTeamColor { get; set; } = "#FF0000";
        public string blueTeamColor { get; set; } = "#0000FF";
        public float playerScalingFactor { get; set; } = 1.25f;
        public float teamScalingFactor { get; set; } = 1.0f;
        public float opponentScalingFactor { get; set; } = 1.0f;
        public bool scaleWithMinimap { get; set; } = true;
        public bool pulsePlayerIcon { get; set; } = true;
        public float playerPulseSpeed { get; set; } = 4.0f;
        public float playerPulseStrength { get; set; } = 0.2f;
        public bool pulseTeamIcon { get; set; } = false;
        public float teamPulseSpeed { get; set; } = 4.0f;
        public float teamPulseStrength { get; set; } = 0.2f;
        public bool pulseOpponentIcon { get; set; } = false;
        public float opponentPulseSpeed { get; set; } = 4.0f;
        public float opponentPulseStrength { get; set; } = 0.2f;
        public float puckScale { get; set; } = 0.99f;
        public string puckColor { get; set; } = "#000000";

        /// <summary>Converts a hex string (e.g., "#FF00FF") to a Unity Color. Returns white if parsing fails.</summary>
        public static Color HexToColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var color))
                return color;
            Debug.LogWarning($"[Config] Failed to parse color from hex: {hex}. Defaulting to white.");
            return Color.white;
        }
    }

    public static class ModConfig
    {
        public static string ConfigPath { get; private set; }

        public static void Initialize()
        {
            // Game dir comes from Application.dataPath (PuckPaths), which holds for Plugins/, the
            // workshop folder and the B<version> subfolder alike. The shipped default sits next to the DLL.
            string shippedConfig = Path.Combine(PuckPaths.ModDir, "ModifyMinimapIconsConfig.json");
            string configDir = PuckPaths.ConfigDir;
            if (!Directory.Exists(configDir))
            {
                Debug.Log($"[Config] Creating config directory: {configDir}");
                Directory.CreateDirectory(configDir);
            }

            ConfigPath = Path.Combine(configDir, "ModifyMinimapIconsConfig.json");
            Debug.Log($"[Config] Mod folder: {PuckPaths.ModDir}");
            Debug.Log($"[Config] Shipped config: {shippedConfig} (exists: {File.Exists(shippedConfig)})");
            Debug.Log($"[Config] Target config path: {ConfigPath}");

            if (!File.Exists(ConfigPath))
            {
                if (File.Exists(shippedConfig))
                {
                    Debug.Log("[Config] Copying shipped config to Puck/config...");
                    File.Copy(shippedConfig, ConfigPath);
                }
                else
                {
                    Debug.LogWarning("[Config] No default config found. Creating a new default config.");
                    File.WriteAllText(ConfigPath, JsonConvert.SerializeObject(new ConfigData(), Formatting.Indented));
                }
            }
            else
            {
                Debug.Log("[Config] Config already exists in Puck/config. Not overwriting.");
            }
        }

        public static string LoadConfig()
        {
            if (!File.Exists(ConfigPath))
                Initialize();
            Debug.Log($"[Config] Loading config from: {ConfigPath}");
            return File.ReadAllText(ConfigPath);
        }

        public static void SaveConfig(string json)
        {
            Debug.Log($"[Config] Saving config to: {ConfigPath}");
            File.WriteAllText(ConfigPath, json);
        }
    }
}
