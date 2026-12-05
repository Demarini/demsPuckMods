using HarmonyLib;
using PuckShared;
using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace RotateMinimap
{
    /// <summary>
    /// Runs after UIMinimap.Update (B1494+, Puck.UI): rotates the whole minimap so the local player
    /// always faces up, and counter-rotates the other players' number labels so they stay readable.
    /// The game already translates each row's Root and rotates its Body per tick.
    /// </summary>
    [HarmonyPatch(typeof(UIMinimap), "Update")]
    public static class RotateMinimapPatch
    {
        [HarmonyPostfix]
        public static void Postfix(UIMinimap __instance)
        {
            var minimapVE = PuckMinimap.GetElement(__instance, "minimap");
            if (minimapVE == null) return;

            ulong localId = NetworkManager.Singleton != null ? NetworkManager.Singleton.LocalClientId : ulong.MaxValue;
            PlayerTeam localTeam = PuckMinimap.LocalTeam;

            float localRotation = 0f;
            bool foundLocal = false;
            foreach (var row in PuckMinimap.PlayerRows(__instance))
            {
                // PlayerBody is a NetworkBehaviour: OwnerClientId is valid from spawn, PlayerBody.Player may lag.
                if (row.PlayerBody.OwnerClientId != localId) continue;
                float eulerY = row.PlayerBody.transform.rotation.eulerAngles.y;
                localRotation = (localTeam == PlayerTeam.Blue) ? eulerY : (eulerY + 180f);
                foundLocal = true;
                break;
            }
            if (!foundLocal) return;

            float mapRotation = -localRotation + 180f;
            minimapVE.style.rotate = new Rotate(mapRotation);

            // centerOnPlayer is shelved for now — always use non-centered mode
            foreach (var row in PuckMinimap.PlayerRows(__instance))
            {
                if (row.PlayerBody.OwnerClientId == localId) continue;
                if (row.NumberLabel != null)
                    row.NumberLabel.style.rotate = new Rotate(localRotation - 180f);
            }
        }
    }

    public class RotateMinimap : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("GAFURIX.RotateMinimap");

        public bool OnEnable()
        {
            try
            {
                ModConfig.Initialize();
                ConfigData.Load();
                harmony.PatchAll();
                Debug.Log("[RotateMinimap] Enabled");
                return true;
            }
            catch (Exception e)
            {
                // Surface failures explicitly — a silent catch hid the b897 PlayerBody.Player regression for a whole build.
                Debug.LogError("[RotateMinimap] OnEnable failed: " + e);
                return false;
            }
        }

        public bool OnDisable()
        {
            try { harmony.UnpatchSelf(); }
            catch (Exception e) { Debug.LogError("[RotateMinimap] UnpatchSelf failed: " + e); return false; }
            return true;
        }
    }
}
