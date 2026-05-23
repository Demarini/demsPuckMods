using HarmonyLib;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Scenarios
{
    [HarmonyPatch]
    public static class ScenarioCommandPatch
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
            var callerId = (ulong)message["clientId"];

            // /scenario gauntlet would tear down the rink in a live match —
            // host-only for both /scenario and /sr.
            bool isOurCommand = (command == "/sr") || (command == "/scenario");
            if (!isOurCommand) return true;

            var nm = NetworkManager.Singleton;
            if (nm == null || !nm.IsServer || callerId != nm.LocalClientId)
            {
                Debug.Log($"[Scenario] '{command}' ignored: caller {callerId} is not host");
                return false;
            }

            if (command == "/sr")
            {
                ScenarioManager.Restart(callerId);
                return false;
            }

            if (command != "/scenario") return true;

            var args = (string[])message["args"];
            if (args == null || args.Length < 1)
            {
                Debug.Log("[Scenario] usage: /scenario <name> | /scenario stop");
                return false;
            }

            var first = args[0].ToUpperInvariant();
            if (first == "STOP")
            {
                ScenarioManager.Stop();
                return false;
            }

            var rest = new string[args.Length - 1];
            System.Array.Copy(args, 1, rest, 0, rest.Length);
            ScenarioManager.StartByName(first, callerId, rest);
            return false;
        }
    }
}
