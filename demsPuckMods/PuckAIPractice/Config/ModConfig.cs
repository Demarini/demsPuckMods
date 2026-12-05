using Newtonsoft.Json;
using PuckShared;
using System;
using System.IO;
using UnityEngine;
using PuckAIPractice.Singletons;

namespace PuckAIPractice.Config
{
    public static class ModConfig
    {
        public static string ConfigPath { get; private set; }

        public static void Initialize()
        {
            try
            {
                // Game dir via Application.dataPath (PuckPaths). The old "..\..\..\.." walk from the DLL
                // created literal backslash directories on Linux servers and breaks again now that the DLL
                // lives in <mod>/B1551/ (Plugins or workshop alike).
                string configDir = PuckPaths.ConfigDir;
                Debug.Log($"[PuckAIPractice] Mod dir: {PuckPaths.ModDir}");
                Debug.Log($"[PuckAIPractice] Config dir: {configDir}");
                if (!Directory.Exists(configDir))
                {
                    Debug.Log("[PuckAIPractice] Creating config directory...");
                    Directory.CreateDirectory(configDir);
                }

                ConfigPath = Path.Combine(configDir, "PuckAIPracticeConfig.json");
                Debug.Log($"[PuckAIPractice] Final ConfigPath: {ConfigPath}");

                string defaultConfig = Path.Combine(PuckPaths.ModDir, "PuckAIPracticeConfig.json");
                Debug.Log($"[PuckAIPractice] Looking for default config at: {defaultConfig}");
                if (!File.Exists(ConfigPath))
                {
                    if (File.Exists(defaultConfig))
                    {
                        Debug.Log("[PuckAIPractice] Copying default config to game config folder...");
                        File.Copy(defaultConfig, ConfigPath);
                    }
                    else
                    {
                        Debug.LogWarning("[PuckAIPractice] No default config found, generating new one...");
                        var defaultJson = JsonConvert.SerializeObject(new ConfigData(), Formatting.Indented);
                        File.WriteAllText(ConfigPath, defaultJson);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[PuckAIPractice] Error during ModConfig.Initialize: {ex}");
            }
        }
    }
}
