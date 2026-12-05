using PuckAIPractice.AI;
using PuckAIPractice.GameModes;
using PuckAIPractice.Patches;
using PuckAIPractice.Singletons;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Utilities
{
    public static class BotSpawning
    {
        // B1494+: net positions from the scene (GoalRegistry); the old ±40.23 constants were off on B1551.
        static Vector3 redGoal => RinkGeometry.GoalCenter(PlayerTeam.Red);
        static Vector3 blueGoal => RinkGeometry.GoalCenter(PlayerTeam.Blue);
        static bool blueGoalieSpawned;
        static bool redGoalieSpawned;
        static int botIndex = 0;

        // Fake client ids stay in the 7777777+ range the robot-look patch and registries expect. The game's
        // own bots start at 100000 and count up; no realistic overlap.
        static ulong FakeClientIdFor(PlayerTeam team) => 7777777UL + (ulong)(team == PlayerTeam.Red ? 1 : 0);

        static bool CanSpawn()
        {
            return NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer
                && (PracticeModeDetector.IsPracticeMode || NetworkManager.Singleton.IsServer);
        }

        public static void SpawnChaser(PlayerTeam team, PlayerRole role)
        {
            if (!CanSpawn()) return;

            FakePlayerRegistry.CleanupDestroyed();
            if (FakePlayerRegistry.HasBotForTeam(team))
            {
                Debug.Log($"[BotSpawning] {team} bot already exists; skipping duplicate SpawnChaser");
                return;
            }

            ulong fakeClientId = FakeClientIdFor(team);
            botIndex++;
            FakePlayerRegistry.ReserveFakeClientId(fakeClientId);

            var player = BotPlayerFactory.Spawn(fakeClientId, "demBot_Chaser", 7, team, role, BotCustomization.BuildFromSettings(), "[BotSpawning]");
            if (player == null) return;
            FakePlayerRegistry.Register(player, team);

            var position = BotPlayerFactory.FindUnclaimedPosition(player.Team, player.Role);
            if (position != null)
                position.Server_Claim(player);
        }

        public static void SpawnFakePlayer(int index, PlayerRole role, PlayerTeam team)
        {
            if (!CanSpawn()) return;

            FakePlayerRegistry.CleanupDestroyed();
            if (FakePlayerRegistry.HasBotForTeam(team))
            {
                Debug.Log($"[BotSpawning] {team} bot already exists; skipping duplicate SpawnFakePlayer");
                return;
            }

            ulong fakeClientId = FakeClientIdFor(team);
            botIndex++;
            FakePlayerRegistry.ReserveFakeClientId(fakeClientId);

            string difficulty = team == PlayerTeam.Red ? GoalieSettings.InstanceRed.Difficulty.ToString() : GoalieSettings.InstanceBlue.Difficulty.ToString();
            var player = BotPlayerFactory.Spawn(fakeClientId, $"demBot{team}_{difficulty}", 7, team, role, BotCustomization.BuildFromSettings(), "[BotSpawning]");
            if (player == null) return;

            var position = BotPlayerFactory.FindUnclaimedPosition(player.Team, player.Role);
            if (position != null)
                position.Server_Claim(player);

            FakePlayerRegistry.Register(player, team);
            Goalies.GoaliesAreRunning = true;

            // Claiming the position above already made the game spawn the body at the G position (its
            // HandlePlayerPositionChanged → PreparePlayerForGamePhase path, synchronous in Warmup/FaceOff,
            // after spawnDelay during Play). That is the same placement every later face-off uses, so the
            // first spawn no longer differs from the rest: the old code spawned at a hard-coded goal
            // constant plus DistanceFromNet, which put the first bot well out of its crease on B1551.
            if (!player.IsCharacterSpawned)
            {
                Vector3 neutralForward = RinkGeometry.InRinkDirection(team);
                Vector3 spawnPos = position != null ? position.transform.position : (team == PlayerTeam.Red ? redGoal : blueGoal) + neutralForward;
                Quaternion spawnRot = position != null ? position.transform.rotation : Quaternion.LookRotation(neutralForward, Vector3.up);
                if (GlobalStateManager.GameState.Phase != GamePhase.Play) // during Play the game spawns it after spawnDelay
                    player.Server_SpawnCharacter(spawnPos, spawnRot, role);
            }

            if (ConfigData.Instance.RandomizeBotAppearance && player.PlayerBody != null)
            {
                // Customization is server-owned state now; BuildRandom reads the spawned meshes for valid ids.
                BotCustomization.ApplyRandom(player);
            }

            // Per-body setup (kinematic rigidbody) is done by GoalieAI.InitializeBody whenever it binds a
            // body, since the game replaces the body at every face-off anyway.

            var ai = player.gameObject.AddComponent<GoalieAI>();
            ai.controlledPlayer = player;
            ai.team = player.Team;
            ai.puckTransform = PuckRegistry.GetPlayerPuck(NetworkManager.Singleton.LocalClientId)?.transform;
        }

        public static void DespawnBots(GoalieSession type)
        {
            HashSet<Player> players = FakePlayerRegistry.All.ToHashSet<Player>();
            foreach (Player p in players)
            {
                var botTeam = FakePlayerRegistry.GetTeam(p);
                if (type == GoalieSession.Blue && botTeam == PlayerTeam.Blue)
                    Despawn(p);
                else if (type == GoalieSession.Red && botTeam == PlayerTeam.Red)
                    Despawn(p);
                else if (type == GoalieSession.Both)
                    Despawn(p);
            }
        }

        public static void Despawn(Player p)
        {
            FakePlayerRegistry.Unregister(p);
            try
            {
                if (p != null)
                    p.Server_SetGameState(team: PlayerTeam.None);
                BotPlayerFactory.Despawn(p, "[BotSpawning]");
            }
            catch (Exception ex)
            {
                Debug.Log($"[BotSpawning] Despawn error: {ex.Message}");
            }
        }

        public static bool SuppressAutoGoalieSpawn { get; set; } = false;

        public static void DetectOpenGoalAndSpawnBot()
        {
            if (SuppressAutoGoalieSpawn) return;
            FakePlayerRegistry.CleanupDestroyed();

            // PlayerRegistry now includes bots (ours and the game's); only real goalies count as "goal covered".
            var players = PlayerRegistry.GetPlayers(false);
            bool hasBlueGoalie = false;
            bool hasRedGoalie = false;
            bool hasRedBot = false;
            bool hasBlueBot = false;
            Player blueBot = null;
            Player redBot = null;

            List<Player> bots = FakePlayerRegistry.All.ToList();
            foreach (Player b in bots)
            {
                if (b == null) continue;
                var botTeam = FakePlayerRegistry.GetTeam(b);
                if (botTeam == PlayerTeam.Blue) { hasBlueBot = true; blueBot = b; }
                else if (botTeam == PlayerTeam.Red) { hasRedBot = true; redBot = b; }
            }

            foreach (Player p in players)
            {
                if (p == null || FakePlayerRegistry.IsFake(p)) continue;
                // A human who holds the goalie position counts even before the game spawns the body
                // (spawnDelay), otherwise the bot would respawn into that gap and re-take the slot.
                bool holdsGoalieSlot = p.PlayerPosition != null && p.PlayerPosition.Role == PlayerRole.Goalie && p.PlayerPosition.ClaimedByPlayer == p;
                bool hasGoalieBody = p.Role == PlayerRole.Goalie && p.IsSpawned && p.PlayerBody != null;
                if (holdsGoalieSlot || hasGoalieBody)
                {
                    if (p.Team == PlayerTeam.Red) hasRedGoalie = true;
                    else hasBlueGoalie = true;
                }
            }

            if (hasBlueGoalie)
            {
                if (hasBlueBot) { Despawn(blueBot); blueGoalieSpawned = false; }
            }
            else if (!hasBlueBot)
            {
                SpawnFakePlayer(0, PlayerRole.Goalie, PlayerTeam.Blue);
                blueGoalieSpawned = true;
            }
            else
            {
                ReclaimPositionIfLost(blueBot, PlayerTeam.Blue);
            }

            if (hasRedGoalie)
            {
                if (hasRedBot) { Despawn(redBot); redGoalieSpawned = false; }
            }
            else if (!hasRedBot)
            {
                SpawnFakePlayer(1, PlayerRole.Goalie, PlayerTeam.Red);
                redGoalieSpawned = true;
            }
            else
            {
                ReclaimPositionIfLost(redBot, PlayerTeam.Red);
            }
        }

        /// <summary>
        /// B1494+: on /start (and at period / game resets) the game unclaims every PlayerPosition and sends
        /// players back through position select; humans re-pick, bots cannot. A bot without a position is
        /// never respawned by the game (StandardGameMode spawns characters only for players in Play phase
        /// with a position), so it stayed bodiless until something destroyed it. Re-claiming the goalie slot
        /// makes the game's HandlePlayerPositionChanged → PreparePlayerForGamePhase path respawn the bot the
        /// same way it respawns a human who picked a position.
        /// </summary>
        private static void ReclaimPositionIfLost(Player bot, PlayerTeam team)
        {
            if (bot == null || !bot.IsSpawned) return;
            if (bot.PlayerPosition != null && bot.PlayerPosition.ClaimedByPlayer == bot) return;

            var position = BotPlayerFactory.FindUnclaimedPosition(team, PlayerRole.Goalie);
            if (position == null) return; // a human is taking the slot; the next pass sees a real goalie and despawns the bot

            Debug.Log($"[BotSpawning] {team} goalie bot lost its position (game reset); re-claiming {position.Name}");
            position.Server_Claim(bot);
        }
    }
}
