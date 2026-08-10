using System;
using System.Collections.Generic;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    public class TempBanRecord
    {
        public string Username { get; set; }
        public string Tier { get; set; }
        public string Reason { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class TempBanData
    {
        /// <summary>Steam ID -> record. Only IDs in here are ever unbanned by this mod.</summary>
        public Dictionary<string, TempBanRecord> Bans { get; set; } = new Dictionary<string, TempBanRecord>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Gives the game's permanent-only ban list an expiry date.
    ///
    /// Enforcement is still the game's: a temp ban is written into banned_steam_ids.json
    /// through BanManager, so connection approval rejects the player with no extra code.
    /// This store only remembers *when to take it back out*, and a periodic sweep does so.
    ///
    /// The store is deliberately the sole authority on what this mod may unban. Manual bans
    /// an admin added by hand are not in here, so the sweep can never lift them.
    /// </summary>
    public static class TempBanStore
    {
        private static TempBanData _data = new TempBanData();

        public static void Load()
        {
            _data = JsonStore.ReadOrDefault<TempBanData>(ModPaths.TempBansPath);
            if (_data.Bans == null) _data.Bans = new Dictionary<string, TempBanRecord>(StringComparer.Ordinal);
            Debug.Log($"{ModPaths.LogPrefix} Temp ban store loaded: {_data.Bans.Count} active.");
        }

        private static void Save()
        {
            try
            {
                JsonStore.WriteAtomic(ModPaths.TempBansPath, _data);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to save temp ban store: {ex}");
            }
        }

        public static bool IsTempBanned(string steamId)
        {
            return !string.IsNullOrEmpty(steamId) && _data.Bans.ContainsKey(steamId);
        }

        public static int ActiveCount
        {
            get { return _data.Bans.Count; }
        }

        /// <summary>
        /// Bans a Steam ID until <paramref name="duration"/> has elapsed. If the player is
        /// already temp banned the longer of the two expiries wins, so a second offence
        /// during an existing ban can extend it but never shorten it.
        /// </summary>
        public static bool Add(string steamId, string username, string tier, string reason, TimeSpan duration)
        {
            if (string.IsNullOrEmpty(steamId)) return false;

            BanManager banManager = MonoBehaviourSingleton<BanManager>.Instance;
            if (banManager == null)
            {
                Debug.LogError($"{ModPaths.LogPrefix} BanManager unavailable; cannot temp ban {steamId}.");
                return false;
            }

            DateTime expiry = DateTime.UtcNow.Add(duration);

            TempBanRecord existing;
            if (_data.Bans.TryGetValue(steamId, out existing) && existing.ExpiresAt > expiry)
            {
                expiry = existing.ExpiresAt;
            }

            _data.Bans[steamId] = new TempBanRecord
            {
                Username = username,
                Tier = tier,
                Reason = reason,
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = expiry,
            };

            Save();
            banManager.AddBannedSteamId(steamId);

            ModPaths.AppendActionLog($"TEMPBAN {steamId} ({username}) tier={tier} until={expiry:yyyy-MM-dd HH:mm:ss}Z reason={reason}");
            Debug.Log($"{ModPaths.LogPrefix} Temp banned {username} ({steamId}) until {expiry:u}.");
            return true;
        }

        /// <summary>
        /// Promotes a temp ban to permanent by forgetting it here. The Steam ID stays in
        /// banned_steam_ids.json; the sweep simply no longer has a mandate to remove it.
        /// </summary>
        public static void Forget(string steamId)
        {
            if (!string.IsNullOrEmpty(steamId) && _data.Bans.Remove(steamId)) Save();
        }

        /// <summary>
        /// Lifts every temp ban whose expiry has passed. Safe to call before the game's
        /// managers exist; it simply does nothing until BanManager is up.
        ///
        /// Called on load as well as on a timer, because a ban that expired while the
        /// server was stopped must lift on the next start rather than linger forever.
        /// </summary>
        public static void Sweep()
        {
            if (_data.Bans.Count == 0) return;

            BanManager banManager = MonoBehaviourSingleton<BanManager>.Instance;
            if (banManager == null) return;

            DateTime now = DateTime.UtcNow;
            var expired = new List<string>();
            var revoked = new List<string>();

            foreach (KeyValuePair<string, TempBanRecord> entry in _data.Bans)
            {
                if (entry.Value.ExpiresAt <= now)
                {
                    expired.Add(entry.Key);
                }
                else if (!banManager.IsSteamIdBanned(entry.Key))
                {
                    // Still within its term but no longer in the ban list, which means an
                    // admin unbanned by hand. Their call wins; drop our record so the
                    // player is not silently re-banned on the next write.
                    revoked.Add(entry.Key);
                }
            }

            foreach (string steamId in expired)
            {
                TempBanRecord record = _data.Bans[steamId];
                _data.Bans.Remove(steamId);
                banManager.RemoveBannedSteamId(steamId);

                ModPaths.AppendActionLog($"EXPIRED {steamId} ({record.Username}) tier={record.Tier}");
                Debug.Log($"{ModPaths.LogPrefix} Temp ban expired for {record.Username} ({steamId}); unbanned.");
            }

            foreach (string steamId in revoked)
            {
                TempBanRecord record = _data.Bans[steamId];
                _data.Bans.Remove(steamId);

                ModPaths.AppendActionLog($"REVOKED {steamId} ({record.Username}) manually unbanned by an admin");
                Debug.Log($"{ModPaths.LogPrefix} {record.Username} ({steamId}) was manually unbanned; dropping temp ban record.");
            }

            if (expired.Count > 0 || revoked.Count > 0) Save();
        }
    }
}
