using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    // /puckTo <preset|x z> — server-only puck teleport for goalie AI
    // testing. Drops the first live puck onto a known scenario location
    // (slot shot, wraparound, shallow angle, corner) with velocity zeroed,
    // so the goalie can be exercised through specific scenarios while you
    // watch the thought stream and visual debug.
    //
    // All preset coordinates are written for the Blue end (NetCenter at
    // +Z). For Red-side tests, use the explicit `/puckTo x z` form or
    // negate the Z manually.
    [HarmonyPatch]
    public static class PuckTeleportCommandPatch
    {
        // Puck b897 (2026-05-22): Event_Server_OnChatCommand moved from
        // VoteManagerController to BaseGameMode<TConfig>. Harmony's MonoMod detour can
        // ONLY patch closed-generic IL bodies — patch each concrete game mode the game
        // builds (GameModeManager.RegisterGameModes registers exactly these two).
        static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(BaseGameMode<PublicGameModeConfig>),
                "Event_Server_OnChatCommand", new[] { typeof(Dictionary<string, object>) });
            yield return AccessTools.Method(typeof(BaseGameMode<CompetitiveGameModeConfig>),
                "Event_Server_OnChatCommand", new[] { typeof(Dictionary<string, object>) });
        }

        // Puck Y at approximately ice surface height. The rigidbody settles
        // a hair under this once gravity takes over, but starting slightly
        // above the ice avoids spawning inside the ice collider.
        private const float IceY = 0.05f;

        [HarmonyPrefix]
        public static bool Prefix(Dictionary<string, object> message)
        {
            var command = (string)message["command"];
            if (!string.Equals(command, "/puckto", StringComparison.OrdinalIgnoreCase)) return true;

            var nm = NetworkManager.Singleton;
            var senderId = (ulong)message["clientId"];
            if (nm == null || !nm.IsServer || senderId != nm.LocalClientId)
            {
                Debug.Log($"[PuckTo] ignored: caller {senderId} is not host");
                return false;
            }

            var args = (string[])message["args"];
            if (args == null || args.Length < 1)
            {
                Debug.Log("[PuckTo] usage: /puckTo <preset> | /puckTo <x> <z>");
                Debug.Log("[PuckTo] presets: slot, topSlot, blueLineL, blueLineR, cornerFR, cornerFL, cornerBR, cornerBL, behindNet, shallowR, shallowL, center");
                return false;
            }

            Vector3? target = null;

            // /puckTo <x> <z> — explicit 2D coordinates. Use InvariantCulture
            // so European decimal commas don't sneak in as separators.
            if (args.Length >= 2
                && float.TryParse(args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x)
                && float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
            {
                target = new Vector3(x, IceY, z);
            }
            else
            {
                target = ParsePreset(args[0]);
                if (target == null)
                {
                    Debug.Log($"[PuckTo] unknown preset '{args[0]}'");
                    return false;
                }
            }

            TeleportPuck(target.Value, args[0]);
            return false;
        }

        // Scenarios picked to exercise the goalie's mode dispatch and
        // anchor-vs-puck-line target logic:
        //
        //   slot, topSlot — Normal save, central, no anchor.
        //   blueLineL/R   — Far puck (>15m) → Stopping is allowed again.
        //   cornerFR/FL   — In-front shallow angle → anchor branch.
        //   cornerBR/BL, behindNet — Wraparound branch.
        //   shallowR/L    — In-front shallow angle but less extreme.
        //   center        — Way out, should trigger Sprinting.
        private static Vector3? ParsePreset(string name)
        {
            switch (name.ToLowerInvariant())
            {
                case "slot":      return new Vector3(0f,   IceY, 33f);
                case "topslot":   return new Vector3(0f,   IceY, 28f);
                case "bluelinel": return new Vector3(-8f,  IceY, 22f);
                case "blueliner": return new Vector3(8f,   IceY, 22f);
                case "cornerfr":  return new Vector3(13f,  IceY, 36f);
                case "cornerfl":  return new Vector3(-13f, IceY, 36f);
                case "cornerbr":  return new Vector3(13f,  IceY, 42f);
                case "cornerbl":  return new Vector3(-13f, IceY, 42f);
                case "behindnet": return new Vector3(0f,   IceY, 42f);
                case "shallowr":  return new Vector3(10f,  IceY, 38f);
                case "shallowl":  return new Vector3(-10f, IceY, 38f);
                case "center":    return new Vector3(0f,   IceY, 0f);
                default: return null;
            }
        }

        // Teleports the first live (non-replay) puck. Sets transform AND
        // Rigidbody.position (PhysX caches Rigidbody.position separately),
        // and zeros linear + angular velocity so the puck arrives at rest
        // — otherwise prior shot speed carries over and the goalie reacts
        // to a moving puck immediately.
        private static void TeleportPuck(Vector3 pos, string label)
        {
            var puckManager = PuckManager.Instance;
            if (puckManager == null)
            {
                Debug.LogWarning("[PuckTo] PuckManager not ready");
                return;
            }

            var pucks = puckManager.GetPucks(false);
            if (pucks == null || pucks.Count == 0)
            {
                Debug.LogWarning("[PuckTo] no live pucks");
                return;
            }

            var puck = pucks[0];
            if (puck == null || puck.Rigidbody == null)
            {
                Debug.LogWarning("[PuckTo] puck or rigidbody null");
                return;
            }

            puck.transform.position = pos;
            puck.Rigidbody.position = pos;
            puck.Rigidbody.linearVelocity = Vector3.zero;
            puck.Rigidbody.angularVelocity = Vector3.zero;

            Debug.Log($"[PuckTo] '{label}' → ({pos.x:F2}, {pos.z:F2})");
        }
    }
}
