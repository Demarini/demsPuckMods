using System;
using System.Collections.Generic;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    public class BanRecord
    {
        public string Username { get; set; }

        /// <summary>Human-readable summary, e.g. "racial slur (tier: high)".</summary>
        public string Reason { get; set; }

        public string Tier { get; set; }

        /// <summary>
        /// What they actually did - the message they sent, or the vote they started.
        /// This is the whole point of the file: the answer to "what'd I dooooo".
        /// </summary>
        public string Evidence { get; set; }

        /// <summary>"perma" or "temp".</summary>
        public string Action { get; set; }

        public DateTime IssuedAt { get; set; }

        /// <summary>Null for a permanent ban.</summary>
        public DateTime? ExpiresAt { get; set; }
    }

    public class BanRecordData
    {
        /// <summary>Steam ID -> every ban that ID has ever received, oldest first.</summary>
        public Dictionary<string, List<BanRecord>> Records { get; set; } = new Dictionary<string, List<BanRecord>>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Permanent, structured receipts for every automatic ban.
    ///
    /// BanIdiotsActions.log already records matches, but it is append-only plain text and
    /// mixes warnings in with bans. This is the lookup table: given a Steam ID, exactly why
    /// they were banned, when, for how long, and what they said to earn it.
    ///
    /// Records are never removed. An expired temp ban keeps its entry, because the history
    /// is the point - someone on their third temp ban should look different from a first
    /// offender when you go back through it.
    /// </summary>
    public static class BanRecords
    {
        private static BanRecordData _data = new BanRecordData();

        public static void Load()
        {
            _data = JsonStore.ReadOrDefault<BanRecordData>(ModPaths.BanRecordsPath);
            if (_data.Records == null) _data.Records = new Dictionary<string, List<BanRecord>>(StringComparer.Ordinal);
            Debug.Log($"{ModPaths.LogPrefix} Ban records loaded: {_data.Records.Count} players on file.");
        }

        public static void Add(string steamId, BanRecord record)
        {
            if (string.IsNullOrEmpty(steamId) || record == null) return;

            try
            {
                List<BanRecord> history;
                if (!_data.Records.TryGetValue(steamId, out history))
                {
                    history = new List<BanRecord>();
                    _data.Records[steamId] = history;
                }

                history.Add(record);
                JsonStore.WriteAtomic(ModPaths.BanRecordsPath, _data);

                Debug.Log($"{ModPaths.LogPrefix} Recorded {record.Action} ban for {record.Username} ({steamId}): {record.Reason}");
            }
            catch (Exception ex)
            {
                // The ban itself has already happened by this point. Losing the receipt is
                // bad but must never undo or interrupt the punishment.
                Debug.LogError($"{ModPaths.LogPrefix} Failed to write ban record for {steamId}: {ex}");
            }
        }

        public static List<BanRecord> Get(string steamId)
        {
            List<BanRecord> history;
            if (!string.IsNullOrEmpty(steamId) && _data.Records.TryGetValue(steamId, out history)) return history;

            return new List<BanRecord>();
        }

        public static int TrackedPlayers
        {
            get { return _data.Records.Count; }
        }
    }
}
