using System;
using PuckShared;
using UnityEngine;
using demsInputControl.InputControl;
using demsInputControl.Singletons;

namespace demsInputControl.Patches
{
    /// <summary>
    /// "/delay &lt;ms&gt;" sets the artificial input latency while hosting practice.
    /// B1494+: chat commands are ChatCommand records on the game mode's router (see
    /// PuckChatCommands) instead of a prefix on BaseGameMode.Event_Server_OnChatCommand.
    /// </summary>
    public static class DelayChatCommand
    {
        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(
                new[] { "/delay" }, "<ms>", "Set InputControl's artificial input latency (practice only)",
                Run, PlayerPermission.Everyone, MinimumArguments: 1));
        }

        public static void Unregister()
        {
            PuckChatCommands.UnregisterAll();
        }

        private static void Run(Player player, string[] args)
        {
            var chat = PuckSingletons.Get<ChatManager>();
            if (!PracticeModeDetector.IsPracticeMode)
            {
                chat?.Server_SendErrorMessage("/delay only works while hosting practice", player.OwnerClientId);
                return;
            }
            if (!int.TryParse(args[0], out int delay) || delay < 0)
            {
                chat?.Server_SendErrorMessage("Usage: /delay <milliseconds>", player.OwnerClientId);
                return;
            }
            Debug.Log("[InputControl] /delay " + delay);
            ConfigData.Instance.DelayInputs.ArtificialLatencyMs = delay;
            chat?.Server_SendChatMessage($"Artificial input latency set to {delay} ms", ChatConstants.SERVER_COLOR, player.OwnerClientId);
        }
    }
}
