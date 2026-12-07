public readonly record struct PlayerAssistsChanged(Player Player, int OldAssists, int NewAssists) : IEveryoneEvent;
