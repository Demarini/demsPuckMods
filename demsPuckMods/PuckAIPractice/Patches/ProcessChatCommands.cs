using HarmonyLib;
using Newtonsoft.Json.Linq;
using PuckAIPractice.AI;
using PuckAIPractice.GameModes;
using PuckAIPractice.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Mathematics.Geometry;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Patches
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
        // ONLY patch closed-generic IL bodies — patch each concrete game mode the game
        // builds (GameModeManager.RegisterGameModes registers exactly these two).
        // Note: the old patch reached __instance.voteManager via Traverse for a
        // commented-out Server_CreateVote/SubmitVote path. Both the vote API
        // (Server_CreateVote → Server_AddVote) and that field's location changed
        // (now BaseGameMode<>.VoteManager, Pascal-case). If that path is ever
        // revived, fetch via Traverse.Create(__instance).Field("VoteManager")
        // against the new BaseGameMode<> instance and switch to Server_AddVote.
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
            ulong clientId = (ulong)message["clientId"];
            string[] parsedCommand = (string[])message["args"];
            Player playerByClientId = PlayerManager.Instance.GetPlayerByClientId(clientId);
            VoteChatCommandHelper.VotesNeeded = Mathf.RoundToInt((float)PlayerManager.Instance.GetPlayers(false).Count / 2f + 0.5f);

            if(command == "/chaser" && parsedCommand.Count() == 0)
            {
                BotSpawning.SpawnChaser(PlayerTeam.Blue, PlayerRole.Attacker);
            }
            else if (command == "/goalies" && parsedCommand.Count() == 1)
            {
                // Dead vote-creation path removed during b897 migration — it relied on the
                // old VoteManagerController.voteManager field path and Server_CreateVote/
                // SubmitVote APIs, all of which were rewritten. See class-level note.
                Player player = PlayerManager.Instance.GetPlayerByUsername("dem", false);
                List<string> goalieData = new List<string>() { "both", parsedCommand[0] };
                Player sender = PlayerManager.Instance.GetPlayerByClientId(clientId);
                if (sender != null)
                {
                    return SpawnGoaliesBasedOffCommand(parsedCommand[0], GoalieSession.Both);
                }
            }
            else if (command == "/goalie" && parsedCommand.Count() == 2) 
            {
                //Debug.Log("[GOALIES] Custom command triggered!");
                //Debug.Log(parsedCommand.Count());
                // You can extract the caller ID if needed
                Player sender = PlayerManager.Instance.GetPlayerByClientId(clientId);
                //Debug.Log($"[GOALIES] Command issued by {sender.Username.Value}");
                if (sender != null)
                {
                    GoalieSession type = GoalieSession.Red;
                    if (parsedCommand[1].ToLower() == "red")
                    {
                        type = GoalieSession.Red;
                    }
                    else if (parsedCommand[1].ToLower() == "blue")
                    {
                        type = GoalieSession.Blue;
                    }
                    else
                    {
                        return true;
                    }
                    return SpawnGoaliesBasedOffCommand(parsedCommand[0], type);
                }
            }
            else if (command == "/endgoaliesession")
            {
                //Debug.Log("End Goalie Session");
                Goalies.EndGoalieSession(GoalieSession.Both);
            }
            else
            {
                return true;
            }
                 // Not our command, continue with original method
            return false; // Skip original voting logic
        }
        public static void ApplyGoalieSettings(string difficulty, GoalieSession type)
        {
            if (difficulty.ToLower() == "easy")
            {
                if (type == GoalieSession.Red)
                {
                    GoalieSettings.InstanceRed.ApplyDifficulty(GoalieDifficulty.Easy);
                }
                else if (type == GoalieSession.Blue)
                {
                    GoalieSettings.InstanceBlue.ApplyDifficulty(GoalieDifficulty.Easy);
                }
                else
                {
                    GoalieSettings.InstanceRed.ApplyDifficulty(GoalieDifficulty.Easy);
                    GoalieSettings.InstanceBlue.ApplyDifficulty(GoalieDifficulty.Easy);
                }
            }
            else if (difficulty.ToLower() == "normal")
            {
                if (type == GoalieSession.Red)
                {
                    GoalieSettings.InstanceRed.ApplyDifficulty(GoalieDifficulty.Normal);
                }
                else if (type == GoalieSession.Blue)
                {
                    GoalieSettings.InstanceBlue.ApplyDifficulty(GoalieDifficulty.Normal);
                }
                else
                {
                    GoalieSettings.InstanceRed.ApplyDifficulty(GoalieDifficulty.Normal);
                    GoalieSettings.InstanceBlue.ApplyDifficulty(GoalieDifficulty.Normal);
                }
            }
            else if (difficulty.ToLower() == "hard")
            {
                if (type == GoalieSession.Red)
                {
                    GoalieSettings.InstanceRed.ApplyDifficulty(GoalieDifficulty.Hard);
                }
                else if (type == GoalieSession.Blue)
                {
                    GoalieSettings.InstanceBlue.ApplyDifficulty(GoalieDifficulty.Hard);
                }
                else
                {
                    GoalieSettings.InstanceRed.ApplyDifficulty(GoalieDifficulty.Hard);
                    GoalieSettings.InstanceBlue.ApplyDifficulty(GoalieDifficulty.Hard);
                }
            }
        }
        public static bool SpawnGoaliesBasedOffCommand(string difficulty, GoalieSession type)
        {
            
            if (!Goalies.GoaliesAreRunning)
            {
                ApplyGoalieSettings(difficulty, type);
                if (difficulty.ToLower() == "easy")
                {
                    Goalies.GoaliesAreRunning = true;
                    //Goalies.StartGoalieSessionViaCoroutine(type);
                }
                else if (difficulty.ToLower() == "normal")
                {
                    Goalies.GoaliesAreRunning = true;
                    //Goalies.StartGoalieSessionViaCoroutine(type);
                }
                else if (difficulty.ToLower() == "hard")
                {
                    Goalies.GoaliesAreRunning = true;
                    //Goalies.StartGoalieSessionViaCoroutine(type);
                }
                else
                {
                    return true;
                }
            }
            else
            {
                if (difficulty.ToLower() != "end")
                {
                    Goalies.GoaliesAreRunning = false;
                    ApplyGoalieSettings(difficulty, type);
                    if (difficulty.ToLower() == "easy")
                    {
                        //BotSpawning.DespawnBots(type);
                        Goalies.EndGoalieSession(type);
                        //Goalies.StartGoalieSessionViaCoroutine(type);
                        Goalies.GoaliesAreRunning = true;
                    }
                    else if (difficulty.ToLower() == "normal")
                    {
                        //BotSpawning.DespawnBots(type);
                        Goalies.EndGoalieSession(type);
                        //Goalies.StartGoalieSessionViaCoroutine(type)
                        //Goalies.GoaliesAreRunning = true;;
                    }
                    else if (difficulty.ToLower() == "hard")
                    {
                        //BotSpawning.DespawnBots(type);
                        Goalies.EndGoalieSession(type);
                        //Goalies.StartGoalieSessionViaCoroutine(type);
                        Goalies.GoaliesAreRunning = true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    //Goalies.EndGoalieSession(type);
                }
            }
            return false;
        }
    }
}