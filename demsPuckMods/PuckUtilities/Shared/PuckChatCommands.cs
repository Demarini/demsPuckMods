using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace PuckShared
{
    /// <summary>
    /// Registers mod chat commands with the game's command router (B1494+).
    ///
    /// The game parses "/cmd args" in ChatManager, triggers <c>ChatCommandReceived</c>, and the
    /// active <c>BaseGameMode&lt;T&gt;</c> routes it through its private <c>ChatCommandRouter</c>.
    /// Unknown commands get an "Unknown command" error, so a mod must add its commands to that
    /// router rather than just listening for the event. The router is recreated every time a game
    /// mode initializes (server start / scene load), so commands are re-applied from a Harmony
    /// postfix on <c>BaseGameMode&lt;TConfig&gt;.Initialize</c> for every config type in the game.
    ///
    /// Usage (server side):
    ///   OnEnable:  PuckChatCommands.Register(new ChatCommand(new[] { "/motd" }, "", "Show the MOTD", Run));
    ///   OnDisable: PuckChatCommands.UnregisterAll();
    /// The Harmony patch class below is picked up by the mod's own harmony.PatchAll().
    /// </summary>
    internal static class PuckChatCommands
    {
        private static readonly List<ChatCommand> Registered = new List<ChatCommand>();
        private static readonly string LogTag = "[" + Assembly.GetExecutingAssembly().GetName().Name + "/ChatCommands]";

        public static void Register(ChatCommand command)
        {
            if (command == null || command.Names == null || command.Names.Length == 0)
                throw new ArgumentException("ChatCommand needs at least one name");

            lock (Registered)
            {
                Registered.RemoveAll(c => c.Names.Intersect(command.Names).Any());
                Registered.Add(command);
            }

            object router = GetActiveRouter();
            if (router != null) AddToRouter(router, command);
        }

        public static void UnregisterAll()
        {
            object router = GetActiveRouter();
            lock (Registered)
            {
                if (router != null)
                {
                    foreach (var command in Registered)
                        foreach (var name in command.Names)
                            SafeRemove(router, name);
                }
                Registered.Clear();
            }
        }

        /// <summary>
        /// True once the selected game mode has been initialized, which the game only does after the level
        /// scene's load event has completed on the server (GameModeManager.EnableSelectedGameMode). Before
        /// that the server exists, GlobalStateManager.GameState is readable and, on a host, player positions
        /// are already registered, so this is the only reliable "the rink is actually up" signal.
        /// </summary>
        public static bool IsGameModeActive() => GetActiveGameMode() != null;

        /// <summary>The selected game mode if it is initialized, else null.</summary>
        private static object GetActiveGameMode()
        {
            try
            {
                var manager = PuckSingletons.Get<GameModeManager>();
                if (manager == null) return null;
                object gameMode = AccessTools.Field(typeof(GameModeManager), "selectedGameMode")?.GetValue(manager);
                if (gameMode == null) return null;
                bool initialized = Traverse.Create(gameMode).Property("IsInitialized").GetValue<bool>();
                return initialized ? gameMode : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning(LogTag + " could not resolve active game mode: " + e.Message);
                return null;
            }
        }

        /// <summary>Router of the currently initialized game mode, or null.</summary>
        private static object GetActiveRouter()
        {
            var gameMode = GetActiveGameMode();
            return gameMode != null ? GetRouter(gameMode) : null;
        }

        private static object GetRouter(object gameMode)
        {
            return AccessTools.Property(gameMode.GetType(), "ChatCommands")?.GetValue(gameMode);
        }

        private static void AddToRouter(object router, ChatCommand command)
        {
            try
            {
                var byName = AccessTools.Field(router.GetType(), "commandsByName")?.GetValue(router) as Dictionary<string, ChatCommand>;
                if (byName != null && command.Names.Any(byName.ContainsKey))
                {
                    // Already present (shared generic code can fire the postfix more than once) or the
                    // game owns that name. Either way, don't let ChatCommandRouter.Add throw.
                    var clash = command.Names.First(byName.ContainsKey);
                    if (!ReferenceEquals(byName[clash], command))
                        Debug.LogWarning(LogTag + " command " + clash + " already registered by someone else; skipping");
                    return;
                }
                AccessTools.Method(router.GetType(), "Add", new[] { typeof(ChatCommand) }).Invoke(router, new object[] { command });
            }
            catch (Exception e)
            {
                Debug.LogError(LogTag + " failed to add command " + command.Names[0] + ": " + e);
            }
        }

        private static void SafeRemove(object router, string name)
        {
            try { AccessTools.Method(router.GetType(), "Remove", new[] { typeof(string) }).Invoke(router, new object[] { name }); }
            catch (Exception e) { Debug.LogWarning(LogTag + " failed to remove command " + name + ": " + e.Message); }
        }

        /// <summary>Called by the Initialize postfix; (re)adds every registered command to the new router.</summary>
        internal static void OnGameModeInitialized(object gameMode)
        {
            lock (Registered)
            {
                if (Registered.Count == 0) return;
                object router = GetRouter(gameMode);
                if (router == null) return;
                foreach (var command in Registered) AddToRouter(router, command);
            }
        }
    }

    /// <summary>
    /// Postfix on BaseGameMode&lt;TConfig&gt;.Initialize for every concrete BaseGameModeConfig in the
    /// game assembly (public, competitive, practice, tutorial, and whatever gets added later).
    /// Open generics cannot be patched; closed ones can.
    /// </summary>
    [HarmonyPatch]
    internal static class PuckChatCommands_GameModeInitializePatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var configTypes = typeof(BaseGameModeConfig).Assembly.GetTypes()
                .Where(t => !t.IsAbstract && typeof(BaseGameModeConfig).IsAssignableFrom(t) && t != typeof(BaseGameModeConfig));
            foreach (var configType in configTypes)
            {
                MethodBase method = null;
                try
                {
                    var closed = typeof(BaseGameMode<>).MakeGenericType(configType);
                    method = AccessTools.Method(closed, "Initialize");
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[PuckChatCommands] cannot close BaseGameMode<> over " + configType.Name + ": " + e.Message);
                }
                if (method != null) yield return method;
            }
        }

        static void Postfix(object __instance, bool __result)
        {
            if (__result) PuckChatCommands.OnGameModeInitialized(__instance);
        }
    }
}
