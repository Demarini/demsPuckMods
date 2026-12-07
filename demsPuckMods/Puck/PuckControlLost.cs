public readonly record struct PuckControlLost(Puck Puck, Player Player, PuckControlLossReason Reason) : IServerEvent;
