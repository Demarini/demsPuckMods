using Unity.Collections;

public readonly record struct PlayerSteamIdChanged(Player Player, FixedString32Bytes OldSteamId, FixedString32Bytes NewSteamId) : IEveryoneEvent;
