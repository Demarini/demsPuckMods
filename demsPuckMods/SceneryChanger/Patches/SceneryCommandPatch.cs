using PuckShared;
using SceneryChanger.Behaviors;
using SceneryChanger.Services;
using System;
using UnityEngine;

namespace SceneryChanger.Patches
{
    /// <summary>
    /// /sl, /slMusicVolume, /slAmbientVolume, /slGoalCrowdNoise.
    /// B1494+: BaseGameMode.Event_Server_OnChatCommand is gone; commands are ChatCommand records on the
    /// active game mode's router (PuckChatCommands re-adds them whenever a game mode initializes), which
    /// also lists them in /help. Register from OnEnable, UnregisterAll from OnDisable.
    /// ChatUtils.ParseCommand lower-cases the command token, so names are registered lower-case.
    /// </summary>
    public static class SceneryCommandPatch
    {
        public static void Register()
        {
            PuckChatCommands.Register(new ChatCommand(
                new[] { "/sl" }, "[help]", "Scenery loader commands",
                (player, args) => SendHelp(player.OwnerClientId)));

            PuckChatCommands.Register(new ChatCommand(
                new[] { "/slmusicvolume" }, "[0-100]", "Scenery music volume",
                (player, args) => SetVolume(args, player.OwnerClientId, "Music", "/slMusicVolume",
                    v => {
                        SceneryAudioState.MusicVolume = v;
                        UpdateAudioSources.ApplyVolumesNow();
                    },
                    () => SceneryAudioState.MusicVolume)));

            PuckChatCommands.Register(new ChatCommand(
                new[] { "/slambientvolume" }, "[0-100]", "Scenery ambient audio volume",
                (player, args) => SetVolume(args, player.OwnerClientId, "Ambient Audio", "/slAmbientVolume",
                    v => {
                        SceneryAudioState.AmbientAudioVolume = v;
                        if (SceneryAudioState.AmbientAudioSource != null)
                            SceneryAudioState.AmbientAudioSource.volume = v;
                    },
                    () => SceneryAudioState.AmbientAudioVolume)));

            PuckChatCommands.Register(new ChatCommand(
                new[] { "/slgoalcrowdnoise" }, "[0-100]", "Scenery goal crowd noise volume",
                (player, args) => SetVolume(args, player.OwnerClientId, "Goal Crowd Noise", "/slGoalCrowdNoise",
                    v => SceneryAudioState.GoalCrowdNoiseVolume = v,
                    () => SceneryAudioState.GoalCrowdNoiseVolume)));
        }

        public static void Unregister()
        {
            PuckChatCommands.UnregisterAll();
        }

        static void SetVolume(string[] args, ulong clientId, string label, string commandName,
            Action<float> apply, Func<float> getCurrent)
        {
            if (args == null || args.Length == 0)
            {
                float cur = getCurrent();
                Reply(clientId, $"{label} volume: {Mathf.RoundToInt(cur * 100)}");
                return;
            }
            int val;
            if (!int.TryParse(args[0], out val) || val < 0 || val > 100)
            {
                Reply(clientId, $"Usage: {commandName} <0-100>");
                return;
            }
            float volume = val / 100f;
            apply(volume);
            Reply(clientId, $"{label} volume set to {val}");
            Debug.Log($"[SceneryLoader] {label} volume set to {val} by client {clientId}");
        }

        static void SendHelp(ulong clientId)
        {
            int m = Mathf.RoundToInt(SceneryAudioState.MusicVolume * 100);
            int a = Mathf.RoundToInt(SceneryAudioState.AmbientAudioVolume * 100);
            int g = Mathf.RoundToInt(SceneryAudioState.GoalCrowdNoiseVolume * 100);
            // The game now replaces line breaks in chat with spaces, so send one line per message.
            Reply(clientId, "SceneryLoader Commands:");
            Reply(clientId, "/sl help - Show this help");
            Reply(clientId, $"/slMusicVolume <0-100> - Music volume (current: {m})");
            Reply(clientId, $"/slAmbientVolume <0-100> - Ambient audio volume (current: {a})");
            Reply(clientId, $"/slGoalCrowdNoise <0-100> - Goal crowd noise volume (current: {g})");
        }

        static void Reply(ulong clientId, string text)
        {
            UIChatControllerPatch.SendChatToClient(text, clientId);
        }
    }
}
