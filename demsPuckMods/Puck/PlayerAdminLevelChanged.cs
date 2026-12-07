public readonly record struct PlayerAdminLevelChanged(Player Player, int OldAdminLevel, int NewAdminLevel) : IEveryoneEvent;
