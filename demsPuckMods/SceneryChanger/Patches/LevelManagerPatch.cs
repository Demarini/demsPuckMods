using SceneryChanger.Helpers;
using System;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace SceneryChanger.Patches
{
    /// <summary>
    /// Arena lights + goal crowd cheer driven by the game phase.
    /// B1494+: LevelController and its Event_Everyone_OnGameStateChanged are gone; the game triggers the
    /// typed GameStateChanged event (Everyone scope) instead, so this is an EventManager subscription
    /// rather than a Harmony patch. Class name kept: RinkOnlyPruner calls ResetCaches().
    /// </summary>
    static class Patch_LevelController
    {
        static bool? _lastOn;
        static GameObject _arenaLights;
        static bool _arenaLightsSearched;
        static AudioSource _cachedCrowdSource;
        static bool _crowdSourceSearched;
        static bool _subscribed;

        public static void Subscribe()
        {
            if (_subscribed) return;
            EventManager.Subscribe<GameStateChanged>(OnGameStateChanged);
            _subscribed = true;
        }

        public static void Unsubscribe()
        {
            if (!_subscribed) return;
            EventManager.Unsubscribe<GameStateChanged>(OnGameStateChanged);
            _subscribed = false;
        }

        static void OnGameStateChanged(GameStateChanged message)
        {
            try
            {
                var nm = NetworkManager.Singleton;
                if (nm != null && !nm.IsClient) return;

                GamePhase gamePhase = message.NewGameState.Phase;
                bool isCheering = gamePhase == GamePhase.BlueScore
                               || gamePhase == GamePhase.RedScore
                               || gamePhase == GamePhase.GameOver;
                ToggleCheer(isCheering);

                bool turnOn = gamePhase == GamePhase.BlueScore
                           || gamePhase == GamePhase.RedScore
                           || gamePhase == GamePhase.Warmup
                           || gamePhase == GamePhase.FaceOff;
                if (_lastOn.HasValue && _lastOn.Value == turnOn) return;
                _lastOn = turnOn;

                if (_arenaLights == null)
                {
                    if (_arenaLightsSearched) return;
                    _arenaLightsSearched = true;
                    _arenaLights = ArenaLightUtil.FindArenaLights();
                    if (_arenaLights != null)
                        ResetCrowdSourceCache();
                }
                if (_arenaLights == null) return;
                if (_arenaLights.activeSelf != turnOn)
                    _arenaLights.SetActive(turnOn);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneryLoader] GameStateChanged handler error: {e}");
            }
        }

        public static AudioSource FindGoalCrowdSource()
        {
            if (_cachedCrowdSource != null) return _cachedCrowdSource;
            if (_crowdSourceSearched) return null;
            _crowdSourceSearched = true;
            var root = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                             .FirstOrDefault(t => t.name.Contains("HockeyArenaRoot"));
            if (root == null) return null;
            var noise = root.GetComponentsInChildren<Transform>(true)
                            .FirstOrDefault(t => t.name == "GoalCrowdNoise");
            if (noise == null) return null;
            _cachedCrowdSource = noise.GetComponent<AudioSource>();
            return _cachedCrowdSource;
        }

        public static void ResetCaches()
        {
            _cachedCrowdSource = null;
            _crowdSourceSearched = false;
            _arenaLights = null;
            _arenaLightsSearched = false;
            _lastOn = null;
        }

        public static void ResetCrowdSourceCache()
        {
            _cachedCrowdSource = null;
            _crowdSourceSearched = false;
        }

        public static void ToggleCheer(bool on)
        {
            var src = FindGoalCrowdSource();
            if (src == null) return;
            if (on)
            {
                src.gameObject.SetActive(true);
                src.enabled = true;
                src.Play();
            }
            else
            {
                src.Stop();
                src.gameObject.SetActive(false);
                src.enabled = false;
            }
        }
    }
}
