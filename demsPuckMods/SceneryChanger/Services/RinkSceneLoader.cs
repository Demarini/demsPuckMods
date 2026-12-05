using HarmonyLib;
using SceneryChanger.Behaviors;
using SceneryChanger.Model;
using SceneryChanger.PublicAPI;
using SceneryLoader.Behaviors;
using SceneryLoader.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using SceneryLoader.Singletons;
namespace SceneryChanger.Services
{
    public sealed class SceneContentRoot : MonoBehaviour { } // tiny marker

    public enum LoadSource
    {
        None,         // vanilla rink (nothing scenery-loaded)
        Server,       // loaded from a server !LoadMap directive — client mods can't override
        LocalConfig,  // loaded from SceneryLoaderConfig.local.json fallback
        ClientApi,    // loaded by an external mod via SceneryLoaderAPI.LoadScene
    }

    public static class RinkSceneState
    {
        public static GameObject Container;     // parent for all mod content
        public static GameObject ActiveRoot;    // currently shown root
        public static int CurrentLoadToken;     // monotonically increasing version
        public static string LastBundleName;    // tracked for Unload to know which bundle to release
        public static string LastBundleFolder;  // folder containing the loaded bundle (for manifest deps)
        public static LoadSource CurrentSource = LoadSource.None;
        public static SceneInfo CurrentScene;   // set by every load path (coordinator + API), cleared on unload
    }
    public static class RinkSceneLoader
    {
        static GameObject EnsureContainer()
        {
            if (RinkSceneState.Container) return RinkSceneState.Container;
            var go = new GameObject("SceneryLoaderContent");
            return RinkSceneState.Container = go;
        }
        // Call this from anywhere. It does everything async.
        public static void LoadSceneAsync(Scene scene, SceneInformation si, LoadSource source = LoadSource.LocalConfig, Action<bool> onComplete = null)
        {
            int token = ++RinkSceneState.CurrentLoadToken;
            Debug.Log($"[SceneLoader] LoadSceneAsync token={token} source={source} bundle='{si?.bundleName}' prefab='{si?.prefabName}' skybox='{si?.skyboxName}' enc={!string.IsNullOrWhiteSpace(si?.contentKey64)}");
            CoroutineRunner.Instance.StartCoroutine(LoadSceneFlow(si, token, source, onComplete));
        }
        static IEnumerator LoadSceneFlow(SceneInformation si, int token, LoadSource source, Action<bool> onComplete)
        {
            Debug.Log($"[SceneLoader] LoadSceneFlow ENTER token={token}");

            GameObject stagedRoot = null;
            bool got = false;
            string dllDir = null;
            bool enc = false;
            BundleResolveResult resolved = null;

            // Wrap the synchronous prologue so silent exceptions can't kill the coroutine without trace.
            bool prologueOk = false;
            try
            {
                VanillaSceneSnapshot.Capture();
                RinkOnlyPruner.RemoveHangar();
                dllDir = Path.GetDirectoryName(typeof(BundleLoader).Assembly.Location);
                enc = !string.IsNullOrWhiteSpace(si.contentKey64);
                resolved = BundleResolver.Resolve(si.bundleName, dllDir, preferEncrypted: enc);
                prologueOk = true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SceneLoader] LoadSceneFlow prologue threw: {ex}");
            }

            if (!prologueOk)
            {
                try { VanillaSceneSnapshot.Restore(); } catch (Exception ex) { Debug.LogWarning($"[SceneLoader] Restore after prologue failure warning: {ex.Message}"); }
                onComplete?.Invoke(false);
                yield break;
            }
            Debug.Log($"[SceneLoader] BundleResolver: dllDir='{dllDir}' bundle='{si.bundleName}' enc={enc} -> Exists={resolved?.Exists} Path='{resolved?.BundlePath}'");
            if (resolved == null || !resolved.Exists)
            {
                Debug.LogError($"[SceneLoader] Bundle '{si.bundleName}' not found under '{dllDir}\\AssetBundles' (or sibling mod folders). Aborting load and restoring vanilla.");
                try { VanillaSceneSnapshot.Restore(); } catch (Exception ex) { Debug.LogWarning($"[SceneLoader] Restore on failure warning: {ex.Message}"); }
                onComplete?.Invoke(false);
                yield break;
            }
            RinkSceneState.LastBundleName = si.bundleName;
            RinkSceneState.LastBundleFolder = Path.GetDirectoryName(resolved.BundlePath);
            var info = resolved != null ? resolved.Info : null;
            if (info != null)
            {
                if (info.useGlass) RemoveArena.ShowGlass();
                else RemoveArena.HideGlass();

                if (info.useCustomAmbient)
                {
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = RenderSettings.ambientLight * info.ambientMultiplier;
                    Debug.Log($"[SceneLoader] Ambient multiplier={info.ambientMultiplier} applied");
                }
            }
            else
            {
                RemoveArena.ShowGlass();
            }
            AudioTweaks.TryDisableAmbientAudio();
            yield return BundleLoader.InstantiatePrefabAsync(si.bundleName, si.prefabName, si.contentKey64, go =>
            {
                stagedRoot = go; got = true;
            });

            if (!got || !stagedRoot)
            {
                if (token == RinkSceneState.CurrentLoadToken)
                {
                    Debug.LogError($"[SceneLoader] Instantiate failed for '{si.prefabName}' from '{si.bundleName}'. Restoring vanilla.");
                    try { VanillaSceneSnapshot.Restore(); } catch (Exception ex) { Debug.LogWarning($"[SceneLoader] Restore on failure warning: {ex.Message}"); }
                }
                onComplete?.Invoke(false);
                yield break;
            }

            // If this load was superseded while we were loading, just discard it.
            // A newer load is in flight; it'll own the snapshot lifecycle — don't restore here.
            if (token != RinkSceneState.CurrentLoadToken)
            {
                UnityEngine.Object.Destroy(stagedRoot);
                onComplete?.Invoke(false);
                yield break;
            }

            // Parent staged under our container
            var container = EnsureContainer();
            stagedRoot.transform.SetParent(container.transform, true);

            RebindShadersToGameRuntime(stagedRoot);
            RestoreEmissionKeyword(stagedRoot);
            DumpBrightEmissionRenderers(stagedRoot);
            DumpNamedRenderers(stagedRoot, "Cube", "TestEmission", "TestCube");
            EnableCameraPostProcessing();
            ConfigureMainSun(stagedRoot, info);
            ApplyBundleShadowCasting(stagedRoot, info);
            ReflectionKiller.ApplyReflectionPolicy(stagedRoot, info != null && info.keepReflections);
            ApplyGameLightPolicy(stagedRoot, info);
            SetupMusic(stagedRoot, info, resolved?.FolderPath);
            SetupAmbientAudio(stagedRoot, info, resolved?.FolderPath);
            if (info != null)
                SceneryAudioState.GoalCrowdNoiseVolume = info.goalCrowdNoiseVolume;
            DumpStagedRoot(stagedRoot);

            // --- Apply skybox for *this token* only ---
            // Priority: AssetInformation.skyboxName (bundle-author choice) wins, then fall back
            // to SceneInformation.skyboxName (legacy config / API caller arg) for older bundles
            // that don't bake one in.
            string effectiveSkybox = !string.IsNullOrEmpty(info?.skyboxName) ? info.skyboxName : si.skyboxName;
            if (!string.IsNullOrEmpty(effectiveSkybox))
            {
                CoroutineRunner.Instance.StartCoroutine(SkyboxLoader.ApplySkyboxFromBundleAsync(si.bundleName, effectiveSkybox, si.contentKey64));
            }
            foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                cam.clearFlags = CameraClearFlags.Skybox;
            DynamicGI.UpdateEnvironment();

