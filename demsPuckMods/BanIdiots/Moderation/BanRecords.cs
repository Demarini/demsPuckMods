using System;
using System.Collections.Generic;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    public class BanRecord
    {
        /// <summary>
        /// Duplicated from the dictionary key on purpose. A record pasted out of this file
        /// on its own is useless without the ID it belongs to, and pasting one line at
        /// someone arguing about their ban is the entire point of the file.
        /// </summary>
        public string SteamId { get; set; }

        public string Username { get; set; }

        /// <summary>Which server it happened on, so an incident can be traced back to a log.</summary>
        public string Server { get; set; }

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
        public static void Load()
        {
            BanRecordData data = JsonStore.ReadOrDefault<BanRecordData>(ModPaths.BanRecordsPath);
            int count = data.Records == null ? 0 : data.Records.Count;
            Debug.Log($"{ModPaths.LogPrefix} Ban records: {count} players on file ({ModPaths.BanRecordsPath}).");
        }

        public static void Add(string steamId, BanRecord record)
        {
            if (string.IsNullOrEmpty(steamId) || record == null) return;

            try
            {
                JsonStore.Mutate<BanRecordData>(ModPaths.BanRecordsPath, delegate (BanRecordData data)
                {
                    if (data.Records == null) data.Records = new Dictionary<string, List<BanRecord>>(StringComparer.Ordinal);

                    List<BanRecord> history;
                    if (!data.Records.TryGetValue(steamId, out history))
                    {
                        history = new List<BanRecord>();
                        data.Records[steamId] = history;
                    }

                    history.Add(record);
                });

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
            BanRecordData data = JsonStore.ReadOrDefault<BanRecordData>(ModPaths.BanRecordsPath);

            List<BanRecord> history;
            if (!string.IsNullOrEmpty(steamId) && data.Records != null && data.Records.TryGetValue(steamId, out history)) return history;

            return new List<BanRecord>();
        }

        public static int TrackedPlayers
        {
            get
            {
                BanRecordData data = JsonStore.ReadOrDefault<BanRecordData>(ModPaths.BanRecordsPath);
                return data.Records == null ? 0 : data.Records.Count;
            }
        }
    }
}
