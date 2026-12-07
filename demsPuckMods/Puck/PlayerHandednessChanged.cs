public readonly record struct PlayerHandednessChanged(Player Player, PlayerHandedness OldHandedness, PlayerHandedness NewHandedness) : IEveryoneEvent;
