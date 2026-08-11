using System;
using System.Reflection;
using BanIdiots.Config;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace BanIdiots.Patches
{
    /// <summary>
    /// Intercepts player chat on the server.
    ///
    /// Target choice matters here. The old patch hooked UIChat.Server_ProcessPlayerChatMessage,
    /// which no longer exists - chat moved into ChatManager in b897. Client_SendChatMessageRpc
    /// is the single point every player message passes through on the server, team chat and
    /// global alike, so one prefix covers everything and can drop a message by returning false.
    /// </summary>
    [HarmonyPatch(typeof(ChatManager), "Client_SendChatMessageRpc")]
    public static class ChatFilterPatch
    {
        private static FieldInfo _execStageField;
        private static bool _execStageLookupDone;
        private static bool _warnedAboutExecStage;

        private static bool Prefix(ChatManager __instance, string content, bool isQuickChat, bool isTeamChat, RpcParams rpcParams)
        {
            try
            {
                if (!ConfigData.Instance.Enabled) return true;
                if (string.IsNullOrEmpty(content)) return true;

                NetworkManager networkManager = NetworkManager.Singleton;
                if (networkManager == null || !networkManager.IsServer) return true;

                // This RPC method body runs twice: once on the caller to serialise the send,
                // once on the receiver to execute. Only the execute pass has a real sender.
                if (!IsExecuteStage(__instance)) return true;

                // Slash commands are routed to the command handler and never broadcast,
                // so there is nothing to moderate and nothing to suppress.
                if (content[0] == '/') return true;

                Player player = ResolveSender(networkManager, rpcParams.Receive.SenderClientId);
                if (player == null) return true;

                string steamId = player.SteamId.Value.ToString();

                // Tell VoteGuard this player has actually spoken, which is what lifts the
                // "silent newcomer" protection. Quick chat does not count - a canned
                // "Nice shot!" says nothing about them, and slash commands already
                // returned above. Recorded before the exemption checks so an admin who
                // talks is still known to have talked.
                if (!isQuickChat) VoteGuard.OnPlayerSpoke(steamId);
                if (ConfigData.Instance.IsExempt(steamId)) return true;
                if (ConfigData.Instance.ExemptAdmins && player.AdminLevel.Value > 0) return true;

                WordMatch match = WordList.Match(content);
                if (match == null) return true;

                // true from Handle means "do not broadcast", which is a false return here
                // so the game's own handler never runs for this message.
                return !Enforcer.Handle(player, content, match);
            }
            catch (Exception ex)
            {
                // Fail open. A broken filter that silently eats all chat is far worse than
                // one that misses a slur, and this must never take the server down.
                Debug.LogError($"{ModPaths.LogPrefix} Chat filter threw, letting the message through: {ex}");
                return true;
            }
        }

        private static Player ResolveSender(NetworkManager networkManager, ulong clientId)
        {
            NetworkClient client;
            if (!networkManager.ConnectedClients.TryGetValue(clientId, out client)) return null;
            if (client == null || client.PlayerObject == null) return null;

            return client.PlayerObject.GetComponent<Player>();
        }

        /// <summary>
        /// Reads Netcode's private RPC stage marker by name rather than by value, so a
        /// reordering of the enum in a future Netcode version cannot silently invert this.
        /// If the field ever disappears we log once and carry on; the IsServer check plus
        /// sender resolution are enough to keep us off the send path in practice.
        /// </summary>
        private static bool IsExecuteStage(ChatManager instance)
        {
            if (!_execStageLookupDone)
            {
                _execStageField = AccessTools.Field(typeof(ChatManager), "__rpc_exec_stage");
                _execStageLookupDone = true;
            }

            if (_execStageField == null)
            {
                if (!_warnedAboutExecStage)
                {
                    _warnedAboutExecStage = true;
                    Debug.LogError($"{ModPaths.LogPrefix} Could not find __rpc_exec_stage; relying on sender resolution alone.");
                }

                return true;
            }

            object stage = _execStageField.GetValue(instance);
            return stage != null && string.Equals(stage.ToString(), "Execute", StringComparison.Ordinal);
        }
    }
}
