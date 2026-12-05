using MOTD.Singletons;
using Newtonsoft.Json;
using PuckShared;
using System;
using System.IO;
using UnityEngine;

namespace MOTD.Config
{
    public static class MOTDConfig
    {
        public static string ConfigPath { get; private set; } // <mod root>/MOTDConfig.local.json
        public static string ModDir { get; private set; }     // directory containing this mod's DLL (B<version> folder)
        public static string ModRootDir { get; private set; } // plugin / workshop item folder above the version folders

        private const string PrimaryName = "MOTDConfig.json";       // shipped with the mod, overwritten on every update
        private const string LocalName = "MOTDConfig.local.json";   // admin's persistent copy (we use this)
        private const string BundledMotdName = "MOTD.json";         // bundled default MOTD content

        // Resolves the MOTD.json path the server should send. Prefers the admin-configured
        // JsonFileLocation; falls back to the bundled MOTD.json next to the DLL so the mod
        // works out of the box on a fresh install.
        public static string ResolveMotdJsonPath()
        {
            try
            {
                var configured = ConfigData.Instance?.JsonFileLocation;
                if (!string.IsNullOrEmpty(configured) && File.Exists(configured))
                    return configured;

                if (!string.IsNullOrEmpty(ModDir))
                {
                    string bundled = Path.Combine(ModDir, BundledMotdName);
                    if (File.Exists(bundled)) return bundled;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[MOTD] ResolveMotdJsonPath error: {ex.Message}");
            }
            return null;
        }

        public static void Initialize()
        {
            try
            {
                ModDir = PuckPaths.ModDir;
                ModRootDir = PuckPaths.ModRootDir;
                Debug.Log($"[MOTD] Mod dir: {ModDir}");
                Debug.Log($"[MOTD] Mod root: {ModRootDir}");

                string primaryInMod = Path.Combine(ModDir, PrimaryName);

                // The local override lives in the mod root (workshop item folder), above the
                // B<version> folders, so it survives both workshop updates and game updates.
                // RootFile() migrates a copy an older build left next to the DLL.
                ConfigPath = PuckPaths.RootFile(LocalName);
                Debug.Log($"[MOTD] Effective ConfigPath (local): {ConfigPath}");

                // One-time seed: if local missing, copy from the shipped file if present; else write defaults.
                if (!File.Exists(ConfigPath))
                {
                    if (File.Exists(primaryInMod))
                    {
                        Debug.Log("[MOTD] Seeding local config from shipped MOTDConfig.json.");
                        File.Copy(primaryInMod, ConfigPath, overwrite: false);
                    }
                    else
                    {
                        Debug.LogWarning("[MOTD] No MOTDConfig.json next to DLL; writing defaults to local config.");
                        var defaultJson = JsonConvert.SerializeObject(new ConfigData(), Formatting.Indented);
                        File.WriteAllText(ConfigPath, defaultJson); // writes only; never creates directories
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MOTD] Error during ModConfig.Initialize: {ex}");
                ConfigPath = string.Empty; // signal to skip file I/O
            }
        }
    }
}
