using System;
using BanIdiots.Config;
using Unity.Netcode;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Feeds VoteGuard the two facts it cannot observe from the vote itself: when each
    /// player arrived, and who actually got kicked.
    ///
    /// B1494+: the game publishes typed events through the static EventManager (Puck.Core).
    /// PlayerSpawned fires on everyone once a Player object exists; VoteEnded carries the
    /// replicated VoteState including its Outcome, so there is still no reason to detour anything.
    /// </summary>
    public static class GameEvents
    {
        private static bool _installed;

        public static void Install()
        {
            if (_installed) return;
            EventManager.Subscribe<PlayerSpawned>(OnPlayerSpawned);
            EventManager.Subscribe<VoteEnded>(OnVoteEnded);
            _installed = true;
        }

        public static void Uninstall()
        {
            if (!_installed) return;
            EventManager.Unsubscribe<PlayerSpawned>(OnPlayerSpawned);
            EventManager.Unsubscribe<VoteEnded>(OnVoteEnded);
            _installed = false;
        }

        private static void OnPlayerSpawned(PlayerSpawned message)
        {
            try
            {
                NetworkManager networkManager = NetworkManager.Singleton;
                if (networkManager == null || !networkManager.IsServer) return;
                Player player = message.Player;
                if (player == null || player.IsReplay || player.IsBot) return;
                if (string.IsNullOrEmpty(player.SteamId)) return;
                VoteGuard.OnPlayerJoined(player.SteamId);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} OnPlayerSpawned handler failed: {ex}");
            }
        }

        private static void OnVoteEnded(VoteEnded message)
        {
            try
            {
                NetworkManager networkManager = NetworkManager.Singleton;
                if (networkManager == null || !networkManager.IsServer) return;
                VoteGuard.OnVoteFinished(message.Vote);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} OnVoteEnded handler failed: {ex}");
            }
        }
    }
}
