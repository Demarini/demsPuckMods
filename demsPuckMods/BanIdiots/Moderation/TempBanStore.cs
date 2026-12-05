using PuckShared;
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
    /// Gives the game's permanent-only ban list an expiry date, and spreads temp bans across
    /// every server sharing this file.
    ///
    /// Enforcement is still the game's own: an entry here is written into that server's
    /// banned_steam_ids.json through BanManager, so connection approval does the rejecting.
    /// This store decides who should be banned and until when; the sweep makes each server's
    /// list agree with it, which is what stops an offender simply hopping to another server.
    ///
    /// The shared file is authoritative. To lift a temp ban early, edit its ExpiresAt to a
    /// past time - the next sweep treats it as expired and unbans on every server. Deleting
    /// the entry outright strands the Steam ID in the ban lists (no expiry is ever seen), and
    /// removing the ID from one server's ban list alone will just be reinstated on the next
    /// sweep.
    /// </summary>
    public static class TempBanStore
    {
        public static void Load()
        {
            TempBanData data = JsonStore.ReadOrDefault<TempBanData>(ModPaths.TempBansPath);
            int count = data.Bans == null ? 0 : data.Bans.Count;
            Debug.Log($"{ModPaths.LogPrefix} Temp ban store: {count} active ({ModPaths.TempBansPath}).");
        }

        public static int ActiveCount
        {
            get
            {
                TempBanData data = JsonStore.ReadOrDefault<TempBanData>(ModPaths.TempBansPath);
                return data.Bans == null ? 0 : data.Bans.Count;
            }
        }

        public static bool IsTempBanned(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return false;

            TempBanData data = JsonStore.ReadOrDefault<TempBanData>(ModPaths.TempBansPath);
            return data.Bans != null && data.Bans.ContainsKey(steamId);
        }

        /// <summary>
        /// Bans a Steam ID for <paramref name="duration"/>. If they are already temp banned
        /// the longer expiry wins, so a second offence during a ban can extend it but never
        /// shorten it. Other servers pick it up on their next sweep.
        /// </summary>
        public static bool Add(string steamId, string username, string tier, string reason, TimeSpan duration)
        {
            if (string.IsNullOrEmpty(steamId)) return false;

            BanManager banManager = PuckSingletons.Get<BanManager>();
            if (banManager == null)
            {
                Debug.LogError($"{ModPaths.LogPrefix} BanManager unavailable; cannot temp ban {steamId}.");
                return false;
            }

            DateTime expiry = DateTime.UtcNow.Add(duration);

            try
            {
                JsonStore.Mutate<TempBanData>(ModPaths.TempBansPath, delegate (TempBanData data)
                {
                    if (data.Bans == null) data.Bans = new Dictionary<string, TempBanRecord>(StringComparer.Ordinal);

                    TempBanRecord existing;
                    if (data.Bans.TryGetValue(steamId, out existing) && existing.ExpiresAt > expiry)
                    {
                        expiry = existing.ExpiresAt;
                    }

                    data.Bans[steamId] = new TempBanRecord
                    {
                        Username = username,
                        Tier = tier,
                        Reason = reason,
                        IssuedAt = DateTime.UtcNow,
                        ExpiresAt = expiry,
                    };
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to persist temp ban for {steamId}: {ex}");
                return false;
            }

            banManager.AddBannedSteamId(steamId);

            ModPaths.AppendActionLog($"TEMPBAN {steamId} ({username}) tier={tier} until={expiry:yyyy-MM-dd HH:mm:ss}Z reason={reason}");
            Debug.Log($"{ModPaths.LogPrefix} Temp banned {username} ({steamId}) until {expiry:u}.");
            return true;
        }

        /// <summary>
        /// Promotes a temp ban to permanent by forgetting it here. The Steam ID stays in the
        /// ban list; the sweep simply no longer has a mandate to remove it.
        /// </summary>
        public static void Forget(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return;

            try
            {
                JsonStore.Mutate<TempBanData>(ModPaths.TempBansPath, delegate (TempBanData data)
                {
                    if (data.Bans != null) data.Bans.Remove(steamId);
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to forget temp ban for {steamId}: {ex}");
            }
        }

        /// <summary>
        /// Makes this server's ban list agree with the shared store: lift what has expired,
        /// apply what this server is missing. Safe to call before the game's managers exist.
        ///
        /// Runs on load as well as on a timer, because a ban that expired while the server
        /// was stopped must lift on the next start rather than linger.
        /// </summary>
        public static void Sweep()
        {
            BanManager banManager = PuckSingletons.Get<BanManager>();
            if (banManager == null) return;

            var expired = new List<TempBanRecord>();
            var expiredIds = new List<string>();
            var applied = new List<TempBanRecord>();
            var appliedIds = new List<string>();

            try
            {
                JsonStore.Mutate<TempBanData>(ModPaths.TempBansPath, delegate (TempBanData data)
                {
                    if (data.Bans == null || data.Bans.Count == 0) return;

                    DateTime now = DateTime.UtcNow;

                    foreach (KeyValuePair<string, TempBanRecord> entry in data.Bans)
                    {
                        if (entry.Value.ExpiresAt <= now)
                        {
                            expiredIds.Add(entry.Key);
                            expired.Add(entry.Value);
                        }
                        else if (!banManager.IsSteamIdBanned(entry.Key))
                        {
                            // Issued on another server. Bring this one into line.
                            appliedIds.Add(entry.Key);
                            applied.Add(entry.Value);
                        }
                    }

                    foreach (string steamId in expiredIds) data.Bans.Remove(steamId);
                });
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Temp ban sweep failed: {ex}");
                return;
            }

            for (int i = 0; i < expiredIds.Count; i++)
            {
                banManager.RemoveBannedSteamId(expiredIds[i]);

                // The Mutate above already deleted the shared entry, so no other server's
                // sweep will ever see this expiry - lifting the ban on the peers is this
                // server's job, exactly like PropagatePerma in the other direction. Without
                // this, only the first server to sweep unbanned and the rest kept the player
                // banned forever (geo, 2026-08-18).
                BanPropagator.PropagateUnban(expiredIds[i], expired[i].Username);

                ModPaths.AppendActionLog($"EXPIRED {expiredIds[i]} ({expired[i].Username}) tier={expired[i].Tier}");
                Debug.Log($"{ModPaths.LogPrefix} Temp ban expired for {expired[i].Username} ({expiredIds[i]}); unbanned everywhere.");
            }

            for (int i = 0; i < appliedIds.Count; i++)
            {
                banManager.AddBannedSteamId(appliedIds[i]);
                ModPaths.AppendActionLog($"SYNCED {appliedIds[i]} ({applied[i].Username}) tier={applied[i].Tier} until={applied[i].ExpiresAt:yyyy-MM-dd HH:mm:ss}Z");
                Debug.Log($"{ModPaths.LogPrefix} Applied temp ban issued elsewhere for {applied[i].Username} ({appliedIds[i]}).");
            }
        }
    }
}
