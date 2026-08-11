using System;
using BanIdiots.Config;
using HarmonyLib;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace BanIdiots.Patches
{
    /// <summary>
    /// Gates kick votes before they start.
    ///
    /// VoteManager.Server_AddVote is the one place every vote is created, and the kick call
    /// passes everything needed: steamId is the initiator, data is the target's Steam ID.
    /// Returning false stops the vote from ever existing, so nobody sees a popup.
    ///
    /// Only "kick" is touched - start and forfeit votes pass straight through.
    /// </summary>
    [HarmonyPatch(typeof(VoteManager), "Server_AddVote")]
    public static class VoteKickPatch
    {
        private static bool Prefix(string name, string steamId, object data)
        {
            try
            {
                if (!string.Equals(name, "kick", StringComparison.OrdinalIgnoreCase)) return true;
                if (!ConfigData.Instance.Enabled || !ConfigData.Instance.VoteGuard.Enabled) return true;

                NetworkManager networkManager = NetworkManager.Singleton;
                if (networkManager == null || !networkManager.IsServer) return true;

                string targetSteamId = data as string;
                if (string.IsNullOrEmpty(steamId) || string.IsNullOrEmpty(targetSteamId)) return true;

                PlayerManager playerManager = MonoBehaviourSingleton<PlayerManager>.Instance;
                if (playerManager == null) return true;

                Player initiator = playerManager.GetPlayerBySteamId(new FixedString32Bytes(steamId));

                // Admins keep the tool unconditionally; they are the ones expected to use it
                // when the guard rails would otherwise stop a legitimate removal.
                if (ConfigData.Instance.ExemptAdmins && initiator != null && initiator.AdminLevel.Value > 0) return true;

                int playerCount = playerManager.GetPlayers(false).Count;
                VoteVerdict verdict = VoteGuard.Evaluate(steamId, targetSteamId, playerCount);

                if (verdict.Decision == VoteDecision.Allow)
                {
                    VoteGuard.NoteVoteStarted(steamId);
                    return true;
                }

                Player target = playerManager.GetPlayerBySteamId(new FixedString32Bytes(targetSteamId));
                string initiatorName = initiator == null ? steamId : initiator.Username.Value.ToString();
                string targetName = target == null ? targetSteamId : target.Username.Value.ToString();

                ModPaths.AppendActionLog(
                    $"VOTEBLOCK {steamId} ({initiatorName}) -> {targetSteamId} ({targetName}) reason={verdict.Reason}" +
                    (verdict.Decision == VoteDecision.BlockAndPunish ? " punished=yes" : ""));

                Debug.Log($"{ModPaths.LogPrefix} Blocked kick vote by {initiatorName} against {targetName}: {verdict.Reason}");

                if (ConfigData.Instance.VoteGuard.ExplainBlockedVotes && initiator != null)
                {
                    ChatBridge.SendTo(initiator.OwnerClientId, $"<color=orange>Vote kick refused.</color> {verdict.Message}");
                }

                if (verdict.Decision == VoteDecision.BlockAndPunish && initiator != null)
                {
                    Enforcer.HandleVoteAbuse(initiator, targetName, verdict.Reason);
                }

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
