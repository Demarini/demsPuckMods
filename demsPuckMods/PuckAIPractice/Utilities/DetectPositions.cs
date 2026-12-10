using PuckAIPractice.GameModes;
using PuckAIPractice.Patches;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Utilities
{
    public class DetectPositions : MonoBehaviour
    {
        int frameCounter = 0;
        GamePhase currentPhase = GamePhase.Warmup;
        GamePhase lastPhase = GamePhase.Warmup;

        void Update()
        {
            frameCounter++;
            if (frameCounter < 10) return;

            // B1494+: GameManager.Instance is gone; the synced game state is mirrored in GlobalStateManager.
            GamePhase phase = GlobalStateManager.GameState.Phase;
            bool isServer = NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
            if ((!PracticeModeDetector.IsPracticeMode && !isServer) || phase == GamePhase.Replay)
            {
                if (phase == GamePhase.Replay)
                    BotSpawning.DespawnBots(GoalieSession.Both);
                return;
            }

            // Before B1494 this was gated implicitly: GameManager.Instance stayed null until the level
            // scene loaded. GlobalStateManager.GameState is available from the moment the server starts,
            // so without an explicit gate the goalies spawned before the level existed (seen on server 3:
            // bots at 07:09:39, level load at 07:09:40). On a dedicated server player positions only exist
            // once the level is up, but a practice HOST already has them before the level loads, and a bot
            // spawned at that point is fatal: Netcode's SceneEventProgress snapshots ConnectedClientsIds when
            // the level load starts and waits for every one of them to report LoadComplete. The bot client
            // ids never do, so "Scene load event completed" never fires, the game mode is never enabled and
            // the host's own player never spawns (black screen entering training, 2026-12-09). The game mode
            // is only initialized after that event, so it is the one gate that holds on both host and server.
            if (!PuckShared.PuckChatCommands.IsGameModeActive()) return;
            if (PlayerRegistry.GetPlayerPositions().Count == 0) return;

            frameCounter = 0;
            lastPhase = currentPhase;
            currentPhase = phase;
            BotSpawning.DetectOpenGoalAndSpawnBot();
        }

        public static DetectPositions Create()
        {
            var go = new GameObject("DetectPositions");
            DontDestroyOnLoad(go);
            return go.AddComponent<DetectPositions>();
        }

        // UpdateLabel (scoreboard "BOT" tag) was already disabled before B1494 and the scoreboard it poked
        // (UIManager.Instance.Scoreboard.playerVisualElementMap) no longer exists; the game's table shows
        // bots with an empty MMR cell on its own.
    }
}
