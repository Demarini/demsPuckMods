using demsInputControl.InputControl;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Mathematics.Geometry;
using Unity.Netcode;
using UnityEngine;
using demsInputControl.Singletons;
namespace demsInputControl.Patches
{
    public static class VoteChatCommandHelper
    {
        public static bool IsGoalieVoteStarted { get; set; } = false;
        public static int TotalVotes { get; set; } = 0;
        public static int VotesNeeded { get; set; } = 0;
    }
    [HarmonyPatch]
    public static class GoaliesCommandPatch
    {
        // Puck b897 (2026-05-22): Event_Server_OnChatCommand moved from
        // VoteManagerController to BaseGameMode<TConfig>. Harmony's MonoMod detour can
        // ONLY patch closed-generic IL bodies. Per GameModeManager.RegisterGameModes
        // the game builds PublicGameMode<PublicGameModeConfig> and
        // CompetitiveGameMode<CompetitiveGameModeConfig> — patch the closed BaseGameMode
        // of each. Payload (Dictionary<string, object>) is unchanged.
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
            if (!PracticeModeDetector.IsPracticeMode)
            {
                return true;
            }
            string command = (string)message["command"];
            string[] parsedCommand = (string[])message["args"];
            if (command == "/delay" && parsedCommand.Count() == 1)
            {
                Debug.Log("Command Received: " + parsedCommand[0]);
                int delay = 0;
                if (int.TryParse(parsedCommand[0], out delay))
                {
                    ConfigData.Instance.DelayInputs.ArtificialLatencyMs = delay;
                }
            } 
            else
            {
                return true;
            }     // Not our command, continue with original method
            return false; // Skip original voting logic
        }
    }
}