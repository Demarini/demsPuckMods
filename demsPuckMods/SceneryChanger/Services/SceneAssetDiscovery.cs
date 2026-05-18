using SceneryChanger.PublicAPI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SceneryChanger.Services
{
    /// <summary>
    /// Scans the Plugins tree for folders that contain an AssetInformation.json marker
    /// and returns them as <see cref="SceneInfo"/>. A folder qualifies as a scenery asset
    /// iff it contains an AssetInformation.json next to at least one bundle file.
    /// </summary>
    public static class SceneAssetDiscovery
    {
        private const string MarkerFileName = "AssetInformation.json";
        private const string AssetBundlesSubdir = "AssetBundles";

        public static IReadOnlyList<SceneInfo> Discover(string dllDir)
        {
            var results = new List<SceneInfo>();
            if (string.IsNullOrEmpty(dllDir)) return results;

            var pluginsRoot = Directory.GetParent(dllDir)?.FullName;
            if (string.IsNullOrEmpty(pluginsRoot) || !Directory.Exists(pluginsRoot))
                return results;

            foreach (var modDir in SafeGetDirectories(pluginsRoot))
            {
                var assetBundlesDir = Path.Combine(modDir, AssetBundlesSubdir);
                if (!Directory.Exists(assetBundlesDir)) continue;

                var markerPath = Path.Combine(assetBundlesDir, MarkerFileName);
                if (!File.Exists(markerPath)) continue;

                var bundle = ResolveBundleFile(assetBundlesDir);
                if (bundle == null)
                {
                    Debug.LogWarning($"[SceneAssetDiscovery] {assetBundlesDir} has AssetInformation.json but no bundle file alongside it; skipping.");
                    continue;
                }

                results.Add(new SceneInfo
                {
                    FolderPath = assetBundlesDir,
                    BundleName = Path.GetFileName(bundle),
                    DisplayName = Path.GetFileName(modDir),
                    IsEncrypted = bundle.EndsWith(".abx", StringComparison.OrdinalIgnoreCase),
                });
            }

            return results;
        }

        /// <summary>
        /// Pick the bundle file inside an AssetBundles folder. Excludes Unity's manifest files
        /// (.manifest), the marker JSON, and the folder-named master manifest bundle.
        /// </summary>
        private static string ResolveBundleFile(string assetBundlesDir)
        {
            string masterManifestName = Path.GetFileName(assetBundlesDir);
            string[] files;
            try { files = Directory.GetFiles(assetBundlesDir); }
            catch { return null; }

            return files
                .Where(f => IsCandidateBundleFile(f, masterManifestName))
                .OrderBy(f => f.EndsWith(".abx", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .FirstOrDefault();
        }

        /// <summary>
        /// Returns true only for files that could plausibly be a Unity AssetBundle: no extension,
        /// or one of the known bundle extensions. Whitelisting (rather than blacklisting audio,
        /// images, etc.) is the safe default — workshop authors often drop arbitrary content
        /// (mp3 audio, png thumbnails, txt readmes) into the AssetBundles folder.
        /// </summary>
        public static bool IsCandidateBundleFile(string fullPath, string masterManifestName)
        {
            var name = Path.GetFileName(fullPath);
            if (name.Equals(MarkerFileName, StringComparison.OrdinalIgnoreCase)) return false;
            if (name.Equals(masterManifestName, StringComparison.OrdinalIgnoreCase)) return false;

            var ext = Path.GetExtension(name);
            if (string.IsNullOrEmpty(ext)) return true;
            if (ext.Equals(".unity3d", StringComparison.OrdinalIgnoreCase)) return true;
            if (ext.Equals(".abx", StringComparison.OrdinalIgnoreCase)) return true;
            if (ext.Equals(".bundle", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static string[] SafeGetDirectories(string dir)
        {
            try { return Directory.GetDirectories(dir); }
            catch { return Array.Empty<string>(); }
        }
    }
}
