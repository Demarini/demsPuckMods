public readonly record struct PlayerKickRequested(Player Player, Player TargetPlayer) : IServerEvent;
