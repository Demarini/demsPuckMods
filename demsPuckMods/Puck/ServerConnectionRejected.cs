public readonly record struct ServerConnectionRejected(ulong ClientId, ConnectionApproval ConnectionApproval, ConnectionRejectionCode RejectionCode) : IServerEvent;
