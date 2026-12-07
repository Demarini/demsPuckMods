public readonly record struct ApprovedClientDisconnected(ulong ClientId, ConnectionApproval ConnectionApproval) : IServerEvent;
