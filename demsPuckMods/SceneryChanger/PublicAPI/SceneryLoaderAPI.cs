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

                // If the bundle is already loaded (e.g., it's the currently active scene),
                // Unity refuses to LoadFromFile it again. Reuse the loaded instance instead.
                string bundleNameNoExt = Path.GetFileNameWithoutExtension(bundlePath);
                var alreadyLoaded = AssetBundle.GetAllLoadedAssetBundles()
                    .FirstOrDefault(b => string.Equals(b.name, bundleNameNoExt, StringComparison.OrdinalIgnoreCase));
                if (alreadyLoaded != null)
                {
                    return alreadyLoaded.GetAllAssetNames()
                        .Where(n => n.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                        .Select(Path.GetFileNameWithoutExtension)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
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

                // Mirror the choice into the local config so practice mode and the level_default
                // local-fallback path pick up the same scene on the next coordinator pass. Without
                // this, an API-driven load races with SceneryLoader's own config-driven auto-load
                // (practice especially) and the config-driven load preempts.
                PersistAsLocalDefault(si);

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

                // Mirror the unload into local config: flip useSceneLocally off so practice mode
                // and the local-fallback path don't auto-reload a scene we just unloaded.
                ClearLocalDefault();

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

        /// <summary>
        /// Set the in-bundle music track volume on the currently-loaded scene. Range [0,1];
        /// values outside the range are clamped. Effective immediately — no reload needed.
        /// No-op if no scene is loaded or the bundle has no music. The value is not persisted
        /// to <c>AssetInformation.local.json</c>; callers that want persistence should write
        /// the file themselves.
        /// </summary>
        public static void SetMusicVolume(float volume)
        {
            float v = Mathf.Clamp01(volume);
            SceneryAudioState.MusicVolume = v;
            try { Behaviors.UpdateAudioSources.ApplyVolumesNow(); }
            catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] SetMusicVolume apply failed: {e.Message}"); }
        }

        /// <summary>
        /// Set the in-bundle ambient audio volume on the currently-loaded scene. Range [0,1];
        /// values outside the range are clamped. Effective immediately. No-op if no scene
        /// is loaded or the bundle has no ambient track. Not persisted.
        /// </summary>
        public static void SetAmbientAudioVolume(float volume)
        {
            float v = Mathf.Clamp01(volume);
            SceneryAudioState.AmbientAudioVolume = v;
            if (SceneryAudioState.AmbientAudioSource != null)
                SceneryAudioState.AmbientAudioSource.volume = v;
        }

        /// <summary>
        /// Set the goal-crowd-noise multiplier applied on top of the game's StadiumNoise source.
        /// Range [0,1]; values outside the range are clamped. Effective on the next throttled
        /// audio tick (≤1s). Not persisted.
        /// </summary>
        public static void SetGoalCrowdNoiseVolume(float volume)
        {
            float v = Mathf.Clamp01(volume);
            SceneryAudioState.GoalCrowdNoiseVolume = v;
            try { Behaviors.UpdateAudioSources.ApplyVolumesNow(); }
            catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] SetGoalCrowdNoiseVolume apply failed: {e.Message}"); }
        }

        /// <summary>
        /// Show or hide the vanilla rink glass. Effective immediately — no reload needed.
        /// Not persisted; callers wanting persistence should update <c>AssetInformation.local.json</c>.
        /// </summary>
        public static void SetGlassEnabled(bool enabled)
        {
            try
            {
                if (enabled) RemoveArena.ShowGlass();
                else RemoveArena.HideGlass();
            }
            catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] SetGlassEnabled apply failed: {e.Message}"); }
        }

        /// <summary>
        /// Start or stop in-bundle music playback on the currently-loaded scene. The clip is
        /// pre-loaded during scene setup regardless of the bundle's <c>musicEnabled</c> default,
        /// so toggling on plays the existing clip without re-running the load. No-op if no
        /// MusicSource was set up (e.g. bundle has no Music transform or musicPath).
        /// </summary>
        public static void SetMusicEnabled(bool enabled)
        {
            var src = SceneryAudioState.MusicSource;
            if (src == null) return;
            try
            {
                if (enabled)
                {
                    if (src.clip != null && !src.isPlaying) src.Play();
                }
                else
                {
                    if (src.isPlaying) src.Stop();
                }
            }
            catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] SetMusicEnabled apply failed: {e.Message}"); }
        }

        /// <summary>
        /// Start or stop in-bundle ambient audio on the currently-loaded scene. See
        /// <see cref="SetMusicEnabled"/> for the pre-load semantics.
        /// </summary>
        public static void SetAmbientAudioEnabled(bool enabled)
        {
            var src = SceneryAudioState.AmbientAudioSource;
            if (src == null) return;
            try
            {
                if (enabled)
                {
                    if (src.clip != null && !src.isPlaying) src.Play();
                }
                else
                {
                    if (src.isPlaying) src.Stop();
                }
            }
            catch (Exception e) { Debug.LogError($"[SceneryLoaderAPI] SetAmbientAudioEnabled apply failed: {e.Message}"); }
        }

        // Writes the just-loaded SceneInformation back into ConfigData and persists it.
        // Keeps the local config in sync with whatever the API driver (typically a UI mod)
        // last chose, so the loader's own auto-load paths (practice mode + level_default
        // local fallback) pick up the same scene instead of racing with a stale config.
        private static void PersistAsLocalDefault(SceneInformation si)
        {
            try
            {
                var cfg = SceneryLoader.Singletons.ConfigData.Instance;
                if (cfg.sceneInformation == null) cfg.sceneInformation = new SceneInformation();
                cfg.sceneInformation.bundleName = si.bundleName ?? string.Empty;
                cfg.sceneInformation.prefabName = si.prefabName ?? string.Empty;
                cfg.sceneInformation.skyboxName = si.skyboxName ?? string.Empty;
                cfg.sceneInformation.contentKey64 = si.contentKey64 ?? string.Empty;
                cfg.sceneInformation.useSceneLocally = true;
                SceneryLoader.Singletons.ConfigData.Save();
            }
            catch (Exception e) { Debug.LogWarning($"[SceneryLoaderAPI] PersistAsLocalDefault failed: {e.Message}"); }
        }

        // Sets useSceneLocally=false so the local-fallback paths don't re-load whatever was
        // just unloaded. Keeps the rest of sceneInformation intact so the bundle/prefab is
        // still remembered if the user re-enables it later via config.
        private static void ClearLocalDefault()
        {
            try
            {
                var cfg = SceneryLoader.Singletons.ConfigData.Instance;
                if (cfg.sceneInformation == null) cfg.sceneInformation = new SceneInformation();
                cfg.sceneInformation.useSceneLocally = false;
                SceneryLoader.Singletons.ConfigData.Save();
            }
            catch (Exception e) { Debug.LogWarning($"[SceneryLoaderAPI] ClearLocalDefault failed: {e.Message}"); }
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
