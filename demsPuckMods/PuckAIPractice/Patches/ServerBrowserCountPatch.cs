using System;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Patches
{
    /// <summary>
    /// Keeps bots out of the server browser's player count.
    ///
    /// B1494+: bot Players are spawned with SpawnAsPlayerObject, and Netcode registers a NetworkClient
    /// for the owner id, so NetworkManager.ConnectedClientsList counts them ("Client connected (2) 3/10"
    /// with one human and two goalies). The browser preview (TCPServerPreviewResponse, built inside
    /// ServerManager's TCP callback from ConnectedClientsList.Count) therefore showed 2/10 on an empty
    /// server. The callback is a compiler-generated closure, so the setter of the response's players
    /// property is patched instead: on the server it subtracts the bots that are registered as clients.
    /// Clients also deserialize this type when browsing, but they are not a server, so they are untouched.
    /// </summary>
    [HarmonyPatch(typeof(TCPServerPreviewResponse), nameof(TCPServerPreviewResponse.players), MethodType.Setter)]
    public static class TCPServerPreviewResponse_Players_NoBots
    {
        static float nextDiagTime;

        static void Prefix(ref int value)
        {
            try
            {
                var nm = NetworkManager.Singleton;
                if (nm == null || !nm.IsServer) return;

                // B1572.4: the Netcode version changed and bots no longer show up in
                // ConnectedClients even though ConnectedClientsList still counts them, so the
                // old "bot AND registered as a client" test subtracted nothing and 2/10 came back.
                // Count humans directly from the registry instead; a client still in approval
                // (connected, no Player yet) is the only thing this can miss, briefly.
                int bots = 0, humans = 0;
                var players = PlayerRegistry.GetPlayers(false);
                for (int i = 0; i < players.Count; i++)
                {
                    var p = players[i];
                    if (p == null) continue;
                    if (p.IsBot) bots++; else humans++;
                }
                int before = value;
                if (bots > 0) value = Math.Min(value, humans);

                if (Time.realtimeSinceStartup >= nextDiagTime)
                {
                    nextDiagTime = Time.realtimeSinceStartup + 300f;
                    Debug.Log($"[PuckAIPractice] Browser player count: reported {value} (raw {before}, clients {nm.ConnectedClientsList.Count}, humans {humans}, bots {bots})");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] TCPServerPreviewResponse_Players_NoBots failed: {e}");
            }
        }
    }
}
