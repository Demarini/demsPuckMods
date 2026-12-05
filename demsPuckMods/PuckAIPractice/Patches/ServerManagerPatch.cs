using System;
using PuckAIPractice.GameModes;
using PuckAIPractice.Utilities;
using UnityEngine;

namespace PuckAIPractice.Patches
{
    /// <summary>
    /// Session lifecycle hooks. B1494+ replaced ServerManagerController.Event_Everyone_OnClientDisconnected
    /// and ConnectionManagerController.Event_OnPauseMenuClickDisconnect with typed events; we subscribe
    /// directly instead of patching controller methods that no longer exist.
    /// </summary>
    public static class SessionLifecycleHooks
    {
        static readonly EventListener listener = new EventListener();
        static bool subscribed;

        public static void Subscribe()
        {
            if (subscribed) return;
            listener.Subscribe<PauseMenuClickExitGame>(OnPauseMenuClickExitGame);
            listener.Subscribe<ServerStopped>(OnServerStopped);
            listener.Subscribe<ClientDisconnectedFromServer>(OnClientDisconnectedFromServer);
            subscribed = true;
        }

        public static void Unsubscribe()
        {
            if (!subscribed) return;
            listener.Dispose();
            subscribed = false;
        }

        // "EXIT TO MAIN MENU" from the pause menu (was Event_OnPauseMenuClickDisconnect).
        static void OnPauseMenuClickExitGame(PauseMenuClickExitGame message)
        {
            try
            {
                if (Goalies.GoaliesAreRunning)
                    Goalies.EndGoalieSession(GoalieSession.Both);
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] OnPauseMenuClickExitGame error: {e}");
            }
        }

        // The hosting server (practice) went down: every fake player NetworkObject is gone with it.
        static void OnServerStopped(ServerStopped message)
        {
            try
            {
                FakePlayerRegistry.CleanupDestroyed();
                Goalies.GoaliesAreRunning = false;
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] OnServerStopped error: {e}");
            }
        }

        // Was Event_Everyone_OnClientDisconnected (the old postfix body was empty; kept as a hook point).
        static void OnClientDisconnectedFromServer(ClientDisconnectedFromServer message)
        {
        }
    }
}
