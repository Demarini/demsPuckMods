using System;
using System.Globalization;
using PuckShared;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    /// <summary>/puckto &lt;preset&gt; | /puckto &lt;x&gt; &lt;z&gt;. Host only. (ChatCommand registration, B1494+.)</summary>
    public static class PuckTeleportCommands
    {
        private const float IceY = 0.05f;

        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(new[] { "/puckto" }, "<preset> | <x> <z>",
                "Teleport the live puck (host only)", Run, PlayerPermission.Everyone, 1));
        }

        static void Run(Player player, string[] args)
        {
            var nm = NetworkManager.Singleton;
            if (nm == null || !nm.IsServer || player.OwnerClientId != nm.LocalClientId)
            {
                Debug.Log($"[PuckTo] ignored: caller {player.OwnerClientId} is not host");
                return;
            }

            Vector3? target;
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
                    Debug.Log("[PuckTo] presets: slot, topSlot, blueLineL, blueLineR, cornerFR, cornerFL, cornerBR, cornerBL, behindNet, shallowR, shallowL, center");
                    return;
                }
            }
            TeleportPuck(target.Value, args[0]);
        }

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

        private static void TeleportPuck(Vector3 pos, string label)
        {
            // B1494+: pucks are tracked by the static PuckRegistry; PuckManager only answers spawn requests.
            var pucks = PuckRegistry.GetPucks(false);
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
