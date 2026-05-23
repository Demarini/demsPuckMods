using HarmonyLib;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    [HarmonyPatch]
    public static class GoalieCommandPatchNew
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

        [HarmonyPrefix]
        public static bool Prefix(Dictionary<string, object> message)
        {
            var command = (string)message["command"];
            bool isGoalieNew = string.Equals(command, "/goalienew", StringComparison.OrdinalIgnoreCase);
            bool isGoalieMeasure = string.Equals(command, "/goaliemeasure", StringComparison.OrdinalIgnoreCase);
            if (!isGoalieNew && !isGoalieMeasure) return true;

            // Host-only — random clients shouldn't be able to spawn bots on
            // a real server. The host (LocalClientId on the server) is the
            // only one with permission.
            var nm = NetworkManager.Singleton;
            var senderId = (ulong)message["clientId"];
            if (nm == null || !nm.IsServer || senderId != nm.LocalClientId)
            {
                Debug.Log($"[GoalieNew] {command} ignored: caller {senderId} is not host");
                return false;
            }

            if (isGoalieMeasure)
            {
                HandleMeasureCommand((string[])message["args"]);
                return false;
            }

            Debug.Log("[GoalieNew] /goalieNew received");

            var args = (string[])message["args"];
            if (args == null || args.Length < 1)
            {
                Debug.Log("[GoalieNew] usage: /goalieNew <blue|red|both> | /goalieNew clear [blue|red]");
                return false;
            }

            var first = args[0].ToLowerInvariant();

            if (first == "clear")
            {
                if (args.Length >= 2)
                {
                    var t = args[1].ToLowerInvariant();
                    if (t == "blue") GoalieSpawnerNew.DespawnTeam(PlayerTeam.Blue);
                    else if (t == "red") GoalieSpawnerNew.DespawnTeam(PlayerTeam.Red);
                    else Debug.Log($"[GoalieNew] invalid team '{args[1]}'. Allowed: blue, red");
                }
                else
                {
                    GoalieSpawnerNew.DespawnAll();
                }
                return false;
            }

            switch (first)
            {
                case "blue":
                    GoalieSpawnerNew.Spawn(PlayerTeam.Blue);
                    break;
                case "red":
                    GoalieSpawnerNew.Spawn(PlayerTeam.Red);
                    break;
                case "both":
                    GoalieSpawnerNew.Spawn(PlayerTeam.Blue);
                    GoalieSpawnerNew.Spawn(PlayerTeam.Red);
                    break;
                default:
                    Debug.Log($"[GoalieNew] invalid arg '{args[0]}'. Allowed: blue, red, both");
                    break;
            }
            return false;
        }

        // Routes /goalieMeasure <test> to GoalieSpawnerNew.SpawnForMeasurement,
        // and /goalieMeasure clear to DespawnAll. Test name is forwarded
        // verbatim — GoalieMeasure does its own case-insensitive matching.
        private static void HandleMeasureCommand(string[] args)
        {
            if (args == null || args.Length < 1)
            {
                Debug.Log("[GoalieMeasure] usage: /goalieMeasure <butterflyTurn|standTurn|backSkate|dash|superSlide|chainDash> | /goalieMeasure clear");
                return;
            }

            var first = args[0].ToLowerInvariant();
            if (first == "clear")
            {
                GoalieSpawnerNew.DespawnAll();
                return;
            }

            switch (first)
            {
                case "butterflyturn":
                case "standturn":
                case "backskate":
                case "dash":
                case "superslide":
                case "chaindash":
                    GoalieSpawnerNew.SpawnForMeasurement(first);
                    break;
                default:
                    Debug.Log($"[GoalieMeasure] unknown test '{args[0]}'. Allowed: butterflyTurn, standTurn, backSkate, dash, superSlide, chainDash");
                    break;
            }
        }
    }
}
