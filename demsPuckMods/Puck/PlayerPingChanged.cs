public readonly record struct PlayerPingChanged(Player Player, ulong OldPing, ulong NewPing) : IEveryoneEvent;
