public readonly record struct PlayerSavesChanged(Player Player, int OldSaves, int NewSaves) : IEveryoneEvent;
