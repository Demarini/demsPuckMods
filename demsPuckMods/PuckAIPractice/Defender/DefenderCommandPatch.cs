using HarmonyLib;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Defender
{
    [HarmonyPatch]
    public static class DefenderCommandPatch
    {
        private static readonly HashSet<string> AllowedPositions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "LW", "C", "RW", "LD", "RD"
        };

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

        [HarmonyPrefix]
        public static bool Prefix(Dictionary<string, object> message)
        {
            var command = (string)message["command"];
            if (command != "/defender") return true;

            // Host-only — random clients shouldn't be able to spawn bots on
            // a real server. The host (LocalClientId on the server) is the
            // only one with permission.
            var nm = NetworkManager.Singleton;
            var senderId = (ulong)message["clientId"];
            if (nm == null || !nm.IsServer || senderId != nm.LocalClientId)
            {
                Debug.Log($"[Defender] /defender ignored: caller {senderId} is not host");
                return false;
            }

            Debug.Log("[Defender] /defender received");

            var args = (string[])message["args"];
            if (args == null || args.Length < 1)
            {
                Debug.Log("[Defender] usage: /defender <LW|C|RW|LD|RD> | /defender all | /defender clear [position]");
                return false;
            }

            var first = args[0].ToUpperInvariant();

            if (first == "CLEAR")
            {
                if (args.Length >= 2)
                {
                    var targetPos = args[1].ToUpperInvariant();
                    if (!AllowedPositions.Contains(targetPos))
                    {
                        Debug.Log($"[Defender] invalid position '{args[1]}'. Allowed: LW, C, RW, LD, RD");
                        return false;
                    }
                    DefenderSpawner.DespawnAt(targetPos);
                }
                else
                {
                    DefenderSpawner.DespawnAll();
                }
                return false;
            }

            // Resolve the bot team once from the caller (used by both single-pos
            // and "all" branches).
            var callerId = (ulong)message["clientId"];
            var caller = PlayerManager.Instance.GetPlayerByClientId(callerId);
            var callerTeam = caller != null ? caller.Team : PlayerTeam.Blue;
            var botTeam = (callerTeam == PlayerTeam.Red) ? PlayerTeam.Blue : PlayerTeam.Red;

            if (first == "ALL")
            {
                // Defensemen first so they claim their wider zone before the
                // forwards arrive — purely cosmetic since the spawner just
                // skips already-claimed positions.
                var positions = new[] { "LD", "RD", "C", "LW", "RW" };
                int spawned = 0;
                foreach (var pos in positions)
                {
                    if (DefenderSpawner.Spawn(botTeam, pos, callerId) != null) spawned++;
                }
                Debug.Log($"[Defender] /defender all: spawned {spawned} of {positions.Length} on team {botTeam}");
                return false;
            }

            if (!AllowedPositions.Contains(first))
            {
                Debug.Log($"[Defender] invalid position '{args[0]}'. Allowed: LW, C, RW, LD, RD, or 'all'");
                return false;
            }

            DefenderSpawner.Spawn(botTeam, first, callerId);
            return false;
        }
    }
}
