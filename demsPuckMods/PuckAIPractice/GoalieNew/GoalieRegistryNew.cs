using System.Collections.Generic;

namespace PuckAIPractice.GoalieNew
{
    public static class GoalieRegistryNew
    {
        public class Entry
        {
            public Player Player;
            public PlayerTeam Team;
            public ulong ClientId;
        }

        // 10_000_000+ stays clear of Chaser bots (8M+), Defender bots (9M+),
        // the legacy goalie IDs (7777777/7777778), and the replay-copy offset
        // (real id + 1337). BotRobotLookPatch's upper bound is widened to
        // include this range so new goalies still get the robot look.
        private const ulong ClientIdBase = 10000000UL;
        private static ulong nextClientId = ClientIdBase;

        private static readonly Dictionary<ulong, Entry> byClientId = new Dictionary<ulong, Entry>();

        public static ulong AllocateClientId() => nextClientId++;

        public static void Register(Entry entry) => byClientId[entry.ClientId] = entry;

        public static void Unregister(ulong clientId) => byClientId.Remove(clientId);

        public static bool IsGoalieClientId(ulong clientId) => byClientId.ContainsKey(clientId);

        public static Entry GetByClientId(ulong clientId) =>
            byClientId.TryGetValue(clientId, out var e) ? e : null;

        public static bool HasGoalieForTeam(PlayerTeam team)
        {
            foreach (var e in byClientId.Values)
            {
                if (e.Player != null && e.Team == team) return true;
            }
            return false;
        }

        public static Entry GetByTeam(PlayerTeam team)
        {
            foreach (var e in byClientId.Values)
            {
                if (e.Player != null && e.Team == team) return e;
            }
            return null;
        }

        public static IEnumerable<Entry> All => byClientId.Values;

        public static void CleanupDestroyed()
        {
            var stale = new List<ulong>();
            foreach (var kvp in byClientId)
            {
                if (kvp.Value.Player == null) stale.Add(kvp.Key);
            }
            foreach (var id in stale) byClientId.Remove(id);
        }
    }
}
