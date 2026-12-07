using System;
using DG.Tweening;

public class Vote
{
	public readonly int Id;

	public readonly string Name;

	public readonly string Title;

	public readonly string Description;

	public readonly string Question;

	public readonly PlayerTeam[] Teams;

	public readonly string Data;

	public readonly Action Enact;

	public readonly string SteamId;

	internal Tween TimeoutTween;

	public Vote(int id, VoteProposal proposal, string steamId)
	{
		Id = id;
		Name = proposal.Name;
		Title = proposal.Title;
		Description = proposal.Description;
		Question = proposal.Question ?? string.Empty;
		Teams = proposal.Teams;
		Data = proposal.Data ?? string.Empty;
		Enact = proposal.Enact;
		SteamId = steamId;
	}
}
