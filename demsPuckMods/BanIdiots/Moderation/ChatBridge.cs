using System;
using System.Reflection;
using BanIdiots.Config;
using HarmonyLib;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Sends server chat through reflection rather than a direct call.
    ///
    /// This particular API has already been renamed once - it was
    /// Server_SendChatMessageToClients(string, ulong[]) before the 2026-05 update and is
    /// Server_SendChatMessage(string, string, ulong[]) now. MOTD and SceneryLoader both
    /// bind it this way for the same reason: a rename should cost a warning in the log,
    /// not a MissingMethodException that takes the whole mod down on a live server.
    /// </summary>
    public static class ChatBridge
    {
        private static bool _resolved;
        private static MethodInfo _sendToClients;
        private static MethodInfo _broadcast;

        private static void Resolve()
        {
            if (_resolved) return;
            _resolved = true;

            Type chatManagerType = AccessTools.TypeByName("ChatManager");
            if (chatManagerType == null)
            {
                Debug.LogError($"{ModPaths.LogPrefix} ChatManager type not found; chat notifications are disabled.");
                return;
            }

            _sendToClients = AccessTools.Method(chatManagerType, "Server_SendChatMessage", new Type[] { typeof(string), typeof(string), typeof(ulong[]) });
            if (_sendToClients == null)
            {
                Debug.LogWarning($"{ModPaths.LogPrefix} Server_SendChatMessage(string, string, ulong[]) not found; private warnings are disabled.");
            }

            _broadcast = AccessTools.Method(chatManagerType, "Server_BroadcastChatMessage", new Type[] { typeof(string), typeof(string) });
            if (_broadcast == null)
            {
                Debug.LogWarning($"{ModPaths.LogPrefix} Server_BroadcastChatMessage(string, string) not found; ban announcements are disabled.");
            }
        }

        /// <summary>Sends a message visible only to one client. Null colour means default system styling.</summary>
        public static void SendTo(ulong clientId, string content)
        {
            try
            {
                Resolve();

                ChatManager chat = NetworkBehaviourSingleton<ChatManager>.Instance;
                if (chat == null || _sendToClients == null) return;

                _sendToClients.Invoke(chat, new object[] { content, null, new ulong[] { clientId } });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to send private chat message: {ex}");
            }
        }

        public static void Broadcast(string content)
        {
            try
            {
                Resolve();

                ChatManager chat = NetworkBehaviourSingleton<ChatManager>.Instance;
                if (chat == null || _broadcast == null) return;

                _broadcast.Invoke(chat, new object[] { content, null });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to broadcast chat message: {ex}");
            }
        }
    }
}
