public readonly record struct ApprovedClientConnected(ulong ClientId, ConnectionApproval ConnectionApproval) : IServerEvent;
