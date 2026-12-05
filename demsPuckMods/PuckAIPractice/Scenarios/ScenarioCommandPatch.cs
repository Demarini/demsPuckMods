using System;
using PuckShared;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Scenarios
{
    /// <summary>/scenario &lt;name&gt; [args] | /scenario stop; /sr (restart). Host only. (ChatCommand registration, B1494+.)</summary>
    public static class ScenarioCommands
    {
        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(new[] { "/scenario" }, "<rush|gauntlet|gauntletchallenge> [args] | stop",
                "Start or stop a practice scenario (host only)", RunScenario, PlayerPermission.Everyone, 1));
            PuckChatCommands.Register(new ChatCommand(new[] { "/sr" }, "",
                "Restart the last practice scenario (host only)", RunRestart, PlayerPermission.Everyone, 0));
        }

        static bool IsHost(Player player, string command)
        {
            var nm = NetworkManager.Singleton;
            if (nm == null || !nm.IsServer || player.OwnerClientId != nm.LocalClientId)
            {
                Debug.Log($"[Scenario] '{command}' ignored: caller {player.OwnerClientId} is not host");
                return false;
            }
            return true;
        }

        static void RunRestart(Player player, string[] args)
        {
            if (!IsHost(player, "/sr")) return;
            ScenarioManager.Restart(player.OwnerClientId);
        }

        static void RunScenario(Player player, string[] args)
        {
            if (!IsHost(player, "/scenario")) return;

            var first = args[0].ToUpperInvariant();
            if (first == "STOP")
            {
                ScenarioManager.Stop();
                return;
            }
            var rest = new string[args.Length - 1];
            Array.Copy(args, 1, rest, 0, rest.Length);
            ScenarioManager.StartByName(first, player.OwnerClientId, rest);
        }
    }
}
