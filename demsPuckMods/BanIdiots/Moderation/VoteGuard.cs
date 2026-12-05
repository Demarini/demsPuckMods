using System;
using System.Collections.Generic;
using BanIdiots.Config;
using UnityEngine;

namespace BanIdiots
{
    public enum VoteDecision
    {
        Allow,
        Block,
        BlockAndPunish
    }

    public class VoteVerdict
    {
        public VoteDecision Decision;

        /// <summary>Shown to the initiator when blocked.</summary>
        public string Message;

        /// <summary>Short machine-ish reason for the action log.</summary>
        public string Reason;
    }

    /// <summary>
    /// Decides whether a kick vote is allowed to start.
    ///
    /// State is in memory and per server session on purpose: everyone reconnects after a
    /// restart anyway, so join times and speech history would be meaningless if carried
    /// across one. The cost is that a restart also forgets who was recently kicked, which
    /// just means the join grace applies again - the safe direction to fail.
    /// </summary>
    public static class VoteGuard
    {
        private static readonly Dictionary<string, DateTime> JoinedAt = new Dictionary<string, DateTime>(StringComparer.Ordinal);
        private static readonly HashSet<string> HasSpoken = new HashSet<string>(StringComparer.Ordinal);
        private static readonly Dictionary<string, DateTime> KickedAt = new Dictionary<string, DateTime>(StringComparer.Ordinal);
        private static readonly Dictionary<string, DateTime> LastVoteStartedAt = new Dictionary<string, DateTime>(StringComparer.Ordinal);

        public static void Reset()
        {
            JoinedAt.Clear();
            HasSpoken.Clear();
            KickedAt.Clear();
            LastVoteStartedAt.Clear();
        }

        /// <summary>A reconnect resets speech history - they are a fresh arrival again.</summary>
        public static void OnPlayerJoined(string steamId)
        {
            if (string.IsNullOrEmpty(steamId)) return;

            JoinedAt[steamId] = DateTime.UtcNow;
            HasSpoken.Remove(steamId);
        }

        /// <summary>
        /// Records that a player said something real. Quick chat and slash commands do not
        /// count - a canned "Nice shot!" is not the player revealing anything about
        /// themselves, and it should not strip their newcomer protection.
        /// </summary>
        public static void OnPlayerSpoke(string steamId)
        {
            if (!string.IsNullOrEmpty(steamId)) HasSpoken.Add(steamId);
        }

        /// <summary>
        /// Called when any vote finishes (VoteEnded event), so we learn who actually got kicked.
        /// B1494+: the event carries the replicated VoteState; Data holds the target Steam ID for kick votes.
        /// </summary>
        public static void OnVoteFinished(VoteState vote)
        {
            if (!string.Equals(vote.Name.ToString(), GameplayConstants.VOTE_KICK, StringComparison.OrdinalIgnoreCase)) return;
            if (vote.Outcome != VoteOutcome.Passed) return;

            string target = vote.Data.ToString();
            if (string.IsNullOrEmpty(target)) return;

            KickedAt[target] = DateTime.UtcNow;
            Debug.Log($"{ModPaths.LogPrefix} Recorded vote kick of {target}.");
        }

        public static bool WasRecentlyKicked(string steamId)
        {
            DateTime when;
            if (string.IsNullOrEmpty(steamId) || !KickedAt.TryGetValue(steamId, out when)) return false;

            return (DateTime.UtcNow - when).TotalMinutes <= ConfigData.Instance.VoteGuard.RecentlyKickedMinutes;
        }

        /// <summary>Records that an initiator started a vote. Only called when one is allowed through.</summary>
        public static void NoteVoteStarted(string initiatorSteamId)
        {
            if (!string.IsNullOrEmpty(initiatorSteamId)) LastVoteStartedAt[initiatorSteamId] = DateTime.UtcNow;
        }

        public static VoteVerdict Evaluate(string initiatorSteamId, string targetSteamId, int playerCount)
        {
            VoteGuardConfig config = ConfigData.Instance.VoteGuard;

            if (!config.Enabled) return Allow();

            // The game has no self-kick check, only an admin one, so "/vk <your own name>"
            // goes straight through. Someone doing that is not hijacking a lobby and cannot
            // be harassing themselves - HermTheWorm collected a strike for it. Let it pass
            // untouched rather than judging it.
            if (string.Equals(initiatorSteamId, targetSteamId, StringComparison.Ordinal)) return Allow();

            // A player the lobby just voted out, reconnecting the moment they are able,
            // gets none of the protections below. The room already decided.
            bool targetIsReturningKickee = WasRecentlyKicked(targetSteamId);
            if (targetIsReturningKickee) return Allow();

            if (playerCount < config.MinimumPlayers)
            {
                return Block(
                    $"Vote kick needs at least {config.MinimumPlayers} players in the server.",
                    $"below minimum players ({playerCount}/{config.MinimumPlayers})");
            }

            DateTime lastVote;
            if (LastVoteStartedAt.TryGetValue(initiatorSteamId, out lastVote))
            {
                double elapsed = (DateTime.UtcNow - lastVote).TotalSeconds;
                if (elapsed < config.InitiatorCooldownSeconds)
                {
                    int wait = (int)Math.Ceiling(config.InitiatorCooldownSeconds - elapsed);
                    return Block(
                        $"You started a vote kick recently. Wait {wait} more seconds.",
                        $"initiator cooldown ({wait}s remaining)");
                }
            }

            DateTime joined;
            if (JoinedAt.TryGetValue(targetSteamId, out joined))
            {
                double age = (DateTime.UtcNow - joined).TotalSeconds;
                bool spoken = HasSpoken.Contains(targetSteamId);

                // A target who has never typed real chat keeps the grace for longer: a
                // patient group waiting out the base window and kicking someone who never
                // said a word is the same lobby-hijack as doing it at 3 seconds, just
                // slower. The extension is finite so a silent gameplay-griefer can still
                // be removed once it lapses.
                double grace = spoken ? config.JoinGraceSeconds : Math.Max(config.JoinGraceSeconds, config.SilentGraceSeconds);

                if (age < grace)
                {
                    int wait = (int)Math.Ceiling(grace - age);

                    // Kicking someone who just walked in and has not said a word is not a
                    // judgement about their behaviour - there is no behaviour yet. That is
                    // the lobby-hijack move, and it is the one vote offence worth a ban.
                    // Only the base window carries the strike: inside the silent extension
                    // the vote is refused with an explanation, because "they have been
                    // here five minutes" is a plausible-good-faith vote in a way that
                    // "they joined three seconds ago" is not.
                    if (!spoken && age < config.JoinGraceSeconds)
                    {
                        return new VoteVerdict
                        {
                            Decision = VoteDecision.BlockAndPunish,
                            Message = "That player just joined and has not said anything. Give them a chance.",
                            Reason = $"targeted a silent newcomer {(int)age}s after they joined",
                        };
                    }

                    if (!spoken)
                    {
                        return Block(
                            $"That player has not typed anything in chat yet. You can vote in {wait} seconds.",
                            $"silent target within extended grace ({(int)age}s of {(int)grace}s)");
                    }

                    return Block(
                        $"That player only just joined. You can vote in {wait} seconds.",
                        $"target within join grace ({(int)age}s of {(int)grace}s)");
                }
            }

            return Allow();
        }

        private static VoteVerdict Allow()
        {
            return new VoteVerdict { Decision = VoteDecision.Allow };
        }

        private static VoteVerdict Block(string message, string reason)
        {
            return new VoteVerdict { Decision = VoteDecision.Block, Message = message, Reason = reason };
        }
    }
}
