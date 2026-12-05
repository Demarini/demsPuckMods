using System;
using BanIdiots.Config;
using PuckShared;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Sends server chat. B1494+: the mod compiles against the current ChatManager, so the calls
    /// are typed; a future rename shows up as a compile error at migration time instead of a
    /// MissingMethodException on a live server. The singleton is reached through PuckSingletons
    /// because the public Instance accessor is gone.
    /// </summary>
    public static class ChatBridge
    {
        private static ChatManager Chat => PuckSingletons.Get<ChatManager>();

        /// <summary>Sends a message visible only to one client. Null colour means default system styling.</summary>
        public static void SendTo(ulong clientId, string content)
        {
            try
            {
                ChatManager chat = Chat;
                if (chat == null) { Debug.LogWarning($"{ModPaths.LogPrefix} ChatManager unavailable; private warning dropped."); return; }
                chat.Server_SendChatMessage(content, null, clientId);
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
                ChatManager chat = Chat;
                if (chat == null) { Debug.LogWarning($"{ModPaths.LogPrefix} ChatManager unavailable; ban announcement dropped."); return; }
                chat.Server_BroadcastChatMessage(content, null);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to broadcast chat message: {ex}");
            }
        }
    }
}
