using System;
using System.Linq;
using PuckAIPractice.AI;
using PuckAIPractice.GameModes;
using PuckAIPractice.Utilities;
using PuckShared;
using UnityEngine;

namespace PuckAIPractice.Patches
{
    public static class VoteChatCommandHelper
    {
        public static bool IsGoalieVoteStarted { get; set; } = false;
        public static int TotalVotes { get; set; } = 0;
        public static int VotesNeeded { get; set; } = 0;
    }

    /// <summary>
    /// /chaser (legacy no-arg form), /goalies &lt;difficulty&gt;, /goalie &lt;difficulty&gt; &lt;red|blue&gt;, /endgoaliesession.
    /// B1494+: registered as ChatCommand records through PuckChatCommands instead of a prefix on
    /// BaseGameMode&lt;T&gt;.Event_Server_OnChatCommand. Practice-only, like before. The no-arg "/chaser"
    /// is now served by ChaserCommands (which also handles the positional form) to avoid a duplicate name.
    /// </summary>
    public static class GoaliesCommands
    {
        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(new[] { "/goalies" }, "<easy|normal|hard|end>",
                "Spawn AI goalies on both nets (practice)", RunGoalies, PlayerPermission.Everyone, 1));
            PuckChatCommands.Register(new ChatCommand(new[] { "/goalie" }, "<easy|normal|hard|end> <red|blue>",
                "Spawn an AI goalie on one net (practice)", RunGoalie, PlayerPermission.Everyone, 2));
            PuckChatCommands.Register(new ChatCommand(new[] { "/endgoaliesession" }, "",
                "Remove the AI goalies (practice)", RunEnd, PlayerPermission.Everyone, 0));
        }

        static bool PracticeOnly(Player player)
        {
            if (PracticeModeDetector.IsPracticeMode) return true;
            PuckSingletons.Get<ChatManager>()?.Server_SendErrorMessage("Goalie bots are only available while hosting practice", player.OwnerClientId);
            return false;
        }

        static void RunGoalies(Player player, string[] args)
        {
            if (!PracticeOnly(player)) return;
            VoteChatCommandHelper.VotesNeeded = Mathf.RoundToInt((float)PlayerRegistry.GetPlayers(false).Count / 2f + 0.5f);
            SpawnGoaliesBasedOffCommand(args[0], GoalieSession.Both);
        }

        static void RunGoalie(Player player, string[] args)
        {
            if (!PracticeOnly(player)) return;
            GoalieSession type;
            string team = args[1].ToLowerInvariant();
            if (team == "red") type = GoalieSession.Red;
            else if (team == "blue") type = GoalieSession.Blue;
            else
            {
                PuckSingletons.Get<ChatManager>()?.Server_SendErrorMessage("Usage: /goalie <easy|normal|hard|end> <red|blue>", player.OwnerClientId);
                return;
            }
            SpawnGoaliesBasedOffCommand(args[0], type);
        }

        static void RunEnd(Player player, string[] args)
        {
            if (!PracticeOnly(player)) return;
            Goalies.EndGoalieSession(GoalieSession.Both);
        }

        public static void ApplyGoalieSettings(string difficulty, GoalieSession type)
        {
            GoalieDifficulty? level = null;
            switch (difficulty.ToLower())
            {
                case "easy": level = GoalieDifficulty.Easy; break;
                case "normal": level = GoalieDifficulty.Normal; break;
                case "hard": level = GoalieDifficulty.Hard; break;
            }
            if (level == null) return;

            if (type == GoalieSession.Red || type == GoalieSession.Both)
                GoalieSettings.InstanceRed.ApplyDifficulty(level.Value);
            if (type == GoalieSession.Blue || type == GoalieSession.Both)
                GoalieSettings.InstanceBlue.ApplyDifficulty(level.Value);
        }

        /// <summary>Returns true when the argument was not understood (kept from the old prefix's contract).</summary>
        public static bool SpawnGoaliesBasedOffCommand(string difficulty, GoalieSession type)
        {
            string d = difficulty.ToLower();
            bool known = d == "easy" || d == "normal" || d == "hard";

            if (!Goalies.GoaliesAreRunning)
            {
                if (!known) return true;
                ApplyGoalieSettings(difficulty, type);
                Goalies.GoaliesAreRunning = true;
                return false;
            }

            if (d == "end") return false;
            if (!known) return true;

            Goalies.GoaliesAreRunning = false;
            ApplyGoalieSettings(difficulty, type);
            Goalies.EndGoalieSession(type);
            // The original left "normal" with GoaliesAreRunning = false and set it true for easy/hard;
            // DetectOpenGoalAndSpawnBot respawns the goalie either way, so keep that behaviour.
            if (d != "normal") Goalies.GoaliesAreRunning = true;
            return false;
        }
    }
}
