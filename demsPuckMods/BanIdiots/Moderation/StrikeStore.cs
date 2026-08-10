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
    /// Per-player, per-tier offence counters backed by BanIdiotsStrikes.json.
    ///
    /// Strikes are stored as timestamps rather than a bare integer so a decay window can
    /// be applied at read time: someone who said something once a year ago is not one
    /// slip away from a fortnight ban.
    /// </summary>
    public static class StrikeStore
    {
        private static StrikeData _data = new StrikeData();

        public static void Load()
        {
            _data = JsonStore.ReadOrDefault<StrikeData>(ModPaths.StrikesPath);
            if (_data.Players == null) _data.Players = new Dictionary<string, StrikeRecord>(StringComparer.Ordinal);
            Debug.Log($"{ModPaths.LogPrefix} Strike store loaded: {_data.Players.Count} players tracked.");
        }

        private static void Save()
        {
            try
            {
                JsonStore.WriteAtomic(ModPaths.StrikesPath, _data);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to save strike store: {ex}");
            }
        }

        /// <summary>
        /// Records one offence and returns how many strikes at that tier are now active
        /// (i.e. inside the decay window). Always returns at least 1.
        /// </summary>
        public static int AddStrike(string steamId, string username, string tier)
        {
            if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(tier)) return 0;

            StrikeRecord record;
            if (!_data.Players.TryGetValue(steamId, out record))
            {
                record = new StrikeRecord();
                _data.Players[steamId] = record;
            }

            record.Username = username;

            List<DateTime> stamps;
            if (!record.Strikes.TryGetValue(tier, out stamps))
            {
                stamps = new List<DateTime>();
                record.Strikes[tier] = stamps;
            }

            stamps.Add(DateTime.UtcNow);

            int active = PruneAndCount(stamps);
            Save();
            return active;
        }

        /// <summary>Active strike count at a tier without recording anything.</summary>
        public static int GetActiveStrikes(string steamId, string tier)
        {
            StrikeRecord record;
            List<DateTime> stamps;

            if (string.IsNullOrEmpty(steamId) ||
                !_data.Players.TryGetValue(steamId, out record) ||
                !record.Strikes.TryGetValue(tier, out stamps))
            {
                return 0;
            }

            return CountWithinWindow(stamps);
        }

        /// <summary>Wipes a player's history. Used when an admin clears someone, and after a perma ban.</summary>
        public static void ClearPlayer(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return;
            if (_data.Players.Remove(steamId)) Save();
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
