using HarmonyLib;
using PuckAIPractice.AI;
using PuckAIPractice.Chaser;
using PuckAIPractice.Config;
using PuckAIPractice.Defender;
using PuckAIPractice.GameModes;
using PuckAIPractice.GoalieNew;
using PuckAIPractice.Patches;
using PuckAIPractice.Scenarios;
using PuckAIPractice.Singletons;
using PuckAIPractice.Utilities;
using PuckShared;
using System;
using UnityEngine;

namespace PuckAIPractice
{
    public class InitializePuckAI : IPuckPlugin
    {
        static readonly Harmony harmony = new Harmony("GAFURIX.PuckAIPractice");
        static DetectPositions detectPositions;

        public bool OnEnable()
        {
            Debug.Log("[PuckAIPractice] Enabled");
            try
            {
                GoalieRunner.Initialize();
                PuckAIPractice.Config.ModConfig.Initialize();
                detectPositions = DetectPositions.Create();
                ScenarioInputListener.Create();
                GauntletHud.Create();
                ConfigData.Load();
                Goalies.GoaliesAreRunning = true;
                GoalieSettings.InstanceBlue.ApplyDifficulty(ConfigData.Instance.BlueGoalieDefaultDifficulty);
                GoalieSettings.InstanceRed.ApplyDifficulty(ConfigData.Instance.RedGoalieDefaultDifficulty);

                harmony.PatchAll();

                // B1494+: typed events replace the string event system and the *Controller patch targets.
                PhaseChangeHooks.Subscribe();
                SessionLifecycleHooks.Subscribe();
                PositionClaimHooks.Subscribe();

                // B1494+: chat commands are ChatCommand records on the game mode's router (PuckChatCommands),
                // not prefixes on BaseGameMode<T>.Event_Server_OnChatCommand.
                GoaliesCommands.Register();
                ChaserCommands.Register();
                DefenderCommands.Register();
                GoalieNewCommands.Register();
                PuckTeleportCommands.Register();
                ScenarioCommands.Register();
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] OnEnable failed: {e}");
                return false;
            }
            return true;
        }

        public bool OnDisable()
        {
            try
            {
                // The spawner is a DontDestroyOnLoad MonoBehaviour; without this a runtime disable from the
                // mods menu left it ticking and still spawning goalies with the mod "off".
                if (detectPositions != null)
                {
                    UnityEngine.Object.Destroy(detectPositions.gameObject);
                    detectPositions = null;
                }
                try { BotSpawning.DespawnBots(GoalieSession.Both); }
                catch (Exception e) { Debug.LogWarning($"[PuckAIPractice] Despawning bots on disable failed: {e.Message}"); }
                PuckChatCommands.UnregisterAll();
                PhaseChangeHooks.Unsubscribe();
                SessionLifecycleHooks.Unsubscribe();
                PositionClaimHooks.Unsubscribe();
                harmony.UnpatchSelf();
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] OnDisable failed: {e}");
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Lets a human take the net from a goalie bot. Since B1494 our bots claim the goalie PlayerPosition
    /// (that is what makes the game respawn them at face-offs), and the game refuses a claim request for
    /// a position somebody else holds. Mods subscribe before the game mode does, so this listener runs
    /// first: it despawns our bot (which unclaims the slot) and the game mode's own handler then claims
    /// it for the human in the same dispatch. The periodic goalie check sees a real goalie afterwards.
    /// </summary>
    public static class PositionClaimHooks
    {
        static readonly EventListener listener = new EventListener();
        static bool subscribed;

        public static void Subscribe()
        {
            if (subscribed) return;
            listener.Subscribe<PlayerPositionClaimRequested>(OnPlayerPositionClaimRequested);
            subscribed = true;
        }

        public static void Unsubscribe()
        {
            if (!subscribed) return;
            listener.Dispose();
            subscribed = false;
        }

        static void OnPlayerPositionClaimRequested(PlayerPositionClaimRequested message)
        {
            try
            {
                var player = message.Player;
                var position = message.PlayerPosition;
                if (player == null || position == null || !position.IsClaimed) return;
                if (FakePlayerRegistry.IsFake(player)) return;
                var holder = position.ClaimedByPlayer;
                if (holder == null || !FakePlayerRegistry.IsFake(holder)) return;
                if (position.Team != player.Team) return;

                Debug.Log($"[PuckAIPractice] {player.Username} wants {position.Team} {position.Name}; yielding the goalie bot");
                BotSpawning.Despawn(holder);
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] PositionClaimHooks failed: {e}");
            }
        }
    }

    /// <summary>Pause the goalie AI during replays (was a postfix on GameManager.OnGameStateChanged).</summary>
    public static class PhaseChangeHooks
    {
        static readonly EventListener listener = new EventListener();
        static bool subscribed;

        public static void Subscribe()
        {
            if (subscribed) return;
            listener.Subscribe<GameStateChanged>(OnGameStateChanged);
            subscribed = true;
        }

        public static void Unsubscribe()
        {
            if (!subscribed) return;
            listener.Dispose();
            subscribed = false;
        }

        static void OnGameStateChanged(GameStateChanged message)
        {
            GameState oldGameState = message.OldGameState;
            GameState newGameState = message.NewGameState;
            if (oldGameState.Phase == newGameState.Phase)
                return;

            bool enable;
            if (newGameState.Phase == GamePhase.Replay) enable = false;
            else if (oldGameState.Phase == GamePhase.Replay) enable = true;
            else return;

            foreach (Player bot in FakePlayerRegistry.All)
            {
                if (bot == null) continue;
                var ai = bot.GetComponent<GoalieAI>();
                if (ai != null) ai.enabled = enable;
            }
        }
    }
}
