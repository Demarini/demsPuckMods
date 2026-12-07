using Unity.Collections;

public readonly record struct PlayerUsernameChanged(Player Player, FixedString32Bytes OldUsername, FixedString32Bytes NewUsername) : IEveryoneEvent;
