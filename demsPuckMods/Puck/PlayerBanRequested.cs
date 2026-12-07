public readonly record struct PlayerBanRequested(Player Player, Player TargetPlayer) : IServerEvent;
