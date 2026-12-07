public readonly record struct PlayerGoalsChanged(Player Player, int OldGoals, int NewGoals) : IEveryoneEvent;
