using System;
using System.Collections.Generic;
using UnityEngine;
using SM = UnityEngine.SceneManagement;

namespace FpsMeter
{
    /// <summary>
    /// Logs a frame-rate summary line every window (5s) to Player.log:
    ///
    ///   [FpsMeter] scene=level_default avg=498.2 low1%=311.0 worst=6.8ms frames=2489
    ///
    /// avg    - frames / elapsed wall time
    /// low1%  - FPS equivalent of the 99th-percentile frame time (the "feel" number)
    /// worst  - single slowest frame in the window
    ///
    /// Scene transitions and vsync/target-frame-rate caps are logged so sessions can be
    /// separated when reading the log after a multi-server test run.
    /// </summary>
    public class FpsSampler : MonoBehaviour
    {
        const float WindowSeconds = 5f;

        static FpsSampler _instance;

        readonly List<float> _frameTimes = new List<float>(4096);
        float _windowElapsed;
        int _lastVsync = -1;
        int _lastTargetFps = int.MinValue;

        public static void Install()
        {
            if (_instance != null) return;
            var go = new GameObject("~FpsMeter");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _instance = go.AddComponent<FpsSampler>();

            SM.SceneManager.sceneLoaded -= OnSceneLoaded;
            SM.SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public static void Uninstall()
        {
            SM.SceneManager.sceneLoaded -= OnSceneLoaded;
            if (_instance == null) return;
            UnityEngine.Object.Destroy(_instance.gameObject);
            _instance = null;
        }

        static void OnSceneLoaded(SM.Scene scene, SM.LoadSceneMode mode)
        {
            Debug.Log($"[FpsMeter] ---- scene loaded: {scene.name} ({mode}) ----");
            if (_instance != null) _instance.ResetWindow();
        }

        void ResetWindow()
        {
            _frameTimes.Clear();
            _windowElapsed = 0f;
        }

        void Update()
        {
            // unscaledDeltaTime so replays/slow motion don't skew the numbers
            float dt = Time.unscaledDeltaTime;
            if (dt <= 0f) return;

            _frameTimes.Add(dt);
            _windowElapsed += dt;

            LogCapsIfChanged();

            if (_windowElapsed < WindowSeconds) return;

            int frames = _frameTimes.Count;
            if (frames > 0)
            {
                float avg = frames / _windowElapsed;

                _frameTimes.Sort();
                float p99 = _frameTimes[Mathf.Clamp(Mathf.CeilToInt(frames * 0.99f) - 1, 0, frames - 1)];
                float worst = _frameTimes[frames - 1];

                Debug.Log($"[FpsMeter] scene={SM.SceneManager.GetActiveScene().name} " +
                          $"avg={avg:F1} low1%={1f / p99:F1} worst={worst * 1000f:F1}ms frames={frames}");
            }

            ResetWindow();
        }

        void LogCapsIfChanged()
        {
            int vsync = QualitySettings.vSyncCount;
            int target = Application.targetFrameRate;
            if (vsync == _lastVsync && target == _lastTargetFps) return;

            _lastVsync = vsync;
            _lastTargetFps = target;
            Debug.Log($"[FpsMeter] caps: vSyncCount={vsync} targetFrameRate={target}");
        }
    }
}
