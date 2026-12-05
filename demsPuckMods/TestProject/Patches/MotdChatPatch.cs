using HarmonyLib;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MOTD.Behaviors;
using MOTD.Config;
using PuckShared;
using TestProject.Singletons;
using TestProject.Utilities;
using Unity.Netcode;
using UnityEngine;

namespace MOTD.Patches
{
    /// <summary>
    /// Server side: sends the MOTD JSON to every client once its scene is synchronized, and on
    /// request via /motd. B1494+ replaced SceneManager.Server_OnClientSceneSynchronizeComplete
    /// with the typed ClientSceneSynchronizeComplete server event, so this is an event
    /// subscription (Subscribe/Unsubscribe from OnEnable/OnDisable), not a Harmony patch.
    /// </summary>
    public static class MotdWelcome
    {
        // Protocol: each non-final MOTD chunk goes out as "!MOTD <data>"; the final (or
        // only) chunk goes out as "!ENDMOTD <data>". Receivers append "!MOTD" chunks to a
        // buffer and process+clear on "!ENDMOTD". This keeps the stream identifiable even
        // when other mods' chat messages interleave between our chunks.
        public const string MotdPrefix = "!MOTD ";
        public const string EndMotdPrefix = "!ENDMOTD ";

        // ChatMessage.Content is a FixedString512Bytes (CHAT_MESSAGE_MAX_BYTES = 509); stay well
        // under that to allow for any wrapping other chat mods add and multi-byte payload chars.
        const int MaxMessageBytes = 450;

        // Per-join the original re-read MOTD JSON from disk + parsed it + chunked it. With many
        // joiners this stalled the server tick; cache the prebuilt outgoing messages keyed on the
        // file's last-write-time so admins can still edit MOTD.json live and have it picked up.
        static string _cachedJsonPath;
        static DateTime _cachedJsonMtime;
        static string[] _cachedMessages;

        static bool _subscribed;

        public static void Subscribe()
        {
            if (_subscribed) return;
            EventManager.Subscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
            PuckChatCommands.Register(new ChatCommand(
                new[] { "/motd" }, "", "Show the server's message of the day again",
                (player, args) => { if (player != null) SendMotd(player.OwnerClientId); }));
            _subscribed = true;
        }

        public static void Unsubscribe()
        {
            if (!_subscribed) return;
            EventManager.Unsubscribe<ClientSceneSynchronizeComplete>(OnClientSceneSynchronizeComplete);
            PuckChatCommands.UnregisterAll();
            _subscribed = false;
        }

        static void OnClientSceneSynchronizeComplete(ClientSceneSynchronizeComplete message)
        {
            SendMotd(message.ClientId);
        }

        static void SendMotd(ulong clientId)
        {
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
                return;
            try
            {
                var path = MOTDConfig.ResolveMotdJsonPath();
                if (string.IsNullOrEmpty(path)) return;

                var messages = GetCachedMessages(path);
                if (messages == null) return;

                var chatManager = PuckSingletons.Get<ChatManager>();
                if (chatManager == null) { Debug.LogWarning("[MOTD] ChatManager not found"); return; }

                // These payloads are never user-visible: the AddChatMessage prefix below consumes
                // them as "!MOTD"/"!ENDMOTD" wire frames, so color is moot (null = default).
                for (int i = 0; i < messages.Length; i++)
                    chatManager.Server_SendChatMessage(messages[i], null, clientId);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[MOTD] SendMotd error: {e}");
            }
        }

        // Returns the cached MOTD messages, rebuilding only if the source file changed
        // since last call. Returns null if the file is missing or the doc fails to parse.
        static string[] GetCachedMessages(string path)
        {
            if (!File.Exists(path)) return null;
            var mtime = File.GetLastWriteTimeUtc(path);
            if (_cachedMessages != null && _cachedJsonPath == path && _cachedJsonMtime == mtime)
                return _cachedMessages;

            string json = File.ReadAllText(path);
            string error = "";
            MOTDSettings doc;
            ModalDocIO.TryLoad(json, out doc, out error);
            if (doc == null)
            {
                Debug.Log($"[MOTD] Could not load MOTD doc: {error}");
                _cachedMessages = null;
                _cachedJsonPath = path;
                _cachedJsonMtime = mtime;
                return null;
            }

            // Minify before chunking. Pretty-printed JSON contains \n/\r which trips
            // any server-side chat patch that splits multi-line system messages by
            // newline, shredding each chunk into many partial messages. The game itself
            // now also replaces line breaks in chat with spaces.
            string compactJson;
            try { compactJson = JObject.Parse(json).ToString(Newtonsoft.Json.Formatting.None); }
            catch (Exception ex)
            {
                Debug.LogWarning($"[MOTD] Failed to minify JSON, falling back to raw: {ex.Message}");
                compactJson = json;
            }

            string[] messages = BuildMessages(compactJson);
            Debug.Log($"[MOTD] Cached {messages.Length} MOTD message(s) for {path}");
            _cachedMessages = messages;
            _cachedJsonPath = path;
            _cachedJsonMtime = mtime;
            return messages;
        }

