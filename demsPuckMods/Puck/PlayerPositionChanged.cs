public readonly record struct PlayerPositionChanged(Player Player, PlayerPosition OldPlayerPosition, PlayerPosition NewPlayerPosition) : IEveryoneEvent;
