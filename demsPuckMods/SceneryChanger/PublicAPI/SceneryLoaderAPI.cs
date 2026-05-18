using SceneryChanger.Model;
using SceneryChanger.Services;
using SceneryLoader.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SceneryChanger.PublicAPI
{
    /// <summary>
    /// Stable public surface for cross-mod integration with the Scenery Loader.
    /// External mods should reflect on this type only (e.g.
    /// <c>Type.GetType("SceneryChanger.PublicAPI.SceneryLoaderAPI, SceneryChanger")</c>).
    /// Internal types may be renamed or refactored at any time.
    /// </summary>
    public static class SceneryLoaderAPI
    {
        public const int ApiVersion = 1;

        /// <summary>
        /// Fires after a scene finishes loading successfully (one frame after the swap is visible).
        /// Argument is the SceneInfo passed to <see cref="LoadScene"/>; never null on success.
        /// </summary>
        public static event Action<SceneInfo> OnSceneLoaded;

        /// <summary>
        /// Fires after <see cref="UnloadCurrentScene"/> has restored the vanilla rink.
        /// </summary>
        public static event Action OnSceneUnloaded;

        /// <summary>
        /// Currently-active scenery, or null if vanilla rink is showing. Reflects loads from any
        /// source (server directive, local config fallback, or <see cref="LoadScene"/>).
        /// </summary>
        public static SceneInfo GetCurrentScene() => RinkSceneState.CurrentScene;

        /// <summary>Fired by the load pipeline. External callers must not invoke.</summary>
        internal static void NotifyLoaded(SceneInfo info) => SafeRaise(OnSceneLoaded, info, nameof(OnSceneLoaded));

        /// <summary>Fired by the load pipeline. External callers must not invoke.</summary>
        internal static void NotifyUnloaded() => SafeRaise(OnSceneUnloaded, nameof(OnSceneUnloaded));

        /// <summary>
        /// True when the active scene was pushed by the multiplayer server (via the !LoadMap
        /// directive). While locked, <see cref="LoadScene"/> and <see cref="UnloadCurrentScene"/>
        /// refuse and return false — the client cannot diverge from the server's pick. Clears on
        /// the next scene transition (the coordinator picks a fresh source then).
        /// </summary>
        public static bool IsServerLocked => RinkSceneState.CurrentSource == LoadSource.Server;

        /// <summary>
        /// Enumerate every scenery asset folder present on disk. Cheap: only scans folders,
        /// does not open any AssetBundles. To list prefabs inside a bundle, call
        /// <see cref="ListPrefabsInBundle"/> with the returned <see cref="SceneInfo.FolderPath"/>.
        /// </summary>
        public static IReadOnlyList<SceneInfo> ListAvailableScenes()
        {
            try
            {
                string dllDir = Path.GetDirectoryName(typeof(SceneryLoaderAPI).Assembly.Location);
                return SceneAssetDiscovery.Discover(dllDir);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SceneryLoaderAPI] ListAvailableScenes failed: {e}");
                return Array.Empty<SceneInfo>();
            }
        }

        /// <summary>
        /// Load the bundle in <paramref name="folderPath"/> (synchronously) and return the names
        /// of every GameObject prefab inside. Encrypted bundles are skipped (returns empty list)
        /// because external callers don't have access to the decryption key.
        /// </summary>
        public static IReadOnlyList<string> ListPrefabsInBundle(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
                return Array.Empty<string>();

            string bundlePath = null;
            try
            {
                bundlePath = FindBundlePath(folderPath);
                if (bundlePath == null) return Array.Empty<string>();
                if (bundlePath.EndsWith(".abx", StringComparison.OrdinalIgnoreCase))
                {
                    Debug.LogWarning($"[SceneryLoaderAPI] Cannot enumerate prefabs in encrypted bundle '{bundlePath}' without a key.");
                    return Array.Empty<string>();
                }

                var ab = AssetBundle.LoadFromFile(bundlePath);
                if (ab == null)
                {
                    Debug.LogWarning($"[SceneryLoaderAPI] Failed to open bundle '{bundlePath}' for prefab enumeration.");
                    return Array.Empty<string>();
                }

                try
                {
                    return ab.GetAllAssetNames()
                        .Where(n => n.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                        .Select(Path.GetFileNameWithoutExtension)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                }
                finally
                {
                    ab.Unload(false);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SceneryLoaderAPI] ListPrefabsInBundle('{folderPath}') failed: {e}");
                return Array.Empty<string>();
            }
        }

        /// <summary>
        /// Asynchronously load <paramref name="prefabName"/> from the bundle in
        /// <paramref name="folderPath"/>. <paramref name="skyboxName"/> is a legacy fallback —
        /// modern bundles bake their skybox into AssetInformation.json, which wins over this
        /// argument. Returns true if the load started successfully (validation passed and the
        /// coroutine is queued). <see cref="OnSceneLoaded"/> fires when the load completes.
        /// </summary>
        public static bool LoadScene(string folderPath, string prefabName, string skyboxName = null)
        {
            try
            {
                if (IsServerLocked)
                {
                    Debug.LogWarning("[SceneryLoaderAPI] LoadScene refused: server has set the current scene; client cannot override.");
                    return false;
                }
                if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
                {
                    Debug.LogWarning($"[SceneryLoaderAPI] LoadScene: folder '{folderPath}' does not exist.");
                    return false;
                }
                if (string.IsNullOrEmpty(prefabName))
                {
                    Debug.LogWarning("[SceneryLoaderAPI] LoadScene: prefabName is required.");
                    return false;
                }

                string bundlePath = FindBundlePath(folderPath);
                if (bundlePath == null)
                {
                    Debug.LogWarning($"[SceneryLoaderAPI] LoadScene: no bundle file in '{folderPath}'.");
                    return false;
                }

                var si = new SceneInformation
                {
                    bundleName = Path.GetFileNameWithoutExtension(bundlePath),
                    prefabName = prefabName,
                    skyboxName = skyboxName ?? string.Empty,
                    useSceneLocally = true,
                };

                Debug.Log($"[SceneryLoaderAPI] LoadScene requested: bundle='{si.bundleName}' prefab='{si.prefabName}' skybox='{si.skyboxName}' folder='{folderPath}'");
                // The pipeline fires NotifyLoaded() on success — no need to mirror the event here.
                RinkSceneLoader.LoadSceneAsync(default(UnityEngine.SceneManagement.Scene), si, LoadSource.ClientApi, success =>
                {
                    if (!success)
                        Debug.LogWarning($"[SceneryLoaderAPI] LoadScene completed unsuccessfully for folder='{folderPath}' prefab='{prefabName}'.");
                });
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SceneryLoaderAPI] LoadScene('{folderPath}', '{prefabName}') failed: {e}");
                return false;
            }
        }

        /// <summary>
        /// Tear down the active scenery and restore the vanilla rink. Returns true if an unload
        /// was queued. Fires <see cref="OnSceneUnloaded"/> when restoration completes. No-op
        /// (still returns true and fires the event) if nothing is currently loaded.
        /// </summary>
        public static bool UnloadCurrentScene()
        {
            try
            {
                if (IsServerLocked)
                {
                    Debug.LogWarning("[SceneryLoaderAPI] UnloadCurrentScene refused: server has set the current scene; client cannot unload.");
                    return false;
                }
                Debug.Log("[SceneryLoaderAPI] UnloadCurrentScene requested.");
                // The pipeline fires NotifyUnloaded() on completion — no need to mirror the event here.
                RinkSceneLoader.UnloadSceneAsync(null);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SceneryLoaderAPI] UnloadCurrentScene failed: {e}");
                return false;
            }
        }

        private static string FindBundlePath(string assetBundlesDir)
        {
            string masterManifestName = Path.GetFileName(assetBundlesDir);
            return Directory.GetFiles(assetBundlesDir)
                .Where(f => SceneAssetDiscovery.IsCandidateBundleFile(f, masterManifestName))
                .OrderBy(f => f.EndsWith(".abx", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .FirstOrDefault();
        }

        private static void SafeRaise<T>(Action<T> handler, T arg, string name)
        {
            if (handler == null) return;
            foreach (var d in handler.GetInvocationList())
            {
                try { ((Action<T>)d).Invoke(arg); }
                catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] {name} subscriber threw: {e}"); }
            }
        }

        private static void SafeRaise(Action handler, string name)
        {
            if (handler == null) return;
            foreach (var d in handler.GetInvocationList())
            {
                try { ((Action)d).Invoke(); }
                catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] {name} subscriber threw: {e}"); }
            }
        }
    }
}
