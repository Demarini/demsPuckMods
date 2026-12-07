using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;

public class VoteManager : NetworkBehaviourSingleton<VoteManager>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("VoteManager");

	private readonly EventListener eventListener = new EventListener();

	private readonly Dictionary<int, Vote> votes = new Dictionary<int, Vote>();

	private readonly NetworkList<VoteState> voteStates = new NetworkList<VoteState>();

	private readonly NetworkList<VoteVoter> voteVoters = new NetworkList<VoteVoter>();

	private int nextVoteId;

	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		if (networkManager.IsServer)
		{
			Server_ClearPreviousSessionVotes();
		}
		base.OnNetworkPreSpawn(ref networkManager);
	}

	public override void Awake()
	{
		base.Awake();
		voteStates.OnListChanged += OnVoteStatesChanged;
		voteVoters.OnListChanged += OnVoteVotersChanged;
		eventListener.Subscribe<VoteCastRequested>(OnVoteCastRequested);
		eventListener.Subscribe<PlayerDespawned>(OnPlayerDespawned);
		eventListener.Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	protected override void OnNetworkPostSpawn()
	{
		if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsConnectedClient)
		{
			SynchronizeVoteRegistry();
		}
		base.OnNetworkPostSpawn();
	}

	protected override void OnNetworkSessionSynchronized()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			SynchronizeVoteRegistry();
		}
		base.OnNetworkSessionSynchronized();
	}

	public override void OnNetworkDespawn()
	{
		if (base.IsServer)
		{
			Server_DiscardVotes();
		}
		VoteRegistry.Clear();
		base.OnNetworkDespawn();
	}

	public VoteCastResult Server_StartVote(Player initiator, VoteProposal proposal)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return VoteCastResult.VoteNotFound;
		}
		if (Array.IndexOf(proposal.Teams, initiator.Team) < 0)
		{
			return VoteCastResult.NotEligible;
		}
		Vote vote = new Vote(nextVoteId++, proposal, initiator.SteamId);
		ThrowIfNotReplicable(vote);
		votes.Add(vote.Id, vote);
		Server_AddVoters(vote);
		voteStates.Add(CreateVoteState(vote));
		Logger.Info(string.Format("Vote '{0}' started by {1} (teams: {2}, required: {3})", vote.Name, vote.SteamId, string.Join(", ", vote.Teams), VoteRegistry.GetRequiredVotes(vote.Id)));
		vote.TimeoutTween = TimeManager.Delay(GameplayTimings.Current.VoteTimeoutSeconds, delegate
		{
			Server_EndVote(vote, VoteOutcome.Failed);
		}, Clock.App);
		return Server_CastVote(vote.Id, initiator);
	}

	public VoteCastResult Server_CastVote(int voteId, Player voter, bool inFavour = true)
	{
		if (!NetworkManager.Singleton.IsServer || !votes.TryGetValue(voteId, out var value))
		{
			return VoteCastResult.VoteNotFound;
		}
		int num = IndexOfVoter(voteId, voter.SteamId);
		if (num < 0)
		{
			return VoteCastResult.NotEligible;
		}
		VoteVoter value2 = voteVoters[num];
		if (value2.Ballot != VoteBallot.None)
		{
			return VoteCastResult.AlreadyVoted;
		}
		value2.Ballot = (inFavour ? VoteBallot.InFavour : VoteBallot.Against);
		voteVoters[num] = value2;
		int num2 = VoteRegistry.CountBallots(voteId, VoteBallot.InFavour);
		Logger.Info("Vote '" + value.Name + "': " + voter.SteamId + " voted " + (inFavour ? "in favour" : "against") + " " + $"({num2}/{VoteRegistry.GetRequiredVotes(voteId)} required)");
		Server_EndVoteIfDecided(value);
		return VoteCastResult.Cast;
	}

	private static bool IsStillEligible(Vote vote, string steamId)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(steamId);
		if ((bool)playerBySteamId)
		{
			return Array.IndexOf(vote.Teams, playerBySteamId.Team) >= 0;
		}
		return false;
	}

	public void Server_CancelVotes(string name)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		foreach (Vote item in votes.Values.Where((Vote vote) => vote.Name == name).ToList())
		{
			Server_EndVote(item, VoteOutcome.Cancelled);
		}
	}

	private void Server_ReevaluateVotes()
	{
		if (votes.Count == 0)
		{
			return;
		}
		foreach (Vote item in votes.Values.ToList())
		{
			Server_RemoveDepartedVoters(item);
			Server_EndVoteIfDecided(item);
		}
	}

	private void Server_AddVoters(Vote vote)
	{
		List<Player> playersByTeams = PlayerRegistry.GetPlayersByTeams(vote.Teams);
		for (int i = 0; i < playersByTeams.Count; i++)
		{
			voteVoters.Add(new VoteVoter
			{
				VoteId = vote.Id,
				SteamId = playersByTeams[i].SteamId
			});
		}
	}

	private void Server_RemoveDepartedVoters(Vote vote)
	{
		for (int num = voteVoters.Count - 1; num >= 0; num--)
		{
			VoteVoter voteVoter = voteVoters[num];
			if (voteVoter.VoteId == vote.Id && !IsStillEligible(vote, voteVoter.SteamId.ToString()))
			{
				voteVoters.RemoveAt(num);
			}
		}
	}

	private void Server_EndVoteIfDecided(Vote vote)
	{
		int num = VoteRegistry.CountBallots(vote.Id, VoteBallot.InFavour);
		int num2 = VoteRegistry.CountBallots(vote.Id, VoteBallot.None);
		int requiredVotes = VoteRegistry.GetRequiredVotes(vote.Id);
		if (num >= requiredVotes)
		{
			Server_EndVote(vote, VoteOutcome.Passed);
		}
		else if (num + num2 < requiredVotes)
		{
			Server_EndVote(vote, VoteOutcome.Failed);
		}
	}

	private void Server_EndVote(Vote vote, VoteOutcome outcome)
	{
		if (votes.Remove(vote.Id))
		{
			vote.TimeoutTween.Kill();
			Logger.Info($"Vote '{vote.Name}' ended: {outcome}");
			Server_EndReplicatedVote(vote.Id, outcome);
			if (outcome == VoteOutcome.Passed)
			{
				vote.Enact();
			}
		}
	}

	private void Server_EndReplicatedVote(int voteId, VoteOutcome outcome)
	{
		int num = IndexOfVoteState(voteId);
		Server_PublishOutcome(num, outcome);
		voteStates.RemoveAt(num);
		Server_RemoveVoters(voteId);
	}

	private void Server_PublishOutcome(int voteStateIndex, VoteOutcome outcome)
	{
		VoteState value = voteStates[voteStateIndex];
		value.Outcome = outcome;
		voteStates[voteStateIndex] = value;
	}

	private void Server_RemoveVoters(int voteId)
	{
		for (int num = voteVoters.Count - 1; num >= 0; num--)
		{
			if (voteVoters[num].VoteId == voteId)
			{
				voteVoters.RemoveAt(num);
			}
		}
	}

	private void Server_DiscardVotes()
	{
		foreach (Vote value in votes.Values)
		{
			value.TimeoutTween.Kill();
		}
		votes.Clear();
	}

	private void Server_ClearPreviousSessionVotes()
	{
		if (voteStates.Count > 0)
		{
			voteStates.Clear();
		}
		if (voteVoters.Count > 0)
		{
			voteVoters.Clear();
		}
	}

	private static void ThrowIfNotReplicable(Vote vote)
	{
		ThrowIfTooLong(vote.Name, FixedString32Bytes.UTF8MaxLengthInBytes, "Name");
		ThrowIfTooLong(vote.Title, FixedString128Bytes.UTF8MaxLengthInBytes, "Title");
		ThrowIfTooLong(vote.Description, FixedString64Bytes.UTF8MaxLengthInBytes, "Description");
		ThrowIfTooLong(vote.Data, FixedString64Bytes.UTF8MaxLengthInBytes, "Data");
		ThrowIfTooLong(vote.Question, FixedString128Bytes.UTF8MaxLengthInBytes, "Question");
	}

	private static void ThrowIfTooLong(string value, int maxBytes, string fieldName)
	{
		if (!StringUtils.FitsInUtf8Bytes(value, maxBytes))
		{
			throw new ArgumentException($"Vote {fieldName} '{value}' is longer than {maxBytes} UTF-8 bytes");
		}
	}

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

	private int IndexOfVoteState(int voteId)
	{
		for (int i = 0; i < voteStates.Count; i++)
		{
			if (voteStates[i].Id == voteId)
			{
				return i;
			}
		}
		return -1;
	}

	private int IndexOfVoter(int voteId, FixedString32Bytes steamId)
	{
		for (int i = 0; i < voteVoters.Count; i++)
		{
			if (voteVoters[i].VoteId == voteId)
			{
				VoteVoter voteVoter = voteVoters[i];
				if (voteVoter.SteamId == steamId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void SynchronizeVoteRegistry()
	{
		for (int i = 0; i < voteVoters.Count; i++)
		{
			AddVoterToRegistry(voteVoters[i]);
		}
		for (int j = 0; j < voteStates.Count; j++)
		{
			if (voteStates[j].Outcome == VoteOutcome.None)
			{
				AddVoteToRegistry(voteStates[j]);
			}
		}
	}

	private void AddVoteToRegistry(VoteState vote)
	{
		if (VoteRegistry.TryGetVote(vote.Id, out var _))
		{
			return;
		}
		VoteRegistry.Add(vote);
		EventManager.Trigger(new VoteStarted(vote));
		for (int i = 0; i < voteVoters.Count; i++)
		{
			if (voteVoters[i].VoteId == vote.Id)
			{
				AddBallotToRegistry(voteVoters[i]);
			}
		}
	}

	private static void RemoveVoteFromRegistry(VoteState vote)
	{
		if (VoteRegistry.TryGetVote(vote.Id, out var _))
		{
			VoteRegistry.Remove(vote);
			EventManager.Trigger(new VoteEnded(vote));
		}
	}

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
		AddBallotToRegistry(voter);
	}

	private static void AddBallotToRegistry(VoteVoter voter)
	{
		if (voter.Ballot != VoteBallot.None && VoteRegistry.TryGetVote(voter.VoteId, out var vote) && !VoteRegistry.HasVoted(voter.VoteId, voter.SteamId.ToString()))
		{
			VoteRegistry.ReplaceVoter(voter);
			EventManager.Trigger(new VoteBallotAdded(vote, voter));
		}
	}

	private static void RemoveVoterFromRegistry(VoteVoter voter)
	{
		if (VoteRegistry.TryGetVoter(voter.VoteId, voter.SteamId.ToString(), out var voter2))
		{
			VoteRegistry.RemoveVoter(voter2);
			if (voter2.Ballot != VoteBallot.None && VoteRegistry.TryGetVote(voter.VoteId, out var vote))
			{
				EventManager.Trigger(new VoteBallotRemoved(vote, voter2));
			}
		}
	}

	private void OnVoteStatesChanged(NetworkListEvent<VoteState> changeEvent)
	{
		if (!base.IsSpawned)
		{
			return;
		}
		switch (changeEvent.Type)
		{
		case NetworkListEvent<VoteState>.EventType.Add:
			AddVoteToRegistry(changeEvent.Value);
			break;
		case NetworkListEvent<VoteState>.EventType.Value:
			if (changeEvent.Value.Outcome == VoteOutcome.None)
			{
				break;
			}
			goto case NetworkListEvent<VoteState>.EventType.RemoveAt;
		case NetworkListEvent<VoteState>.EventType.RemoveAt:
			RemoveVoteFromRegistry(changeEvent.Value);
			break;
		case NetworkListEvent<VoteState>.EventType.Insert:
		case NetworkListEvent<VoteState>.EventType.Remove:
			break;
		}
	}

	private void OnVoteVotersChanged(NetworkListEvent<VoteVoter> changeEvent)
	{
		if (base.IsSpawned)
		{
			switch (changeEvent.Type)
			{
			case NetworkListEvent<VoteVoter>.EventType.Add:
			case NetworkListEvent<VoteVoter>.EventType.Value:
				AddVoterToRegistry(changeEvent.Value);
				break;
			case NetworkListEvent<VoteVoter>.EventType.RemoveAt:
				RemoveVoterFromRegistry(changeEvent.Value);
				break;
			case NetworkListEvent<VoteVoter>.EventType.Insert:
			case NetworkListEvent<VoteVoter>.EventType.Remove:
				break;
			}
		}
	}

	private void OnVoteCastRequested(VoteCastRequested message)
	{
		VoteRegistry.AddLocalBallotRequest(message.VoteId);
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (CanReevaluateVotes())
		{
			Server_ReevaluateVotes();
		}
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		if (message.OldGameState.Team != message.NewGameState.Team && CanReevaluateVotes())
		{
			Server_ReevaluateVotes();
		}
	}

	private bool CanReevaluateVotes()
	{
		if (base.IsServer && base.IsSpawned)
		{
			return !base.NetworkManager.ShutdownInProgress;
		}
		return false;
	}

	protected override void __initializeVariables()
	{
		if (voteStates == null)
		{
			throw new Exception("VoteManager.voteStates cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		voteStates.Initialize(this);
		__nameNetworkVariable(voteStates, "voteStates");
		NetworkVariableFields.Add(voteStates);
		if (voteVoters == null)
		{
			throw new Exception("VoteManager.voteVoters cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		voteVoters.Initialize(this);
		__nameNetworkVariable(voteVoters, "voteVoters");
		NetworkVariableFields.Add(voteVoters);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "VoteManager";
	}
}
