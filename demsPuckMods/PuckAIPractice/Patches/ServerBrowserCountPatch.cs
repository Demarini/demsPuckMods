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
    /// <summary>
    /// Shared counting for both hooks below: number of non-bot players the server should advertise.
    /// Returns -1 when not on a server or when there are no bots to hide.
    /// </summary>
    internal static class BrowserPlayerCount
    {
        static float nextDiagTime;

        public static int HumanCount(int raw, string source)
        {
            var nm = NetworkManager.Singleton;
            if (nm == null || !nm.IsServer) return -1;

            int bots = 0, humans = 0;
            var players = PlayerRegistry.GetPlayers(false);
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                if (p == null) continue;
                if (p.IsBot) bots++; else humans++;
            }
            if (bots == 0) return -1;

            int reported = Math.Min(raw, humans);
            if (Time.realtimeSinceStartup >= nextDiagTime)
            {
                nextDiagTime = Time.realtimeSinceStartup + 300f;
                Debug.Log($"[PuckAIPractice] Browser player count via {source}: reported {reported} (raw {raw}, clients {nm.ConnectedClientsList.Count}, humans {humans}, bots {bots})");
            }
            return reported;
        }
    }

    /// <summary>
    /// Primary hook. The preview JSON is built inside ServerManager's TCP callback and handed to
    /// TCPServer.SendMessageAsync; rewriting the players field there works no matter when the
    /// callback was JIT-compiled. On publicly listed servers, browser clients hit the preview port
    /// while the server is still loading mods, so the callback is compiled before PuckAIPractice
    /// loads, with the trivial players setter inlined into it, and the setter patch below never runs
    /// for it (seen on servers 1/2 after the B1572.4 update; the unlisted server 3 was fine).
    /// </summary>
    [HarmonyPatch(typeof(TCPServer), nameof(TCPServer.SendMessageAsync))]
    public static class TCPServer_SendMessageAsync_NoBots
    {
        static void Prefix(ref string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message) || !message.Contains("\"players\"")) return;
                // Newtonsoft rather than System.Text.Json: the csproj wildcard excludes System.*.dll,
                // and a JObject round-trip keeps every other field exactly as the game wrote it.
                var preview = Newtonsoft.Json.Linq.JObject.Parse(message);
                if ((int?)preview["type"] != (int)TCPServerMessageType.PreviewResponse) return;
                int raw = (int?)preview["players"] ?? 0;

                int reported = BrowserPlayerCount.HumanCount(raw, "SendMessageAsync");
                if (reported < 0 || reported == raw) return;
                preview["players"] = reported;
                message = preview.ToString(Newtonsoft.Json.Formatting.None);
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] TCPServer_SendMessageAsync_NoBots failed: {e}");
            }
        }
    }

    /// <summary>
    /// Definitive hook: the preview handler itself, i.e. the compiler-generated lambda ServerManager
    /// attaches to TCPServer.OnMessageReceived. Everything it calls (the players setter, even
    /// TCPServer.SendMessageAsync) proved to be inlined into it once it had been JIT-compiled by an
    /// early browser ping, so the hooks on those callees never ran on publicly listed servers. A
    /// delegate target cannot be inlined, so a detour on the lambda always runs. The prefix answers
    /// preview requests itself with a human-only count and skips the original; on any surprise it
    /// falls through to the game's handler.
    /// </summary>
    [HarmonyPatch]
    public static class ServerManager_PreviewHandler_NoBots
    {
        static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var found = new System.Collections.Generic.List<System.Reflection.MethodBase>();
            var types = new System.Collections.Generic.List<Type> { typeof(ServerManager) };
            types.AddRange(typeof(ServerManager).GetNestedTypes(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic));
            foreach (var t in types)
            {
                foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly))
                {
                    var ps = m.GetParameters();
                    if (ps.Length != 2 || ps[0].ParameterType != typeof(string) || ps[1].ParameterType != typeof(string)) continue;
                    try
                    {
                        foreach (var ins in HarmonyLib.PatchProcessor.ReadMethodBody(m))
                        {
                            if (ins.Value is System.Reflection.MemberInfo mi && mi.DeclaringType == typeof(TCPServerPreviewResponse))
                            {
                                found.Add(m);
                                Debug.Log($"[PuckAIPractice] Browser preview handler found: {t.Name}.{m.Name}");
                                break;
                            }
                        }
                    }
                    catch { /* abstract / no body */ }
                }
            }
            if (found.Count == 0) Debug.LogWarning("[PuckAIPractice] Browser preview handler not found; bot-free player count falls back to the setter hook");
            return found;
        }

        static bool Prefix(string ipPort, string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message)) return true;
                Newtonsoft.Json.Linq.JObject request;
                try { request = Newtonsoft.Json.Linq.JObject.Parse(message); }
                catch (Newtonsoft.Json.JsonException) { return true; } // port scanners send junk; the game logs its own parse error
                if ((int?)request["type"] != (int)TCPServerMessageType.PreviewRequest) return true;

                var nm = NetworkManager.Singleton;
                var sm = PuckShared.PuckSingletons.Get<ServerManager>();
                if (nm == null || !nm.IsServer || sm == null || sm.ServerConfig == null || sm.TcpServer == null) return true;

                int raw = nm.ConnectedClientsList.Count;
                int reported = BrowserPlayerCount.HumanCount(raw, "preview handler");
                if (reported < 0) reported = raw;

                var cfg = sm.ServerConfig;
                var response = new Newtonsoft.Json.Linq.JObject
                {
                    ["type"] = (int)TCPServerMessageType.PreviewResponse,
                    ["name"] = cfg.name,
                    ["players"] = reported,
                    ["maxPlayers"] = cfg.maxPlayers,
                    ["isPasswordProtected"] = !string.IsNullOrEmpty(cfg.password),
                    ["clientRequiredModIds"] = new Newtonsoft.Json.Linq.JArray(cfg.ClientRequiredModIds ?? Array.Empty<string>()),
                };
                sm.TcpServer.SendMessageAsync(ipPort, response.ToString(Newtonsoft.Json.Formatting.None));
                return false;
            }
            catch (Exception e)
            {
                Debug.LogError($"[PuckAIPractice] ServerManager_PreviewHandler_NoBots failed, deferring to the game: {e}");
                return true;
            }
        }
    }

    /// <summary>Secondary hook; only effective when the preview callback is compiled after this mod loads.</summary>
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
