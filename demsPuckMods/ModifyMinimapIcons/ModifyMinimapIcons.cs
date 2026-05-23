using HarmonyLib;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements;

namespace ModifyMinimapIcons
{
    [HarmonyPatch(typeof(UIMinimap), "SetScale")]
    public static class MinimapScalePatch
    {
        [HarmonyPostfix]
        public static void Postfix(float scale)
        {
            MinimapValues.CurrentScale = scale;
        }
    }

    [HarmonyPatch(typeof(UIMinimap), "Update")]
    public static class MinimapPlayerIconPatch
    {
        private static int lastMinimapId = -1;
        private static object CachedLocalPlayer;
        private static readonly Dictionary<ulong, int> pendingRemovals = new Dictionary<ulong, int>();

        public static void ResetCache()
        {
            CachedLocalPlayer = null;
            pendingRemovals.Clear();
        }

        // Returns the IDictionary entry key (PlayerBody object) matching local client.
        // b897: PlayerBody.Player is now a property that lazily resolves NetworkObjectReference
        // and returns null until the sync completes. PlayerBody itself is a NetworkBehaviour, so
        // its OwnerClientId is valid from spawn — use it directly instead of .Player.OwnerClientId.
        private static object FindLocalPlayer(IDictionary playerMap)
        {
            ulong localId = NetworkManager.Singleton.LocalClientId;

            var cachedNb = CachedLocalPlayer as NetworkBehaviour;
            if (cachedNb == null || cachedNb.OwnerClientId != localId)
                CachedLocalPlayer = null;

            foreach (DictionaryEntry entry in playerMap)
            {
                var nb = entry.Key as NetworkBehaviour;
                if (nb != null && nb.OwnerClientId == localId)
                {
                    if (CachedLocalPlayer != entry.Key)
                        CachedLocalPlayer = entry.Key;
                    return CachedLocalPlayer;
                }
            }

            CachedLocalPlayer = null;
            return null;
        }

        // b897 fallback: try the .Player property/field first, then PlayerManager lookup by
        // OwnerClientId. Returns null only if the player truly can't be resolved.
        private static Player ResolvePlayer(object playerBodyObj)
        {
            var p = Traverse.Create(playerBodyObj).Property("Player").GetValue<Player>();
            if (p != null) return p;
            p = Traverse.Create(playerBodyObj).Field("Player").GetValue<Player>();
            if (p != null) return p;
            var nb = playerBodyObj as NetworkBehaviour;
            var pm = MonoBehaviourSingleton<PlayerManager>.Instance;
            if (nb != null && pm != null)
                return pm.GetPlayerByClientId(nb.OwnerClientId);
            return null;
        }

