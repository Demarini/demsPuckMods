public readonly record struct PlayerCanSpawnPropsChanged(Player Player, bool OldCanSpawnProps, bool NewCanSpawnProps) : IEveryoneEvent;
