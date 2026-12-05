using System;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace PuckAIPractice.Patches
{
    /// <summary>
    /// Keeps bots out of votes.
    ///
    /// B1494+: our goalies are real IsBot Players in PlayerRegistry, and VoteManager.Server_AddVoters
    /// enrolls every player on the voting teams without an IsBot check, so a /start vote with two
    /// goalie bots needed "bot votes" that could never come. This postfix removes bot voters (ours and
    /// the game's own /bots) from the vote right after the game adds them, so the required majority is
    /// computed over humans only.
    /// </summary>
    [HarmonyPatch(typeof(VoteManager), "Server_AddVoters")]
    public static class VoteManager_AddVoters_NoBots
    {
        static void Postfix(VoteManager __instance, Vote vote)
        {
            try
            {
                var voters = AccessTools.Field(typeof(VoteManager), "voteVoters")?.GetValue(__instance) as NetworkList<VoteVoter>;
                if (voters == null || vote == null) return;

                int removed = 0;
                for (int i = voters.Count - 1; i >= 0; i--)
                {
                    VoteVoter voter = voters[i];
                    if (voter.VoteId != vote.Id) continue;
                    Player player = PlayerRegistry.GetPlayerBySteamId(voter.SteamId.ToString());
                    if (player != null && player.IsBot)
                    {
                        voters.RemoveAt(i);
                        removed++;
                    }
                }
                if (removed > 0)
                    Debug.Log($"[PuckAIPractice] Vote '{vote.Name}' ({vote.Id}): removed {removed} bot voter(s)");
            }
            catch (Exception e)
            {
                // Fail open: a vote with too many required votes is better than a vote system that throws.
                Debug.LogError($"[PuckAIPractice] VoteManager_AddVoters_NoBots failed: {e}");
            }
        }
    }
}