            // Final token check before we swap visible content
            if (token != RinkSceneState.CurrentLoadToken)
            {
                UnityEngine.Object.Destroy(stagedRoot);
                onComplete?.Invoke(false);
                yield break;
            }

            // --- Swap: destroy previous ActiveRoot, then make staged the ActiveRoot ---
            var old = RinkSceneState.ActiveRoot;
            RinkSceneState.ActiveRoot = stagedRoot;

            if (old) UnityEngine.Object.Destroy(old); // destroy AFTER new is ready to avoid blank frames
            yield return null; // let Destroy settle

            // --- Spectators: search inside the staged prefab and tag positions ---
            yield return SpawnSpectatorsFromStagedRoot(stagedRoot, token);

            // --- Diagnostic: dump lighting/shadow state after everything settles ---
            CoroutineRunner.Instance.StartCoroutine(DumpLightingStateDelayed(stagedRoot, 1.5f));

            // Optional cleanup of stray legacy objects AFTER swap
            //ClearLegacyOutsideContainer(); // see helper below (non-blocking)

            RinkSceneState.CurrentSource = source;
            RinkSceneState.CurrentScene = BuildSceneInfo(resolved);
            try { SceneryLoaderAPI.NotifyLoaded(RinkSceneState.CurrentScene); }
            catch (Exception ex) { Debug.LogError($"[SceneLoader] NotifyLoaded subscriber threw: {ex}"); }
            onComplete?.Invoke(true);
        }

        static SceneInfo BuildSceneInfo(BundleResolveResult resolved)
        {
            if (resolved == null) return null;
            string folder = resolved.FolderPath ?? Path.GetDirectoryName(resolved.BundlePath);
            string displayName = folder != null ? Path.GetFileName(Path.GetDirectoryName(folder)) : null;
            return new SceneInfo
            {
                FolderPath = folder,
                BundleName = resolved.BundleFileName,
                DisplayName = displayName,
                IsEncrypted = !string.IsNullOrEmpty(resolved.BundleFileName)
                    && resolved.BundleFileName.EndsWith(".abx", StringComparison.OrdinalIgnoreCase),
            };
        }

        /// <summary>
        /// Unload the active scenery: destroy staged content, release the bundle, and restore the
        /// vanilla rink via <see cref="VanillaSceneSnapshot"/>. Safe to call when nothing is loaded.
        /// </summary>
        public static void UnloadSceneAsync(Action<bool> onComplete = null)
        {
            int token = ++RinkSceneState.CurrentLoadToken;
            Debug.Log($"[SceneLoader] UnloadSceneAsync token={token} activeRoot='{(RinkSceneState.ActiveRoot != null ? RinkSceneState.ActiveRoot.name : "<null>")}' bundle='{RinkSceneState.LastBundleName}'");
            CoroutineRunner.Instance.StartCoroutine(UnloadSceneFlow(onComplete));
        }

        static IEnumerator UnloadSceneFlow(Action<bool> onComplete)
        {
            try
            {
                // Stop any audio playing through our tracked sources before we tear them down.
                if (SceneryAudioState.MusicSource != null)
                {
                    try { SceneryAudioState.MusicSource.Stop(); } catch { }
                    SceneryAudioState.MusicSource = null;
                }
                if (SceneryAudioState.AmbientAudioSource != null)
                {
                    try { SceneryAudioState.AmbientAudioSource.Stop(); } catch { }
                    SceneryAudioState.AmbientAudioSource = null;
                }
            }
            catch (Exception e) { Debug.LogWarning($"[SceneLoader] Unload: audio cleanup warning: {e.Message}"); }

            // Destroy the active staged root (the visible bundle instance).
            var active = RinkSceneState.ActiveRoot;
            RinkSceneState.ActiveRoot = null;
            if (active) UnityEngine.Object.Destroy(active);
            yield return null; // let Destroy settle

            // Release the AssetBundle from Unity's cache so a future load can re-instantiate cleanly.
            if (!string.IsNullOrEmpty(RinkSceneState.LastBundleName))
            {
                yield return BundleLoader.ForceUnloadBundlePublic(
                    RinkSceneState.LastBundleName.ToLowerInvariant(),
                    RinkSceneState.LastBundleFolder);
                RinkSceneState.LastBundleName = null;
                RinkSceneState.LastBundleFolder = null;
            }

            // Re-activate everything we hid; restore RenderSettings/lights/probes to vanilla.
            try { VanillaSceneSnapshot.Restore(); }
            catch (Exception e) { Debug.LogWarning($"[SceneLoader] Unload: snapshot restore warning: {e.Message}"); }

            RestoreCrowdDensity();

            RinkSceneState.CurrentSource = LoadSource.None;
            RinkSceneState.CurrentScene = null;
            try { SceneryLoaderAPI.NotifyUnloaded(); }
            catch (Exception ex) { Debug.LogError($"[SceneLoader] NotifyUnloaded subscriber threw: {ex}"); }
            Debug.Log("[SceneLoader] UnloadSceneFlow complete.");
            onComplete?.Invoke(true);
        }

        // Selects the URP main directional light that will produce the scene's shadow pass.
        // Priority: the game's preserved original directional (kept alive by RinkOnlyPruner's
        // RemoveHangar) — it already has correct culling and bias for the stick. If that's
        // gone, falls back to a Directional Light named "MainSun" inside the bundle.
        // The game's URP asset has supportsAdditionalLightShadows=false, so only this main
        // directional can cast shadows — strobe/decorative directionals in the bundle stay
        // off the shadow path regardless of their settings.
        static void ConfigureMainSun(GameObject stagedRoot, AssetInformation info)
        {
            try
            {
                bool useGameDir = info == null || info.useGameDirectional;
                Light gameDirectional = FindGameDirectional(stagedRoot);

                if (useGameDir && gameDirectional != null)
                {
                    VanillaSceneSnapshot.TrackLightModification(gameDirectional);
                    gameDirectional.enabled = true;
                    if (gameDirectional.shadows == LightShadows.None) gameDirectional.shadows = LightShadows.Soft;

                    if (info != null && info.gameDirectionalShadowStrength >= 0f)
                        gameDirectional.shadowStrength = info.gameDirectionalShadowStrength;
                    else if (gameDirectional.shadowStrength < 0.01f)
                        gameDirectional.shadowStrength = 1f;

                    float originalIntensity = gameDirectional.intensity;
                    if (info != null && info.gameDirectionalIntensity >= 0f)
                        gameDirectional.intensity = info.gameDirectionalIntensity;

                    RenderSettings.sun = gameDirectional;
                    DisableOtherGameDirectionals(stagedRoot, gameDirectional);
                    Debug.Log($"[SceneLoader] MainSun: using game directional '{gameDirectional.name}' parent='{gameDirectional.transform.parent?.name}' " +
                              $"intensity={gameDirectional.intensity:F2} (was {originalIntensity:F2}) " +
                              $"shadows={gameDirectional.shadows} strength={gameDirectional.shadowStrength:F2}");
                    return;
                }

                // Asked not to use the game directional — disable them all so URP can't auto-pick one as main.
                if (!useGameDir)
                {
                    DisableOtherGameDirectionals(stagedRoot, null);
                    Debug.Log("[SceneLoader] MainSun: useGameDirectional=false, disabled game directionals");
                }

                Light bundleMain = FindBundleMainSun(stagedRoot);
                if (bundleMain == null)
                {
                    Debug.LogWarning(useGameDir
                        ? "[SceneLoader] No game directional preserved and no bundle 'MainSun' found. Scene will have no main-light shadows."
                        : "[SceneLoader] useGameDirectional=false but bundle has no 'MainSun' directional. Scene will have no main-light shadows.");
                    RenderSettings.sun = null;
                    return;
                }

                bundleMain.enabled = true;
                if (bundleMain.shadows == LightShadows.None) bundleMain.shadows = LightShadows.Soft;
                if (bundleMain.shadowStrength < 0.01f) bundleMain.shadowStrength = 1f;
                RenderSettings.sun = bundleMain;

                if (!bundleMain.gameObject.activeInHierarchy)
                    Debug.LogWarning($"[SceneLoader] Bundle MainSun '{bundleMain.name}' is NOT active in hierarchy — " +
                                     "shadows will not render until it's active.");

                Debug.Log($"[SceneLoader] MainSun: using bundle 'MainSun' '{bundleMain.name}' parent='{bundleMain.transform.parent?.name}' " +
                          $"activeInHierarchy={bundleMain.gameObject.activeInHierarchy} intensity={bundleMain.intensity:F2} " +
                          $"shadows={bundleMain.shadows} strength={bundleMain.shadowStrength:F2}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader] ConfigureMainSun failed: {e.Message}");
            }
        }

