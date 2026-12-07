public readonly record struct PlayerIsMutedChanged(Player Player, bool OldIsMuted, bool NewIsMuted) : IEveryoneEvent;
