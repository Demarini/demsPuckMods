using System;
using System.Collections.Generic;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    public class StrikeRecord
    {
        /// <summary>Last name we saw this player under. For admins reading the file; never used for lookup.</summary>
        public string Username { get; set; }

        /// <summary>Tier name -> UTC timestamps of each offence at that tier.</summary>
        public Dictionary<string, List<DateTime>> Strikes { get; set; } = new Dictionary<string, List<DateTime>>(StringComparer.OrdinalIgnoreCase);
    }

    public class StrikeData
    {
        /// <summary>Steam ID -> record.</summary>
        public Dictionary<string, StrikeRecord> Players { get; set; } = new Dictionary<string, StrikeRecord>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Per-player, per-tier offence counters.
    ///
    /// Strikes are stored as timestamps rather than a bare integer so a decay window can be
    /// applied at read time: someone who slipped once a year ago is not one word away from a
    /// fortnight ban.
    ///
    /// Nothing is cached in memory. When this file is shared between servers a cached copy
    /// would be stale the moment another server wrote, and writing it back would erase their
    /// work - so every operation goes to disk under a lock.
    /// </summary>
    public static class StrikeStore
    {
        public static void Load()
        {
            StrikeData data = JsonStore.ReadOrDefault<StrikeData>(ModPaths.StrikesPath);
            int count = data.Players == null ? 0 : data.Players.Count;
            Debug.Log($"{ModPaths.LogPrefix} Strike store: {count} players tracked ({ModPaths.StrikesPath}).");
        }

        /// <summary>
        /// Records one offence and returns how many strikes at that tier are now active
        /// (i.e. inside the decay window). Always returns at least 1 on success.
        /// </summary>
        public static int AddStrike(string steamId, string username, string tier)
        {
            if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(tier)) return 0;

            int active = 0;

            try
            {
                JsonStore.Mutate<StrikeData>(ModPaths.StrikesPath, delegate (StrikeData data)
                {
                    if (data.Players == null) data.Players = new Dictionary<string, StrikeRecord>(StringComparer.Ordinal);

                    StrikeRecord record;
                    if (!data.Players.TryGetValue(steamId, out record))
                    {
                        record = new StrikeRecord();
                        data.Players[steamId] = record;
                    }

                    record.Username = username;

                    List<DateTime> stamps;
                    if (!record.Strikes.TryGetValue(tier, out stamps))
                    {
                        stamps = new List<DateTime>();
                        record.Strikes[tier] = stamps;
                    }

                    stamps.Add(DateTime.UtcNow);
                    active = PruneAndCount(stamps);
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to record strike for {steamId}: {ex}");
                return active > 0 ? active : 1;
            }

            return active;
        }

        /// <summary>Active strike count at a tier without recording anything.</summary>
        public static int GetActiveStrikes(string steamId, string tier)
        {
            if (string.IsNullOrEmpty(steamId)) return 0;

            StrikeData data = JsonStore.ReadOrDefault<StrikeData>(ModPaths.StrikesPath);

            StrikeRecord record;
            List<DateTime> stamps;
            if (data.Players == null ||
                !data.Players.TryGetValue(steamId, out record) ||
                !record.Strikes.TryGetValue(tier, out stamps))
            {
                return 0;
            }

            return CountWithinWindow(stamps);
        }

        /// <summary>Wipes a player's history. Used after a ban lands, and when an admin clears someone.</summary>
        public static void ClearPlayer(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return;

            try
            {
                JsonStore.Mutate<StrikeData>(ModPaths.StrikesPath, delegate (StrikeData data)
                {
                    if (data.Players != null) data.Players.Remove(steamId);
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to clear strikes for {steamId}: {ex}");
            }
        }

        /// <summary>
        /// Drops expired timestamps from the list in place and returns what is left.
        /// Pruning on write keeps the file from growing without bound for regulars.
        /// </summary>
        private static int PruneAndCount(List<DateTime> stamps)
        {
            double days = ConfigData.Instance.StrikeDecayDays;
            if (days <= 0) return stamps.Count;

            DateTime cutoff = DateTime.UtcNow.AddDays(-days);
            stamps.RemoveAll(delegate (DateTime stamp) { return stamp < cutoff; });
            return stamps.Count;
        }

        private static int CountWithinWindow(List<DateTime> stamps)
        {
            double days = ConfigData.Instance.StrikeDecayDays;
            if (days <= 0) return stamps.Count;

            DateTime cutoff = DateTime.UtcNow.AddDays(-days);
            int count = 0;
            foreach (DateTime stamp in stamps)
            {
                if (stamp >= cutoff) count++;
            }

            return count;
        }
    }
}
