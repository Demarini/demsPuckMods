using System;
using PuckShared;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    /// <summary>/goalienew &lt;blue|red|both&gt; | clear [blue|red]; /goaliemeasure &lt;test&gt; | clear. Host only. (ChatCommand registration, B1494+.)</summary>
    public static class GoalieNewCommands
    {
        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(new[] { "/goalienew" }, "<blue|red|both> | clear [blue|red]",
                "Spawn the physics-driven AI goalie (host only)", RunGoalieNew, PlayerPermission.Everyone, 1));
            PuckChatCommands.Register(new ChatCommand(new[] { "/goaliemeasure" }, "<butterflyTurn|standTurn|backSkate|dash|superSlide|chainDash> | clear",
                "Run a goalie movement measurement (host only)", RunGoalieMeasure, PlayerPermission.Everyone, 1));
        }

        static bool IsHost(Player player, string command)
        {
            var nm = NetworkManager.Singleton;
            if (nm == null || !nm.IsServer || player.OwnerClientId != nm.LocalClientId)
            {
                Debug.Log($"[GoalieNew] {command} ignored: caller {player.OwnerClientId} is not host");
                return false;
            }
            return true;
        }

        static void RunGoalieNew(Player player, string[] args)
        {
            if (!IsHost(player, "/goalienew")) return;
            Debug.Log("[GoalieNew] /goalieNew received");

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
                return;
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
        }

        static void RunGoalieMeasure(Player player, string[] args)
        {
            if (!IsHost(player, "/goaliemeasure")) return;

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
