using HarmonyLib;
using PuckShared;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

    /// <summary>
    /// Runs after UIMinimap.Update (B1494+, Puck.UI). The game translates each player row's Root and
    /// rotates its Body every tick; we only tint and scale the Body, and repaint the puck dot.
    /// </summary>
    [HarmonyPatch(typeof(UIMinimap), "Update")]
    public static class MinimapPlayerIconPatch
    {
        private static UIMinimap lastMinimap;
        private static PlayerBody cachedLocalBody;

        // Puck dots are painted with generateVisualContent (black circle) rather than a background
        // color, so recoloring means swapping in our own painter once per element.
        private static readonly ConditionalWeakTable<VisualElement, object> paintedPucks = new ConditionalWeakTable<VisualElement, object>();

        public static void ResetCache()
        {
            cachedLocalBody = null;
        }

        private static PlayerBody FindLocalBody(UIMinimap minimap)
        {
            if (NetworkManager.Singleton == null) return null;
            ulong localId = NetworkManager.Singleton.LocalClientId;
            if (cachedLocalBody != null && cachedLocalBody.OwnerClientId == localId) return cachedLocalBody;

            // PlayerBody is a NetworkBehaviour, so OwnerClientId is valid from spawn even while
            // PlayerBody.Player is still null (see b897 notes).
            cachedLocalBody = null;
            foreach (var row in PuckMinimap.PlayerRows(minimap))
            {
                if (row.PlayerBody.OwnerClientId == localId) { cachedLocalBody = row.PlayerBody; break; }
            }
            return cachedLocalBody;
        }

        private static Player ResolvePlayer(PlayerBody body)
        {
            return body.Player ?? PlayerRegistry.GetPlayerByClientId(body.OwnerClientId);
        }

        [HarmonyPostfix]
        public static void Postfix(UIMinimap __instance)
        {
            if (!ReferenceEquals(__instance, lastMinimap))
            {
                lastMinimap = __instance;
                cachedLocalBody = null;
            }
            var cfg = ConfigData.Instance;
            float minimapScale = MinimapValues.CurrentScale > 0f ? MinimapValues.CurrentScale : 1f;

            PlayerBody localBody = FindLocalBody(__instance);
            PlayerTeam localTeam = PuckMinimap.LocalTeam;
            bool isSpectator = localTeam != PlayerTeam.Red && localTeam != PlayerTeam.Blue;

            foreach (var row in PuckMinimap.PlayerRows(__instance))
            {
                var body = row.Body;
                if (body == null || body.panel == null) continue;

                var texture = body.resolvedStyle.backgroundImage.texture;
                if (texture != null) body.style.backgroundImage = new StyleBackground(texture);

                bool isLocal = localBody != null && ReferenceEquals(row.PlayerBody, localBody);
                var player = ResolvePlayer(row.PlayerBody);
                if (player == null && !isLocal) continue; // bots without a Player: leave the game's styling
                PlayerTeam targetTeam = player != null ? player.Team : PlayerTeam.None;

                float finalScale = 1f;
                if (isLocal)
                {
                    if (cfg.usePlayerColor)
                        body.style.unityBackgroundImageTintColor = new StyleColor(ConfigData.HexToColor(cfg.playerColor));
                    finalScale = cfg.playerScalingFactor;
                    if (cfg.pulsePlayerIcon)
                        finalScale += Pulse(cfg.playerPulseSpeed) * cfg.playerPulseStrength;
                }
                else if (isSpectator)
                {
                    body.style.unityBackgroundImageTintColor = new StyleColor(TeamFallbackColor(cfg, targetTeam));
                    finalScale = targetTeam == PlayerTeam.Red ? cfg.teamScalingFactor : cfg.opponentScalingFactor;
                }
                else if (targetTeam == localTeam)
                {
                    body.style.unityBackgroundImageTintColor = new StyleColor(cfg.useTeamColor
                        ? ConfigData.HexToColor(cfg.teamColor)
                        : TeamFallbackColor(cfg, localTeam));
                    finalScale = cfg.teamScalingFactor;
                    if (cfg.pulseTeamIcon)
                        finalScale += Pulse(cfg.teamPulseSpeed) * cfg.teamPulseStrength;
                }
                else
                {
                    body.style.unityBackgroundImageTintColor = new StyleColor(cfg.useOpponentColor
                        ? ConfigData.HexToColor(cfg.opponentColor)
                        : TeamFallbackColor(cfg, targetTeam));
                    finalScale = cfg.opponentScalingFactor;
                    if (cfg.pulseOpponentIcon)
                        finalScale += Pulse(cfg.opponentPulseSpeed) * cfg.opponentPulseStrength;
                }

                float s = cfg.scaleWithMinimap ? finalScale * minimapScale : finalScale;
                body.style.scale = new StyleScale(new Scale(new Vector3(s, s, 1f)));
            }

            Color puckColor = ConfigData.HexToColor(cfg.puckColor);
            foreach (var puckRow in PuckMinimap.PuckRows(__instance))
            {
                var root = puckRow.Value;
                var dot = root.Q(null, "minimapPuck") ?? root;
                if (!paintedPucks.TryGetValue(dot, out _))
                {
                    paintedPucks.Add(dot, null);
                    dot.generateVisualContent = ctx => DrawPuckDot(ctx, puckColor);
                }
                dot.MarkDirtyRepaint();
                float ps = cfg.scaleWithMinimap ? cfg.puckScale * minimapScale : cfg.puckScale;
                root.style.scale = new StyleScale(new Scale(new Vector3(ps * 0.9f, ps, 1f)));
            }
        }

        private static float Pulse(float speed) => (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;

        private static Color TeamFallbackColor(ConfigData cfg, PlayerTeam team)
        {
            return ConfigData.HexToColor(team == PlayerTeam.Red ? cfg.redTeamColor : cfg.blueTeamColor);
        }

        private static void DrawPuckDot(MeshGenerationContext context, Color color)
        {
            Rect rect = context.visualElement.contentRect;
            if (rect.width <= 0f || rect.height <= 0f) return;
            // Same shape the game draws (UIUtils.FillCircle), configured color.
            UIUtils.FillCircle(context.painter2D, rect.center, Mathf.Min(rect.width, rect.height) / 2f, color);
        }
    }

    public class ModifyMinimapIcons : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("GAFURIX.ModifyMinimapIcons");

        public bool OnEnable()
        {
            try
            {
                ModConfig.Initialize();
                ConfigData.Load();
                harmony.PatchAll();
                Debug.Log("[ModifyMinimapIcons] Enabled");
                return true;
            }
            catch (Exception e)
            {
                // Surface failures explicitly — a silent catch hid the b897 PlayerBody.Player regression for a whole build.
                Debug.LogError("[ModifyMinimapIcons] OnEnable failed: " + e);
                return false;
            }
        }

        public bool OnDisable()
        {
            try { harmony.UnpatchSelf(); MinimapPlayerIconPatch.ResetCache(); }
            catch (Exception e) { Debug.LogError("[ModifyMinimapIcons] UnpatchSelf failed: " + e); return false; }
            return true;
        }
    }
}
