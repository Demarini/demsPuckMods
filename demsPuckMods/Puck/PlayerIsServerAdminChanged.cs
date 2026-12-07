public readonly record struct PlayerIsServerAdminChanged(Player Player, bool OldIsServerAdmin, bool NewIsServerAdmin) : IEveryoneEvent;
