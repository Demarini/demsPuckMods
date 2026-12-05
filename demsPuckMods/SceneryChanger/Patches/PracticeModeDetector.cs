using HarmonyLib;
using PuckShared;
using System;
using Unity.Netcode;
using UnityEngine;

namespace SceneryChanger.Patches
{
    /// <summary>
    /// B1494+: WebSocketManager (and the serverAuthenticateRequest emit this used to sniff) is gone.
    /// Practice is now its own game mode: the host's ServerManager config selects "practice". The
    /// ConnectionManager hooks are kept as a fallback for the connection-data name check.
    /// </summary>
    public static class PracticeModeDetector
    {
        static bool _flagFromConnectionData;

        public static bool IsPracticeMode
        {
            get
            {
                var nm = NetworkManager.Singleton;
                if (nm != null && nm.IsHost)
                {
                    var config = PuckSingletons.Get<ServerManager>()?.ServerConfig;
                    if (config != null)
                    {
                        if (string.Equals(config.gameMode, "practice", StringComparison.OrdinalIgnoreCase)) return true;
                        if (string.Equals(config.name, "PRACTICE", StringComparison.OrdinalIgnoreCase)) return true;
                    }
                }
                return _flagFromConnectionData;
            }
        }

        public static void OnClientStart(string ip, ushort port, string password, string connectionDataJson)
        {
            _flagFromConnectionData = false;
            try
            {
                if (connectionDataJson != null && connectionDataJson.Contains("\"name\":\"PRACTICE\""))
                    _flagFromConnectionData = true;
            }
            catch
            {
            }
        }

        public static void OnClientDisconnect()
        {
            _flagFromConnectionData = false;
        }

        [HarmonyPatch(typeof(ConnectionManager), nameof(ConnectionManager.Client_StartClient))]
        public static class Patch_ClientStartClient
        {
            [HarmonyPostfix]
            static void Postfix(ConnectionManager __instance, string ipAddress, ushort port, string password)
            {
                string json = null;
                try
                {
                    if (__instance != null && NetworkManager.Singleton != null && NetworkManager.Singleton.NetworkConfig.ConnectionData != null)
                        json = System.Text.Encoding.ASCII.GetString(NetworkManager.Singleton.NetworkConfig.ConnectionData);
                }
                catch (Exception e) { Debug.LogWarning($"[SceneryLoader] ConnectionData read failed: {e.Message}"); }
                OnClientStart(ipAddress, port, password, json);
            }
        }

        [HarmonyPatch(typeof(ConnectionManager), nameof(ConnectionManager.Client_Disconnect))]
        public static class Patch_ClientDisconnect
        {
            [HarmonyPostfix]
            static void Postfix()
            {
                OnClientDisconnect();
            }
        }
    }
}
