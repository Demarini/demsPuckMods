using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000279 RID: 633
public class VoteManager : NetworkBehaviourSingleton<VoteManager>
{
	// Token: 0x0600144F RID: 5199 RVA: 0x000303A1 File Offset: 0x0002E5A1
	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		if (networkManager.IsServer)
		{
			this.Server_ClearPreviousSessionVotes();
		}
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x000303BC File Offset: 0x0002E5BC
	public override void Awake()
	{
		base.Awake();
		this.voteStates.OnListChanged += this.OnVoteStatesChanged;
		this.voteVoters.OnListChanged += this.OnVoteVotersChanged;
		this.eventListener.Subscribe<VoteCastRequested>(new Action<VoteCastRequested>(this.OnVoteCastRequested));
		this.eventListener.Subscribe<PlayerDespawned>(new Action<PlayerDespawned>(this.OnPlayerDespawned));
		this.eventListener.Subscribe<PlayerGameStateChanged>(new Action<PlayerGameStateChanged>(this.OnPlayerGameStateChanged));
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x00030442 File Offset: 0x0002E642
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x00030455 File Offset: 0x0002E655
	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			this.SynchronizeVoteRegistry();
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x0003047B File Offset: 0x0002E67B
	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			this.SynchronizeVoteRegistry();
		}
		base.OnNetworkSessionSynchronized();
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x00030495 File Offset: 0x0002E695
	public override void OnNetworkDespawn()
	{
		if (base.IsServer)
		{
			this.Server_DiscardVotes();
		}
		VoteRegistry.Clear();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x000304B0 File Offset: 0x0002E6B0
	public VoteCastResult Server_StartVote(Player initiator, VoteProposal proposal)
	{
		VoteManager.<>c__DisplayClass12_0 CS$<>8__locals1 = new VoteManager.<>c__DisplayClass12_0();
		CS$<>8__locals1.<>4__this = this;
		if (!NetworkManager.Singleton.IsServer)
		{
			return VoteCastResult.VoteNotFound;
		}
		if (Array.IndexOf<PlayerTeam>(proposal.Teams, initiator.Team) < 0)
		{
			return VoteCastResult.NotEligible;
		}
		VoteManager.<>c__DisplayClass12_0 CS$<>8__locals2 = CS$<>8__locals1;
		int num = this.nextVoteId;
		this.nextVoteId = num + 1;
		CS$<>8__locals2.vote = new Vote(num, proposal, initiator.SteamId);
		VoteManager.ThrowIfNotReplicable(CS$<>8__locals1.vote);
		this.votes.Add(CS$<>8__locals1.vote.Id, CS$<>8__locals1.vote);
		this.Server_AddVoters(CS$<>8__locals1.vote);
		this.voteStates.Add(VoteManager.CreateVoteState(CS$<>8__locals1.vote));
		VoteManager.Logger.Info(string.Format("Vote '{0}' started by {1} (teams: {2}, required: {3})", new object[]
		{
			CS$<>8__locals1.vote.Name,
			CS$<>8__locals1.vote.SteamId,
			string.Join<PlayerTeam>(", ", CS$<>8__locals1.vote.Teams),
			VoteRegistry.GetRequiredVotes(CS$<>8__locals1.vote.Id)
		}));
		CS$<>8__locals1.vote.TimeoutTween = DOVirtual.DelayedCall(30f, delegate
		{
			CS$<>8__locals1.<>4__this.Server_EndVote(CS$<>8__locals1.vote, VoteOutcome.Failed);
		}, true);
		return this.Server_CastVote(CS$<>8__locals1.vote.Id, initiator, true);
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x000305F8 File Offset: 0x0002E7F8
	public VoteCastResult Server_CastVote(int voteId, Player voter, bool inFavour = true)
	{
		Vote vote;
		if (!NetworkManager.Singleton.IsServer || !this.votes.TryGetValue(voteId, out vote))
		{
			return VoteCastResult.VoteNotFound;
		}
		int num = this.IndexOfVoter(voteId, voter.SteamId);
		if (num < 0)
		{
			return VoteCastResult.NotEligible;
		}
		VoteVoter voteVoter = this.voteVoters[num];
		if (voteVoter.Ballot != VoteBallot.None)
		{
			return VoteCastResult.AlreadyVoted;
		}
		voteVoter.Ballot = (inFavour ? VoteBallot.InFavour : VoteBallot.Against);
		this.voteVoters[num] = voteVoter;
		int num2 = VoteRegistry.CountBallots(voteId, VoteBallot.InFavour);
		VoteManager.Logger.Info(string.Concat(new string[]
		{
			"Vote '",
			vote.Name,
			"': ",
			voter.SteamId,
			" voted ",
			inFavour ? "in favour" : "against",
			" ",
			string.Format("({0}/{1} required)", num2, VoteRegistry.GetRequiredVotes(voteId))
		}));
		this.Server_EndVoteIfDecided(vote);
		return VoteCastResult.Cast;
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x000306F8 File Offset: 0x0002E8F8
	private static bool IsStillEligible(Vote vote, string steamId)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		return playerBySteamId && Array.IndexOf<PlayerTeam>(vote.Teams, playerBySteamId.Team) >= 0;
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x00030730 File Offset: 0x0002E930
	public void Server_CancelVotes(string name)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		IEnumerable<Vote> values = this.votes.Values;
		Func<Vote, bool> <>9__0;
		Func<Vote, bool> predicate;
		if ((predicate = <>9__0) == null)
		{
			predicate = (<>9__0 = ((Vote vote) => vote.Name == name));
		}
		foreach (Vote vote2 in values.Where(predicate).ToList<Vote>())
		{
			this.Server_EndVote(vote2, VoteOutcome.Cancelled);
		}
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x000307CC File Offset: 0x0002E9CC
	private void Server_ReevaluateVotes()
	{
		if (this.votes.Count == 0)
		{
			return;
		}
		foreach (Vote vote in this.votes.Values.ToList<Vote>())
		{
			this.Server_RemoveDepartedVoters(vote);
			this.Server_EndVoteIfDecided(vote);
		}
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x00030840 File Offset: 0x0002EA40
	private void Server_AddVoters(Vote vote)
	{
		List<Player> playersByTeams = PlayerRegistry.GetPlayersByTeams(vote.Teams, false);
		for (int i = 0; i < playersByTeams.Count; i++)
		{
			this.voteVoters.Add(new VoteVoter
			{
				VoteId = vote.Id,
				SteamId = playersByTeams[i].SteamId
			});
		}
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x000308A4 File Offset: 0x0002EAA4
	private void Server_RemoveDepartedVoters(Vote vote)
	{
		for (int i = this.voteVoters.Count - 1; i >= 0; i--)
		{
			VoteVoter voteVoter = this.voteVoters[i];
			if (voteVoter.VoteId == vote.Id && !VoteManager.IsStillEligible(vote, voteVoter.SteamId.ToString()))
			{
				this.voteVoters.RemoveAt(i);
			}
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0003090C File Offset: 0x0002EB0C
	private void Server_EndVoteIfDecided(Vote vote)
	{
		int num = VoteRegistry.CountBallots(vote.Id, VoteBallot.InFavour);
		int num2 = VoteRegistry.CountBallots(vote.Id, VoteBallot.None);
		int requiredVotes = VoteRegistry.GetRequiredVotes(vote.Id);
		if (num >= requiredVotes)
		{
			this.Server_EndVote(vote, VoteOutcome.Passed);
			return;
		}
		if (num + num2 < requiredVotes)
		{
			this.Server_EndVote(vote, VoteOutcome.Failed);
		}
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x0003095C File Offset: 0x0002EB5C
	private void Server_EndVote(Vote vote, VoteOutcome outcome)
	{
		if (!this.votes.Remove(vote.Id))
		{
			return;
		}
		vote.TimeoutTween.Kill(false);
		VoteManager.Logger.Info(string.Format("Vote '{0}' ended: {1}", vote.Name, outcome));
		this.Server_EndReplicatedVote(vote.Id, outcome);
		if (outcome == VoteOutcome.Passed)
		{
			vote.Enact();
		}
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x000309C8 File Offset: 0x0002EBC8
	private void Server_EndReplicatedVote(int voteId, VoteOutcome outcome)
	{
		int num = this.IndexOfVoteState(voteId);
		this.Server_PublishOutcome(num, outcome);
		this.voteStates.RemoveAt(num);
		this.Server_RemoveVoters(voteId);
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x000309F8 File Offset: 0x0002EBF8
	private void Server_PublishOutcome(int voteStateIndex, VoteOutcome outcome)
	{
		VoteState value = this.voteStates[voteStateIndex];
		value.Outcome = outcome;
		this.voteStates[voteStateIndex] = value;
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x00030A28 File Offset: 0x0002EC28
	private void Server_RemoveVoters(int voteId)
	{
		for (int i = this.voteVoters.Count - 1; i >= 0; i--)
		{
			if (this.voteVoters[i].VoteId == voteId)
			{
				this.voteVoters.RemoveAt(i);
			}
		}
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x00030A70 File Offset: 0x0002EC70
	private void Server_DiscardVotes()
	{
		foreach (Vote vote in this.votes.Values)
		{
			vote.TimeoutTween.Kill(false);
		}
		this.votes.Clear();
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x00030AD8 File Offset: 0x0002ECD8
	private void Server_ClearPreviousSessionVotes()
	{
		if (this.voteStates.Count > 0)
		{
			this.voteStates.Clear();
		}
		if (this.voteVoters.Count > 0)
		{
			this.voteVoters.Clear();
		}
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x00030B0C File Offset: 0x0002ED0C
	private static void ThrowIfNotReplicable(Vote vote)
	{
		VoteManager.ThrowIfTooLong(vote.Name, FixedString32Bytes.UTF8MaxLengthInBytes, "Name");
		VoteManager.ThrowIfTooLong(vote.Title, FixedString128Bytes.UTF8MaxLengthInBytes, "Title");
		VoteManager.ThrowIfTooLong(vote.Description, FixedString64Bytes.UTF8MaxLengthInBytes, "Description");
		VoteManager.ThrowIfTooLong(vote.Data, FixedString64Bytes.UTF8MaxLengthInBytes, "Data");
		VoteManager.ThrowIfTooLong(vote.Question, FixedString128Bytes.UTF8MaxLengthInBytes, "Question");
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x00030B82 File Offset: 0x0002ED82
	private static void ThrowIfTooLong(string value, int maxBytes, string fieldName)
	{
		if (!StringUtils.FitsInUtf8Bytes(value, maxBytes))
		{
			throw new ArgumentException(string.Format("Vote {0} '{1}' is longer than {2} UTF-8 bytes", fieldName, value, maxBytes));
		}
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x00030BA8 File Offset: 0x0002EDA8
	private static VoteState CreateVoteState(Vote vote)
	{
		return new VoteState
		{
			Id = vote.Id,
			Name = vote.Name,
			Title = vote.Title,
			Description = vote.Description,
			TeamMask = VoteState.GetTeamMask(vote.Teams),
			SteamId = vote.SteamId,
			Data = vote.Data,
			Question = vote.Question
		};
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x00030C4C File Offset: 0x0002EE4C
	private int IndexOfVoteState(int voteId)
	{
		for (int i = 0; i < this.voteStates.Count; i++)
		{
			if (this.voteStates[i].Id == voteId)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x00030C88 File Offset: 0x0002EE88
	private int IndexOfVoter(int voteId, FixedString32Bytes steamId)
	{
		for (int i = 0; i < this.voteVoters.Count; i++)
		{
			if (this.voteVoters[i].VoteId == voteId && this.voteVoters[i].SteamId == steamId)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x00030CE0 File Offset: 0x0002EEE0
	private void SynchronizeVoteRegistry()
	{
		for (int i = 0; i < this.voteVoters.Count; i++)
		{
			VoteManager.AddVoterToRegistry(this.voteVoters[i]);
		}
		for (int j = 0; j < this.voteStates.Count; j++)
		{
			if (this.voteStates[j].Outcome == VoteOutcome.None)
			{
				this.AddVoteToRegistry(this.voteStates[j]);
			}
		}
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x00030D50 File Offset: 0x0002EF50
	private void AddVoteToRegistry(VoteState vote)
	{
		VoteState voteState;
		if (VoteRegistry.TryGetVote(vote.Id, out voteState))
		{
			return;
		}
		VoteRegistry.Add(vote);
		EventManager.Trigger<VoteStarted>(new VoteStarted(vote));
		for (int i = 0; i < this.voteVoters.Count; i++)
		{
			if (this.voteVoters[i].VoteId == vote.Id)
			{
				VoteManager.AddBallotToRegistry(this.voteVoters[i]);
			}
		}
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x00030DC0 File Offset: 0x0002EFC0
	private static void RemoveVoteFromRegistry(VoteState vote)
	{
		VoteState voteState;
		if (!VoteRegistry.TryGetVote(vote.Id, out voteState))
		{
			return;
		}
		VoteRegistry.Remove(vote);
		EventManager.Trigger<VoteEnded>(new VoteEnded(vote));
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x00030DF0 File Offset: 0x0002EFF0
	private static void AddVoterToRegistry(VoteVoter voter)
	{
		if (!VoteRegistry.IsVoter(voter.VoteId, voter.SteamId.ToString()))
		{
			VoteRegistry.AddVoter(new VoteVoter
			{
				VoteId = voter.VoteId,
				SteamId = voter.SteamId
			});
		}
		VoteManager.AddBallotToRegistry(voter);
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x00030E4C File Offset: 0x0002F04C
	private static void AddBallotToRegistry(VoteVoter voter)
	{
		VoteState vote;
		if (voter.Ballot == VoteBallot.None || !VoteRegistry.TryGetVote(voter.VoteId, out vote))
		{
			return;
		}
		if (VoteRegistry.HasVoted(voter.VoteId, voter.SteamId.ToString()))
		{
			return;
		}
		VoteRegistry.ReplaceVoter(voter);
		EventManager.Trigger<VoteBallotAdded>(new VoteBallotAdded(vote, voter));
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x00030EA4 File Offset: 0x0002F0A4
	private static void RemoveVoterFromRegistry(VoteVoter voter)
	{
		VoteVoter voteVoter;
		if (!VoteRegistry.TryGetVoter(voter.VoteId, voter.SteamId.ToString(), out voteVoter))
		{
			return;
		}
		VoteRegistry.RemoveVoter(voteVoter);
		VoteState vote;
		if (voteVoter.Ballot != VoteBallot.None && VoteRegistry.TryGetVote(voter.VoteId, out vote))
		{
			EventManager.Trigger<VoteBallotRemoved>(new VoteBallotRemoved(vote, voteVoter));
		}
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x00030EFC File Offset: 0x0002F0FC
	private void OnVoteStatesChanged(NetworkListEvent<VoteState> changeEvent)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		switch (changeEvent.Type)
		{
		case NetworkListEvent<VoteState>.EventType.Add:
			this.AddVoteToRegistry(changeEvent.Value);
			return;
		case NetworkListEvent<VoteState>.EventType.Insert:
		case NetworkListEvent<VoteState>.EventType.Remove:
			return;
		case NetworkListEvent<VoteState>.EventType.RemoveAt:
			break;
		case NetworkListEvent<VoteState>.EventType.Value:
			if (changeEvent.Value.Outcome == VoteOutcome.None)
			{
				return;
			}
			break;
		default:
			return;
		}
		VoteManager.RemoveVoteFromRegistry(changeEvent.Value);
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x00030F5C File Offset: 0x0002F15C
	private void OnVoteVotersChanged(NetworkListEvent<VoteVoter> changeEvent)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		switch (changeEvent.Type)
		{
		case NetworkListEvent<VoteVoter>.EventType.Add:
		case NetworkListEvent<VoteVoter>.EventType.Value:
			VoteManager.AddVoterToRegistry(changeEvent.Value);
			return;
		case NetworkListEvent<VoteVoter>.EventType.Insert:
		case NetworkListEvent<VoteVoter>.EventType.Remove:
			break;
		case NetworkListEvent<VoteVoter>.EventType.RemoveAt:
			VoteManager.RemoveVoterFromRegistry(changeEvent.Value);
			break;
		default:
			return;
		}
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x00030FAB File Offset: 0x0002F1AB
	private void OnVoteCastRequested(VoteCastRequested message)
	{
		VoteRegistry.AddLocalBallotRequest(message.VoteId);
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x00030FB9 File Offset: 0x0002F1B9
	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (this.CanReevaluateVotes())
		{
			this.Server_ReevaluateVotes();
		}
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x00030FC9 File Offset: 0x0002F1C9
	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		if (message.OldGameState.Team != message.NewGameState.Team && this.CanReevaluateVotes())
		{
			this.Server_ReevaluateVotes();
		}
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x00030FF3 File Offset: 0x0002F1F3
	private bool CanReevaluateVotes()
	{
		return base.IsServer && base.IsSpawned && !base.NetworkManager.ShutdownInProgress;
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x0003105C File Offset: 0x0002F25C
	protected override void __initializeVariables()
	{
		bool flag = this.voteStates == null;
		if (flag)
		{
			throw new Exception("VoteManager.voteStates cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.voteStates.Initialize(this);
		base.__nameNetworkVariable(this.voteStates, "voteStates");
		this.NetworkVariableFields.Add(this.voteStates);
		flag = (this.voteVoters == null);
		if (flag)
		{
			throw new Exception("VoteManager.voteVoters cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.voteVoters.Initialize(this);
		base.__nameNetworkVariable(this.voteVoters, "voteVoters");
		this.NetworkVariableFields.Add(this.voteVoters);
		base.__initializeVariables();
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x0003110C File Offset: 0x0002F30C
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x00031116 File Offset: 0x0002F316
	protected internal override string __getTypeName()
	{
		return "VoteManager";
	}

	// Token: 0x04000751 RID: 1873
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("VoteManager");

	// Token: 0x04000752 RID: 1874
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000753 RID: 1875
	private readonly Dictionary<int, Vote> votes = new Dictionary<int, Vote>();

	// Token: 0x04000754 RID: 1876
	private readonly NetworkList<VoteState> voteStates = new NetworkList<VoteState>();

	// Token: 0x04000755 RID: 1877
	private readonly NetworkList<VoteVoter> voteVoters = new NetworkList<VoteVoter>();

	// Token: 0x04000756 RID: 1878
	private int nextVoteId;
}