        // Splits json into one or more wire messages using the !MOTD / !ENDMOTD scheme.
        // Single-fit MOTDs ship as one "!ENDMOTD <json>" message — receivers treat that
        // as both first and last, processing immediately.
        static string[] BuildMessages(string json)
        {
            string single = EndMotdPrefix + json;
            if (Encoding.UTF8.GetByteCount(single) <= MaxMessageBytes)
                return new[] { single };

            int endPrefixBytes = Encoding.UTF8.GetByteCount(EndMotdPrefix);
            int dataBudget = MaxMessageBytes - endPrefixBytes;
            var chunks = ChunkString(json, dataBudget);
            var messages = new string[chunks.Count];
            for (int i = 0; i < chunks.Count - 1; i++)
                messages[i] = MotdPrefix + chunks[i];
            messages[chunks.Count - 1] = EndMotdPrefix + chunks[chunks.Count - 1];
            return messages;
        }

        static List<string> ChunkString(string s, int maxBytesPerChunk)
        {
            var chunks = new List<string>();
            int start = 0;
            while (start < s.Length)
            {
                int len = Math.Min(s.Length - start, maxBytesPerChunk);
                while (len > 0 && Encoding.UTF8.GetByteCount(s, start, len) > maxBytesPerChunk)
                    len--;
                chunks.Add(s.Substring(start, len));
                start += len;
            }
            return chunks;
        }
    }

    /// <summary>
    /// Client side: ChatManager.AddChatMessage is the single entry point for every message the
    /// client displays (UIChat only listens to the ChatMessageAdded event it triggers), so a prefix
    /// here consumes the MOTD wire frames before they can reach the chat registry or the UI.
    /// </summary>
    [HarmonyPatch(typeof(ChatManager), nameof(ChatManager.AddChatMessage))]
    public static class ChatManager_AddChatMessage_MotdPatch
    {
        static readonly StringBuilder _buffer = new StringBuilder();

        // Priority.First ensures we observe the raw ChatMessage text before any other
        // chat-patching mod (e.g. nametag/colorizer mods) can mutate chatMessage.Content.
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        static bool Prefix(ChatMessage chatMessage)
        {
            if (chatMessage == null) return true;
            var text = chatMessage.Content.ToString().Trim();

            // Final (or only) chunk — append and process.
            if (text.StartsWith(MotdWelcome.EndMotdPrefix, StringComparison.Ordinal))
            {
                _buffer.Append(text.Substring(MotdWelcome.EndMotdPrefix.Length));
                string json = _buffer.ToString();
                _buffer.Length = 0;
                ProcessMotdJson(json);
                return false;
            }

            // Intermediate chunk — append and swallow.
            if (text.StartsWith(MotdWelcome.MotdPrefix, StringComparison.Ordinal))
            {
                _buffer.Append(text.Substring(MotdWelcome.MotdPrefix.Length));
                return false;
            }

            return true;
        }

        static void ProcessMotdJson(string json)
        {
            // Dedicated servers (and the hosting server process) have no UI to show the modal in.
            if (!SimpleModal.IsInstalled) return;

            string error = "";
            MOTDSettings doc;
            ModalDocIO.TryLoad(json, out doc, out error);
            if (error == null && doc != null)
            {
                SimpleModal.ApplyTheme(ThemeMapper.ToTheme(doc.Theme, SimpleModal.DarkDefault));
                SimpleModal.Show(
                    title: doc.ModalDoc.title,
                    richText: ModalDocIO.MdToUnity(doc.ModalDoc.richText),
                    dontShowKey: BuildDismissKey(),
                    bannerUrl: doc.ModalDoc.bannerImageUrl,
                    panelBgUrl: doc.ModalDoc.panelImageUrl,
                    height: doc.ModalDoc.panelHeightPercent,
                    width: doc.ModalDoc.panelWidthPercent,
                    theme: doc.Theme,
                    doc: doc.ModalDoc,
                    version: doc.Version);
            }
            else
            {
                Debug.Log($"[MOTD] Failed to parse MOTD: {error}");
            }
        }

        // Per-server dismissal key from the transport's connection address. Falls back to the
        // generic "MOTD" key if anything is unavailable, preserving original behavior.
        static string BuildDismissKey()
        {
            try
            {
                var connectionManager = PuckSingletons.Get<ConnectionManager>();
                var transport = connectionManager?.UnityTransport;
                if (transport == null) return "MOTD";
                var connData = transport.ConnectionData;
                if (string.IsNullOrEmpty(connData.Address)) return "MOTD";
                return $"MOTD@{connData.Address}:{connData.Port}";
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[MOTD] BuildDismissKey fallback to generic: {e.Message}");
                return "MOTD";
            }
        }
    }
}
