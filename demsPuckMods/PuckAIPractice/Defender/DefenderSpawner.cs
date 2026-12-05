using System;
using System.Linq;
using PuckAIPractice.Singletons;
using PuckAIPractice.Utilities;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Defender
{
    public static class DefenderSpawner
    {
        public static Player Spawn(PlayerTeam team, string positionName, ulong targetClientId)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            var position = BotPlayerFactory.FindPosition(team, positionName);
            if (position == null)
            {
                Debug.LogWarning($"[Defender] No PlayerPosition named '{positionName}' on team {team}");
                return null;
            }
            if (position.IsClaimed)
            {
                Debug.LogWarning($"[Defender] {team} {positionName} already claimed by {position.ClaimedByPlayer?.Username}");
                return null;
            }

            var clientId = DefenderRegistry.AllocateClientId();
            var player = BotPlayerFactory.Spawn(clientId, $"demDef_{positionName}", 99, team, PlayerRole.Attacker, BotCustomization.BuildFromSettings(), "[Defender]");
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

            var ai = player.gameObject.AddComponent<DefenderAI>();
            ai.ControlledPlayer = player;
            ai.TargetClientId = targetClientId;
            var settler = player.gameObject.AddComponent<BotSpawnSettler>();
            settler.Begin(player.PlayerBody?.Rigidbody, ai, 0.2f);

            string posUpper = positionName.ToUpperInvariant();
            switch (posUpper)
            {
                case "LD":
                case "RD":
                    ai.HomePullBackDistance = 18f;
                    ai.HomeTuckInDistance = 4f;
                    ai.ZoneRadius = 25f;
                    break;
                case "LW":
                case "RW":
                    ai.HomePullBackDistance = 15f;
                    ai.HomeTuckInDistance = 4f;
                    ai.ZoneRadius = 16f;
                    break;
                case "C":
                    ai.HomePullBackDistance = 15f;
                    ai.HomeTuckInDistance = 0f;
                    ai.ZoneRadius = 17f;
                    break;
            }

            Vector3 spawnPos = position.transform.position;
            Vector3 backwardDir;
            if (Mathf.Abs(spawnPos.z) > 0.1f)
            {
                backwardDir = new Vector3(0f, 0f, Mathf.Sign(spawnPos.z));
            }
            else
            {
                var reference = BotPlayerFactory.FindPosition(team, "LD") ?? BotPlayerFactory.FindPosition(team, "RD")
                              ?? BotPlayerFactory.FindPosition(team, "LW") ?? BotPlayerFactory.FindPosition(team, "RW");
                if (reference != null && Mathf.Abs(reference.transform.position.z) > 0.1f)
                    backwardDir = new Vector3(0f, 0f, Mathf.Sign(reference.transform.position.z));
                else
                    backwardDir = Vector3.back;
            }
            Vector3 attackDir = -backwardDir;
            Vector3 inwardDir = Vector3.zero;
            if (Mathf.Abs(spawnPos.x) > 0.1f)
                inwardDir = new Vector3(-Mathf.Sign(spawnPos.x), 0f, 0f);

            const float patrolAxisAngleDeg = 25f;
            float angleRad = patrolAxisAngleDeg * Mathf.Deg2Rad;
            Vector3 angledAxis = (inwardDir.sqrMagnitude > 0.0001f)
                ? (inwardDir * Mathf.Cos(angleRad) + attackDir * Mathf.Sin(angleRad)).normalized
                : Vector3.right;  // C: no inward direction, use pure lateral X
            ai.StaticHome = spawnPos
                + backwardDir * ai.HomePullBackDistance
                + inwardDir * ai.HomeTuckInDistance;
            ai.PatrolAxis = angledAxis;
            ai.ThreatDirection = attackDir;

            DefenderRegistry.Register(new DefenderRegistry.Entry
            {
                Player = player,
                Team = team,
                PositionName = positionName,
                ClientId = clientId,
            });
            Debug.Log($"[Defender] Spawned at {team} {positionName} (clientId={clientId}, spawnPos={spawnPos}, backward={backwardDir}, inward={inwardDir}, axis={ai.PatrolAxis}, home={ai.StaticHome})");
            return player;
        }

        public static int DespawnAll()
        {
            DefenderRegistry.CleanupDestroyed();
            var entries = DefenderRegistry.All.ToList();
            int count = 0;
            foreach (var e in entries)
            {
                if (DespawnEntry(e)) count++;
            }
            Debug.Log($"[Defender] Cleared {count} defender bot(s)");
            return count;
        }

        public static bool DespawnAt(string positionName)
        {
            DefenderRegistry.CleanupDestroyed();
            var entry = DefenderRegistry.All
                .FirstOrDefault(e => string.Equals(e.PositionName, positionName, StringComparison.OrdinalIgnoreCase));
            if (entry == null)
            {
                Debug.Log($"[Defender] No defender bot at position {positionName}");
                return false;
            }
            return DespawnEntry(entry);
        }

        private static bool DespawnEntry(DefenderRegistry.Entry e)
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
                    BotPlayerFactory.Despawn(e.Player, "[Defender]");
                }
                DefenderRegistry.Unregister(e.ClientId);
                Debug.Log($"[Defender] Despawned at {e.Team} {e.PositionName}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Defender] Despawn error: {ex.Message}");
                DefenderRegistry.Unregister(e.ClientId);
                return false;
            }
        }
    }
}
