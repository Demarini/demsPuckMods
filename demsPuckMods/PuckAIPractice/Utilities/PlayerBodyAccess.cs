using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Utilities
{
    /// <summary>
    /// Access to PlayerBody internals the bot code needs on B1551+.
    /// The body's synced state (isSliding, hasFallen, stamina, ...) became read-only properties over
    /// private NetworkVariables, and the input/dash methods are private: HandleInputs → ApplyInputs(PlayerInput),
    /// DashLeft/DashRight → Dash(float direction) (-1 = left, +1 = right), plus StandUp() and Server_UpdateAudio().
    /// All handles are cached; this runs every physics tick for every bot.
    /// </summary>
    public static class PlayerBodyAccess
    {
        private static readonly Dictionary<string, FieldInfo> Fields = new Dictionary<string, FieldInfo>();
        private static readonly MethodInfo ApplyInputsMethod = AccessTools.Method(typeof(PlayerBody), "ApplyInputs", new[] { typeof(PlayerInput) });
        private static readonly MethodInfo DashMethod = AccessTools.Method(typeof(PlayerBody), "Dash", new[] { typeof(float) });
        private static readonly MethodInfo CancelDashMethod = AccessTools.Method(typeof(PlayerBody), "CancelDash");
        private static readonly MethodInfo StandUpMethod = AccessTools.Method(typeof(PlayerBody), "StandUp");
        private static readonly MethodInfo UpdateAudioMethod = AccessTools.Method(typeof(PlayerBody), "Server_UpdateAudio");

        static PlayerBodyAccess()
        {
            if (ApplyInputsMethod == null) Debug.LogError("[PlayerBodyAccess] PlayerBody.ApplyInputs(PlayerInput) not found");
            if (DashMethod == null) Debug.LogError("[PlayerBodyAccess] PlayerBody.Dash(float) not found");
            if (StandUpMethod == null) Debug.LogWarning("[PlayerBodyAccess] PlayerBody.StandUp() not found");
            if (UpdateAudioMethod == null) Debug.LogWarning("[PlayerBodyAccess] PlayerBody.Server_UpdateAudio() not found");
        }

        private static FieldInfo Field(string name)
        {
            if (!Fields.TryGetValue(name, out var field))
            {
                field = AccessTools.Field(typeof(PlayerBody), name);
                if (field == null) Debug.LogError($"[PlayerBodyAccess] PlayerBody.{name} not found");
                Fields[name] = field;
            }
            return field;
        }

        /// <summary>Writes a private NetworkVariable&lt;bool&gt; (isSliding, hasFallen, isSprinting, isStopping, isExtendedLeft, isExtendedRight).</summary>
        public static void SetBool(PlayerBody body, string fieldName, bool value)
        {
            var variable = Field(fieldName)?.GetValue(body) as NetworkVariable<bool>;
            if (variable != null && variable.Value != value) variable.Value = value;
        }

        /// <summary>Writes a private compressed float NetworkVariable (stamina, speed).</summary>
        public static void SetFloat(PlayerBody body, string fieldName, float value)
        {
            var variable = Field(fieldName)?.GetValue(body) as CompressedNetworkVariable<float, byte>;
            if (variable != null) variable.Value = value;
        }

        public static void SetSliding(PlayerBody body, bool value) => SetBool(body, "isSliding", value);
        public static void SetFallen(PlayerBody body, bool value) => SetBool(body, "hasFallen", value);
        public static void SetExtendedLeft(PlayerBody body, bool value) => SetBool(body, "isExtendedLeft", value);
        public static void SetExtendedRight(PlayerBody body, bool value) => SetBool(body, "isExtendedRight", value);
        public static void SetSpeed(PlayerBody body, float value) => SetFloat(body, "speed", value);

        public static float GetPrivateFloat(PlayerBody body, string fieldName, float fallback = 0f)
        {
            var field = Field(fieldName);
            return field != null ? (float)field.GetValue(body) : fallback;
        }

        public static bool GetPrivateBool(PlayerBody body, string fieldName, bool fallback = false)
        {
            var field = Field(fieldName);
            return field != null ? (bool)field.GetValue(body) : fallback;
        }

        public static void SetPrivate(PlayerBody body, string fieldName, object value)
        {
            Field(fieldName)?.SetValue(body, value);
        }

        /// <summary>The game's per-tick input application (formerly HandleInputs).</summary>
        public static void ApplyInputs(PlayerBody body, PlayerInput input)
        {
            ApplyInputsMethod?.Invoke(body, new object[] { input });
        }

        /// <summary>Real server-side dash impulse. direction &lt; 0 = left, &gt; 0 = right (what DashLeft/DashRight used to do).</summary>
        public static void Dash(PlayerBody body, float direction)
        {
            DashMethod?.Invoke(body, new object[] { direction });
        }

        public static void DashLeft(PlayerBody body) => Dash(body, -1f);
        public static void DashRight(PlayerBody body) => Dash(body, 1f);

        /// <summary>Private CancelDash(); the mod's CancelDashSimPatch prefix handles fake bodies.</summary>
        public static void CancelDash(PlayerBody body)
        {
            CancelDashMethod?.Invoke(body, null);
        }

        public static void StandUp(PlayerBody body)
        {
            if (StandUpMethod != null) StandUpMethod.Invoke(body, null);
            else { body.HasSlipped = false; SetFallen(body, false); }
        }

        public static void UpdateAudio(PlayerBody body)
        {
            UpdateAudioMethod?.Invoke(body, null);
        }
    }
}
