using System;
using System.Collections;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>
    /// Turns a word match into a punishment: record the strike, compare against the tier's
    /// threshold, and either warn, temp ban, or perma ban.
    /// </summary>
    public static class Enforcer
    {
        /// <summary>Handles one offending message. Returns true if it should not be broadcast.</summary>
        public static bool Handle(Player player, string message, WordMatch match)
        {
            TierConfig tier;
            if (!ConfigData.Instance.TryGetTier(match.Tier, out tier))
            {
                Debug.LogError($"{ModPaths.LogPrefix} Matched tier '{match.Tier}' vanished from config; ignoring.");
                return false;
            }

            ApplyTier(player, match.Tier, tier, $"word '{match.Word}'", message, $"word={match.Word}");
            return tier.SuppressMessage;
        }

        /// <summary>
        /// Punishes vote kick abuse through the same strike ladder as chat offences, so a
        /// repeat lobby-hijacker escalates and lands in the same ban records.
        /// </summary>
        public static void HandleVoteAbuse(Player initiator, string targetName, string detail)
        {
            string tierName = ConfigData.Instance.VoteGuard.PunishTier;

            TierConfig tier;
            if (!ConfigData.Instance.TryGetTier(tierName, out tier))
            {
                Debug.LogError($"{ModPaths.LogPrefix} VoteGuard punish tier '{tierName}' is not defined in config; nobody will be punished for vote abuse.");
                return;
            }

            string evidence = $"vote kick against {targetName} - {detail}";
            ApplyTier(initiator, tierName, tier, "vote kick abuse", evidence, $"target={targetName}");
        }

        /// <summary>
        /// Shared ladder: record a strike, compare against the tier threshold, then either
        /// warn or punish. <paramref name="evidence"/> is what ends up in the ban record as
        /// the answer to "what did I actually do".
        /// </summary>
        private static void ApplyTier(Player player, string tierName, TierConfig tier, string reasonLabel, string evidence, string logDetail)
        {
            ConfigData config = ConfigData.Instance;

            string steamId = player.SteamId.Value.ToString();
            string username = player.Username.Value.ToString();

            int strikes = StrikeStore.AddStrike(steamId, username, tierName);
            bool triggered = strikes >= tier.Strikes;

            ModPaths.AppendActionLog(
                $"MATCH {steamId} ({username}) tier={tierName} {logDetail} strikes={strikes}/{tier.Strikes} " +
                $"action={(triggered ? tier.Action : "none")}{(config.DryRun ? " [DRY RUN]" : "")} evidence={evidence}");

            if (config.DryRun)
            {
                Debug.Log($"{ModPaths.LogPrefix} [DRY RUN] {username} tripped '{tierName}' ({strikes}/{tier.Strikes}); no action taken.");
                return;
            }

            if (!triggered)
            {
                WarnOffender(player, tier, strikes);
                return;
            }

            ApplyPunishment(player, tierName, tier, reasonLabel, evidence, steamId, username);
        }

        private static void WarnOffender(Player player, TierConfig tier, int strikes)
        {
            if (!ConfigData.Instance.WarnOffender) return;

            int remaining = Math.Max(0, tier.Strikes - strikes);
            string consequence = DescribePunishment(tier);

            string text = string.IsNullOrEmpty(tier.WarnMessage)
                ? $"<color=orange>Warning {{strikes}}/{{threshold}}</color> - language like that is not allowed here. {{remaining}} more and you are {{consequence}}."
                : tier.WarnMessage;

            text = text.Replace("{strikes}", strikes.ToString())
                       .Replace("{threshold}", tier.Strikes.ToString())
                       .Replace("{remaining}", remaining.ToString())
                       .Replace("{consequence}", consequence);

            ChatBridge.SendTo(player.OwnerClientId, text);
        }

        private static void ApplyPunishment(Player player, string tierName, TierConfig tier, string reasonLabel, string evidence, string steamId, string username)
        {
            // Server_KickPlayer shuts the whole server down when handed client 0, since that
            // is the host on a listen server. Nothing should ever reach here with client 0 on
            // a dedicated box, but the blast radius is bad enough to be worth the guard.
            if (player.OwnerClientId == 0UL)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Refusing to punish client 0 ({username}); that would stop the server.");
                return;
            }

            ServerManager server = NetworkBehaviourSingleton<ServerManager>.Instance;
            if (server == null)
            {
                Debug.LogError($"{ModPaths.LogPrefix} ServerManager unavailable; cannot punish {username} ({steamId}).");
                return;
            }

            string reason = $"{reasonLabel} (tier: {tierName})";

            if (tier.ParsedAction == TierAction.Perma)
            {
                // Drop any outstanding temp ban record first, otherwise the sweep would
                // happily lift this permanent ban when the old expiry came around.
                TempBanStore.Forget(steamId);
                StrikeStore.ClearPlayer(steamId);

                server.Server_BanPlayer(player);

                // One-shot push to the other servers' ban lists. Not reconciled afterwards,
                // so a later manual unban is not overruled.
                BanPropagator.PropagatePerma(steamId, username);

                BanRecords.Add(steamId, new BanRecord
                {
                    SteamId = steamId,
                    Username = username,
                    Server = ModPaths.ServerName,
                    Reason = reason,
                    Tier = tierName,
                    Evidence = evidence,
                    Action = "perma",
                    IssuedAt = DateTime.UtcNow,
                    ExpiresAt = null,
                });

                ModPaths.AppendActionLog($"PERMABAN {steamId} ({username}) reason={reason} evidence={evidence}");
                Debug.Log($"{ModPaths.LogPrefix} Permanently banned {username} ({steamId}) for {reason}.");
                Announce($"<b><color=orange>ADMIN</color></b> banned {username}.");
                return;
            }

            if (tier.ParsedAction == TierAction.Temp)
            {
                var duration = TimeSpan.FromDays(tier.BanDays);
                if (!TempBanStore.Add(steamId, username, tierName, reason, duration))
                {
                    Debug.LogError($"{ModPaths.LogPrefix} Temp ban failed for {username} ({steamId}); leaving them connected.");
                    return;
                }

                // The ID is already in the ban list, so kick without banning again.
                // applyTimeout: false because the ban itself is the enforcement.
                server.Server_KickPlayer(player, DisconnectionCode.Banned, null, false);

                StrikeStore.ClearPlayer(steamId);

                BanRecords.Add(steamId, new BanRecord
                {
                    SteamId = steamId,
                    Username = username,
                    Server = ModPaths.ServerName,
                    Reason = reason,
                    Tier = tierName,
                    Evidence = evidence,
                    Action = "temp",
                    IssuedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.Add(duration),
                });

                Announce($"<b><color=orange>ADMIN</color></b> banned {username} for {DescribeDuration(duration)}.");
                return;
            }

            // Warn tier that reached its threshold: say so, but take no further action.
            Announce($"<color=orange>{username} has been warned for chat behaviour.</color>");
        }

        private static void Announce(string content)
        {
            if (!ConfigData.Instance.AnnounceBans) return;

            ChatBridge.Broadcast(content);
        }

        private static string DescribePunishment(TierConfig tier)
        {
            switch (tier.ParsedAction)
            {
                case TierAction.Perma: return "banned permanently";
                case TierAction.Temp: return $"banned for {DescribeDuration(TimeSpan.FromDays(tier.BanDays))}";
                default: return "warned";
            }
        }

        private static string DescribeDuration(TimeSpan duration)
        {
            if (duration.TotalDays >= 14) return $"{(int)(duration.TotalDays / 7)} weeks";
            if (duration.TotalDays >= 7) return $"{(int)(duration.TotalDays / 7)} week";
            if (duration.TotalDays >= 1) return $"{(int)duration.TotalDays} day{((int)duration.TotalDays == 1 ? "" : "s")}";
            return $"{(int)duration.TotalHours} hours";
        }
    }

    /// <summary>
    /// Drives the temp ban expiry sweep. A plain MonoBehaviour on a DontDestroyOnLoad object,
    /// because expiry has to keep working across scene loads and with nobody connected.
    /// </summary>
    public class BanIdiotsTicker : MonoBehaviour
    {
        private static GameObject _host;

        public static void Install()
        {
            if (_host != null) return;

            _host = new GameObject("BanIdiotsTicker");
            UnityEngine.Object.DontDestroyOnLoad(_host);
            _host.AddComponent<BanIdiotsTicker>();
        }

        public static void Uninstall()
        {
            if (_host == null) return;

            UnityEngine.Object.Destroy(_host);
            _host = null;
        }

        private void Start()
        {
            StartCoroutine(SweepLoop());
        }

        private IEnumerator SweepLoop()
        {
            while (true)
            {
                double interval = ConfigData.Instance.SweepIntervalSeconds;
                if (interval < 5) interval = 5;

                yield return new WaitForSeconds((float)interval);

                try
                {
                    TempBanStore.Sweep();
                }
                catch (Exception ex)
                {
                    // Never let one bad sweep kill the coroutine; the next tick retries.
                    Debug.LogError($"{ModPaths.LogPrefix} Temp ban sweep failed: {ex}");
                }
            }
        }
    }
}
