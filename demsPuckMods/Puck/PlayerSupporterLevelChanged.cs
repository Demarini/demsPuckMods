public readonly record struct PlayerSupporterLevelChanged(Player Player, int OldSupporterLevel, int NewSupporterLevel) : IEveryoneEvent;
