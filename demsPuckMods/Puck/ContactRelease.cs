using UnityEngine;

public readonly record struct ContactRelease(GameObject Other, Vector3 Position, Vector3 Velocity, float ReleasedAt);
