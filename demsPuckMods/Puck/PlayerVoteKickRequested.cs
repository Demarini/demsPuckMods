public readonly record struct PlayerVoteKickRequested(Player Player, Player TargetPlayer) : IServerEvent;
