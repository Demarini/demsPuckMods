using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace BanIdiots.Config
{
    /// <summary>
    /// Resolves every path the mod reads or writes, all of them next to the DLL.
    ///
    /// Shipped defaults (BanIdiotsConfig.json / BanIdiotsWords.json) come down with the
    /// workshop item and get overwritten on every update. We seed a ".local.json" copy
    /// once and read only that, so live server tuning survives a workshop update.
    /// State files (strikes, temp bans) have no shipped counterpart and are created empty.
    /// </summary>
    public static class ModPaths
    {
        public const string LogPrefix = "[BanIdiots]";

        public static string ModDir { get; private set; }
        public static string ConfigPath { get; private set; }
        public static string WordsPath { get; private set; }
        public static string StrikesPath { get; private set; }
        public static string TempBansPath { get; private set; }
        public static string BanRecordsPath { get; private set; }
        public static string ActionLogPath { get; private set; }

        public static bool IsInitialized => !string.IsNullOrEmpty(ModDir);

        /// <summary>
        /// Which server instance this is, for stamping ban records. Derived from the install
        /// layout - "/srv/puck/server1/Plugins/BanIdiots" yields "server1" - since that is
        /// the directory the launcher already keys everything else off.
        /// </summary>
        public static string ServerName { get; private set; } = "unknown";

        public static void Initialize()
        {
            try
            {
                string assemblyPath = Assembly.GetExecutingAssembly().Location;
                ModDir = Path.GetDirectoryName(assemblyPath) ?? ".";
                ServerName = DeriveServerName(ModDir);
                Debug.Log($"{LogPrefix} Mod dir: {ModDir} (server: {ServerName})");

                ConfigPath = SeedLocal("BanIdiotsConfig.json", "BanIdiotsConfig.local.json");
                WordsPath = SeedLocal("BanIdiotsWords.json", "BanIdiotsWords.local.json");
                StrikesPath = Path.Combine(ModDir, "BanIdiotsStrikes.json");
                TempBansPath = Path.Combine(ModDir, "BanIdiotsTempBans.json");
                BanRecordsPath = Path.Combine(ModDir, "BanIdiotsBanRecords.json");
                ActionLogPath = Path.Combine(ModDir, "BanIdiotsActions.log");
            }
            catch (Exception ex)
            {
                // Signal to every caller that file I/O is off the table. The mod then runs
                // on in-memory defaults rather than dying, but the failure is never silent.
                ModDir = string.Empty;
                ConfigPath = string.Empty;
                WordsPath = string.Empty;
                StrikesPath = string.Empty;
                TempBansPath = string.Empty;
                BanRecordsPath = string.Empty;
                ActionLogPath = string.Empty;
                Debug.LogError($"{LogPrefix} ModPaths.Initialize failed, running on in-memory defaults: {ex}");
            }
        }

        /// <summary>
        /// Walks up from the mod folder past "Plugins" to the server install directory and
        /// uses its name. Falls back to the folder name if the layout is not what we expect.
        /// </summary>
        private static string DeriveServerName(string modDir)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(modDir);

                // <server>/Plugins/BanIdiots -> up two levels
                if (dir.Parent != null &&
                    string.Equals(dir.Parent.Name, "Plugins", StringComparison.OrdinalIgnoreCase) &&
                    dir.Parent.Parent != null)
                {
                    return dir.Parent.Parent.Name;
                }

                return dir.Name;
            }
            catch
            {
                return "unknown";
            }
        }

        /// <summary>
        /// Returns the path to the .local copy, creating it from the shipped file on first run.
        /// If neither exists the caller is expected to write its own defaults there.
        /// </summary>
        private static string SeedLocal(string shippedName, string localName)
        {
            string shipped = Path.Combine(ModDir, shippedName);
            string local = Path.Combine(ModDir, localName);

            if (!File.Exists(local) && File.Exists(shipped))
            {
                File.Copy(shipped, local, overwrite: false);
                Debug.Log($"{LogPrefix} Seeded {localName} from {shippedName}.");
            }

            return local;
        }

        /// <summary>
        /// Repoints the three state files at a directory shared by every server on the box.
        /// Called after the config loads, since the config itself always lives beside the DLL.
        /// The action log stays local - it is a per-server narrative, not shared state.
        /// </summary>
        public static void ApplySharedState(string sharedPath)
        {
            if (string.IsNullOrEmpty(sharedPath)) return;

            try
            {
                if (!Directory.Exists(sharedPath))
                {
                    Directory.CreateDirectory(sharedPath);
                    Debug.Log($"{LogPrefix} Created shared state directory {sharedPath}.");
                }

                StrikesPath = Path.Combine(sharedPath, "BanIdiotsStrikes.json");
                TempBansPath = Path.Combine(sharedPath, "BanIdiotsTempBans.json");
                BanRecordsPath = Path.Combine(sharedPath, "BanIdiotsBanRecords.json");

                Debug.Log($"{LogPrefix} Sharing strikes, temp bans and ban records from {sharedPath}.");
            }
            catch (Exception ex)
            {
                // Keep the per-server paths rather than dying. Escalation stops aggregating
                // across servers, which is a degradation, not an outage.
                Debug.LogError($"{LogPrefix} Could not use shared state path '{sharedPath}', falling back to per-server files: {ex}");
            }
        }

        /// <summary>Appends one line to the action log. Never throws; logging must not block a ban.</summary>
        public static void AppendActionLog(string line)
        {
            if (string.IsNullOrEmpty(ActionLogPath)) return;

            try
            {
                File.AppendAllText(ActionLogPath, $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}Z] {line}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{LogPrefix} Failed to write action log: {ex}");
            }
        }
    }
}
