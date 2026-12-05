using System;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PuckShared
{
    /// <summary>
    /// Path helpers that hold for both deployment shapes:
    ///   dev test:  &lt;game&gt;/Plugins/&lt;Mod&gt;/B1551/&lt;Mod&gt;.dll
    ///   workshop:  &lt;SteamLibrary&gt;/steamapps/workshop/content/2994020/&lt;id&gt;/B1551/&lt;Mod&gt;.dll
    /// Never walk a fixed number of levels up from the DLL to find the game: use <see cref="GameDir"/>.
    /// Files a mod writes that must survive game updates (".local.json" overrides) belong in
    /// <see cref="ModRootDir"/>, which is the workshop item / plugin folder above the B&lt;version&gt;
    /// folders. Steam leaves files it did not put there alone, and the next version folder does
    /// not hide them.
    /// </summary>
    internal static class PuckPaths
    {
        private static readonly Regex VersionDir = new Regex(@"^B\d+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>Folder containing the running mod DLL (the B&lt;version&gt; folder on B1494+).</summary>
        public static string ModDir
        {
            get
            {
                string location = Assembly.GetExecutingAssembly().Location;
                return string.IsNullOrEmpty(location) ? Path.GetFullPath(".") : Path.GetDirectoryName(location);
            }
        }

        /// <summary>Plugin / workshop item root: ModDir's parent when ModDir is a B&lt;version&gt; folder, else ModDir.</summary>
        public static string ModRootDir
        {
            get
            {
                string modDir = ModDir;
                string name = Path.GetFileName(modDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                if (VersionDir.IsMatch(name))
                {
                    string parent = Path.GetDirectoryName(modDir);
                    if (!string.IsNullOrEmpty(parent)) return parent;
                }
                return modDir;
            }
        }

        /// <summary>Game (or dedicated server) install directory: parent of &lt;Puck_Data&gt;, falling back to the cwd the game itself uses for Plugins/.</summary>
        public static string GameDir
        {
            get
            {
                try
                {
                    string dataPath = Application.dataPath;
                    if (!string.IsNullOrEmpty(dataPath))
                    {
                        string parent = Path.GetDirectoryName(dataPath.TrimEnd('/', '\\'));
                        if (!string.IsNullOrEmpty(parent) && Directory.Exists(parent)) return parent;
                    }
                }
                catch { /* Application.* may be unavailable off the main thread */ }
                return Path.GetFullPath(".");
            }
        }

        /// <summary>&lt;GameDir&gt;/config, the conventional home for &lt;Mod&gt;Config.json files.</summary>
        public static string ConfigDir => Path.Combine(GameDir, "config");

        /// <summary>
        /// Resolves a file that lives in the mod root, migrating it from the version folder if an
        /// older build of the mod wrote it next to the DLL.
        /// </summary>
        public static string RootFile(string fileName)
        {
            string target = Path.Combine(ModRootDir, fileName);
            try
            {
                string legacy = Path.Combine(ModDir, fileName);
                if (!File.Exists(target) && File.Exists(legacy) && !string.Equals(legacy, target, StringComparison.OrdinalIgnoreCase))
                    File.Move(legacy, target);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[PuckPaths] could not migrate " + fileName + " to mod root: " + e.Message);
            }
            return target;
        }
    }
}
