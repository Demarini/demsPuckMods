public readonly record struct ReadinessChanged(ServerReadinessPhase OldPhase, ServerReadinessPhase NewPhase) : IServerEvent;
