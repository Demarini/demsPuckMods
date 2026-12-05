using System;
using System.Collections.Generic;
using System.IO;
using BanIdiots.Config;
using Newtonsoft.Json;
using UnityEngine;

namespace BanIdiots
{
    /// <summary>What happens once a player reaches a tier's strike threshold.</summary>
    public enum TierAction
    {
        Warn,
        Temp,
        Perma
    }

    public class TierConfig
    {
        /// <summary>How many offences at this tier before the action fires. 1 = immediate.</summary>
        public int Strikes { get; set; } = 3;

        /// <summary>"warn", "temp", or "perma". Unrecognised values fall back to "warn".</summary>
        public string Action { get; set; } = "temp";

        /// <summary>Length of a temp ban. Ignored for warn/perma.</summary>
        public double BanDays { get; set; } = 14;

        /// <summary>Drop the offending message instead of broadcasting it.</summary>
        public bool SuppressMessage { get; set; } = true;

        /// <summary>
        /// Warning shown to the offender before they hit the threshold. Null or empty uses
        /// the generic wording. {strikes}, {threshold}, {remaining} and {consequence} are
        /// substituted. Lets the evasion tier say "we know what you meant" rather than
        /// accusing someone of a slur they did not literally type.
        /// </summary>
        public string WarnMessage { get; set; }

        /// <summary>
        /// Also match with every space and separator stripped, so "n i g g e r" is caught.
        /// Costs false positives (the pattern can match inside a longer word), so enable it
        /// only on tiers where evasion is likely and a wrong hit is tolerable.
        /// </summary>
        public bool AggressiveMatching { get; set; } = false;

        public TierAction ParsedAction
        {
            get
            {
                if (string.Equals(Action, "perma", StringComparison.OrdinalIgnoreCase)) return TierAction.Perma;
                if (string.Equals(Action, "temp", StringComparison.OrdinalIgnoreCase)) return TierAction.Temp;
                if (string.Equals(Action, "warn", StringComparison.OrdinalIgnoreCase)) return TierAction.Warn;

                Debug.LogError($"{ModPaths.LogPrefix} Unknown tier action '{Action}', treating as 'warn'.");
                return TierAction.Warn;
            }
        }
    }

    /// <summary>
    /// Guard rails for the vote kick system. The game requires ceil((n-1) * 0.75) votes,
    /// which in a three player lobby is two - so a pair of friends can remove anyone they
    /// like whenever the server is quiet. These rules close that off without taking the
    /// tool away from lobbies dealing with a genuine griefer.
    /// </summary>
    public class VoteGuardConfig
    {
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// No kick votes below this many players. At 3 a genuine griefer can still be
        /// removed when no admin is around, which is most of the time; the join grace and
        /// initiator cooldown remain the defence against a pair ganging up.
        /// </summary>
        public int MinimumPlayers { get; set; } = 3;

        /// <summary>A player cannot be kick-voted for this long after connecting.</summary>
        public double JoinGraceSeconds { get; set; } = 180;

        /// <summary>
        /// A player who has never typed a real chat message (quick chat does not count)
        /// stays protected for this long after connecting - the join grace, extended.
        /// Exists because a patient group can wait out JoinGraceSeconds and kick someone
        /// who never got a chance to reveal anything about themselves (RUBLES, 2026-08-20,
        /// kicked 18 seconds after the grace lapsed having typed nothing but "-hy" and "?").
        /// Kept finite so a silent gameplay-griefer can still be removed.
        /// </summary>
        public double SilentGraceSeconds { get; set; } = 360;

        /// <summary>How long an initiator must wait between starting kick votes.</summary>
        public double InitiatorCooldownSeconds { get; set; } = 300;

        /// <summary>
        /// A player kicked this recently forfeits the join grace period. Someone who gets
        /// voted out and reconnects the moment the timeout lapses should not be handed a
        /// fresh two minutes of protection - the lobby already made its decision.
        /// </summary>
        public double RecentlyKickedMinutes { get; set; } = 30;

        /// <summary>Tell the initiator why their vote was refused instead of failing silently.</summary>
        public bool ExplainBlockedVotes { get; set; } = true;

        /// <summary>Tier used to punish targeting a silent newcomer. Must exist in Tiers.</summary>
        public string PunishTier { get; set; } = "votekick";
    }

    public class ConfigData
    {
        private static ConfigData _instance;

        public static ConfigData Instance
        {
            get { if (_instance == null) Load(); return _instance; }
        }

        // ---- settings ----------------------------------------------------------

        /// <summary>Master switch. False = the chat patch returns immediately.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Detect and log, but never ban, kick, or suppress. Run this way for the first
        /// day or so on a live server to see what the word list actually catches.
        /// </summary>
        public bool DryRun { get; set; } = true;

        /// <summary>Strikes older than this stop counting toward a threshold. 0 = never expire.</summary>
        public double StrikeDecayDays { get; set; } = 30;

        /// <summary>How often to check for temp bans that are ready to lift.</summary>
        public double SweepIntervalSeconds { get; set; } = 60;

        /// <summary>Tell the offender privately how many strikes they now have.</summary>
        public bool WarnOffender { get; set; } = true;

        /// <summary>Announce bans to everyone, the way the admin ban does.</summary>
        public bool AnnounceBans { get; set; } = true;

