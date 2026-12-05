using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200027D RID: 637
public static class VoteRegistry
{
	// Token: 0x17000353 RID: 851
	// (get) Token: 0x06001494 RID: 5268 RVA: 0x000314CA File Offset: 0x0002F6CA
	public static IReadOnlyList<VoteState> Votes
	{
		get
		{
			return VoteRegistry.votes;
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x06001495 RID: 5269 RVA: 0x000314D1 File Offset: 0x0002F6D1
	public static IReadOnlyList<VoteVoter> Voters
	{
		get
		{
			return VoteRegistry.voters;
		}
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x000314D8 File Offset: 0x0002F6D8
	public static bool TryGetVote(int id, out VoteState vote)
	{
		int num = VoteRegistry.IndexOf(id);
		vote = ((num >= 0) ? VoteRegistry.votes[num] : default(VoteState));
		return num >= 0;
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x00031514 File Offset: 0x0002F714
	public static bool TryGetTeamVoteByName(string name, PlayerTeam team, out VoteState vote)
	{
		for (int i = 0; i < VoteRegistry.votes.Count; i++)
		{
			if (VoteRegistry.votes[i].Name == name && VoteRegistry.votes[i].IncludesTeam(team))
			{
				vote = VoteRegistry.votes[i];
				return true;
			}
		}
		vote = default(VoteState);
		return false;
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x00031584 File Offset: 0x0002F784
	public static bool HasTeamVote(PlayerTeam team)
	{
		for (int i = 0; i < VoteRegistry.votes.Count; i++)
		{
			if (VoteRegistry.votes[i].IncludesTeam(team))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x000315C0 File Offset: 0x0002F7C0
	public static bool TryGetLocalPendingVote(out VoteState vote)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		vote = default(VoteState);
		if (!localPlayer)
		{
			return false;
		}
		for (int i = 0; i < VoteRegistry.votes.Count; i++)
		{
			if (VoteRegistry.IsVoter(VoteRegistry.votes[i].Id, localPlayer.SteamId) && !VoteRegistry.HasLocalPlayerAnswered(VoteRegistry.votes[i].Id))
			{
				vote = VoteRegistry.votes[i];
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x00031644 File Offset: 0x0002F844
	public static bool TryGetVoter(int voteId, string steamId, out VoteVoter voter)
	{
		int num = VoteRegistry.IndexOfVoter(voteId, steamId);
		voter = ((num >= 0) ? VoteRegistry.voters[num] : default(VoteVoter));
		return num >= 0;
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x00031688 File Offset: 0x0002F888
	public static int CountBallots(int voteId, VoteBallot ballot)
	{
		int num = 0;
		for (int i = 0; i < VoteRegistry.voters.Count; i++)
		{
			if (VoteRegistry.voters[i].VoteId == voteId && VoteRegistry.voters[i].Ballot == ballot)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x000316D7 File Offset: 0x0002F8D7
	public static bool IsVoter(int voteId, string steamId)
	{
		return VoteRegistry.IndexOfVoter(voteId, steamId) >= 0;
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x000316EC File Offset: 0x0002F8EC
	public static int GetRequiredVotes(int voteId)
	{
		int num = 0;
		for (int i = 0; i < VoteRegistry.voters.Count; i++)
		{
			if (VoteRegistry.voters[i].VoteId == voteId)
			{
				num++;
			}
		}
		return VoteRegistry.GetMajority(num);
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x00031730 File Offset: 0x0002F930
	public static bool HasVoted(int voteId, string steamId)
	{
		VoteVoter voteVoter;
		return VoteRegistry.TryGetVoter(voteId, steamId, out voteVoter) && voteVoter.Ballot > VoteBallot.None;
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x00031754 File Offset: 0x0002F954
	public static bool HasLocalPlayerAnswered(int voteId)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		return VoteRegistry.localBallotRequestVoteIds.Contains(voteId) || (localPlayer && VoteRegistry.HasVoted(voteId, localPlayer.SteamId));
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x0003178C File Offset: 0x0002F98C
	public static void Add(VoteState vote)
	{
		VoteRegistry.votes.Add(vote);
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x00031799 File Offset: 0x0002F999
	public static void AddVoter(VoteVoter voter)
	{
		VoteRegistry.voters.Add(voter);
	}

	// Token: 0x060014A2 RID: 5282 RVA: 0x000317A6 File Offset: 0x0002F9A6
	public static void ReplaceVoter(VoteVoter voter)
	{
		VoteRegistry.voters[VoteRegistry.IndexOfVoter(voter.VoteId, voter.SteamId)] = voter;
	}

	// Token: 0x060014A3 RID: 5283 RVA: 0x000317C4 File Offset: 0x0002F9C4
	public static void RemoveVoter(VoteVoter voter)
	{
		VoteRegistry.voters.RemoveAt(VoteRegistry.IndexOfVoter(voter.VoteId, voter.SteamId));
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x000317E1 File Offset: 0x0002F9E1
	public static void AddLocalBallotRequest(int voteId)
	{
		VoteRegistry.localBallotRequestVoteIds.Add(voteId);
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x000317F0 File Offset: 0x0002F9F0
	public static void Remove(VoteState vote)
	{
		for (int i = VoteRegistry.voters.Count - 1; i >= 0; i--)
		{
			if (VoteRegistry.voters[i].VoteId == vote.Id)
			{
				VoteRegistry.voters.RemoveAt(i);
			}
		}
		VoteRegistry.localBallotRequestVoteIds.Remove(vote.Id);
		VoteRegistry.votes.RemoveAt(VoteRegistry.IndexOf(vote.Id));
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x0003185D File Offset: 0x0002FA5D
	public static void Clear()
	{
		VoteRegistry.votes.Clear();
		VoteRegistry.voters.Clear();
		VoteRegistry.localBallotRequestVoteIds.Clear();
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x0003187D File Offset: 0x0002FA7D
	private static int GetMajority(int voterCount)
	{
		if (voterCount <= 1)
		{
			return 1;
		}
		if (voterCount != 2)
		{
			return Mathf.CeilToInt((float)(voterCount - 1) * 0.75f);
		}
		return 2;
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x0003189C File Offset: 0x0002FA9C
	private static int IndexOf(int id)
	{
		for (int i = 0; i < VoteRegistry.votes.Count; i++)
		{
			if (VoteRegistry.votes[i].Id == id)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x000318D4 File Offset: 0x0002FAD4
	private static int IndexOfVoter(int voteId, FixedString32Bytes steamId)
	{
		for (int i = 0; i < VoteRegistry.voters.Count; i++)
		{
			if (VoteRegistry.voters[i].VoteId == voteId && VoteRegistry.voters[i].SteamId == steamId)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x0003185D File Offset: 0x0002FA5D
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		VoteRegistry.votes.Clear();
		VoteRegistry.voters.Clear();
		VoteRegistry.localBallotRequestVoteIds.Clear();
	}

	// Token: 0x04000762 RID: 1890
	[AutoStaticsCleanup]
	private static readonly List<VoteState> votes = new List<VoteState>();

	// Token: 0x04000763 RID: 1891
	[AutoStaticsCleanup]
	private static readonly List<VoteVoter> voters = new List<VoteVoter>();

	// Token: 0x04000764 RID: 1892
	[AutoStaticsCleanup]
	private static readonly HashSet<int> localBallotRequestVoteIds = new HashSet<int>();

	// Token: 0x04000765 RID: 1893
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(VoteRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "VoteRegistry");
}
