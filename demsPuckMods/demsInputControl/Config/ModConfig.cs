using System;
using System.IO;
using Newtonsoft.Json;
using PuckShared;
using UnityEngine;
using demsInputControl.Singletons;

namespace demsInputControl.Config
{
    public static class InputControlModConfig
    {
        public static string ConfigPath { get; private set; }

        public static void Initialize()
        {
            try
            {
                // Game dir via Application.dataPath; walking "..\..\..\.." up from the DLL broke as soon as
                // the mod moved from Plugins/ to the workshop folder (and again with the B<version> folder).
                string configDir = PuckPaths.ConfigDir;
                Debug.Log($"[InputControl] Mod dir: {PuckPaths.ModDir}");
                Debug.Log($"[InputControl] Config dir: {configDir}");
                if (!Directory.Exists(configDir))
                {
                    Debug.Log("[InputControl] Creating config directory...");
                    Directory.CreateDirectory(configDir);
                }

                ConfigPath = Path.Combine(configDir, "InputControlConfig.json");
                Debug.Log($"[InputControl] Final ConfigPath: {ConfigPath}");

                string defaultConfig = Path.Combine(PuckPaths.ModDir, "InputControlConfig.json");
                if (!File.Exists(ConfigPath))
                {
                    if (File.Exists(defaultConfig))
                    {
                        Debug.Log("[InputControl] Copying default config to game config folder...");
                        File.Copy(defaultConfig, ConfigPath);
                    }
                    else
                    {
                        Debug.LogWarning("[InputControl] No default config found, generating new one...");
                        var defaultJson = JsonConvert.SerializeObject(new ConfigData(), Formatting.Indented);
                        File.WriteAllText(ConfigPath, defaultJson);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[InputControl] Error during InputControlModConfig.Initialize: {ex}");
            }
        }
    }
}
