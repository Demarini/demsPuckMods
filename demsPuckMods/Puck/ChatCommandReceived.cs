public readonly record struct ChatCommandReceived(ulong ClientId, string Command, string[] Args) : IServerEvent;
