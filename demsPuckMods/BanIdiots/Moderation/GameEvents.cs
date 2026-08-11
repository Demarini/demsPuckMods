using System;
using System.Collections.Generic;
using BanIdiots.Config;
using Unity.Netcode;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Feeds VoteGuard the two facts it cannot observe from the vote itself: when each
    /// player arrived, and who actually got kicked.
    ///
    /// Uses the game's EventManager rather than more Harmony patches - these are published
    /// events with stable names, so there is no reason to detour anything.
    /// </summary>
    public static class GameEvents
    {
        private static Action<Dictionary<string, object>> _onPlayerAdded;
        private static Action<Dictionary<string, object>> _onVoteRemoved;

        public static void Install()
        {
            if (_onPlayerAdded != null) return;

            _onPlayerAdded = OnPlayerAdded;
            _onVoteRemoved = OnVoteRemoved;

            EventManager.AddEventListener("Event_Everyone_OnPlayerAdded", _onPlayerAdded);
            EventManager.AddEventListener("Event_Server_OnVoteRemoved", _onVoteRemoved);
        }

        public static void Uninstall()
        {
            if (_onPlayerAdded == null) return;

            EventManager.RemoveEventListener("Event_Everyone_OnPlayerAdded", _onPlayerAdded);
            EventManager.RemoveEventListener("Event_Server_OnVoteRemoved", _onVoteRemoved);

            _onPlayerAdded = null;
            _onVoteRemoved = null;
        }

        private static void OnPlayerAdded(Dictionary<string, object> message)
        {
            try
            {
                NetworkManager networkManager = NetworkManager.Singleton;
                if (networkManager == null || !networkManager.IsServer) return;

                object value;
                if (message == null || !message.TryGetValue("player", out value)) return;

                Player player = value as Player;
                if (player == null) return;

                VoteGuard.OnPlayerJoined(player.SteamId.Value.ToString());
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} OnPlayerAdded handler failed: {ex}");
            }
        }

        private static void OnVoteRemoved(Dictionary<string, object> message)
        {
            try
            {
                object value;
                if (message == null || !message.TryGetValue("vote", out value)) return;

                Vote vote = value as Vote;
                if (vote == null) return;

                VoteGuard.OnVoteFinished(vote);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} OnVoteRemoved handler failed: {ex}");
            }
        }
    }
}
