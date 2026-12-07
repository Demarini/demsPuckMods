public readonly record struct PuckTouched(Puck Puck, Player Player, bool IsStick) : IServerEvent;
