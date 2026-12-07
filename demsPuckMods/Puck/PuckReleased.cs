using UnityEngine;

public readonly record struct PuckReleased(Puck Puck, Player Player, bool IsStick, Vector3 Position, Vector3 Velocity, float ReleasedAt) : IServerEvent;
