using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIVotes : UIView
{
	private readonly record struct VoteRow(Window Root, Label QuestionLabel, VisualElement YesRow, Label YesKeyLabel, VisualElement YesIcon, Label YesCountLabel, VisualElement NoRow, Label NoKeyLabel, VisualElement NoIcon, Label NoCountLabel);

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset voteAsset;

	private KeyedElementList<int, VoteRow> voteRows;

	private readonly List<int> visibleVoteIds = new List<int>();

	private readonly Comparison<int> compareVotes = CompareVotes;

	protected override bool ShouldBeVisible
	{
		get
		{
			if (GlobalStateManager.UIPhase == UIPhase.Playing)
			{
				return VoteRegistry.HasTeamVote(UIView.LocalTeam);
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		voteRows = new KeyedElementList<int, VoteRow>(base.View.Query<VisualElement>("Votes"), CreateVoteRow, (VoteRow row) => row.Root);
	}

	private VoteRow CreateVoteRow(int voteId)
	{
		Window window = voteAsset.Instantiate().Q<Window>("Vote");
		return new VoteRow(window, window.Q<Label>("QuestionLabel"), window.Q("Yes"), window.Q<Label>("YesKeyLabel"), window.Q("YesIcon"), window.Q<Label>("YesCountLabel"), window.Q("No"), window.Q<Label>("NoKeyLabel"), window.Q("NoIcon"), window.Q<Label>("NoCountLabel"));
	}

	private static void PaintVoteRow(VoteState vote, VoteRow row)
	{
		row.Root.Title = "VOTE BY " + GetInitiatorUsername(vote);
		row.QuestionLabel.text = PlayerUtils.ResolvePlayerTags(vote.Question.ToString());
		row.YesCountLabel.text = VoteRegistry.CountBallots(vote.Id, VoteBallot.InFavour).ToString();
		row.NoCountLabel.text = VoteRegistry.CountBallots(vote.Id, VoteBallot.Against).ToString();
	}

	private static string GetInitiatorUsername(VoteState vote)
	{
		Player playerBySteamId = PlayerRegistry.GetPlayerBySteamId(vote.SteamId.ToString());
		if (!playerBySteamId)
		{
			return string.Empty;
		}
		return PlayerUtils.WrapInTeamColor(PlayerUtils.GetDisplayName(playerBySteamId), playerBySteamId.Team);
	}

	private static void PaintBallot(VoteRow row, VoteBallot ballot, bool isPending, string yesKey, string noKey)
	{
		Visibility visibility = ((!isPending) ? Visibility.Hidden : Visibility.Visible);
		row.YesKeyLabel.text = yesKey;
		row.NoKeyLabel.text = noKey;
		row.YesKeyLabel.style.visibility = visibility;
		row.NoKeyLabel.style.visibility = visibility;
		row.YesIcon.EnableInClassList("voted", ballot == VoteBallot.InFavour);
		row.NoIcon.EnableInClassList("voted", ballot == VoteBallot.Against);
		row.YesRow.EnableInClassList("unchosen", ballot == VoteBallot.Against);
		row.NoRow.EnableInClassList("unchosen", ballot == VoteBallot.InFavour);
	}

	private static VoteBallot GetLocalBallot(Player localPlayer, int voteId)
	{
		if (!localPlayer || !VoteRegistry.TryGetVoter(voteId, localPlayer.SteamId, out var voter))
		{
			return VoteBallot.None;
		}
		return voter.Ballot;
	}

	private static int GetPendingVoteId()
	{
		if (!VoteRegistry.TryGetLocalPendingVote(out var vote))
		{
			return -1;
		}
		return vote.Id;
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<VoteStarted>(OnVoteStarted);
		Subscribe<VoteBallotAdded>(OnVoteBallotAdded);
		Subscribe<VoteBallotRemoved>(OnVoteBallotRemoved);
		Subscribe<VoteEnded>(OnVoteEnded);
		Subscribe<VoteCastRequested>(OnVoteCastRequested);
		Subscribe<PlayerSpawned>(OnPlayerSpawned);
		Subscribe<PlayerDespawned>(OnPlayerDespawned);
		Subscribe<PlayerGameStateChanged>(OnPlayerGameStateChanged);
		Subscribe<PlayerUsernameChanged>(OnPlayerUsernameChanged);
		Subscribe<KeyBindsLoaded>(OnKeyBindsLoaded);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
		Subscribe<KeyBindsSaved>(OnKeyBindsSaved);
	}

	private void OnVoteStarted(VoteStarted message)
	{
		MarkDirty();
	}

	private void OnVoteBallotAdded(VoteBallotAdded message)
	{
		MarkDirty();
	}

	private void OnVoteBallotRemoved(VoteBallotRemoved message)
	{
		MarkDirty();
	}

	private void OnVoteEnded(VoteEnded message)
	{
		MarkDirty();
	}

	private void OnVoteCastRequested(VoteCastRequested message)
	{
		MarkDirty();
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		MarkDirty();
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		MarkDirty();
	}

	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		MarkDirty();
	}

	private void OnPlayerUsernameChanged(PlayerUsernameChanged message)
	{
		MarkDirty();
	}

	private void OnKeyBindsLoaded(KeyBindsLoaded message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnKeyBindsSaved(KeyBindsSaved message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		CollectVisibleVotes();
		voteRows.Reconcile(visibleVoteIds);
		PaintVoteRows();
		voteRows.Sort(compareVotes);
	}

	private void PaintVoteRows()
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		int pendingVoteId = GetPendingVoteId();
		string keyBindDisplayString = InputManager.GetKeyBindDisplayString(InputManager.VoteYesAction);
		string keyBindDisplayString2 = InputManager.GetKeyBindDisplayString(InputManager.VoteNoAction);
		for (int i = 0; i < visibleVoteIds.Count; i++)
		{
			int num = visibleVoteIds[i];
			bool isPending = num == pendingVoteId;
			if (VoteRegistry.TryGetVote(num, out var vote) && voteRows.TryGet(num, out var row))
			{
				PaintVoteRow(vote, row);
				PaintBallot(row, GetLocalBallot(localPlayer, num), isPending, keyBindDisplayString, keyBindDisplayString2);
			}
		}
	}

	private static int CompareVotes(int voteIdA, int voteIdB)
	{
		bool flag = VoteRegistry.HasLocalPlayerAnswered(voteIdA);
		bool flag2 = VoteRegistry.HasLocalPlayerAnswered(voteIdB);
		if (flag != flag2)
		{
			return flag.CompareTo(flag2);
		}
		return voteIdB.CompareTo(voteIdA);
	}

	private void CollectVisibleVotes()
	{
		IReadOnlyList<VoteState> votes = VoteRegistry.Votes;
		PlayerTeam localTeam = UIView.LocalTeam;
		visibleVoteIds.Clear();
		for (int i = 0; i < votes.Count; i++)
		{
			if (votes[i].IncludesTeam(localTeam))
			{
				visibleVoteIds.Add(votes[i].Id);
			}
		}
	}
}
