using System;

public readonly record struct VoteProposal(string Name, string Title, string Description, string Question, PlayerTeam[] Teams, Action Enact, string Data = "");
