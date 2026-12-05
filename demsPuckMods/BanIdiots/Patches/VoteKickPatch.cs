using System;
using BanIdiots.Config;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace BanIdiots.Patches
{
    /// <summary>
    /// Gates kick votes before they start.
    ///
    /// B1494+: VoteManager.Server_StartVote(Player initiator, VoteProposal proposal) is the one
    /// place every vote is created. The game mode builds kick votes with Name "kick" and the
    /// target's Steam ID in Data (StandardGameMode.StartVoteKick). Returning false stops the vote
    /// from ever existing, so nobody sees a popup; the caller just gets a NotEligible result.
    ///
    /// Only "kick" is touched - start and forfeit votes pass straight through. The game itself
    /// now refuses self-kicks and kicks of admins before it gets here (VoteKickUtils).
    /// </summary>
    [HarmonyPatch(typeof(VoteManager), nameof(VoteManager.Server_StartVote))]
    public static class VoteKickPatch
    {
        private static bool Prefix(Player initiator, VoteProposal proposal, ref VoteCastResult __result)
        {
            try
            {
                if (!string.Equals(proposal.Name, GameplayConstants.VOTE_KICK, StringComparison.OrdinalIgnoreCase)) return true;
                if (!ConfigData.Instance.Enabled || !ConfigData.Instance.VoteGuard.Enabled) return true;
                NetworkManager networkManager = NetworkManager.Singleton;
                if (networkManager == null || !networkManager.IsServer) return true;
                if (initiator == null) return true;

                string steamId = initiator.SteamId;
                string targetSteamId = proposal.Data;
                if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(targetSteamId)) return true;

                // Admins keep the tool unconditionally; they are the ones expected to use it
                // when the guard rails would otherwise stop a legitimate removal.
                if (ConfigData.Instance.ExemptAdmins && initiator.AdminLevel > 0) return true;

                int playerCount = PlayerRegistry.GetPlayers(false).Count;
                VoteVerdict verdict = VoteGuard.Evaluate(steamId, targetSteamId, playerCount);
                if (verdict.Decision == VoteDecision.Allow)
                {
                    VoteGuard.NoteVoteStarted(steamId);
                    return true;
                }

                Player target = PlayerRegistry.GetPlayerBySteamId(targetSteamId);
                string initiatorName = string.IsNullOrEmpty(initiator.Username) ? steamId : initiator.Username;
                string targetName = target == null || string.IsNullOrEmpty(target.Username) ? targetSteamId : target.Username;
                ModPaths.AppendActionLog(
                    $"VOTEBLOCK {steamId} ({initiatorName}) -> {targetSteamId} ({targetName}) reason={verdict.Reason}" +
                    (verdict.Decision == VoteDecision.BlockAndPunish ? " punished=yes" : ""));
                Debug.Log($"{ModPaths.LogPrefix} Blocked kick vote by {initiatorName} against {targetName}: {verdict.Reason}");

                if (ConfigData.Instance.VoteGuard.ExplainBlockedVotes)
                {
                    ChatBridge.SendTo(initiator.OwnerClientId, $"<color=orange>Vote kick refused.</color> {verdict.Message}");
                }
                if (verdict.Decision == VoteDecision.BlockAndPunish)
                {
                    Enforcer.HandleVoteAbuse(initiator, targetName, verdict.Reason);
                }

                __result = VoteCastResult.NotEligible;
                return false;
            }
            catch (Exception ex)
            {
                // Fail open. A broken guard that silently swallows every vote would be worse
                // than one that occasionally lets an abusive vote through.
                Debug.LogError($"{ModPaths.LogPrefix} Vote guard threw, allowing the vote: {ex}");
                return true;
            }
        }
    }
}
