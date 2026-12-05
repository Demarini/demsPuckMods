using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using demsInputControl.InputControl;
using demsInputControl.Logging;
using demsInputControl.Singletons;

namespace demsInputControl
{
    /// <summary>
    /// Artificial input latency (DelayInputs config).
    ///
    /// B1494+ ships its own practice latency simulator: every input RPC goes through
    /// PlayerInput.latencySimulator (InputLatencySimulator), which delays when
    /// PracticeLatencyUtils.IsSimulating() and by SettingsManager.PracticeLatency milliseconds.
    /// Instead of re-implementing the whole input tick as before, this layers the mod's latency
    /// (base + per-send jitter + optional spike) onto that simulator with two small patches:
    ///   - IsSimulating() → true while the mod's latency is active
    ///   - SettingsManager.PracticeLatency getter → game value + mod latency while active
    /// Side effect: while active, the SIMULATED PING slider in Settings shows the combined value.
    /// </summary>
    public static class ModLatency
    {
        private static float _pingSpikeEndTime = -1f;
        private static float _pingSpikeExtraLatency = 0f;

        public static bool IsActive
        {
            get
            {
                var cfg = ConfigData.Instance?.DelayInputs;
                if (cfg == null || cfg.ArtificialLatencyMs <= 0f) return false;
                return !cfg.OnlyInPracticeMode || PracticeModeDetector.IsPracticeMode;
            }
        }

        /// <summary>Extra latency in milliseconds for the next send: base + jitter + spike.</summary>
        public static int CurrentExtraMs
        {
            get
            {
                var cfg = ConfigData.Instance.DelayInputs;
                float jitter = UnityEngine.Random.Range(-cfg.JitterMs, cfg.JitterMs);
                float extra = (Time.time <= _pingSpikeEndTime) ? _pingSpikeExtraLatency : 0f;
                return Mathf.Max(0, Mathf.RoundToInt(cfg.ArtificialLatencyMs + jitter + extra));
            }
        }

        public static void SimulatePingSpike(float extraLatencyMs = 100f, float durationSeconds = 0.05f)
        {
            _pingSpikeExtraLatency = extraLatencyMs;
            _pingSpikeEndTime = Time.time + durationSeconds;
            InputControlLogger.Log(LogCategory.PracticeModeDetection, $"[PingSpike] Simulating spike of +{extraLatencyMs}ms for {durationSeconds}s");
        }
    }

    [HarmonyPatch(typeof(PracticeLatencyUtils), nameof(PracticeLatencyUtils.IsSimulating))]
    public static class PracticeLatencyUtils_IsSimulating_Patch
    {
        static void Postfix(ref bool __result)
        {
            if (!__result && ModLatency.IsActive) __result = true;
        }
    }

    [HarmonyPatch(typeof(SettingsManager), nameof(SettingsManager.PracticeLatency), MethodType.Getter)]
    public static class SettingsManager_PracticeLatency_Patch
    {
        static void Postfix(ref int __result)
        {
            if (ModLatency.IsActive) __result += ModLatency.CurrentExtraMs;
        }
    }

    [HarmonyPatch(typeof(Movement), "FixedUpdate")]
    public static class MovementFixedUpdateLogger
    {
        private static readonly ConditionalWeakTable<Movement, MovementStateCache> StateCache = new ConditionalWeakTable<Movement, MovementStateCache>();

        private class MovementStateCache
        {
            public bool LastForward;
            public bool LastBackward;
        }

        static void Prefix(Movement __instance)
        {
            if (!InputControlLogger.IsEnabled(LogCategory.Velocity)) return;

            if (!StateCache.TryGetValue(__instance, out var cache))
            {
                cache = new MovementStateCache();
                StateCache.Add(__instance, cache);
            }
            if (__instance == null || __instance.Rigidbody == null)
                return;

            Vector3 worldVel = __instance.Rigidbody.linearVelocity;
            Vector3 localVel = __instance.MovementDirection.InverseTransformVector(worldVel);
            InputControlLogger.Log(LogCategory.Velocity, $"LocalVelocity.z: {localVel.z:F3}, WorldVelocity: {worldVel}");
            InputControlLogger.Log(LogCategory.Velocity, $"MoveForwards: {__instance.MoveForwards}, MoveBackwards: {__instance.MoveBackwards}");

            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            float currentMaxSpeed = __instance.GetType().GetField("currentMaxSpeed", flags)?.GetValue(__instance) as float? ?? -1f;
            float currentAcceleration = __instance.GetType().GetField("currentAcceleration", flags)?.GetValue(__instance) as float? ?? -1f;
            InputControlLogger.Log(LogCategory.Velocity, $"Speed: {__instance.Speed:F3}, currentMaxSpeed: {currentMaxSpeed:F3}, currentAcceleration: {currentAcceleration:F3}");

            Vector3 forward = __instance.MovementDirection.forward;
            Vector3 velocityDir = worldVel.normalized;
            float dot = Vector3.Dot(forward, velocityDir);
            Debug.DrawRay(__instance.transform.position, forward * 3f, Color.green);
            Debug.DrawRay(__instance.transform.position, velocityDir * 3f, Color.red);
            InputControlLogger.Log(LogCategory.Velocity, $"forward: {forward}");
            InputControlLogger.Log(LogCategory.Velocity, $"Dot(forward, velocity): {dot:F3}");
            if (dot < 0f)
            {
                InputControlLogger.LogWarning(LogCategory.Velocity, "🚨 Velocity is opposite of forward direction — may be canceling out!");
            }

            bool currentForward = __instance.IsMovingForwards;
            bool currentBackward = __instance.IsMovingBackwards;
            if (currentForward != cache.LastForward)
            {
                InputControlLogger.Log(LogCategory.Velocity, $"IsMovingForwards changed to {currentForward}");
                cache.LastForward = currentForward;
            }
            if (currentBackward != cache.LastBackward)
            {
                InputControlLogger.Log(LogCategory.Velocity, $"IsMovingBackwards changed to {currentBackward}");
                cache.LastBackward = currentBackward;
            }
        }
    }
}