        [HarmonyPostfix]
        public static void Postfix(UIMinimap __instance)
        {
            if (__instance.GetInstanceID() != lastMinimapId)
            {
                lastMinimapId = __instance.GetInstanceID();
                CachedLocalPlayer = null;
                pendingRemovals.Clear();
            }

            var cfg = ConfigData.Instance;

            // Dictionary<PlayerBody, VisualElement> — accessed via IDictionary so the patch class
            // doesn't need a compile-time PlayerBody type reference.
            var playerMap = Traverse.Create(__instance).Field("playerBodyVisualElementMap").GetValue<object>() as IDictionary;
            var puckMap   = Traverse.Create(__instance).Field("puckVisualElementMap").GetValue<object>() as IDictionary;

            if (playerMap == null || playerMap.Count == 0)
            {
                CachedLocalPlayer = null;
                pendingRemovals.Clear();
                return;
            }

            foreach (DictionaryEntry entry in playerMap)
            {
                var playerBodyObj = entry.Key;
                var icon = entry.Value as VisualElement;
                var nb = playerBodyObj as NetworkBehaviour;
                var pbComp = playerBodyObj as Component;

                if (nb == null || pbComp?.transform == null || icon == null || icon.panel == null)
                {
                    ulong id = nb?.OwnerClientId ?? 0;
                    if (!pendingRemovals.ContainsKey(id)) pendingRemovals[id] = 0;
                    pendingRemovals[id]++;
                }
                else
                {
                    ulong id = nb.OwnerClientId;
                    if (pendingRemovals.ContainsKey(id)) pendingRemovals.Remove(id);
                }
            }

            object localPlayerObj = FindLocalPlayer(playerMap);
            if (localPlayerObj == null || NetworkManager.Singleton == null)
            {
                CachedLocalPlayer = null;
                return;
            }

            bool isSpectator = (__instance.Team != PlayerTeam.Red && __instance.Team != PlayerTeam.Blue);

            foreach (DictionaryEntry entry in playerMap)
            {
                var playerBodyObj = entry.Key;
                var icon = entry.Value as VisualElement;
                var nbEntry = playerBodyObj as NetworkBehaviour;

                if (nbEntry == null || icon == null || icon.panel == null) continue;

                VisualElement body = icon.Query<VisualElement>("Body");
                if (body == null || body.panel == null) continue;

                var texture = body.resolvedStyle.backgroundImage.texture;
                if (texture != null) body.style.backgroundImage = new StyleBackground(texture);

                bool isLocal = (playerBodyObj == localPlayerObj);

                // Team is derived from the Player; if Player can't be resolved (e.g. AI bot
                // with no real Player NetworkObject), skip team-dependent styling for that icon.
                var player = ResolvePlayer(playerBodyObj);
                if (player == null && !isLocal) continue;
                PlayerTeam targetTeam = player != null ? player.Team : PlayerTeam.None;
                float finalScale = 1f;

                if (isLocal)
                {
                    if (cfg.usePlayerColor)
                        body.style.unityBackgroundImageTintColor = new StyleColor(ConfigData.HexToColor(cfg.playerColor));
                    finalScale = cfg.playerScalingFactor;
                    if (cfg.pulsePlayerIcon)
                    {
                        float pulse = (Mathf.Sin(Time.time * cfg.playerPulseSpeed) + 1f) * 0.5f;
                        finalScale += pulse * cfg.playerPulseStrength;
                    }
                }
                else if (isSpectator)
                {
                    Color teamColor = (targetTeam == PlayerTeam.Red)
                        ? ConfigData.HexToColor(cfg.redTeamColor)
                        : ConfigData.HexToColor(cfg.blueTeamColor);
                    body.style.unityBackgroundImageTintColor = new StyleColor(teamColor);
                    finalScale = (targetTeam == PlayerTeam.Red ? cfg.teamScalingFactor : cfg.opponentScalingFactor);
                }
                else
                {
                    if (targetTeam == __instance.Team)
                    {
                        if (cfg.useTeamColor)
                            body.style.unityBackgroundImageTintColor = new StyleColor(ConfigData.HexToColor(cfg.teamColor));
                        else
                        {
                            Color fallback = (__instance.Team == PlayerTeam.Red)
                                ? ConfigData.HexToColor(cfg.redTeamColor)
                                : ConfigData.HexToColor(cfg.blueTeamColor);
                            body.style.unityBackgroundImageTintColor = new StyleColor(fallback);
                        }
                        finalScale = cfg.teamScalingFactor;
                        if (cfg.pulseTeamIcon)
                        {
                            float pulse = (Mathf.Sin(Time.time * cfg.teamPulseSpeed) + 1f) * 0.5f;
                            finalScale += pulse * cfg.teamPulseStrength;
                        }
                    }
                    else
                    {
                        if (cfg.useOpponentColor)
                            body.style.unityBackgroundImageTintColor = new StyleColor(ConfigData.HexToColor(cfg.opponentColor));
                        else
                        {
                            Color fallback = (targetTeam == PlayerTeam.Red)
                                ? ConfigData.HexToColor(cfg.redTeamColor)
                                : ConfigData.HexToColor(cfg.blueTeamColor);
                            body.style.unityBackgroundImageTintColor = new StyleColor(fallback);
                        }
                        finalScale = cfg.opponentScalingFactor;
                        if (cfg.pulseOpponentIcon)
                        {
                            float pulse = (Mathf.Sin(Time.time * cfg.opponentPulseSpeed) + 1f) * 0.5f;
                            finalScale += pulse * cfg.opponentPulseStrength;
                        }
                    }
                }

                float minimapScale = MinimapValues.CurrentScale;
                // b897: use modern style.scale API. The obsolete VisualElement.transform.scale
                // path may no-op in this Unity version.
                body.style.scale = new StyleScale(new Scale(new Vector3(finalScale * minimapScale, finalScale * minimapScale, 1f)));
            }

            if (puckMap != null)
            {
                foreach (DictionaryEntry entry in puckMap)
                {
                    var puck = entry.Key as Puck;
                    var value = entry.Value as VisualElement;
                    if (puck == null || value == null) continue;
                    float minimapScale = MinimapValues.CurrentScale;
                    value.style.scale = new StyleScale(new Scale(new Vector3(cfg.puckScale * .9f * minimapScale, cfg.puckScale * minimapScale, 1f)));
                    value.style.backgroundColor = new StyleColor(ConfigData.HexToColor(cfg.puckColor));
                }
            }
        }
    }

    public class ModifyMinimapIcons : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("GAFURIX.ModifyMinimapIcons");

        public bool OnEnable()
        {
            ModConfig.Initialize();
            ConfigData.Load();
            try
            {
                harmony.PatchAll();
                Debug.Log("[ModifyMinimapIcons] Enabled");
            }
            catch (Exception e)
            {
                // Surface failures explicitly — the previous silent catch hid the b897 PlayerBody.Player
                // regression for an entire game build. Don't go back to swallowing.
                Debug.LogError("[ModifyMinimapIcons] PatchAll failed: " + e);
                return false;
            }
            return true;
        }

        public bool OnDisable()
        {
            try { harmony.UnpatchSelf(); }
            catch (Exception e) { Debug.LogError("[ModifyMinimapIcons] UnpatchSelf failed: " + e); return false; }
            return true;
        }
    }
}
