using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Utilities
{
    public static class BotCustomization
    {
        private static readonly System.Random Rng = new System.Random();
        private static readonly FieldInfo CustomizationStateField = AccessTools.Field(typeof(Player), "customizationState");

        /// <summary>
        /// The host's own equipped items, built the same way ConnectionData builds them for a real join
        /// (B1494+: the per-slot SettingsManager properties became GetTeamRoleItemId(slot, team, role)).
        /// </summary>
        public static PlayerCustomizationState BuildFromSettings()
        {
            try
            {
                return new PlayerCustomizationState
                {
                    FlagID = SettingsManager.FlagID,
                    MustacheID = SettingsManager.MustacheID,
                    BeardID = SettingsManager.BeardID,
                    HeadgearIDBlueAttacker = Slot(TeamRoleItemSlot.Headgear, PlayerTeam.Blue, PlayerRole.Attacker),
                    HeadgearIDRedAttacker = Slot(TeamRoleItemSlot.Headgear, PlayerTeam.Red, PlayerRole.Attacker),
                    HeadgearIDBlueGoalie = Slot(TeamRoleItemSlot.Headgear, PlayerTeam.Blue, PlayerRole.Goalie),
                    HeadgearIDRedGoalie = Slot(TeamRoleItemSlot.Headgear, PlayerTeam.Red, PlayerRole.Goalie),
                    JerseyIDBlueAttacker = Slot(TeamRoleItemSlot.Jersey, PlayerTeam.Blue, PlayerRole.Attacker),
                    JerseyIDRedAttacker = Slot(TeamRoleItemSlot.Jersey, PlayerTeam.Red, PlayerRole.Attacker),
                    JerseyIDBlueGoalie = Slot(TeamRoleItemSlot.Jersey, PlayerTeam.Blue, PlayerRole.Goalie),
                    JerseyIDRedGoalie = Slot(TeamRoleItemSlot.Jersey, PlayerTeam.Red, PlayerRole.Goalie),
                    StickSkinIDBlueAttacker = Slot(TeamRoleItemSlot.StickSkin, PlayerTeam.Blue, PlayerRole.Attacker),
                    StickSkinIDRedAttacker = Slot(TeamRoleItemSlot.StickSkin, PlayerTeam.Red, PlayerRole.Attacker),
                    StickSkinIDBlueGoalie = Slot(TeamRoleItemSlot.StickSkin, PlayerTeam.Blue, PlayerRole.Goalie),
                    StickSkinIDRedGoalie = Slot(TeamRoleItemSlot.StickSkin, PlayerTeam.Red, PlayerRole.Goalie),
                    StickShaftTapeIDBlueAttacker = Slot(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Blue, PlayerRole.Attacker),
                    StickShaftTapeIDRedAttacker = Slot(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Red, PlayerRole.Attacker),
                    StickShaftTapeIDBlueGoalie = Slot(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Blue, PlayerRole.Goalie),
                    StickShaftTapeIDRedGoalie = Slot(TeamRoleItemSlot.StickShaftTape, PlayerTeam.Red, PlayerRole.Goalie),
                    StickBladeTapeIDBlueAttacker = Slot(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Blue, PlayerRole.Attacker),
                    StickBladeTapeIDRedAttacker = Slot(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Red, PlayerRole.Attacker),
                    StickBladeTapeIDBlueGoalie = Slot(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Blue, PlayerRole.Goalie),
                    StickBladeTapeIDRedGoalie = Slot(TeamRoleItemSlot.StickBladeTape, PlayerTeam.Red, PlayerRole.Goalie),
                };
            }
            catch (Exception ex)
            {
                // Dedicated servers have no settings; the host's own Player (if any) is the next best source.
                Debug.LogWarning($"[BotCustomization] BuildFromSettings failed ({ex.Message}); falling back to local player state");
                var local = PlayerRegistry.LocalPlayer;
                return local ? local.CustomizationState : default(PlayerCustomizationState);
            }
        }

        private static int Slot(TeamRoleItemSlot slot, PlayerTeam team, PlayerRole role) => SettingsManager.GetTeamRoleItemId(slot, team, role);

        /// <summary>Server-side write of a bot's customization (Player.customizationState is a private NetworkVariable now).</summary>
        public static void Apply(Player player, PlayerCustomizationState state)
        {
            if (player == null) return;
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;
            var variable = CustomizationStateField?.GetValue(player) as NetworkVariable<PlayerCustomizationState>;
            if (variable == null)
            {
                Debug.LogWarning("[BotCustomization] Player.customizationState not found; appearance left as spawned");
                return;
            }
            variable.Value = state;
        }

        public static void ApplyRandom(Player player)
        {
            Apply(player, BuildRandom(player));
        }

        public static PlayerCustomizationState BuildRandom(Player player)
        {
            var state = BuildFromSettings();
            if (player == null) return state;

            var body = player.PlayerBody;
            var mesh = body != null ? body.PlayerMesh : null;
            if (mesh == null) return state;

            var head = mesh.PlayerHead;
            if (head != null)
            {
                state.FlagID = PickRandomId(head, "flags", flag => true) ?? state.FlagID;
                var role = player.Role;
                var headgearId = PickRandomId(head, "headgear", h =>
                {
                    var isForRole = AccessTools.Method(h.GetType(), "IsForRole");
                    if (isForRole == null) return true;
                    return (bool)isForRole.Invoke(h, new object[] { role });
                });
                if (headgearId.HasValue)
                    SetHeadgearForTeamRole(ref state, player.Team, role, headgearId.Value);
                state.MustacheID = PickRandomId(head, "mustaches", m => true) ?? state.MustacheID;
                state.BeardID = PickRandomId(head, "beards", b => true) ?? state.BeardID;
            }

            var torso = mesh.PlayerTorso;
            if (torso != null)
            {
                var team = player.Team;
                var jerseyId = PickRandomId(torso, "jerseys", j =>
                {
                    var isForTeam = AccessTools.Method(j.GetType(), "IsForTeam");
                    if (isForTeam == null) return true;
                    return (bool)isForTeam.Invoke(j, new object[] { team });
                });
                if (jerseyId.HasValue)
                    SetJerseyForTeamRole(ref state, team, player.Role, jerseyId.Value);
            }

            var stick = body != null ? body.Stick : null;
            var stickMesh = stick != null ? stick.StickMesh : null;
            if (stickMesh != null)
            {
                var team = player.Team;
                var skinId = PickRandomId(stickMesh, "skins", s =>
                {
                    var isForTeam = AccessTools.Method(s.GetType(), "IsForTeam");
                    if (isForTeam == null) return true;
                    return (bool)isForTeam.Invoke(s, new object[] { team });
                });
                if (skinId.HasValue)
                    SetStickSkinForTeamRole(ref state, team, player.Role, skinId.Value);
                var shaftTapeId = PickRandomId(stickMesh, "shaftTapes", t => true);
                if (shaftTapeId.HasValue)
                    SetShaftTapeForTeamRole(ref state, team, player.Role, shaftTapeId.Value);
                var bladeTapeId = PickRandomId(stickMesh, "bladeTapes", t => true);
                if (bladeTapeId.HasValue)
                    SetBladeTapeForTeamRole(ref state, team, player.Role, bladeTapeId.Value);
            }
            return state;
        }

        private static int? PickRandomId(object owner, string fieldName, Func<object, bool> predicate)
        {
            try
            {
                var list = Traverse.Create(owner).Field(fieldName).GetValue() as System.Collections.IList;
                if (list == null || list.Count == 0) return null;
                var candidates = new List<int>();
                foreach (var item in list)
                {
                    if (item == null) continue;
                    if (!predicate(item)) continue;
                    var idField = item.GetType().GetField("ID") ?? item.GetType().GetField("id");
                    if (idField == null) continue;
                    var idVal = idField.GetValue(item);
                    if (idVal is int idInt) candidates.Add(idInt);
                }
                if (candidates.Count == 0) return null;
                return candidates[Rng.Next(candidates.Count)];
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[BotCustomization] PickRandomId({fieldName}) failed: {ex.Message}");
                return null;
            }
        }

        private static void SetHeadgearForTeamRole(ref PlayerCustomizationState s, PlayerTeam team, PlayerRole role, int id)
        {
            if (team == PlayerTeam.Blue && role == PlayerRole.Attacker) s.HeadgearIDBlueAttacker = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Attacker) s.HeadgearIDRedAttacker = id;
            else if (team == PlayerTeam.Blue && role == PlayerRole.Goalie) s.HeadgearIDBlueGoalie = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Goalie) s.HeadgearIDRedGoalie = id;
        }

        private static void SetJerseyForTeamRole(ref PlayerCustomizationState s, PlayerTeam team, PlayerRole role, int id)
        {
            if (team == PlayerTeam.Blue && role == PlayerRole.Attacker) s.JerseyIDBlueAttacker = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Attacker) s.JerseyIDRedAttacker = id;
            else if (team == PlayerTeam.Blue && role == PlayerRole.Goalie) s.JerseyIDBlueGoalie = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Goalie) s.JerseyIDRedGoalie = id;
        }

        private static void SetStickSkinForTeamRole(ref PlayerCustomizationState s, PlayerTeam team, PlayerRole role, int id)
        {
            if (team == PlayerTeam.Blue && role == PlayerRole.Attacker) s.StickSkinIDBlueAttacker = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Attacker) s.StickSkinIDRedAttacker = id;
            else if (team == PlayerTeam.Blue && role == PlayerRole.Goalie) s.StickSkinIDBlueGoalie = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Goalie) s.StickSkinIDRedGoalie = id;
        }

        private static void SetShaftTapeForTeamRole(ref PlayerCustomizationState s, PlayerTeam team, PlayerRole role, int id)
        {
            if (team == PlayerTeam.Blue && role == PlayerRole.Attacker) s.StickShaftTapeIDBlueAttacker = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Attacker) s.StickShaftTapeIDRedAttacker = id;
            else if (team == PlayerTeam.Blue && role == PlayerRole.Goalie) s.StickShaftTapeIDBlueGoalie = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Goalie) s.StickShaftTapeIDRedGoalie = id;
        }

        private static void SetBladeTapeForTeamRole(ref PlayerCustomizationState s, PlayerTeam team, PlayerRole role, int id)
        {
            if (team == PlayerTeam.Blue && role == PlayerRole.Attacker) s.StickBladeTapeIDBlueAttacker = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Attacker) s.StickBladeTapeIDRedAttacker = id;
            else if (team == PlayerTeam.Blue && role == PlayerRole.Goalie) s.StickBladeTapeIDBlueGoalie = id;
            else if (team == PlayerTeam.Red && role == PlayerRole.Goalie) s.StickBladeTapeIDRedGoalie = id;
        }
    }
}
