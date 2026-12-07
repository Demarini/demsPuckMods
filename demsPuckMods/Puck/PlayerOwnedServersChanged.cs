using System.Collections.Generic;

public readonly record struct PlayerOwnedServersChanged(IReadOnlyList<PlayerOwnedServerData> OldPlayerOwnedServers, IReadOnlyList<PlayerOwnedServerData> NewPlayerOwnedServers);
