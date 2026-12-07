public readonly record struct PlayerGameStateChanged(Player Player, PlayerGameState OldGameState, PlayerGameState NewGameState) : IEveryoneEvent;
