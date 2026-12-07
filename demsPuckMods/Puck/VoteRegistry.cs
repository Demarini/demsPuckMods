using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class VoteRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<VoteState> votes = new List<VoteState>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<VoteVoter> voters = new List<VoteVoter>();

	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly HashSet<int> localBallotRequestVoteIds = new HashSet<int>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		votes.Clear();
		voters.Clear();
		localBallotRequestVoteIds.Clear();
	}, "VoteRegistry");

	public static IReadOnlyList<VoteState> Votes => votes;

	public static IReadOnlyList<VoteVoter> Voters => voters;

	public static bool TryGetVote(int id, out VoteState vote)
	{
		int num = IndexOf(id);
		vote = ((num >= 0) ? votes[num] : default(VoteState));
		return num >= 0;
	}

	public static bool TryGetTeamVoteByName(string name, PlayerTeam team, out VoteState vote)
	{
		for (int i = 0; i < votes.Count; i++)
		{
			VoteState voteState = votes[i];
			if (voteState.Name == name && votes[i].IncludesTeam(team))
			{
				vote = votes[i];
				return true;
			}
		}
		vote = default(VoteState);
		return false;
	}

	public static bool HasTeamVote(PlayerTeam team)
	{
		for (int i = 0; i < votes.Count; i++)
		{
			if (votes[i].IncludesTeam(team))
			{
				return true;
			}
		}
		return false;
	}

	public static bool TryGetLocalPendingVote(out VoteState vote)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		vote = default(VoteState);
		if (!localPlayer)
		{
			return false;
		}
		for (int i = 0; i < votes.Count; i++)
		{
			if (IsVoter(votes[i].Id, localPlayer.SteamId) && !HasLocalPlayerAnswered(votes[i].Id))
			{
				vote = votes[i];
				return true;
			}
		}
		return false;
	}

	public static bool TryGetVoter(int voteId, string steamId, out VoteVoter voter)
	{
		int num = IndexOfVoter(voteId, steamId);
		voter = ((num >= 0) ? voters[num] : default(VoteVoter));
		return num >= 0;
	}

	public static int CountBallots(int voteId, VoteBallot ballot)
	{
		int num = 0;
		for (int i = 0; i < voters.Count; i++)
		{
			if (voters[i].VoteId == voteId && voters[i].Ballot == ballot)
			{
				num++;
			}
		}
		return num;
	}

	public static bool IsVoter(int voteId, string steamId)
	{
		return IndexOfVoter(voteId, steamId) >= 0;
	}

	public static int GetRequiredVotes(int voteId)
	{
		int num = 0;
		for (int i = 0; i < voters.Count; i++)
		{
			if (voters[i].VoteId == voteId)
			{
				num++;
			}
		}
		return GetMajority(num);
	}

	public static bool HasVoted(int voteId, string steamId)
	{
		if (TryGetVoter(voteId, steamId, out var voter))
		{
			return voter.Ballot != VoteBallot.None;
		}
		return false;
	}

	public static bool HasLocalPlayerAnswered(int voteId)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		if (!localBallotRequestVoteIds.Contains(voteId))
		{
			if ((bool)localPlayer)
			{
				return HasVoted(voteId, localPlayer.SteamId);
			}
			return false;
		}
		return true;
	}

	public static void Add(VoteState vote)
	{
		votes.Add(vote);
	}

	public static void AddVoter(VoteVoter voter)
	{
		voters.Add(voter);
	}

	public static void ReplaceVoter(VoteVoter voter)
	{
		voters[IndexOfVoter(voter.VoteId, voter.SteamId)] = voter;
	}

	public static void RemoveVoter(VoteVoter voter)
	{
		voters.RemoveAt(IndexOfVoter(voter.VoteId, voter.SteamId));
	}

	public static void AddLocalBallotRequest(int voteId)
	{
		localBallotRequestVoteIds.Add(voteId);
	}

	public static void Remove(VoteState vote)
	{
		for (int num = voters.Count - 1; num >= 0; num--)
		{
			if (voters[num].VoteId == vote.Id)
			{
				voters.RemoveAt(num);
			}
		}
		localBallotRequestVoteIds.Remove(vote.Id);
		votes.RemoveAt(IndexOf(vote.Id));
	}

	public static void Clear()
	{
		votes.Clear();
		voters.Clear();
		localBallotRequestVoteIds.Clear();
	}

	private static int GetMajority(int voterCount)
	{
		switch (voterCount)
		{
		case 0:
		case 1:
			return 1;
		case 2:
			return 2;
		default:
			return Mathf.CeilToInt((float)(voterCount - 1) * 0.75f);
		}
	}

	private static int IndexOf(int id)
	{
		for (int i = 0; i < votes.Count; i++)
		{
			if (votes[i].Id == id)
			{
				return i;
			}
		}
		return -1;
	}

	private static int IndexOfVoter(int voteId, FixedString32Bytes steamId)
	{
		for (int i = 0; i < voters.Count; i++)
		{
			if (voters[i].VoteId == voteId)
			{
				VoteVoter voteVoter = voters[i];
				if (voteVoter.SteamId == steamId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		votes.Clear();
		voters.Clear();
		localBallotRequestVoteIds.Clear();
	}
}
