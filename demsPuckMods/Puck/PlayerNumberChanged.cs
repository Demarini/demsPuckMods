public readonly record struct PlayerNumberChanged(Player Player, int OldNumber, int NewNumber) : IEveryoneEvent;
