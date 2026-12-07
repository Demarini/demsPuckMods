public readonly record struct PlayerMmrChanged(Player Player, int OldMmr, int NewMmr) : IEveryoneEvent;
