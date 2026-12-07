using System;
using UnityEngine;

public readonly record struct PuckSpawnRequested(Vector3 Position, Quaternion Rotation, bool IsReplay = false, Action<Puck> Spawned = null) : IServerEvent;
