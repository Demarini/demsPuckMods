using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Utilities
{
    /// <summary>
    /// One place that knows how a mod bot becomes a Player on B1551+.
    ///
    /// Before B1494 the mod instantiated PlayerManager.playerPrefab itself, called
    /// NetworkObject.SpawnWithOwnership(fakeClientId) and then poked the Player's NetworkVariables
    /// (Username.Value = ...). Those variables are private now and the game has its own bot system:
    /// BotManager triggers PlayerSpawnRequested with IsBot = true and PlayerManager spawns the Player
    /// as a player object for a synthetic client id. We do the same, so bots go through every path
    /// the game expects (PlayerRegistry, ReplayRecorder seeding + spawn events, scoreboard with no
    /// MMR, ServerManager.Server_KickPlayer → BotManager.Server_DespawnBot, UIMinimap, ...).
    ///
    /// Consequences: fake players are no longer hidden from PlayerRegistry.GetPlayers (the game's own
    /// bots are visible too), and the game's "/bots clear" despawns them as well; every registry here
    /// already tolerates destroyed players via CleanupDestroyed().
    /// </summary>
    public static class BotPlayerFactory
    {
        /// <summary>Spawns a bot Player through PlayerSpawnRequested and sets its team/role. Returns null when not server or spawn failed.</summary>
        public static Player Spawn(ulong clientId, string username, int number, PlayerTeam team, PlayerRole role, PlayerCustomizationState customization, string logTag)
        {
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return null;

            Player spawned = null;
            var gameState = new PlayerGameState { Phase = PlayerPhase.TeamSelect, Team = PlayerTeam.None, Role = PlayerRole.None };
            EventManager.Trigger(new PlayerSpawnRequested(
                clientId, gameState, customization, PlayerHandedness.Right,
                "BOT" + clientId, username, number, 0, 0, 0,
                IsSupporterLevelHidden: false, IsAdminLevelHidden: false, IsMuted: false, IsServerAdmin: false,
                IsReplay: false, IsBot: true,
                Spawned: player => spawned = player));

            if (spawned == null)
            {
                Debug.LogError($"{logTag} PlayerSpawnRequested produced no Player (is PlayerManager alive?)");
                return null;
            }

            spawned.Server_SetGameState(team: team, role: role);
            return spawned;
        }

        /// <summary>Mirror of BotManager.Server_DespawnBot for our own bots: unclaim, despawn character, despawn object.</summary>
        public static void Despawn(Player player, string logTag)
        {
            if (player == null) return;
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;
            try
            {
                if (player.PlayerPosition != null && player.PlayerPosition.ClaimedByPlayer == player)
                    player.PlayerPosition.Server_Unclaim();
                if (player.IsCharacterSpawned)
                    player.Server_DespawnCharacter();
                if (player.NetworkObject != null && player.NetworkObject.IsSpawned)
                    player.NetworkObject.Despawn(true);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{logTag} Despawn error: {ex}");
            }
        }

        /// <summary>
        /// Moves a body instantly. PlayerBody.Server_Teleport is gone in B1551; the body is a server-authoritative
        /// rigidbody synchronized by SynchronizedObject, so writing the rigidbody pose is what the old method did.
        /// </summary>
        public static void Teleport(PlayerBody body, Vector3 position, Quaternion rotation)
        {
            if (body == null) return;
            var rb = body.Rigidbody;
            if (rb != null)
            {
                rb.position = position;
                rb.rotation = rotation;
                if (!rb.isKinematic)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
            body.transform.SetPositionAndRotation(position, rotation);
        }

        /// <summary>Clears the fallen state (PlayerBody.OnStandUp is gone; StandUp() is private).</summary>
        public static void StandUp(PlayerBody body)
        {
            if (body == null) return;
            PlayerBodyAccess.StandUp(body);
        }

        public static PlayerPosition FindPosition(PlayerTeam team, string name)
        {
            return PlayerRegistry.GetPlayerPositions()
                .FirstOrDefault(p => p != null && p.Team == team && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public static PlayerPosition FindPosition(PlayerTeam team, PlayerRole role)
        {
            return PlayerRegistry.GetPlayerPositions()
                .FirstOrDefault(p => p != null && p.Team == team && p.Role == role);
        }

        public static PlayerPosition FindUnclaimedPosition(PlayerTeam team, PlayerRole? role = null)
        {
            return PlayerRegistry.GetPlayerPositions()
                .FirstOrDefault(p => p != null && p.Team == team && !p.IsClaimed && (!role.HasValue || p.Role == role.Value));
        }

        public static IReadOnlyList<PlayerPosition> AllPositions => PlayerRegistry.GetPlayerPositions();
    }
}
