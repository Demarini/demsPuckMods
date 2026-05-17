using HarmonyLib;
using PuckAIPractice.Singletons;
using PuckAIPractice.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.GoalieNew
{
    public static class GoalieSpawnerNew
    {
        public static Player Spawn(PlayerTeam team)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            var playerManager = PlayerManager.Instance;
            if (playerManager == null)
            {
                Debug.LogWarning("[GoalieNew] PlayerManager not ready");
                return null;
            }

            GoalieRegistryNew.CleanupDestroyed();
            if (GoalieRegistryNew.HasGoalieForTeam(team))
            {
                Debug.Log($"[GoalieNew] {team} goalie already exists; skipping spawn");
                return null;
            }

            var position = FindGoaliePosition(team);
            if (position == null)
            {
                Debug.LogWarning($"[GoalieNew] No PlayerPosition with Role=Goalie on team {team}");
                return null;
            }
            if (position.IsClaimed)
            {
                Debug.LogWarning($"[GoalieNew] {team} goalie position already claimed by {position.ClaimedByPlayer?.Username.Value}");
                return null;
            }

            var prefab = Traverse.Create(playerManager).Field("playerPrefab").GetValue<Player>();
            if (prefab == null)
            {
                Debug.LogError("[GoalieNew] playerPrefab missing");
                return null;
            }

            var playerObj = UnityEngine.Object.Instantiate(prefab);
            var netObj = playerObj.GetComponent<NetworkObject>();
            var clientId = GoalieRegistryNew.AllocateClientId();

            netObj.SpawnWithOwnership(clientId, true);

            var player = playerObj.GetComponent<Player>();
            player.Username.Value = $"demGoalie_{team}";
            player.Number.Value = 30;
            player.CustomizationState.Value = BotCustomization.BuildFromSettings();
            player.Server_SetGameState(team: team, role: PlayerRole.Goalie);

            position.Server_Claim(player);

            // Compute the saving-mode default pose explicitly: at the
            // GoalieAINew.DefaultDepth off the goal line, X=0, facing into
            // the rink. The PlayerPosition's transform sits on the goal
            // mouth itself (depth 0). Keep this in sync with the
            // GoalieAINew.DefaultDepth default — if they diverge, the
            // goalie trips Positioning on spawn and skates to the AI's
            // target depth.
            float netZ = team == PlayerTeam.Blue ? 40.23f : -40.23f;
            Vector3 inRinkDir = team == PlayerTeam.Blue ? Vector3.back : Vector3.forward;
            Vector3 spawnPos = new Vector3(
                0f,
                position.transform.position.y,
                netZ) + inRinkDir * 2f;
            Quaternion spawnRot = Quaternion.LookRotation(inRinkDir, Vector3.up);

            player.Server_SpawnCharacter(spawnPos, spawnRot, PlayerRole.Goalie);

            if (player.PlayerBody != null)
            {
                player.PlayerBody.Server_Teleport(spawnPos, spawnRot);
                player.PlayerBody.OnStandUp();
            }

            if (ConfigData.Instance.RandomizeBotAppearance)
            {
                player.CustomizationState.Value = BotCustomization.BuildRandom(player);
            }

            var ai = player.gameObject.AddComponent<GoalieAINew>();
            ai.ControlledPlayer = player;
            ai.Team = team;

            // Goalies should never flop — permanent topple immunity matches
            // their role and is what the gauntlet bots already use.
            var topple = player.gameObject.AddComponent<BotTopplePreventer>();
            topple.Bind(player.PlayerBody);

            // Brief kinematic + AI-pause window after spawn so PhysX can't
            // launch the body on spawn-frame collider overlap with the net
            // frame. See BotSpawnSettler.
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

        // Spawns a goalie at center ice (0, y, 0) facing +Z with the
        // GoalieMeasure harness attached instead of GoalieAINew. Despawns
        // any existing goalie first so the harness always runs on a clean
        // slate. Skips PlayerPosition.Server_Claim — center ice isn't on
        // a position and we don't want to occupy the real goalie slot.
        public static Player SpawnForMeasurement(string testName)
        {
            if (!NetworkManager.Singleton.IsServer) return null;

            var playerManager = PlayerManager.Instance;
            if (playerManager == null)
            {
                Debug.LogWarning("[GoalieMeasure] PlayerManager not ready");
                return null;
            }

            // Clean slate: any existing goalie (real or prior measurement)
            // is despawned first so we don't stack bots or hit the
            // HasGoalieForTeam guard.
            DespawnAll();

            // Y of ice surface — use any goalie PlayerPosition as reference.
            // The X/Z of the goalie position transform sits on the goal
            // mouth, but the Y matches the rink height we want.
            var refPosition = FindGoaliePosition(PlayerTeam.Blue) ?? FindGoaliePosition(PlayerTeam.Red);
            float yIce = refPosition != null ? refPosition.transform.position.y : 0f;

            var prefab = Traverse.Create(playerManager).Field("playerPrefab").GetValue<Player>();
            if (prefab == null)
            {
                Debug.LogError("[GoalieMeasure] playerPrefab missing");
                return null;
            }

            var playerObj = UnityEngine.Object.Instantiate(prefab);
            var netObj = playerObj.GetComponent<NetworkObject>();
            var clientId = GoalieRegistryNew.AllocateClientId();

            netObj.SpawnWithOwnership(clientId, true);

            var player = playerObj.GetComponent<Player>();
            player.Username.Value = "demGoalieMeasure";
            player.Number.Value = 99;
            player.CustomizationState.Value = BotCustomization.BuildFromSettings();
            player.Server_SetGameState(team: PlayerTeam.Blue, role: PlayerRole.Goalie);

            Vector3 spawnPos = new Vector3(0f, yIce, 0f);
            Quaternion spawnRot = Quaternion.LookRotation(Vector3.forward, Vector3.up);

            player.Server_SpawnCharacter(spawnPos, spawnRot, PlayerRole.Goalie);

            if (player.PlayerBody != null)
            {
                player.PlayerBody.Server_Teleport(spawnPos, spawnRot);
                player.PlayerBody.OnStandUp();
            }

            if (ConfigData.Instance.RandomizeBotAppearance)
            {
                player.CustomizationState.Value = BotCustomization.BuildRandom(player);
            }

            var measure = player.gameObject.AddComponent<GoalieMeasure>();
            measure.ControlledPlayer = player;
            measure.TestName = testName;

            var topple = player.gameObject.AddComponent<BotTopplePreventer>();
            topple.Bind(player.PlayerBody);

            // Same spawn-launch protection used by the other spawners. The
            // settler re-enables GoalieMeasure when its 0.2s window expires;
            // GoalieMeasure.OnEnable resets its settle clock so the full 1s
            // measurement settle runs AFTER the settler has released.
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
                    var pos = FindGoaliePosition(e.Team);
                    if (pos != null && pos.ClaimedByPlayer == e.Player)
                    {
                        pos.Server_Unclaim();
                    }
                    e.Player.Server_DespawnCharacter();
                    e.Player.Server_SetGameState(team: PlayerTeam.None);
                    PlayerManager.Instance.RemovePlayer(e.Player);
                    e.Player.NetworkObject.Despawn(true);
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

        private static PlayerPosition FindGoaliePosition(PlayerTeam team)
        {
            return UnityEngine.Object.FindObjectsOfType<PlayerPosition>()
                .FirstOrDefault(p => p.Team == team && p.Role == PlayerRole.Goalie);
        }
    }
}
