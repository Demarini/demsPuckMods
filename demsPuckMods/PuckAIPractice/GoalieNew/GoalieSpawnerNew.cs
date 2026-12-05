using System;
using System.Linq;
using PuckAIPractice.Singletons;
using PuckAIPractice.Utilities;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    public static class GoalieSpawnerNew
    {
        public static Player Spawn(PlayerTeam team)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            GoalieRegistryNew.CleanupDestroyed();
            if (GoalieRegistryNew.HasGoalieForTeam(team))
            {
                Debug.Log($"[GoalieNew] {team} goalie already exists; skipping spawn");
                return null;
            }

            var position = BotPlayerFactory.FindPosition(team, PlayerRole.Goalie);
            if (position == null)
            {
                Debug.LogWarning($"[GoalieNew] No PlayerPosition with Role=Goalie on team {team}");
                return null;
            }
            if (position.IsClaimed)
            {
                Debug.LogWarning($"[GoalieNew] {team} goalie position already claimed by {position.ClaimedByPlayer?.Username}");
                return null;
            }

            var clientId = GoalieRegistryNew.AllocateClientId();
            var player = BotPlayerFactory.Spawn(clientId, $"demGoalie_{team}", 30, team, PlayerRole.Goalie, BotCustomization.BuildFromSettings(), "[GoalieNew]");
            if (player == null) return null;

            position.Server_Claim(player);

            // B1494+: net position and facing from the scene (GoalRegistry), not the old ±40.23 constants.
            Vector3 inRinkDir = RinkGeometry.InRinkDirection(team);
            Vector3 spawnPos = RinkGeometry.NetCenter(team, position.transform.position.y) + inRinkDir * 2f;
            Quaternion spawnRot = Quaternion.LookRotation(inRinkDir, Vector3.up);

            player.Server_SpawnCharacter(spawnPos, spawnRot, PlayerRole.Goalie);
            if (player.PlayerBody != null)
            {
                BotPlayerFactory.Teleport(player.PlayerBody, spawnPos, spawnRot);
                BotPlayerFactory.StandUp(player.PlayerBody);
            }
            if (ConfigData.Instance.RandomizeBotAppearance)
                BotCustomization.ApplyRandom(player);

            var ai = player.gameObject.AddComponent<GoalieAINew>();
            ai.ControlledPlayer = player;
            ai.Team = team;
            var topple = player.gameObject.AddComponent<BotTopplePreventer>();
            topple.Bind(player.PlayerBody);
            var settler = player.gameObject.AddComponent<BotSpawnSettler>();
            settler.Begin(player.PlayerBody?.Rigidbody, ai, 0.2f);

            GoalieRegistryNew.Register(new GoalieRegistryNew.Entry
            {
                Player = player,
                Team = team,
                ClientId = clientId,
            });
            Debug.Log($"[GoalieNew] Spawned at {team} goalie position (clientId={clientId}, pos={position.transform.position})");
            return player;
        }

        public static Player SpawnForMeasurement(string testName)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            DespawnAll();
            var refPosition = BotPlayerFactory.FindPosition(PlayerTeam.Blue, PlayerRole.Goalie) ?? BotPlayerFactory.FindPosition(PlayerTeam.Red, PlayerRole.Goalie);
            float yIce = refPosition != null ? refPosition.transform.position.y : 0f;

            var clientId = GoalieRegistryNew.AllocateClientId();
            var player = BotPlayerFactory.Spawn(clientId, "demGoalieMeasure", 99, PlayerTeam.Blue, PlayerRole.Goalie, BotCustomization.BuildFromSettings(), "[GoalieMeasure]");
            if (player == null) return null;

            Vector3 spawnPos = new Vector3(0f, yIce, 0f);
            Quaternion spawnRot = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            player.Server_SpawnCharacter(spawnPos, spawnRot, PlayerRole.Goalie);
            if (player.PlayerBody != null)
            {
                BotPlayerFactory.Teleport(player.PlayerBody, spawnPos, spawnRot);
                BotPlayerFactory.StandUp(player.PlayerBody);
            }
            if (ConfigData.Instance.RandomizeBotAppearance)
                BotCustomization.ApplyRandom(player);

            var measure = player.gameObject.AddComponent<GoalieMeasure>();
            measure.ControlledPlayer = player;
            measure.TestName = testName;
            var topple = player.gameObject.AddComponent<BotTopplePreventer>();
            topple.Bind(player.PlayerBody);
            var settler = player.gameObject.AddComponent<BotSpawnSettler>();
            settler.Begin(player.PlayerBody?.Rigidbody, measure, 0.2f);

            GoalieRegistryNew.Register(new GoalieRegistryNew.Entry
            {
                Player = player,
                Team = PlayerTeam.Blue,
                ClientId = clientId,
            });
            Debug.Log($"[GoalieMeasure] Spawned at center ice for test '{testName}' (clientId={clientId})");
            return player;
        }

        public static int DespawnAll()
        {
            GoalieRegistryNew.CleanupDestroyed();
            var entries = GoalieRegistryNew.All.ToList();
            int count = 0;
            foreach (var e in entries)
            {
                if (DespawnEntry(e)) count++;
            }
            Debug.Log($"[GoalieNew] Cleared {count} goalie bot(s)");
            return count;
        }

        public static bool DespawnTeam(PlayerTeam team)
        {
            GoalieRegistryNew.CleanupDestroyed();
            var entry = GoalieRegistryNew.GetByTeam(team);
            if (entry == null)
            {
                Debug.Log($"[GoalieNew] No goalie bot on team {team}");
                return false;
            }
            return DespawnEntry(entry);
        }

        private static bool DespawnEntry(GoalieRegistryNew.Entry e)
        {
            if (!NetworkManager.Singleton.IsServer) return false;
            try
            {
                if (e.Player != null)
                {
                    var pos = BotPlayerFactory.FindPosition(e.Team, PlayerRole.Goalie);
                    if (pos != null && pos.ClaimedByPlayer == e.Player)
                        pos.Server_Unclaim();
                    e.Player.Server_SetGameState(team: PlayerTeam.None);
                    BotPlayerFactory.Despawn(e.Player, "[GoalieNew]");
                }
                GoalieRegistryNew.Unregister(e.ClientId);
                Debug.Log($"[GoalieNew] Despawned {e.Team} goalie");
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GoalieNew] Despawn error: {ex.Message}");
                GoalieRegistryNew.Unregister(e.ClientId);
                return false;
            }
        }
    }
}
