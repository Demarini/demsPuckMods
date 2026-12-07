public readonly record struct PlayerPositionClaimedByPlayerChanged(PlayerPosition PlayerPosition, Player OldClaimedByPlayer, Player NewClaimedByPlayer) : IEveryoneEvent;
