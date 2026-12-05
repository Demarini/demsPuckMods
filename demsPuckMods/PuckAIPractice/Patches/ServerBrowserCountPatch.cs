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
        static void Prefix(ref int value)
        {
            try
            {
                var nm = NetworkManager.Singleton;
                if (nm == null || !nm.IsServer) return;

                int bots = 0;
                var players = PlayerRegistry.GetPlayers(false);
                for (int i = 0; i < players.Count; i++)
                {
                    var p = players[i];
                    if (p != null && p.IsBot && nm.ConnectedClients.ContainsKey(p.OwnerClientId)) bots++;
                }
                if (bots > 0) value = Math.Max(0, value - bots);
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] TCPServerPreviewResponse_Players_NoBots failed: {e}");
            }
        }
    }
}
