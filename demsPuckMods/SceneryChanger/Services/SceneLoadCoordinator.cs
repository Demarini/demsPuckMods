using SceneryChanger.Behaviors;
using SceneryChanger.Model;
using SceneryLoader.Behaviors;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneryChanger.Services
{
    public static class SceneLoadCoordinator
    {
        public static float ServerWindowSec = 3f;

        static bool _waiting;
        static float _deadline;
        static SceneInformation _serverSI;
        static SceneSignature _serverSig;
        static SceneSignature _pendingSig;
        static bool _practice;
        static Coroutine _waitCo;     // NEW: handle so we can cancel the waiter

        /// <summary>
        /// Clears RinkSceneState (current source, scene info, active root, bundle refs) and
        /// fires <see cref="PublicAPI.SceneryLoaderAPI.OnSceneUnloaded"/> if anything was loaded.
        /// Idempotent — safe to call when state is already empty.
        ///
        /// Call this whenever a Unity scene transition invalidates the previously-loaded rink
        /// scene (any non-rink scene means no active server scene; a fresh level_default load
        /// destroyed the prior scene root).
        /// </summary>
        public static void ClearActiveSceneState()
        {
            // The crowd manager persists across scenes; put its density back before the new
            // scene's crowd positions run Start() and spawn at our bumped value. sceneLoaded
            // fires before Start, so this lands in time. Runs BEFORE the CurrentSource check:
            // the density is bumped mid-load-flow but CurrentSource is only set at the end,
            // so a disconnect or superseded load inside that window would otherwise leave the
            // bump behind. Self-guarded — a no-op when nothing was bumped.
            RinkSceneLoader.RestoreCrowdDensity();

            if (RinkSceneState.CurrentSource == LoadSource.None) return;

            RinkSceneState.CurrentSource = LoadSource.None;
            RinkSceneState.CurrentScene = null;
            RinkSceneState.ActiveRoot = null;
            RinkSceneState.LastBundleName = null;
            RinkSceneState.LastBundleFolder = null;
            try { PublicAPI.SceneryLoaderAPI.NotifyUnloaded(); }
            catch (Exception ex) { Debug.LogWarning($"[Coordinator] NotifyUnloaded threw: {ex.Message}"); }
        }

        public static void OnSceneLoaded(Scene scene, bool isPractice, SceneInformation localSI)
        {
            ClearActiveSceneState();

            if (!scene.name.Equals("level_default", StringComparison.OrdinalIgnoreCase)) { Reset(); return; }

            _practice = isPractice;
            _serverSI = null; _serverSig = null;
            _pendingSig = null;

            if (_practice)
            {
                if (localSI != null && localSI.useSceneLocally)
                    RequestLoad(scene, localSI, "LOCAL (practice)", LoadSource.LocalConfig);
                return;
            }

            // start window
            _waiting = true;
            _deadline = Time.realtimeSinceStartup + ServerWindowSec;

            // ensure only one waiter running
            if (_waitCo != null) CoroutineRunner.Instance.StopCoroutine(_waitCo);
            _waitCo = CoroutineRunner.Instance.StartCoroutine(WaitForServerThenChoose(scene, localSI));
        }

        public static void OnServerSceneDirective(SceneInformation siFromServer)
        {
            if (siFromServer == null) return;

            var sig = new SceneSignature(siFromServer);

            // If already requested same scene, ignore
            if (_pendingSig != null && sig.Equals(_pendingSig)) return;

            _serverSI = siFromServer;
            _serverSig = sig;

            if (_waiting)
            {
                // PREEMPT: stop the waiter and load immediately from server
                _waiting = false;
                if (_waitCo != null) { CoroutineRunner.Instance.StopCoroutine(_waitCo); _waitCo = null; }

                // pick server instantly
                RequestLoad(RinkOnlyPruner.scene, siFromServer, "SERVER (preempt)", LoadSource.Server);
            }
            else
            {
                // Window elapsed; policy: ignore or supersede.
                // If you want to supersede even after local load, do it here:
                // RequestLoad(RinkOnlyPruner.scene, siFromServer, "SERVER (late supersede)");
                Debug.Log("[Coordinator] Server directive arrived after window; ignoring.");
            }
        }

        public static void OnSceneUnloaded() => Reset();

        static void Reset()
        {
            _waiting = false;
            _serverSI = null; _serverSig = null; _pendingSig = null;
            if (_waitCo != null) { CoroutineRunner.Instance.StopCoroutine(_waitCo); _waitCo = null; }
        }

        static IEnumerator WaitForServerThenChoose(Scene scene, SceneInformation localSI)
        {
            while (_waiting && Time.realtimeSinceStartup < _deadline)
                yield return null;

            _waiting = false; _waitCo = null;

            // Prefer server if it arrived during window, else local (if allowed)
            var chosen = _serverSI ?? (localSI != null && localSI.useSceneLocally ? localSI : null);
            if (chosen == null)
            {
                Debug.Log($"[Coordinator] No server directive and local disabled; idle. (localSI null? {localSI == null}, useSceneLocally={localSI?.useSceneLocally})");
                yield break;
            }

            var sig = new SceneSignature(chosen);
            if (_pendingSig != null && sig.Equals(_pendingSig)) { Debug.Log("[Coordinator] Duplicate request; skip."); yield break; }

            var source = _serverSI != null ? LoadSource.Server : LoadSource.LocalConfig;
            RequestLoad(scene, chosen, _serverSI != null ? "SERVER" : "LOCAL (timeout)", source);
        }

        static void RequestLoad(Scene scene, SceneInformation si, string sourceTag, LoadSource source)
        {
            if (NetworkManager.Singleton.IsServer && !NetworkManager.Singleton.IsClient)
            {
                Debug.Log("Is Server and Not Client, Don't Load");
                return;
            }
            else
            {
                Debug.Log("Is Client, Load Scene");
            }


            var sig = new SceneSignature(si);
            _pendingSig = sig;
            Debug.Log($"[Coordinator] Requesting load: {sourceTag} -> {sig}");
            RinkSceneLoader.LoadSceneAsync(scene, si, source);
        }
    }
}