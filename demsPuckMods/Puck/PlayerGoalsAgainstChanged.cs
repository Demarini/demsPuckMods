public readonly record struct PlayerGoalsAgainstChanged(Player Player, int OldGoalsAgainst, int NewGoalsAgainst) : IEveryoneEvent;