        // Find the game's original directional light — an active directional that's NOT inside
        // the staged bundle root. Strobes/decorative directionals authored in bundles are skipped.
        // b1153: the vanilla scene now has FIVE directionals — four Baked (zero realtime
        // contribution, used for lightmapping) plus one Realtime sun at 0.40 under 'Realtime'.
        // Prefer the realtime one: it's the light players actually see. Grabbing a baked one
        // leaves the 0.40 realtime sun unmanaged and the ice washes out.
        static Light FindGameDirectional(GameObject stagedRoot)
        {
            var all = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Light activeBaked = null, inactiveFallback = null;
            foreach (var l in all)
            {
                if (l == null || l.type != LightType.Directional) continue;
                if (stagedRoot != null && l.transform.IsChildOf(stagedRoot.transform)) continue;
                if (!l.gameObject.activeInHierarchy) { inactiveFallback = inactiveFallback ?? l; continue; }
                if (l.bakingOutput.lightmapBakeType == LightmapBakeType.Realtime) return l;
                activeBaked = activeBaked ?? l;
            }
            return activeBaked ?? inactiveFallback;
        }

        // b1153: with multiple game directionals in the scene, everything except the chosen
        // MainSun must be turned off — ApplyGameLightPolicy intentionally skips directionals.
        // Pass keep=null to disable every non-bundle directional (useGameDirectional=false).
        static void DisableOtherGameDirectionals(GameObject stagedRoot, Light keep)
        {
            int disabled = 0;
            foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (l == null || l.type != LightType.Directional || l == keep) continue;
                if (stagedRoot != null && l.transform.IsChildOf(stagedRoot.transform)) continue;
                if (!l.enabled) continue;
                VanillaSceneSnapshot.TrackLightModification(l);
                l.enabled = false;
                disabled++;
            }
            if (disabled > 0)
                Debug.Log($"[SceneLoader] MainSun: disabled {disabled} other game directional(s)");
        }

        // Decide what to do with the game's non-directional point/spot lights (the directional is
        // handled separately by ConfigureMainSun). Default behavior disables them — this kills the
        // hangar's ambient lit look but is desirable for moody bundles. When keepGameLights=true,
        // they stay alive so the URP/Lit shader's specular pass gives the ice the small bright
        // dots you see in the vanilla arena.
        static void ApplyGameLightPolicy(GameObject stagedRoot, AssetInformation info)
        {
            try
            {
                bool keep = info != null && info.keepGameLights;
                int kept = 0, disabled = 0;
                foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (l == null) continue;
                    if (l.type == LightType.Directional) continue;
                    if (stagedRoot != null && l.transform.IsChildOf(stagedRoot.transform)) continue;
                    if (keep)
                    {
                        VanillaSceneSnapshot.TrackLightModification(l);
                        l.enabled = true;
                        kept++;
                    }
                    else
                    {
                        if (l.enabled)
                        {
                            VanillaSceneSnapshot.TrackLightModification(l);
                            l.enabled = false;
                            disabled++;
                        }
                    }
                }
                Debug.Log($"[GameLightPolicy] keepGameLights={keep} kept={kept} disabled={disabled} (game point/spot lights outside staged root)");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[GameLightPolicy] failed: {e.Message}");
            }
        }

        // Flip bundle renderers' shadowCastingMode based on propsCastShadows. Default-off avoids
        // rendering hundreds of decorative meshes into the shadow map every frame (×cascades).
        // Only the game's player/stick (outside the staged root) needs to be a caster for the
        // ice shadow we actually care about.
        static void ApplyBundleShadowCasting(GameObject stagedRoot, AssetInformation info)
        {
            if (stagedRoot == null) return;
            try
            {
                bool castShadows = info != null && info.propsCastShadows;
                var target = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                int changed = 0, total = 0;
                foreach (var r in stagedRoot.GetComponentsInChildren<Renderer>(true))
                {
                    if (r == null) continue;
                    total++;
                    if (r.shadowCastingMode != target)
                    {
                        r.shadowCastingMode = target;
                        changed++;
                    }
                }
                Debug.Log($"[SceneLoader] Bundle shadow casting: propsCastShadows={castShadows} -> set {target} on {changed}/{total} renderers");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader] ApplyBundleShadowCasting failed: {e.Message}");
            }
        }

        static Light FindBundleMainSun(GameObject stagedRoot)
        {
            if (stagedRoot == null) return null;
            foreach (var l in stagedRoot.GetComponentsInChildren<Light>(true))
            {
                if (l == null || l.type != LightType.Directional) continue;
                if (l.name.Equals("MainSun", StringComparison.OrdinalIgnoreCase)) return l;
            }
            return null;
        }

        static IEnumerator DumpLightingStateDelayed(GameObject stagedRoot, float delaySec)
        {
            yield return new WaitForSeconds(delaySec);
            DumpLightingState(stagedRoot);
        }

        static void DumpLightingState(GameObject stagedRoot)
        {
            try
            {
                // ===== Render pipeline & quality =====
                var pipeline = GraphicsSettings.currentRenderPipeline;
                Debug.Log($"[SceneLoader][Light] Pipeline='{pipeline?.GetType().FullName ?? "BuiltIn"}' " +
                          $"qShadows={QualitySettings.shadows} shadowDistance={QualitySettings.shadowDistance} " +
                          $"cascades={QualitySettings.shadowCascades} shadowRes={QualitySettings.shadowResolution} " +
                          $"projection={QualitySettings.shadowProjection} shadowmaskMode={QualitySettings.shadowmaskMode}");

                // Probe URP/HDRP asset for shadow toggles via reflection (works without compile-time URP dep)
                if (pipeline != null)
                {
                    var pType = pipeline.GetType();
                    string[] interesting = {
                        "supportsMainLightShadows", "mainLightShadowmapResolution",
                        "supportsAdditionalLightShadows", "additionalLightsShadowmapResolution",
                        "supportsSoftShadows", "shadowDistance", "shadowCascadeCount",
                        "mainLightRenderingMode", "additionalLightsRenderingMode",
                        "supportsHDR", "useSRPBatcher"
                    };
                    var bf = System.Reflection.BindingFlags.Instance |
                             System.Reflection.BindingFlags.NonPublic |
                             System.Reflection.BindingFlags.Public;
                    foreach (var name in interesting)
                    {
                        try
                        {
                            var prop = pType.GetProperty(name, bf);
                            if (prop != null) { Debug.Log($"[SceneLoader][Light] Pipeline.{name}={prop.GetValue(pipeline)}"); continue; }
                            var field = pType.GetField(name, bf);
                            if (field != null) Debug.Log($"[SceneLoader][Light] Pipeline.{name}={field.GetValue(pipeline)}");
                        }
                        catch (Exception e) { Debug.Log($"[SceneLoader][Light] Pipeline.{name} read failed: {e.Message}"); }
                    }
                }

                // ===== RenderSettings =====
                Debug.Log($"[SceneLoader][Light] RenderSettings ambientMode={RenderSettings.ambientMode} " +
                          $"ambientLight={RenderSettings.ambientLight} ambientIntensity={RenderSettings.ambientIntensity:F2} " +
                          $"skybox='{(RenderSettings.skybox != null ? RenderSettings.skybox.name : "<null>")}' " +
                          $"defaultReflectionMode={RenderSettings.defaultReflectionMode} " +
                          $"reflectionIntensity={RenderSettings.reflectionIntensity:F2} " +
                          $"sun='{(RenderSettings.sun != null ? RenderSettings.sun.name : "<null>")}'");

                // ===== All Light components in the scene =====
                var allLights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                int dirCount = 0, enabledActive = 0, shadowCasters = 0;
                Debug.Log($"[SceneLoader][Light] Total Light components in scene: {allLights.Length}");
                foreach (var l in allLights)
                {
                    if (l == null) continue;
                    bool inStaged = stagedRoot != null && l.transform.IsChildOf(stagedRoot.transform);
                    bool active = l.gameObject.activeInHierarchy;
                    if (l.enabled && active) enabledActive++;
                    if (l.type == LightType.Directional) dirCount++;
                    if (l.enabled && active && l.shadows != LightShadows.None) shadowCasters++;

                    // NOTE: Light.lightmapBakeType is editor-only; at runtime we only see bakingOutput.
                    // bakingOutput.isBaked==false means the scene wasn't baked (the common case for
                    // dynamically-loaded bundles). If isBaked==true and lightmapBakeType==Baked, that
                    // means runtime shadows on dynamic meshes are impossible — light only baked.
                    var bo = l.bakingOutput;
                    Debug.Log($"[SceneLoader][Light]  - '{l.name}' parent='{l.transform.parent?.name}' inStaged={inStaged} " +
                              $"type={l.type} enabled={l.enabled} active={active} " +
                              $"bakeIsBaked={bo.isBaked} bakeType={bo.lightmapBakeType} mixedMode={bo.mixedLightingMode} " +
                              $"shadows={l.shadows} shadowStrength={l.shadowStrength:F2} " +
                              $"shadowRes={l.shadowResolution} shadowBias={l.shadowBias:F3} normalBias={l.shadowNormalBias:F3} " +
                              $"intensity={l.intensity:F2} bounce={l.bounceIntensity:F2} range={l.range:F1} " +
                              $"renderMode={l.renderMode} cullingMask=0x{l.cullingMask:X8}");
                }
                Debug.Log($"[SceneLoader][Light] Summary: directional={dirCount} enabled&active={enabledActive} shadowCasters={shadowCasters}");

                // ===== Player / stick renderers (the things we want shadows ON) =====
                var allRenderers = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                var playerLike = allRenderers
                    .Where(r => r != null && !r.transform.IsChildOf(stagedRoot != null ? stagedRoot.transform : null) &&
                                (r.name.IndexOf("stick", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 r.name.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 r.name.IndexOf("puck", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 r.name.IndexOf("body", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 r.name.IndexOf("skater", StringComparison.OrdinalIgnoreCase) >= 0))
                    .Take(15).ToList();
                Debug.Log($"[SceneLoader][Light] Player-like renderers sampled: {playerLike.Count}");
                foreach (var r in playerLike)
                {
                    Debug.Log($"[SceneLoader][Light]  P '{r.name}' parent='{r.transform.parent?.name}' " +
                              $"layer={r.gameObject.layer}({LayerMask.LayerToName(r.gameObject.layer)}) " +
                              $"shadowCastingMode={r.shadowCastingMode} receiveShadows={r.receiveShadows} " +
                              $"enabled={r.enabled} active={r.gameObject.activeInHierarchy} " +
                              $"shader='{(r.sharedMaterial != null && r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "<null>")}'");
                }

                // ===== Ice / rink renderers (the things we want shadows ON) =====
                var iceLike = allRenderers
                    .Where(r => r != null &&
                                (r.name.IndexOf("ice", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 r.name.IndexOf("rink", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 r.name.IndexOf("floor", StringComparison.OrdinalIgnoreCase) >= 0))
                    .Take(10).ToList();
                Debug.Log($"[SceneLoader][Light] Ice/rink-like renderers sampled: {iceLike.Count}");
                foreach (var r in iceLike)
                {
                    Debug.Log($"[SceneLoader][Light]  I '{r.name}' parent='{r.transform.parent?.name}' " +
                              $"layer={r.gameObject.layer}({LayerMask.LayerToName(r.gameObject.layer)}) " +
                              $"shadowCastingMode={r.shadowCastingMode} receiveShadows={r.receiveShadows} " +
                              $"shader='{(r.sharedMaterial != null && r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "<null>")}'");
                }

                // ===== Layers a directional light culls in vs renderer layers in use =====
                var dirLights = allLights.Where(l => l != null && l.type == LightType.Directional && l.enabled && l.gameObject.activeInHierarchy).ToList();
                if (dirLights.Count > 0)
                {
                    var rendererLayers = new HashSet<int>();
                    foreach (var r in allRenderers)
                        if (r != null && r.enabled && r.gameObject.activeInHierarchy)
                            rendererLayers.Add(r.gameObject.layer);
                    foreach (var dl in dirLights)
                    {
                        var missed = rendererLayers.Where(layer => (dl.cullingMask & (1 << layer)) == 0).ToList();
                        if (missed.Count > 0)
                        {
                            var missedNames = string.Join(", ", missed.Select(l => $"{l}({LayerMask.LayerToName(l)})"));
                            Debug.LogWarning($"[SceneLoader][Light] Directional light '{dl.name}' does NOT illuminate layers: {missedNames}");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader][Light] DumpLightingState failed: {e}");
            }
        }
        static void SetupMusic(GameObject root, AssetInformation info, string bundleFolder)
        {
            var musicTransform = root.transform.Find("Music");
            if (musicTransform == null)
            {
                foreach (Transform child in root.transform)
                {
                    musicTransform = child.Find("Music");
                    if (musicTransform != null) break;
                }
            }
            if (musicTransform == null)
            {
                Debug.Log("[SceneLoader] No 'Music' GameObject found in prefab, skipping music setup");
                return;
            }

            var audioSource = musicTransform.GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = musicTransform.gameObject.AddComponent<AudioSource>();
                audioSource.loop = true;
                audioSource.spatialBlend = 0f;
            }

            audioSource.Stop();
            audioSource.clip = null;
            audioSource.playOnAwake = false;
            audioSource.enabled = true;  // Always keep the component enabled; toggle playback via Play/Stop
            SceneryAudioState.MusicSource = audioSource;

            // Always load the clip if a valid path exists, regardless of musicEnabled.
            // This lets the live SetMusicEnabled API toggle playback without re-running the
            // clip load — Play() works on an already-prepared source.
            string musicFile = ResolveAudioPath(info?.musicPath, bundleFolder);
            if (string.IsNullOrEmpty(musicFile) || !File.Exists(musicFile))
            {
                if (!string.IsNullOrWhiteSpace(info?.musicPath))
                    Debug.LogWarning($"[SceneLoader] Music file not found: '{musicFile}'");
                return;
            }

            SceneryAudioState.MusicVolume = info.musicVolume;
            SceneryChanger.Behaviors.UpdateAudioSources.ApplyVolumesNow();
            bool playOnLoad = info.musicEnabled;
            Debug.Log($"[SceneLoader] Loading music: '{musicFile}' volume={info.musicVolume:F2} playOnLoad={playOnLoad}");
            CoroutineRunner.Instance.StartCoroutine(LoadAudio(audioSource, musicFile, "music", playOnLoad));
        }

        static string ResolveAudioPath(string audioPath, string bundleFolder)
        {
            if (string.IsNullOrWhiteSpace(audioPath)) return null;

            if (Path.IsPathRooted(audioPath) && File.Exists(audioPath))
                return audioPath;

            if (!string.IsNullOrEmpty(bundleFolder))
            {
                var relative = Path.Combine(bundleFolder, audioPath);
                if (File.Exists(relative)) return relative;
            }

            return audioPath;
        }

        static IEnumerator LoadAudio(AudioSource source, string filePath, string label, bool playOnLoad)
        {
            var uri = "file:///" + filePath.Replace('\\', '/');
            using (var www = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.MPEG))
            {
                yield return www.SendWebRequest();
                if (www.result != UnityEngine.Networking.UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"[SceneLoader] Failed to load {label} '{filePath}': {www.error}");
                    yield break;
                }
                var clip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(www);
                clip.name = Path.GetFileNameWithoutExtension(filePath);
                source.clip = clip;
                if (playOnLoad) source.Play();
                Debug.Log($"[SceneLoader] Loaded {label}: {clip.name} (volume={source.volume:F2}) playing={source.isPlaying}");
            }
        }

        static void SetupAmbientAudio(GameObject root, AssetInformation info, string bundleFolder)
        {
            var audioTransform = root.transform.Find("AmbientAudio");
            if (audioTransform == null)
            {
                foreach (Transform child in root.transform)
                {
                    audioTransform = child.Find("AmbientAudio");
                    if (audioTransform != null) break;
                }
            }

            // No AmbientAudio transform in the prefab AND no path configured → nothing to do.
            // (We always create the source if a path exists so live SetAmbientAudioEnabled works.)
            bool hasPath = info != null && !string.IsNullOrWhiteSpace(info.ambientAudioPath);
            if (audioTransform == null && !hasPath)
            {
                SceneryAudioState.AmbientAudioSource = null;
                return;
            }

            if (audioTransform == null)
            {
                var go = new GameObject("AmbientAudio");
                go.transform.SetParent(root.transform, false);
                audioTransform = go.transform;
            }

            var audioSource = audioTransform.GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = audioTransform.gameObject.AddComponent<AudioSource>();
                audioSource.loop = true;
                audioSource.spatialBlend = 0f;
            }

            audioSource.Stop();
            audioSource.clip = null;
            audioSource.playOnAwake = false;
            audioSource.enabled = true;  // Always keep the component enabled; toggle playback via Play/Stop
            SceneryAudioState.AmbientAudioSource = audioSource;

            // Always load the clip if a valid path exists, regardless of ambientAudioEnabled.
            // Lets SetAmbientAudioEnabled toggle playback live without re-running the load.
            string audioFile = ResolveAudioPath(info?.ambientAudioPath, bundleFolder);
            if (string.IsNullOrEmpty(audioFile) || !File.Exists(audioFile))
            {
                if (!string.IsNullOrWhiteSpace(info?.ambientAudioPath))
                    Debug.LogWarning($"[SceneLoader] Ambient audio file not found: '{audioFile}'");
                return;
            }

            audioSource.volume = info.ambientAudioVolume;
            SceneryAudioState.AmbientAudioVolume = info.ambientAudioVolume;
            bool playOnLoad = info.ambientAudioEnabled;
            Debug.Log($"[SceneLoader] Loading ambient audio: '{audioFile}' volume={info.ambientAudioVolume:F2} playOnLoad={playOnLoad}");
            CoroutineRunner.Instance.StartCoroutine(LoadAudio(audioSource, audioFile, "ambient audio", playOnLoad));
        }

        static void RebindShadersToGameRuntime(GameObject root)
        {
            try
            {
                int rebound = 0, missed = 0, kept = 0;
                var seen = new HashSet<Material>();
                var missedShaders = new HashSet<string>();
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null || !seen.Add(m)) continue;
                        if (m.shader == null) continue;
                        var name = m.shader.name;
                        var fresh = Shader.Find(name);
                        if (fresh == null) { missed++; missedShaders.Add(name); continue; }
                        if (fresh == m.shader) { kept++; continue; }
                        m.shader = fresh;
                        rebound++;
                    }
                }
                Debug.Log($"[SceneLoader] Shader rebind: rebound={rebound} keptSame={kept} missed={missed} missedNames=[{string.Join(", ", missedShaders)}]");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader] Shader rebind failed: {e.Message}");
            }
        }

        // Targeted dump for objects whose name matches a test pattern (e.g. "Cube" for r_607-style
        // bundle tests). The bright-emission dump filters by HDR>1 to keep noise down, which means
        // test objects with low/LDR emission don't show up there. This complements it: dump every
        // renderer whose name starts with a configured prefix, regardless of emission level, so we
        // can see exactly what shader/keywords/color a "broken" test material has.
        static void DumpNamedRenderers(GameObject root, params string[] namePrefixes)
        {
            try
            {
                int dumped = 0;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    bool match = false;
                    foreach (var prefix in namePrefixes)
                    {
                        if (r.name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) { match = true; break; }
                    }
                    if (!match) continue;

                    foreach (var m in r.sharedMaterials)
                    {
                        var parentChain = new List<string>();
                        var t = r.transform;
                        for (int depth = 0; depth < 5 && t != null; depth++) { parentChain.Add(t.name); t = t.parent; }
                        var hierarchy = string.Join(" < ", parentChain);

                        if (m == null)
                        {
                            Debug.Log($"[SceneLoader][NamedDump] '{r.name}' (hier='{hierarchy}') mat=<null>");
                            continue;
                        }
                        var em = m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor") : (Color?)null;
                        var hasEmissionMap = m.HasProperty("_EmissionMap") ? (m.GetTexture("_EmissionMap") != null ? "yes" : "null") : "no-prop";
                        var giFlags = m.globalIlluminationFlags;
                        var keywords = string.Join(",", m.shaderKeywords);

                        Debug.Log($"[SceneLoader][NamedDump] '{r.name}' (hier='{hierarchy}') " +
                                  $"layer={r.gameObject.layer}({LayerMask.LayerToName(r.gameObject.layer)}) " +
                                  $"active={r.gameObject.activeInHierarchy} enabled={r.enabled} " +
                                  $"forceOff={r.forceRenderingOff} shadowMode={r.shadowCastingMode} " +
                                  $"mat='{m.name}' shader='{m.shader?.name}' em={(em?.ToString() ?? "<no-prop>")} emMap={hasEmissionMap} " +
                                  $"GI={giFlags} keywords=[{keywords}]");
                        dumped++;
                        if (dumped >= 30) { Debug.Log("[SceneLoader][NamedDump] (capped at 30 entries)"); return; }
                    }
                }
                Debug.Log($"[SceneLoader][NamedDump] Total renderers matching prefixes [{string.Join(",", namePrefixes)}]: {dumped}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader][NamedDump] failed: {e.Message}");
            }
        }

        // Dump full state of every renderer whose material has bright emission (HDR>1) — useful
        // when emission appears mechanically set up (keyword on, color non-black) but produces no
        // visible glow in-game. The standard "first 5 samples" in RestoreEmissionKeyword can miss
        // the renderer that's actually broken; this dumps every candidate so we can spot the
        // outlier (wrong shader, wrong layer, forceRenderingOff, etc.) without guessing.
        // Cheap because emission-color>1 materials are rare; if it ever gets noisy in a busy
        // scene we'll add a config gate.
        static void DumpBrightEmissionRenderers(GameObject root)
        {
            try
            {
                int dumped = 0;
                var seenMaterials = new HashSet<Material>();
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) continue;
                        if (!m.HasProperty("_EmissionColor")) continue;
                        var em = m.GetColor("_EmissionColor");
                        if (em.maxColorComponent <= 1f) continue; // only HDR-bright ones
                        if (!seenMaterials.Add(m) && dumped > 0)
                        {
                            // Still want to log shared-material reuse on a *different* renderer,
                            // since the renderer state itself may be why it's invisible.
                        }

                        var parentChain = new List<string>();
                        var t = r.transform;
                        for (int depth = 0; depth < 5 && t != null; depth++) { parentChain.Add(t.name); t = t.parent; }
                        var hierarchy = string.Join(" < ", parentChain);

                        var hasEmissionMap = m.HasProperty("_EmissionMap") ? (m.GetTexture("_EmissionMap") != null ? "yes" : "null") : "no-prop";
                        var giFlags = m.globalIlluminationFlags;
                        var keywords = string.Join(",", m.shaderKeywords);

                        Debug.Log($"[SceneLoader][EmissionDump] '{r.name}' (hier='{hierarchy}') " +
                                  $"layer={r.gameObject.layer}({LayerMask.LayerToName(r.gameObject.layer)}) " +
                                  $"active={r.gameObject.activeInHierarchy} enabled={r.enabled} " +
                                  $"forceOff={r.forceRenderingOff} shadowMode={r.shadowCastingMode} " +
                                  $"mat='{m.name}' shader='{m.shader?.name}' em={em} emMap={hasEmissionMap} " +
                                  $"GI={giFlags} keywords=[{keywords}]");
                        dumped++;
                        if (dumped >= 30) { Debug.Log("[SceneLoader][EmissionDump] (capped at 30 entries)"); return; }
                    }
                }
                Debug.Log($"[SceneLoader][EmissionDump] Total bright-emission renderers dumped: {dumped}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader][EmissionDump] failed: {e.Message}");
            }
        }

        // Re-enable the _EMISSION shader keyword on materials whose emission color is non-black.
        // Unity's asset bundle pipeline frequently strips the _EMISSION variant or clears the
        // keyword across the serialize/deserialize cycle, so a bundle author's emissive material
        // can come out the other side with the color set but no visible glow. RebindShadersToGameRuntime
        // already swapped each shader for the runtime instance (which has all variants compiled in),
        // so by now Shader.Find has resolved a complete URP/Lit — we just need to flip the keyword
        // back on. Also force GI flags to None: Baked emission requires lightmaps that don't ship
        // with asset bundles, and Realtime requires Enlighten realtime GI which Puck doesn't run.
        // Conservative: only touches materials with a non-black emission color, so we can't
        // accidentally light up surfaces whose authors intentionally left emission "off".
        static void RestoreEmissionKeyword(GameObject root)
        {
            try
            {
                int forcedOn = 0, alreadyOn = 0, blackSkipped = 0, noProperty = 0, mapBound = 0;
                var seen = new HashSet<Material>();
                var samples = new List<string>();
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null || !seen.Add(m)) continue;
                        if (!m.HasProperty("_EmissionColor")) { noProperty++; continue; }

                        var em = m.GetColor("_EmissionColor");
                        if (em.maxColorComponent <= 0f) { blackSkipped++; continue; }

                        bool wasEnabled = m.IsKeywordEnabled("_EMISSION");
                        m.EnableKeyword("_EMISSION");
                        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;

                        // Diagnostic: keyword broadening reverted. If the runtime debug cubes
                        // glow again after this revert, then enabling _METALLICSPECGLOSSMAP /
                        // _OCCLUSIONMAP on bundle materials was somehow regressing emission
                        // rendering globally (suspect: shader variant cache interaction).

                        // URP/Lit and Complex Lit's emission code samples _EmissionMap and
                        // multiplies by _EmissionColor. If the slot is null and the shader's
                        // default-white binding didn't kick in (which happens after our runtime
                        // shader swap in RebindShadersToGameRuntime), the sample returns black
                        // and zeros out the emission no matter how bright the color is. Bind
                        // Texture2D.whiteTexture so 1×emissionColor=emissionColor and the
                        // emission path renders as authored.
                        if (m.HasProperty("_EmissionMap") && m.GetTexture("_EmissionMap") == null)
                        {
                            m.SetTexture("_EmissionMap", Texture2D.whiteTexture);
                            mapBound++;
                        }

                        if (wasEnabled) alreadyOn++;
                        else forcedOn++;

                        // Capture a handful of representative samples so r_607-style bundle
                        // issues are diagnosable from logs alone (no Puck attach needed).
                        if (samples.Count < 5)
                            samples.Add($"'{m.name}' shader='{m.shader?.name ?? "<null>"}' em={em} wasEnabled={wasEnabled}");
                    }
                }
                Debug.Log($"[SceneLoader] Emission restore: forcedOn={forcedOn} alreadyOn={alreadyOn} mapBound={mapBound} blackSkipped={blackSkipped} noEmissionProperty={noProperty}");
                if (samples.Count > 0)
                    Debug.Log($"[SceneLoader] Emission samples: {string.Join(" | ", samples)}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader] Emission restore failed: {e.Message}");
            }
        }

        // Flip renderPostProcessing on every Camera so URP actually runs the post-process stack
        // (bloom, tonemapping, etc.). The toggle defaults off per-camera in URP, so without this
        // any Volume the bundle ships — Bloom, color grading, vignette — silently does nothing.
        // We only enable the per-camera flag; the bundle is responsible for providing the Volume.
        static void EnableCameraPostProcessing()
        {
            try
            {
                int enabled = 0, already = 0, noData = 0;
                foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                {
                    if (cam == null) continue;
                    var data = cam.GetUniversalAdditionalCameraData();
                    if (data == null) { noData++; continue; }
                    if (data.renderPostProcessing) already++;
                    else { data.renderPostProcessing = true; enabled++; }
                }
                Debug.Log($"[SceneLoader] Camera post-processing: enabled={enabled} already={already} noURPData={noData}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader] EnableCameraPostProcessing failed: {e.Message}");
            }
        }

        static void DumpStagedRoot(GameObject root)
        {
            try
            {
                var t = root.transform;
                var renderers = root.GetComponentsInChildren<Renderer>(true);
                int enabledRenderers = 0;
                Bounds combined = default;
                bool first = true;
                int magentaShaderCount = 0;
                int nullMatCount = 0;
                var layerHist = new Dictionary<int, int>();
                var shaderHist = new Dictionary<string, int>();
                foreach (var r in renderers)
                {
                    if (r.enabled && r.gameObject.activeInHierarchy) enabledRenderers++;
                    if (first) { combined = r.bounds; first = false; }
                    else combined.Encapsulate(r.bounds);

                    int layer = r.gameObject.layer;
                    if (!layerHist.ContainsKey(layer)) layerHist[layer] = 0;
                    layerHist[layer]++;

                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) { nullMatCount++; continue; }
                        var sh = m.shader;
                        var sname = sh?.name ?? "<null>";
                        if (!shaderHist.ContainsKey(sname)) shaderHist[sname] = 0;
                        shaderHist[sname]++;
                        if (sh == null || sname == "Hidden/InternalErrorShader" || sname.StartsWith("Hidden/"))
                            magentaShaderCount++;
                    }
                }
                Debug.Log($"[SceneLoader] Staged root '{root.name}' active={root.activeSelf}/{root.activeInHierarchy} pos={t.position} scale={t.lossyScale} renderers={renderers.Length} enabled={enabledRenderers} bounds={(first ? "n/a" : combined.ToString())} nullMats={nullMatCount} brokenShaders={magentaShaderCount}");
                Debug.Log($"[SceneLoader] Container '{root.transform.parent?.name}' active={root.transform.parent?.gameObject.activeInHierarchy} scene='{root.scene.name}'");

                // Layer histogram + names
                var layerStr = string.Join(", ", layerHist.OrderByDescending(kv => kv.Value).Select(kv => $"{kv.Key}({LayerMask.LayerToName(kv.Key)})={kv.Value}"));
                Debug.Log($"[SceneLoader] Renderer layer histogram: {layerStr}");

                // Shader histogram
                var shaderStr = string.Join(", ", shaderHist.OrderByDescending(kv => kv.Value).Take(8).Select(kv => $"'{kv.Key}'={kv.Value}"));
                Debug.Log($"[SceneLoader] Top shaders in use: {shaderStr}");

                // Cameras: which layers do they render? Frustum?
                foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                {
                    Debug.Log($"[SceneLoader] Camera '{cam.name}' enabled={cam.enabled} cullingMask=0x{cam.cullingMask:X8} far={cam.farClipPlane} pos={cam.transform.position}");
                    // For each layer the renderers use, say whether this camera renders it
                    foreach (var kv in layerHist)
                    {
                        bool sees = (cam.cullingMask & (1 << kv.Key)) != 0;
                        if (!sees)
                            Debug.LogWarning($"[SceneLoader]   Camera '{cam.name}' does NOT render layer {kv.Key} ({LayerMask.LayerToName(kv.Key)}) — {kv.Value} renderers there");
                    }
                }

                // First few children
                int childDump = 0;
                foreach (Transform c in t)
                {
                    if (childDump++ >= 8) break;
                    var rends = c.GetComponentsInChildren<Renderer>(true).Length;
                    Debug.Log($"[SceneLoader]   child[{childDump - 1}] '{c.name}' active={c.gameObject.activeInHierarchy} layer={c.gameObject.layer}({LayerMask.LayerToName(c.gameObject.layer)}) pos={c.position} scale={c.lossyScale} rendersInTree={rends}");
                }

                // ShadowCastingMode + forceRenderingOff histograms
                var shadowHist = new Dictionary<UnityEngine.Rendering.ShadowCastingMode, int>();
                int forceOffCount = 0;
                int nullMeshCount = 0;
                int zeroVertCount = 0;
                int meshFilterCount = 0;
                foreach (var r in renderers)
                {
                    var mode = r.shadowCastingMode;
                    if (!shadowHist.ContainsKey(mode)) shadowHist[mode] = 0;
                    shadowHist[mode]++;
                    if (r.forceRenderingOff) forceOffCount++;

                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null)
                    {
                        meshFilterCount++;
                        if (mf.sharedMesh == null) nullMeshCount++;
                        else if (mf.sharedMesh.vertexCount == 0) zeroVertCount++;
                    }
                }
                var shadowStr = string.Join(", ", shadowHist.Select(kv => $"{kv.Key}={kv.Value}"));
                Debug.Log($"[SceneLoader] ShadowCastingMode histogram: {shadowStr}; forceRenderingOff={forceOffCount}; meshFilters={meshFilterCount} nullMesh={nullMeshCount} zeroVerts={zeroVertCount}");

                // Sample a few individual mesh renderers at world position so we can see WHERE they are
                int sampleN = Math.Min(5, renderers.Length);
                for (int i = 0; i < sampleN; i++)
                {
                    var r = renderers[i];
                    var mf = r.GetComponent<MeshFilter>();
                    var mesh = mf != null ? mf.sharedMesh : null;
                    var matName = r.sharedMaterial != null ? r.sharedMaterial.name : "<null>";
                    var shaderName = r.sharedMaterial != null && r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "<null>";
                    Debug.Log($"[SceneLoader] Sample[{i}] '{r.name}' worldPos={r.transform.position} bounds={r.bounds} mesh='{(mesh != null ? mesh.name : "<null>")}' verts={(mesh != null ? mesh.vertexCount : 0)} mat='{matName}' shader='{shaderName}' enabled={r.enabled} shadowMode={r.shadowCastingMode}");
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneLoader] DumpStagedRoot failed: {e.Message}");
            }
        }

        // Escape hatch: set false to disable bundle crowd spawning entirely (vanilla crowd
        // removal still runs). The b1153 "guy at center ice" was the scan matching Crowd*
        // bundle names (reverted) and members facing backwards (fixed by the 180° flip).
        const bool SpawnBundleCrowd = true;

        // The crowd manager (CrowdManager on b1153+, SpectatorManager before) is a
        // MonoBehaviourSingleton — DontDestroyOnLoad — so its density field OUTLIVES the scene.
        // Bumping it to 1.0 for a custom arena and never restoring it meant every vanilla
        // server visited afterwards spawned a spectator in every seat: 4x the crowd meshes,
        // reported as "FPS tanks on vanilla servers after visiting a scenery server" (500->200,
        // confirmed 2026-08-22 with FpsMeter). Save the vanilla value on first bump and put it
        // back whenever the loaded scenery is torn down.
        static float? _savedCrowdDensity;

        // Reflection, not the manager's .Instance — MonoBehaviourSingleton<T>.Instance has been
        // seen to throw TypeLoadException at runtime (generic inflation).
        static Traverse ResolveCrowdDensityField()
        {
            var mgrType = AccessTools.TypeByName("CrowdManager")
                          ?? AccessTools.TypeByName("SpectatorManager");
            if (mgrType == null) return null;

            var mgrObj = UnityEngine.Object.FindFirstObjectByType(mgrType);
            if (mgrObj == null) return null;

            var density = Traverse.Create(mgrObj).Field("crowdDensity");
            if (!density.FieldExists())
                density = Traverse.Create(mgrObj).Field("spectatorDensity");
            return density.FieldExists() ? density : null;
        }

        static void BumpCrowdDensity()
        {
            try
            {
                var density = ResolveCrowdDensityField();
                if (density == null) return;

                if (!_savedCrowdDensity.HasValue)
                    _savedCrowdDensity = density.GetValue<float>();
                density.SetValue(1.0f);
                Debug.Log($"[SceneLoader] Crowd density -> 1.0 (vanilla {_savedCrowdDensity.Value:F2} saved for restore)");
            }
            catch (Exception e) { Debug.LogWarning($"[SceneLoader] Could not set crowd density: {e.Message}"); }
        }

        /// <summary>Puts the game's crowd density back to the pre-bump value. Safe to call when
        /// nothing was bumped. Runs on every scenery teardown (unload + scene transition).</summary>
        public static void RestoreCrowdDensity()
        {
            if (!_savedCrowdDensity.HasValue) return;
            try
            {
                var density = ResolveCrowdDensityField();
                if (density == null) return; // manager gone entirely; nothing to restore on

                density.SetValue(_savedCrowdDensity.Value);
                Debug.Log($"[SceneLoader] Crowd density restored to {_savedCrowdDensity.Value:F2}");
                _savedCrowdDensity = null;
            }
            catch (Exception e) { Debug.LogWarning($"[SceneLoader] Could not restore crowd density: {e.Message}"); }
        }

        static IEnumerator SpawnSpectatorsFromStagedRoot(GameObject stagedRoot, int token)
        {
            Debug.Log($"[SceneLoader] Spectators: entry (token={token}, currentToken={RinkSceneState.CurrentLoadToken}, stagedRoot={(stagedRoot != null ? stagedRoot.name : "<null>")})");
            if (token != RinkSceneState.CurrentLoadToken) yield break;
            if (stagedRoot == null) { Debug.LogWarning("[SceneLoader] Spectators: staged root is null"); yield break; }

            yield return null; // let one frame settle so children are awake

            // b1117: SpectatorPosition/SpectatorManager renamed to CrowdPosition/CrowdManager
            // (density field spectatorDensity -> crowdDensity). Registration flow is unchanged:
            // the component's Start() fires the position-spawned event and the manager spawns a
            // member per position, gated by density — so density must be bumped BEFORE tagging.
            // Resolve new names first, fall back to old ones so this works on both builds.
            var spectatorPositionType = AccessTools.TypeByName("CrowdPosition")
                                        ?? AccessTools.TypeByName("SpectatorPosition");
            if (spectatorPositionType == null)
            {
                Debug.LogWarning("[SceneLoader] Type 'CrowdPosition'/'SpectatorPosition' not found at runtime; skipping spectators.");
                yield break;
            }

            // b1153: vanilla CrowdPositions self-register on Start and CrowdManager spawns a
            // "Crowd Member(Clone)" per position — name-based hiding can't catch these. Destroy
            // the vanilla position components (everything outside the bundle root): OnDestroy
            // fires the despawn event and CrowdManager removes the paired member itself.
            try
            {
                int removedVanilla = 0;
                foreach (var obj in UnityEngine.Object.FindObjectsByType(spectatorPositionType, FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    var comp = obj as Component;
                    if (comp == null) continue;
                    if (comp.transform.IsChildOf(stagedRoot.transform)) continue;
                    UnityEngine.Object.Destroy(comp);
                    removedVanilla++;
                }
                Debug.Log($"[SceneLoader] Spectators: removed {removedVanilla} vanilla crowd position(s)");
            }
            catch (Exception e) { Debug.LogWarning($"[SceneLoader] Vanilla crowd cleanup failed: {e.Message}"); }

            if (!SpawnBundleCrowd)
            {
                Debug.Log("[SceneLoader] Spectators: bundle crowd spawning disabled; skipping tagging");
                yield break;
            }

            BumpCrowdDensity();

            // Walk the entire staged prefab and find any transform whose name starts with "Spectator"
            // (excluding organizational parents named with Column/Row). This is OUR bundle-authoring
            // convention — the game's Spectator->Crowd rename does not apply to marker names, so do
            // NOT match "Crowd*" here (a bundle audio node or group named Crowd* would spawn a stray).
            var allTransforms = stagedRoot.GetComponentsInChildren<Transform>(true);
            var spots = new List<Transform>();
            var nameSamples = new List<string>();
            foreach (var tr in allTransforms)
            {
                if (tr.name.StartsWith("Spectator", StringComparison.OrdinalIgnoreCase) &&
                    !tr.name.Contains("Column") && !tr.name.Contains("Row") &&
                    !tr.name.Contains("SpectatorList", StringComparison.OrdinalIgnoreCase) &&
                    !tr.name.Contains("SpectatorLocations", StringComparison.OrdinalIgnoreCase))
                {
                    spots.Add(tr);
                }
                else if (tr.name.IndexOf("spec", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         tr.name.IndexOf("audience", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         tr.name.IndexOf("fan", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         tr.name.IndexOf("seat", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (nameSamples.Count < 20) nameSamples.Add(tr.name);
                }
            }

            Debug.Log($"[SceneLoader] Spectators: scanned {allTransforms.Length} transforms, found {spots.Count} 'Spectator*' spots");
            if (spots.Count == 0)
            {
                if (nameSamples.Count > 0)
                    Debug.LogWarning($"[SceneLoader] No 'Spectator*' spots — possible alternate names in bundle: [{string.Join(", ", nameSamples)}]");
                else
                    Debug.LogWarning("[SceneLoader] No spectator-like transforms found in bundle. Bundle may not contain spectator markers.");
                yield break;
            }

            // b1153: CrowdManager spawns the member with the marker's rotation, and the new
            // "Crowd Member" prefab faces the opposite way to the old Spectator mesh — bundles
            // were authored for the old facing, so flip each marker 180° when tagging.
            bool flipForCrowd = spectatorPositionType.Name == "CrowdPosition";

            int tagged = 0, skipped = 0;
            foreach (var child in spots)
            {
                if (child.GetComponent(spectatorPositionType) != null) { skipped++; continue; }

                var plane = child.Find("Plane");
                if (plane != null) UnityEngine.Object.Destroy(plane.gameObject);

                if (flipForCrowd)
                    child.rotation *= Quaternion.Euler(0f, 180f, 0f);
                child.gameObject.AddComponent(spectatorPositionType);
                tagged++;
            }
            Debug.Log($"[SceneLoader] Spectators: tagged={tagged} alreadyTagged={skipped} flipped={flipForCrowd}");
        }

        static IEnumerator SpawnSpectatorsWhenLocationsReady(int token, float timeoutSec)
        {
            float t0 = Time.realtimeSinceStartup;
            Transform locations = null;

            while (token == RinkSceneState.CurrentLoadToken &&
                   locations == null &&
                   Time.realtimeSinceStartup - t0 < timeoutSec)
            {
                // robust search including inactive:
                var all = Resources.FindObjectsOfTypeAll<Transform>();
                locations = all.FirstOrDefault(t => t && t.name == "SpectatorLocations");
                if (!locations) yield return null;
            }

            if (token != RinkSceneState.CurrentLoadToken) yield break; // superseded
            if (!locations)
            {
                Debug.LogWarning("[SceneLoader] Timed out waiting for SpectatorLocations; skipping spectators.");
                yield break;
            }

            yield return null; // let children finish Awake/Start

            // Use reflection to avoid MonoBehaviourSingleton<T>.Instance generic inflation TLE.
            var smType = AccessTools.TypeByName("SpectatorManager");
            var mgr = smType != null ? UnityEngine.Object.FindFirstObjectByType(smType) : null;
            if (!mgr) { Debug.LogWarning("[SceneLoader] SpectatorManager missing."); yield break; }

            // Bump density so most positions actually get a spectator (default is 0.25)
            BumpCrowdDensity();

            // PuckNew: spectators register themselves via SpectatorPosition.Start() ->
            // Event_OnSpectatorPositionSpawned -> SpectatorManager.RegisterSpectatorPosition.
            // The bundle's spots are plain Transforms named "Spectator*"; tag each with a
            // SpectatorPosition component and the game does the rest.
            // Resolve via reflection because SpectatorPosition isn't visible at compile time.
            var spectatorPositionType = AccessTools.TypeByName("SpectatorPosition");
            if (spectatorPositionType == null)
            {
                Debug.LogWarning("[SceneLoader] Type 'SpectatorPosition' not found at runtime; skipping spectators.");
                yield break;
            }

            int tagged = 0, skipped = 0;
            foreach (var child in locations.GetComponentsInChildren<Transform>(true))
            {
                if (child == locations) continue;
                if (!child.name.StartsWith("Spectator")) continue;
                if (child.name.Contains("Column") || child.name.Contains("Row")) continue;
                if (child.GetComponent(spectatorPositionType) != null) { skipped++; continue; }

                var plane = child.Find("Plane");
                if (plane != null) UnityEngine.Object.Destroy(plane.gameObject);

                child.gameObject.AddComponent(spectatorPositionType);
                tagged++;
            }
            Debug.Log($"[SceneLoader] Spectators: tagged={tagged} alreadyTagged={skipped}");
        }
        static void ClearLegacyOutsideContainer()
        {
            DestroyIfExistsByName("SpectatorList");
            DestroyIfExistsByName("SpectatorLocations"); // default markers                                                   // add others you know about (e.g., “HangarRoot”) if RemoveHangar doesn’t catch them
        }

        static void DestroyIfExistsByName(string name)
        {
            var all = Resources.FindObjectsOfTypeAll<GameObject>();
            foreach (var go in all)
                if (go && go.name == name && go.scene.IsValid())
                    UnityEngine.Object.Destroy(go);
        }
    }
}