using HarmonyLib;
using Newtonsoft.Json;
using PuckShared;
using SceneryChanger.Model;
using SceneryChanger.Services;
using SceneryLoader.Behaviors;
using SceneryLoader.Services;
using SceneryLoader.Singletons;
using System;
using Unity.Netcode;
using UnityEngine;

namespace SceneryChanger.Patches
{
    /// <summary>
    /// Server → client scenery handshake over chat.
    ///
    /// B1494+: SceneManager.Server_OnClientSceneSynchronizeComplete is gone; the server now triggers the
    /// typed ClientSceneSynchronizeComplete event, so the "!LoadMap" directive is sent from an event
    /// subscription (Subscribe/Unsubscribe from OnEnable/OnDisable). On the client, UIChat no longer has
    /// AddChatMessage; every displayed message enters through ChatManager.AddChatMessage, which is
    /// where the directive is consumed before it can reach the chat registry or UI.
    /// Class name kept: RinkOnlyPruner and SceneryCommandPatch reference it.
    /// </summary>
    public static class UIChatControllerPatch
    {
        public static SceneInformation sceneInformation = null;

        // Cached !LoadMap payload, keyed on the SceneInformation reference. ConfigData.Load()
        // builds a new ConfigData (and therefore a new sceneInformation reference) each time,
        // so reference inequality is a reliable invalidation signal across scenery reloads.
        static SceneInformation _cachedSi;
        static string _cachedPayload;
        static bool _subscribed;

        public static void Subscribe()
        {
            if (_subscribed) return;
            EventManager.Subscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
            _subscribed = true;
        }

        public static void Unsubscribe()
        {
            if (!_subscribed) return;
            EventManager.Unsubscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
            _subscribed = false;
        }

        static void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
        {
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
                return;
            try
            {
                // ConfigData.Instance lazy-loads once; do NOT call Load() here — it does
                // file I/O and would run on every client join.
                var si = ConfigData.Instance.sceneInformation;
                if (si == null) return;
                if (!ReferenceEquals(si, _cachedSi))
                {
                    _cachedSi = si;
                    _cachedPayload = "!LoadMap " + MessageObfuscation.Encode(JsonConvert.SerializeObject(si));
                }
                SendChatToClient(_cachedPayload, message.ClientId);
                SendChatToClient("Type /sl help for scenery loader commands.", message.ClientId);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SceneryChanger] ClientSceneSynchronizeComplete handler error: {e}");
            }
        }

        internal static void SendChatToClient(string message, ulong clientId)
        {
            var chatManager = PuckSingletons.Get<ChatManager>();
            if (chatManager == null) { Debug.LogWarning("[SceneryChanger] ChatManager not found"); return; }
            // null color → default. The !LoadMap frame is never user-visible (consumed below).
            chatManager.Server_SendChatMessage(message, null, clientId);
        }

        [HarmonyPatch(typeof(ChatManager), nameof(ChatManager.AddChatMessage))]
        public static class ChatManager_AddChatMessage_LoadMapPatch
        {
            [HarmonyPrefix]
            [HarmonyPriority(Priority.First)]
            static bool Prefix(ChatMessage chatMessage)
            {
                if (chatMessage == null) return true;
                var text = chatMessage.Content.ToString().Trim();
                const string cmd = "!LoadMap ";
                if (!text.StartsWith(cmd, StringComparison.Ordinal)) return true;

                var encoded = text.Substring(cmd.Length).Trim();
                if (encoded.IndexOf(' ') >= 0 && encoded.IndexOf('+') < 0)
                    encoded = encoded.Replace(' ', '+');

                string json;
                try
                {
                    json = MessageObfuscation.Decode(encoded);
                }
                catch (FormatException fe)
                {
                    Debug.LogWarning($"[SceneLoader] Bad Base64 in !LoadMap payload: {fe.Message}");
                    return true;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SceneLoader] Decode failed: {e}");
                    return true;
                }

                SceneInformation si;
                try
                {
                    si = JsonConvert.DeserializeObject<SceneInformation>(json);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SceneLoader] JSON parse failed: {e}");
                    return true;
                }

                sceneInformation = si;
                if (!PracticeModeDetector.IsPracticeMode)
                {
                    Debug.Log("[SceneLoader] LoadMap directive received; swapping scene.");
                    SceneLoadCoordinator.OnServerSceneDirective(si);
                }
                return false;
            }
        }
    }
}
