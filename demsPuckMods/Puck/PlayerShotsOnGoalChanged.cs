public readonly record struct PlayerShotsOnGoalChanged(Player Player, int OldShotsOnGoal, int NewShotsOnGoal) : IEveryoneEvent;
