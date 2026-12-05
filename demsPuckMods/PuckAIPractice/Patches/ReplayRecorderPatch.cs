using HarmonyLib;
using PuckAIPractice.Utilities;
using System;
using UnityEngine;

namespace PuckAIPractice
{
    // HISTORY (see HANDOFF.md for the full investigation):
    //  - build 24731491 rewrote the recorder around ReplayRecording + ReplayBindings; the mod's per-tick
    //    Server_Tick postfix died with it (its TypeLoadException inside PhysicsManager froze every client).
    //  - B1494/B1551 went one step further: ReplayRecorderController is gone, ReplayRecorder owns an
    //    EventListener on PlayerSpawned/PlayerBodySpawned/StickSpawned/PuckSpawned, Server_StartRecording
    //    seeds from PlayerRegistry.GetPlayers(), and the Server_Add*SpawnedEvent methods are private.
    //
    // Because bots are now spawned through the game's own PlayerSpawnRequested path (BotPlayerFactory,
    // IsBot = true) they live in PlayerRegistry and fire the same typed spawn events as real players.
    // The recorder therefore seeds and tracks them natively, exactly once:
    //  - no injection at Server_StartRecording (the seed loop covers bots alive at that moment),
    //  - no Block*/Inject* pairs on the controller (the controller no longer exists and the recorder's
    //    own listener handles bots respawned mid-recording),
    //  - the period-transition duplicate bug cannot recur: Server_StartRecording returns early while
    //    recording and we no longer add anything behind it.
    //
    // What stays is the [DIAG] logging on the (now private) adders so a regression can be diagnosed from
    // production logs without a redeploy. Keep it until a few days of clean B1551 production.

    [HarmonyPatch(typeof(ReplayRecorder), "Server_AddPlayerSpawnedEvent")]
    static class DiagLogPlayerSpawnedEvent
    {
        static void Prefix(ReplayRecorder __instance, Player player)
        {
            if (player == null) return;
            bool fake = FakePlayerRegistry.IsFakeClientId(player.OwnerClientId);
            string tag = fake ? "FAKE" : (player.IsBot ? "bot" : "real");
            Debug.Log($"[DIAG] AddPlayerSpawnedEvent clientId={player.OwnerClientId} ({tag}) tick={__instance.Tick} recording={__instance.IsRecording} caller={DiagStack.Caller()}");
        }
    }

    [HarmonyPatch(typeof(ReplayRecorder), "Server_AddPlayerBodySpawnedEvent")]
    static class DiagLogPlayerBodySpawnedEvent
    {
        static void Prefix(ReplayRecorder __instance, PlayerBody playerBody)
        {
            if (playerBody == null) return;
            ulong clientId = playerBody.OwnerClientId;
            bool fake = FakePlayerRegistry.IsFakeClientId(clientId);
            string tag = fake ? "FAKE" : ((playerBody.Player != null && playerBody.Player.IsBot) ? "bot" : "real");
            Debug.Log($"[DIAG] AddPlayerBodySpawnedEvent clientId={clientId} ({tag}) tick={__instance.Tick} recording={__instance.IsRecording} caller={DiagStack.Caller()}");
        }
    }

    internal static class DiagStack
    {
        public static string Caller()
        {
            try
            {
                var frame = new System.Diagnostics.StackTrace(3, false).GetFrame(0);
                var method = frame?.GetMethod();
                return method == null ? "?" : $"{method.DeclaringType?.Name}.{method.Name}";
            }
            catch { return "?"; }
        }
    }
}
