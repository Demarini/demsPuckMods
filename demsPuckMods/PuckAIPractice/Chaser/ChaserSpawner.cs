using System;
using System.Linq;
using PuckAIPractice.Singletons;
using PuckAIPractice.Utilities;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Chaser
{
    public static class ChaserSpawner
    {
        public static Player Spawn(PlayerTeam team, string positionName, ulong targetClientId)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            var position = BotPlayerFactory.FindPosition(team, positionName);
            if (position == null)
            {
                Debug.LogWarning($"[Chaser] No PlayerPosition named '{positionName}' on team {team}");
                return null;
            }
            if (position.IsClaimed)
            {
                Debug.LogWarning($"[Chaser] {team} {positionName} already claimed by {position.ClaimedByPlayer?.Username}");
                return null;
            }

            var clientId = ChaserRegistry.AllocateClientId();
            var player = BotPlayerFactory.Spawn(clientId, $"demBot_{positionName}", 99, team, PlayerRole.Attacker, BotCustomization.BuildFromSettings(), "[Chaser]");
            if (player == null) return null;

            position.Server_Claim(player);
            player.Server_SpawnCharacter(position.transform.position, position.transform.rotation, PlayerRole.Attacker);
            if (player.PlayerBody != null)
            {
                BotPlayerFactory.Teleport(player.PlayerBody, position.transform.position, position.transform.rotation);
                BotPlayerFactory.StandUp(player.PlayerBody);
            }
            if (ConfigData.Instance.RandomizeBotAppearance)
                BotCustomization.ApplyRandom(player);

            var ai = player.gameObject.AddComponent<ChaserAI>();
            ai.ControlledPlayer = player;
            ai.TargetClientId = targetClientId;
            var settler = player.gameObject.AddComponent<BotSpawnSettler>();
            settler.Begin(player.PlayerBody?.Rigidbody, ai, 0.2f);

            ChaserRegistry.Register(new ChaserRegistry.Entry
            {
                Player = player,
                Team = team,
                PositionName = positionName,
                ClientId = clientId,
            });
            Debug.Log($"[Chaser] Spawned at {team} {positionName} (clientId={clientId})");
            return player;
        }

        public static Player SpawnAtWorld(PlayerTeam team, Vector3 worldPos, Quaternion rotation, ulong targetClientId, string label)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            var clientId = ChaserRegistry.AllocateClientId();
            var player = BotPlayerFactory.Spawn(clientId, $"demBot_{label}", 99, team, PlayerRole.Attacker, BotCustomization.BuildFromSettings(), "[Chaser]");
            if (player == null) return null;

            player.Server_SpawnCharacter(worldPos, rotation, PlayerRole.Attacker);
            if (player.PlayerBody != null)
            {
                BotPlayerFactory.Teleport(player.PlayerBody, worldPos, rotation);
                BotPlayerFactory.StandUp(player.PlayerBody);
            }
            if (ConfigData.Instance.RandomizeBotAppearance)
                BotCustomization.ApplyRandom(player);

            var ai = player.gameObject.AddComponent<ChaserAI>();
            ai.ControlledPlayer = player;
            ai.TargetClientId = targetClientId;
            var topple = player.gameObject.AddComponent<BotTopplePreventer>();
            topple.Bind(player.PlayerBody);
            var settler = player.gameObject.AddComponent<BotSpawnSettler>();
            settler.Begin(player.PlayerBody?.Rigidbody, ai, 0.2f);

            ChaserRegistry.Register(new ChaserRegistry.Entry
            {
                Player = player,
                Team = team,
                PositionName = label,
                ClientId = clientId,
            });
            Debug.Log($"[Chaser] Spawned at world {worldPos} (clientId={clientId}, label={label})");
            return player;
        }

        public static int DespawnAll()
        {
            ChaserRegistry.CleanupDestroyed();
            var entries = ChaserRegistry.All.ToList();
            int count = 0;
            foreach (var e in entries)
            {
                if (DespawnEntry(e)) count++;
            }
            Debug.Log($"[Chaser] Cleared {count} chaser bot(s)");
            return count;
        }

        public static bool DespawnAt(string positionName)
        {
            ChaserRegistry.CleanupDestroyed();
            var entry = ChaserRegistry.All
                .FirstOrDefault(e => string.Equals(e.PositionName, positionName, StringComparison.OrdinalIgnoreCase));
            if (entry == null)
            {
                Debug.Log($"[Chaser] No chaser bot at position {positionName}");
                return false;
            }
            return DespawnEntry(entry);
        }

        private static bool DespawnEntry(ChaserRegistry.Entry e)
        {
            if (!NetworkManager.Singleton.IsServer) return false;
            try
            {
                if (e.Player != null)
                {
                    var pos = BotPlayerFactory.FindPosition(e.Team, e.PositionName);
                    if (pos != null && pos.ClaimedByPlayer == e.Player)
                        pos.Server_Unclaim();
                    e.Player.Server_SetGameState(team: PlayerTeam.None);
                    BotPlayerFactory.Despawn(e.Player, "[Chaser]");
                }
                ChaserRegistry.Unregister(e.ClientId);
                Debug.Log($"[Chaser] Despawned at {e.Team} {e.PositionName}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Chaser] Despawn error: {ex.Message}");
                ChaserRegistry.Unregister(e.ClientId);
                return false;
            }
        }
    }
}
