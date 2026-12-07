public readonly record struct ServerChanged(Server OldServer, Server NewServer) : IEveryoneEvent;
