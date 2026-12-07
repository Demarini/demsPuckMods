public readonly record struct GameStateChanged(GameState OldGameState, GameState NewGameState) : IEveryoneEvent;