        /// <summary>Steam IDs that bypass the filter entirely.</summary>
        public List<string> ExemptSteamIds { get; set; } = new List<string>();

        /// <summary>Let anyone with a non-zero AdminLevel through unfiltered.</summary>
        public bool ExemptAdmins { get; set; } = true;

        public VoteGuardConfig VoteGuard { get; set; } = new VoteGuardConfig();

        /// <summary>
        /// Directory holding strikes, temp bans and ban records shared by every server on
        /// this box. Empty keeps them beside the DLL, per-server as before.
        ///
        /// Sharing is what stops an abuser halving their escalation rate by hopping servers.
        /// </summary>
        public string SharedStatePath { get; set; } = "";

        /// <summary>
        /// Every banned_steam_ids.json on this machine, including this server's own. A
        /// permanent ban is written to all of them once, at ban time, so it applies
        /// everywhere immediately. Deliberately one-shot rather than a running reconcile -
        /// an admin who later unbans someone by hand should not be overruled a minute later.
        /// </summary>
        public List<string> PeerBanListPaths { get; set; } = new List<string>();

        /// <summary>
        /// Tier name -> policy. Keys must match the groups in BanIdiotsWords.local.json;
        /// a word group with no matching tier here is logged and ignored.
        /// </summary>
        public Dictionary<string, TierConfig> Tiers { get; set; } = new Dictionary<string, TierConfig>(StringComparer.OrdinalIgnoreCase)
        {
            ["high"] = new TierConfig { Strikes = 1, Action = "perma", BanDays = 0, AggressiveMatching = true },
            ["medium"] = new TierConfig { Strikes = 3, Action = "temp", BanDays = 14 },
            ["low"] = new TierConfig { Strikes = 5, Action = "temp", BanDays = 3 },

            // Real words that are overwhelmingly used to walk around the filter. Warned
            // rather than banned on sight, because they are genuine words - but they still
            // escalate, so nobody gets to repeat the trick indefinitely.
            ["evasion"] = new TierConfig
            {
                Strikes = 3,
                Action = "temp",
                BanDays = 7,
                AggressiveMatching = false,
                WarnMessage = "<color=orange>Warning {strikes}/{threshold}</color> - that reads as working around the language filter. Don't say it again: {remaining} more and you are {consequence}.",
            },

            // Not a word tier. Used by VoteGuard when someone tries to kick a player who
            // just joined and has not said a word - the "hijack the lobby" move.
            ["votekick"] = new TierConfig
            {
                Strikes = 2,
                Action = "temp",
                BanDays = 3,
                WarnMessage = "<color=orange>Warning {strikes}/{threshold}</color> - do not vote kick someone who just joined and has not said anything. {remaining} more and you are {consequence}.",
            },
        };

        // ---- persistence -------------------------------------------------------

        public static void Load()
        {
            try
            {
                if (!ModPaths.IsInitialized) ModPaths.Initialize();

                string path = ModPaths.ConfigPath;
                if (string.IsNullOrEmpty(path))
                {
                    Debug.LogWarning($"{ModPaths.LogPrefix} No config path; using in-memory defaults.");
                    _instance = new ConfigData();
                    return;
                }

                if (!File.Exists(path))
                {
                    Debug.Log($"{ModPaths.LogPrefix} No config at {path}; writing defaults.");
                    _instance = new ConfigData();
                    Save();
                    return;
                }

                _instance = JsonConvert.DeserializeObject<ConfigData>(File.ReadAllText(path)) ?? new ConfigData();

                // A config that parsed but declared no tiers would silently disable every
                // punishment while still looking healthy, so fall back loudly instead.
                if (_instance.Tiers == null || _instance.Tiers.Count == 0)
                {
                    Debug.LogError($"{ModPaths.LogPrefix} Config declares no tiers; restoring built-in defaults.");
                    _instance.Tiers = new ConfigData().Tiers;
                }

                // A .local.json written before a tier existed replaces the whole dictionary,
                // so a newly shipped tier would simply be absent and whatever depends on it
                // would quietly never fire. Backfill anything missing rather than fail silently.
                foreach (KeyValuePair<string, TierConfig> builtIn in new ConfigData().Tiers)
                {
                    if (_instance.Tiers.ContainsKey(builtIn.Key)) continue;

                    _instance.Tiers[builtIn.Key] = builtIn.Value;
                    Debug.LogWarning($"{ModPaths.LogPrefix} Tier '{builtIn.Key}' missing from config; using built-in defaults for it.");
                }

                Debug.Log($"{ModPaths.LogPrefix} Config loaded: enabled={_instance.Enabled} dryRun={_instance.DryRun} tiers={_instance.Tiers.Count}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to load config, using defaults: {ex}");
                _instance = new ConfigData();
            }
        }

        public static void Save()
        {
            try
            {
                if (_instance == null || string.IsNullOrEmpty(ModPaths.ConfigPath)) return;
                JsonStore.WriteAtomic(ModPaths.ConfigPath, _instance);
            }
            catch (Exception ex)
            {
                Debug.LogError($"{ModPaths.LogPrefix} Failed to save config: {ex}");
            }
        }

        public bool TryGetTier(string name, out TierConfig tier)
        {
            tier = null;
            return Tiers != null && Tiers.TryGetValue(name, out tier);
        }

        public bool IsExempt(string steamId)
        {
            return ExemptSteamIds != null && ExemptSteamIds.Contains(steamId);
        }
    }
}
