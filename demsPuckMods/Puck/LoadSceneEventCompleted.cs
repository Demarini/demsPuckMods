using System.Collections.Generic;

public readonly record struct LoadSceneEventCompleted(List<ulong> ClientsThatCompleted, List<ulong> ClientsThatTimedOut, bool IsInitialScene) : IServerEvent;
