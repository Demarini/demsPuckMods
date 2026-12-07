using System;
using UnityEngine;

public readonly record struct PropSpawnRequested(PropType Type, Vector3 Position, Quaternion Rotation, Action<Prop> Spawned = null, Player Spawner = null) : IServerEvent;
